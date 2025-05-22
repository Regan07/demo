using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using DigitoolService.Lib.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DigitoolService.Lib
{
    public class DigicareServices
    {
        private readonly IConfiguration _configuration;
        public DigicareServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Documentation Link 
        // https://ap-prod.digicare.no/api/swagger-ui

        private async Task<DigicareAuthResponse> getAccessToken(DigiCareApiConfiguration digiCareApiConfiguration)
        {
            var httpClient = new HttpClient();
            var requestUri = new Uri(digiCareApiConfiguration.AuthUrl);

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("grant_type", "client_credentials");
            urlencoded.Add("client_id", digiCareApiConfiguration.ClientId);
            urlencoded.Add("client_secret", digiCareApiConfiguration.ClientSecret);
            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var response = await httpClient.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();

            var authResponse = JsonConvert.DeserializeObject<DigicareAuthResponse>(result);

            return authResponse;
        }

        private async Task<List<DigicareReceiptWithTenantInfo>> readAllReceipts(DigiCareApiConfiguration digiCareApiConfiguration)
        {
            var receipts = new List<DigicareReceiptWithTenantInfo>();

            var page = 1;
            var recordsPerPage = 1000;
            var hasNaxtPage = true;

            var tokenObj = await getAccessToken(digiCareApiConfiguration);


            while (hasNaxtPage)
            {
                var httpClient = new HttpClient();
                var requestUri = new Uri(digiCareApiConfiguration.BaseUrl + $"receipts?page={page}&per_page={recordsPerPage}");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{tokenObj.access_token}");

                var response = await httpClient.GetAsync(requestUri);
                var result = await response.Content.ReadAsStringAsync();

                var listItems = JsonConvert.DeserializeObject<List<DigicareReceiptWithTenantInfo>>(result);

                page += 1;

                if (listItems != null && listItems.Count > 0)
                {
                    receipts.AddRange(listItems);
                }
                else
                {
                    hasNaxtPage = false;
                }

                Thread.Sleep(2000); 
            }

            var validReceipts = new List<DigicareReceiptWithTenantInfo>();
            if (receipts != null && receipts.Any())
            {
                foreach (var receipt in receipts)
                {
                    // Invoice_{invoicenumber}_{organization_number}_1686120397244_receipt.xml
                    // Invoice_30029_42342344_1686120397244_receipt.xml
                    //receipt.filename = "Invoice_30029_42342344_1686120397244_receipt.xml";
                    string[] fileNameParts = receipt.filename.Split('_');
                    if (fileNameParts.Length == 5)
                    {
                        string timestampString = fileNameParts[3];
                        receipt.OrganizationNumber = fileNameParts[1]; // second part will be org number as per our logic
                        long timestamp = 0;
                        if (long.TryParse(timestampString, out timestamp))
                        {
                            // Conversion succeeded, use the 'timestamp' variable
                            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
                            receipt.EhfTime = dateTimeOffset.LocalDateTime;
                        }

                        if (receipt.EhfTime != null && !string.IsNullOrEmpty(receipt.OrganizationNumber))
                        {
                            receipt.InvoiceNumber = fileNameParts[2]; // third part will be org number as per our logic
                            validReceipts.Add(receipt);
                        }
                    }
                }
            }

            return validReceipts;
        }

        private async void UpdateEhfStatus(IEnumerable<Tenant> tenants, string adminDBConnString)
        {
            AdminDBRepository<DigiCareApiConfiguration> digiCareConfigRepo = new AdminDBRepository<DigiCareApiConfiguration>(adminDBConnString);
            var digicareConfig = digiCareConfigRepo.GetSingle(x => x.Id > 0);

            if (digicareConfig != null)
            {
                var receipts = await readAllReceipts(digicareConfig);
                if (receipts.Any())
                {
                    var groupByOrganizationNumber = receipts.GroupBy(x => x.OrganizationNumber);
                    foreach (var item in groupByOrganizationNumber)
                    {
                        var orgNo = item.Key;
                        var tenant = tenants.FirstOrDefault(x => x.OrganizationNumber == orgNo); // it should matched with organization number
                        if (tenant != null)
                        {
                            var orgReceipts = item.ToList();
                            if (orgReceipts != null && orgReceipts.Any())
                            {
                                DBRepository<Invoice> invoiceRepo = new DBRepository<Invoice>(_configuration, tenant);
                                var invoiceNumbersFromReceipts = orgReceipts.Where(x => !string.IsNullOrEmpty(x.InvoiceNumber)).Select(x => x.InvoiceNumber).ToList();

                                var invoices = invoiceRepo.GetMultiple(x => x.Number != null && x.Number > 0 && invoiceNumbersFromReceipts.Contains(x.Number.ToString()));

                                if (invoices != null && invoices.Any())
                                {
                                    var inoviceIds = invoices.Select(x => x.Id);
                                    DBRepository<InvoiceActivity> invoiceActivityRepo = new DBRepository<InvoiceActivity>(_configuration, tenant);
                                    var allInvoiceActivities = invoiceActivityRepo.GetMultiple(x => x.Type == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF && inoviceIds.Contains(x.Invoice_Id));

                                    var inoviceReceiptsGroupedByNumber = orgReceipts.GroupBy(x => x.InvoiceNumber);

                                    foreach (var sameInvoiceNumberReceiptGrp in inoviceReceiptsGroupedByNumber)
                                    {
                                        foreach (var invoiceReciept in sameInvoiceNumberReceiptGrp)
                                        {
                                            var inoviceNumber = sameInvoiceNumberReceiptGrp.Key;
                                            var sameInvoiceNumberReceipts = sameInvoiceNumberReceiptGrp.ToList();
                                            if (sameInvoiceNumberReceipts != null && sameInvoiceNumberReceipts.Any())
                                            {

                                                var invoiceObj = invoices.FirstOrDefault(x => x.Number.ToString() == inoviceNumber);
                                                if (invoiceObj != null)
                                                {
                                                    var invoiceActivities = allInvoiceActivities.Where(x => x.Invoice_Id == invoiceObj.Id && string.IsNullOrEmpty(x.MailStatus));
                                                    if (invoiceActivities != null && invoiceActivities.Any())
                                                    {
                                                        //
                                                        if (invoiceActivities.Count() == 1)
                                                        {
                                                            var invoiceActivityObj = invoiceActivities.FirstOrDefault();
                                                            invoiceActivityObj.MailStatus = invoiceReciept.deliveryStatus;
                                                            invoiceActivityRepo.Update(invoiceActivityObj);

                                                            //
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }

        public async void SendEhfStatusAlert(IEnumerable<Tenant> tenants, string adminDBConnString)
        {
            try
            {
                AdminDBRepository<DigiCareApiConfiguration> digiCareConfigRepo = new AdminDBRepository<DigiCareApiConfiguration>(adminDBConnString);
                var digicareConfig = digiCareConfigRepo.GetSingle(x => x.Id > 0);

                if (digicareConfig != null && (digicareConfig.LastEhfStatusNotifiedAt == null || digicareConfig.LastEhfStatusNotifiedAt.Value.Date < DateTime.Now.Date))
                {
                    Log.Info("SendEhfStatusAlert() is called!");
                    var currentTime = DateTime.Now;

                    var receipts = await readAllReceipts(digicareConfig);

                    var receiptsToSendStatus = new List<DigicareReceiptWithTenantInfo>();

                    if (receipts != null && receipts.Any())
                    {
                        Log.Info($"{receipts.Count} number of receipts found!");
                        foreach (var receipt in receipts)
                        {
                            bool isValidReceiptToSendStatus = false;
                            if (receipt.deliveryStatus != "SUCCESS")
                            {
                                isValidReceiptToSendStatus = true;
                            }
                            else
                            {
                                if (digicareConfig.LastEhfStatusNotifiedAt == null)
                                {
                                    isValidReceiptToSendStatus = true;
                                }
                                else if (receipt.EhfTime >= digicareConfig.LastEhfStatusNotifiedAt)
                                {
                                    isValidReceiptToSendStatus = true;
                                }
                            }

                            if (isValidReceiptToSendStatus)
                            {
                                receiptsToSendStatus.Add(receipt);
                            }
                        }

                        if (receiptsToSendStatus.Any())
                        {
                            string statusInfoHtmlContent = string.Empty;

                            var groupByOrganizationNumber = receiptsToSendStatus.GroupBy(x => x.OrganizationNumber);
                            foreach (var item in groupByOrganizationNumber)
                            {
                                var orgNo = item.Key;
                                var tenant = tenants.FirstOrDefault(x => x.OrganizationNumber == orgNo); // it should matched with organization number
                                if (tenant != null)
                                {
                                    var orgReceipts = item.ToList();
                                    if (orgReceipts != null && orgReceipts.Any())
                                    {
                                        DBRepository<Invoice> invoiceRepo = new DBRepository<Invoice>(_configuration, tenant);
                                        var invoiceNumbersFromReceipts = orgReceipts.Where(x => !string.IsNullOrEmpty(x.InvoiceNumber)).Select(x => x.InvoiceNumber).ToList();

                                        var invoices = invoiceRepo.GetMultiple(x => x.Number != null && x.Number > 0 && invoiceNumbersFromReceipts.Contains(x.Number.ToString()));

                                        statusInfoHtmlContent += $"<p> Tenant name : {tenant.Name} </p>"
                                            + @" <table>
                                            <tr>
                                                <th width='25%'> Invoice number </th>
                                                <th width='25%'> Ehf sent on </th>
                                                <th width='25%'> File name </th>
                                                <th width='25%'> Delivery status </th>
                                            </tr>";

                                        foreach (var receipt in orgReceipts)
                                        {
                                            var invoiceObj = invoices.FirstOrDefault(x => x.Number.ToString() == receipt.InvoiceNumber);

                                            statusInfoHtmlContent += $"<tr>" +
                                                $"<td>{receipt.InvoiceNumber} </td>" +
                                                $"<td>{(invoiceObj != null && invoiceObj.EHFSentOn != null ? invoiceObj.EHFSentOn.Value.ToString("dd.MM.yyyy HH:mm") : string.Empty)}</td>" +
                                                $"<td>{receipt.filename}</td>" +
                                                $"<td>{receipt.deliveryStatus}</td>" +
                                                $"</tr>";
                                        }
                                        statusInfoHtmlContent += @"</table>";
                                    }
                                }
                                else
                                {
                                    Log.Error("DigicareServices : SendEhfStatusAlert() -> No tenant found for this organization number:" + orgNo);
                                }
                            }

                            if (!string.IsNullOrEmpty(statusInfoHtmlContent))
                            {
                                SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                                var smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration();

                                string body = @"<!DOCTYPE html>
                                <html>
                                    <head>
                                        <style>
                                            td, th {
                                              border: 1px solid #dddddd;
                                              padding: 8px;
                                            }
                                            table {
                                              width: 100%;
                                            }
                                        </style>
                                    </head>
                                <body>"
                                      + $"{statusInfoHtmlContent}"
                                      + "</body>" +
                                      "</html>";

                                string subject = $"Ehf Status Notification (from Digicare)";
                                var to = digicareConfig.ResponsiblePersonEmails.Split(';').ToList();
                                MailSender.SendMailAsync(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, body, new List<AttachmentModel>());
                            }

                            // delete the success status receipts
                            //foreach (var receipt in receipts)
                            //{
                            //    if (receipt.deliveryStatus == "SUCCESS")
                            //    {
                            //        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{tokenObj.access_token}");
                            //        // response = await httpClient.DeleteAsync(new Uri(ApiUrl + $"receipts/{receipt.id}"));
                            //    }
                            //}

                            digicareConfig.LastEhfStatusNotifiedAt = currentTime;
                            digicareConfig = digiCareConfigRepo.Update(digicareConfig);
                        }

                    }
                    else
                    {
                        Log.Info("No receipt was found!");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("SendEhfStatusAlert() " + ex.ToString());
            }
        }
    }
}

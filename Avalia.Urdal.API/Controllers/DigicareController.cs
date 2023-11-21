using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;
using NuGet.Packaging;
using Spire.Pdf.Grid;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Web;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DigicareController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAdminDBRepository<DigiCareApiConfiguration> _digiCareConfigRepo;
       // private readonly IAdminDBRepository<Tenant> _tenantRepo;

        public DigicareController(IConfiguration configuration,
                                  IAdminDBRepository<DigiCareApiConfiguration> digiCareConfigRepo
                                //  IAdminDBRepository<Tenant> tenantRepo
                                )
        {
            _configuration = configuration;
            _digiCareConfigRepo = digiCareConfigRepo;
        }

        [HttpPost]
        [Route("auth")]
        public async Task<ActionResult<DigicareAuthResponse>> Auth(LoginModel model)
        {
            if (model.UserName == "avalia@avalia.no" && model.Password == "@valia9919!")
            {
                var digicareConfig = await _digiCareConfigRepo.GetSingle(x => x.Id > 0);

                if (digicareConfig != null)
                {
                    var response = await getAccessToken(digicareConfig);

                    return response;
                }
            }
            return Unauthorized();
        }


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


        private async Task<List<DigicareReceiptWithTenantInfo>> readAllReceipts(DigiCareApiConfiguration digiCareApiConfiguration, string accessToken)
        {
            var receipts = new List<DigicareReceiptWithTenantInfo>();

            var page = 1;
            var recordsPerPage = 1000;
            var hasNaxtPage = true;

            // var tokenObj = await getAccessToken(digiCareApiConfiguration);


            while (hasNaxtPage)
            {
                var httpClient = new HttpClient();
                var requestUri = new Uri(digiCareApiConfiguration.BaseUrl + $"receipts?page={page}&per_page={recordsPerPage}");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");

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
            }

            return receipts;
        }

        [HttpGet]
        [Route("get_receipts")]
        public async Task<ActionResult<List<DigicareReceiptsByTenant>>> GetAllReceipts()
        {
            var accessToken = getAuthToken();

            if (string.IsNullOrEmpty(accessToken))
            {
                return Unauthorized();
            }

            var result = new List<DigicareReceiptsByTenant>();

            var newReceipts = new List<DigicareReceiptWithTenantInfo>();

            var digicareConfig = await _digiCareConfigRepo.GetSingle(x => x.Id > 0);

            if (digicareConfig != null)
            {
                var currentTime = DateTime.Now;

                var receipts = await readAllReceipts(digicareConfig, accessToken);
                List<Tenant> allTenants = new List<Tenant>();
                {
                    //get digitool tenants
                    string digitoolAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=DigitoolAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";
                    IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(digitoolAdminConnString);
                    var digitoolTenants = await adminDBRepository.GetAll();
                    allTenants.AddRange(digitoolTenants);
                }

                {
                    //get novap tenants
                    string novapAdminConnString = "Server=vm-avaliacrm\\SQLEXPRESS;initial catalog=NovapDigitalAdmin;User Id=developer;Password=VNXpp9wXjRbweAfr7kfY4QJK;MultipleActiveResultSets=True;TrustServerCertificate=true;";
                    IAdminDBRepository<Tenant> novapAdminDBRepository = new AdminDBRepository<Tenant>(novapAdminConnString);
                    var novapTenants = await novapAdminDBRepository.GetAll();
                    allTenants.AddRange(novapTenants);
                }


                if (receipts != null && receipts.Count > 0)
                {
                    foreach (var receipt in receipts)
                    {
                        string[] fileNameParts = receipt.filename.Split('_');
                        if (fileNameParts.Length == 5)
                        {
                            string timestampString = fileNameParts[3];
                            long timestamp = 0;
                            receipt.date = null;
                            if (long.TryParse(timestampString, out timestamp))
                            {
                                // Conversion succeeded, use the 'timestamp' variable
                                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
                                receipt.date = dateTimeOffset.LocalDateTime;
                            }

                            if (receipt.date != null)
                            {
                                receipt.OrganizationNumber = fileNameParts[1]; // second part will be org number as per our logic
                                receipt.InvoiceNumber = fileNameParts[2]; // third part will be org number as per our logic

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
                                    else if (receipt.date >= digicareConfig.LastEhfStatusNotifiedAt)
                                    {
                                        isValidReceiptToSendStatus = true;
                                    }
                                }

                                if (isValidReceiptToSendStatus)
                                {
                                    newReceipts.Add(receipt);
                                }
                            }
                        }
                    }

                    if (newReceipts.Count > 0)
                    {
                        newReceipts = newReceipts.OrderByDescending(x => x.date).ToList();

                        string statusInfoHtmlContent = string.Empty;

                        var groupByOrganizationNumber = newReceipts.GroupBy(x => x.OrganizationNumber);
                        foreach (var item in groupByOrganizationNumber)
                        {
                            var orgNo = item.Key;
                            if (!string.IsNullOrEmpty(orgNo))
                            {
                                var tenant = allTenants.FirstOrDefault(x => x.OrganizationNumber == orgNo); // it should matched with organization number
                                if (tenant != null)
                                {
                                    var orgReceipts = item.ToList();
                                    if (orgReceipts != null && orgReceipts.Count > 0)
                                    {
                                        DBRepository<Invoice> invoiceRepo = new DBRepository<Invoice>(_configuration, tenant.DBName);
                                        var invoiceNumbersFromReceipts = orgReceipts.Where(x => !string.IsNullOrEmpty(x.InvoiceNumber)).Select(x => x.InvoiceNumber).ToList();

                                        var invoices = await invoiceRepo.GetMultiple(x => x.Number != null && x.Number > 0 && invoiceNumbersFromReceipts.Contains(x.Number.ToString()));
                                        var tenantRepecipts = new DigicareReceiptsByTenant();
                                        tenantRepecipts.TenantName = tenant.Name;
                                        tenantRepecipts.Receipts = new List<DigicareReceiptWithTenantInfo>();

                                        foreach (var receipt in orgReceipts)
                                        {
                                            var invoiceObj = invoices.FirstOrDefault(x => x.Number.ToString() == receipt.InvoiceNumber);
                                            receipt.EHFSentOn = invoiceObj != null ? invoiceObj.EHFSentOn : null;

                                            tenantRepecipts.Receipts.Add(receipt);
                                        }

                                        result.Add(tenantRepecipts);

                                    }
                                }
                            }
                        }

                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("download/{receipt_id}")]
        public async Task<ActionResult<string>> DownloadReceipt(string receipt_id, string invoiceNumber)
        {
            var accessToken = getAuthToken();

            if (string.IsNullOrEmpty(accessToken))
            {
                return Unauthorized();
            }

            var digicareConfig = await _digiCareConfigRepo.GetSingle(x => x.Id > 0);
            var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await httpClient.GetAsync(new Uri(digicareConfig.BaseUrl + $"receipts/{receipt_id}"));
            string filePath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), $"{invoiceNumber}_{receipt_id}.xml");
            if(System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            using (var fs = new FileStream(filePath,
                System.IO.FileMode.CreateNew))
            {
                await response.Content.CopyToAsync(fs);
            }
            return Path.GetFileName(filePath);
        }

        [HttpDelete]
        [Route("{receipt_id}")]
        public async Task<ActionResult<bool>> DeleteReceipt(string receipt_id)
        {
            var accessToken = getAuthToken();

            if (string.IsNullOrEmpty(accessToken))
            {
                return Unauthorized();
            }

            var digicareConfig = await _digiCareConfigRepo.GetSingle(x => x.Id > 0);

            if (digicareConfig != null)
            {
                var httpClient = new HttpClient();

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                await httpClient.DeleteAsync(new Uri(digicareConfig.BaseUrl + $"receipts/{receipt_id}"));

                return Ok(true);
            }

            return true;
        }


        private string getAuthToken()
        {
            string accessToken = string.Empty;
            if (Request.Headers != null && Request.Headers.ContainsKey(Constants.DIGICARE_API_HEADER))
            {
                accessToken = Request.Headers[Constants.DIGICARE_API_HEADER];
            }
            return accessToken;
        }

    }
}

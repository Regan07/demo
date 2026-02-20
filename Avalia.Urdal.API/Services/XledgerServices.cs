using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using CsvHelper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using NuGet.Versioning;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class XledgerServices : IXledgerServices
    {
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<PaymentMethod> _paymentMethodRepository;
        private readonly IDBRepository<XledgerConfiguration> _xledgerRepository;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IMailServices _mailServices;
        private readonly IAuthServices _authServices;

        public XledgerServices(IDBRepository<Invoice> invoicesRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<PaymentMethod> paymentMethodRepository,
            IDBRepository<XledgerConfiguration> xledgerRepository,
            ISmtpConfiguration smtpConfiguration,
            IMailServices mailServices,
            IAuthServices authServices)
        {
            _invoicesRepository = invoicesRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _currencyListRepository = currencyListRepository;
            _orderRepository = orderRepository;
            _smtpConfiguration = smtpConfiguration;
            _paymentMethodRepository = paymentMethodRepository;
            _xledgerRepository = xledgerRepository;
            _mailServices = mailServices;
            _authServices = authServices;
        }

        public void CreateInvoice()
        {

        }

        public async Task<string> CreateImportFile(List<int> invoiceIds)
        {
            List<XledgerGL2CSVModel> records = new List<XledgerGL2CSVModel>();
            var invoicesList = await _invoicesRepository.GetMultiple(x => invoiceIds.Contains(x.Id));
            var invoices = invoicesList.OrderBy(x => x.Number).ToList();
            var allInvoiceItems = await _invoiceItemsRepository.GetMultiple(x => invoiceIds.Contains(x.Invoice_Id));
            var allCurrencies = await _currencyListRepository.GetAll();
            var allPaymentMethods = await _paymentMethodRepository.GetAll();
            foreach (var invoiceObj in invoices)
            {
                if (invoiceObj == null)
                {
                    throw new Exception("Invoice not found!");
                }

                var customerObj = invoiceObj.CustomerData != null ? JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData) : null; // _customersRepository.GetById(invoiceObj.Customer_Id ?? 0);
                if (customerObj == null)
                {
                    throw new Exception("Customer not found!");
                }


                string currency = string.Empty;
                string paymentMethod1 = string.Empty;
                var orderObj = await _orderRepository.GetById(invoiceObj.Order_Id);
                var currencyObj = allCurrencies.FirstOrDefault(x => x.Id == invoiceObj.InvoiceCurrencyId);
                if (currencyObj != null)
                {
                    currency = currencyObj.Name;
                }
                
                if (orderObj != null)
                {
                    var paymentMethod = allPaymentMethods.FirstOrDefault(x => x.Id == orderObj.PaymentMethod1);
                    if (paymentMethod != null)
                    {
                        paymentMethod1 = paymentMethod.Name;
                    }
                }
                if (string.IsNullOrEmpty(currency))
                {
                    currency = "NOK";
                }

                var customerAddress = invoiceObj.CustomerAddressData != null ? JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData) : null;
                if (customerAddress == null)
                {
                    customerAddress = new CustomerAddress();
                }
                if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT)
                {
                    throw new Exception("Invoice is still in draft!");
                }

                string invoiceNumber = string.Empty;
                if (invoiceObj.Number != null)
                {
                    invoiceNumber = invoiceObj.Number.ToString();
                }

                decimal totalSum = 0;
                decimal mva = 0;
                var invoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == invoiceObj.Id).ToList();
                if (invoiceItems != null)
                {
                    foreach (var item in invoiceItems)
                    {
                        totalSum = totalSum + (decimal)item.Sum_Ex_Vat;
                        mva = mva + (decimal)((item.Sum_Ex_Vat * item.Vat) / 100);
                    }
                }

                mva = Math.Round(mva, 2, MidpointRounding.AwayFromZero);
                decimal grandTotal = totalSum + mva;
                var invoiceTotalVal = Math.Round(totalSum + mva, 2, MidpointRounding.AwayFromZero);
                decimal totalSumRoundedValue = Math.Round(invoiceTotalVal, MidpointRounding.AwayFromZero);

                // var invoiceItems = _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);
                //  string kidNumber = _invoiceServices.CreateInvoiceKIDNumber(invoiceNumber, customerObj.Custom_Number);

                //   foreach (var item in invoiceItems)
                //   {
                XledgerGL2CSVModel row = new XledgerGL2CSVModel();
                row.Field_1 = "_";// item.Id.ToString();
                row.Field_2 = string.Empty;//VERIFY
                row.Field_3 = "AR";//VERIFY
                row.Field_4 = invoiceNumber;// invoiceObj.Type.ToString();//VERIFY
                row.Field_5 = string.Empty;//VERIFY
                row.Field_6 = string.Empty;//*
                row.Field_7 = invoiceObj.Invoice_Date.Value.ToString("yyyyMMdd");

                string field_8_Value = "3010";
                if (mva == 0)
                {
                    field_8_Value = "3100";
                }
                row.Field_8 = field_8_Value;
                row.Field_9 = string.Empty;
                row.Field_10 = string.Empty;
                row.Field_11 = string.Empty;
                row.Field_12 = string.Empty;
                row.Field_13 = string.Empty;
                row.Field_14 = string.Empty;
                row.Field_15 = invoiceObj.Invoice_Date.Value.ToString("yyyyMMdd");
                row.Field_16 = invoiceNumber;
                row.Field_17 = string.Empty;
                row.Field_18 = string.Empty;
                row.Field_19 = string.Empty;
                row.Field_20 = string.Empty;
                row.Field_21 = string.Empty;

                if (currency == "EUR")
                {
                    row.Field_22 = "20";
                    row.Field_23 = "EUR";
                }
                else
                {//by default nok
                    row.Field_22 = "2";
                    row.Field_23 = "NO";
                }

                decimal totalInvoice = totalSumRoundedValue;
                totalInvoice = totalInvoice * -1;
                string totalInvoiceStr = String.Format(CultureInfo.InvariantCulture, "{0:0.00000}", totalInvoice);
                row.Field_24 = totalInvoiceStr;

                decimal? exchangeRate = 1;
                if (currencyObj != null && currency != "NOK")
                {
                    exchangeRate = invoiceObj.CurrencyRate;
                }

                var invoiceValueInNOK = totalInvoice * (decimal)exchangeRate;
                string totalInvoiceStrInNOK = String.Format(CultureInfo.InvariantCulture, "{0:0.00000}", invoiceValueInNOK);

                row.Field_25 = totalInvoiceStrInNOK;

                row.Field_26 = string.Empty;
                row.Field_27 = string.Empty;
                row.Field_28 = string.Empty;
                row.Field_29 = string.Empty;
                row.Field_30 = string.Empty;
                row.Field_31 = string.Empty;
                row.Field_32 = string.Empty;
                row.Field_33 = string.Empty;
                row.Field_34 = string.Empty;
                row.Field_35 = string.Empty;
                row.Field_36 = string.Empty;
                row.Field_37 = string.Empty;
                row.Field_38 = string.Empty;
                row.Field_39 = string.Empty;
                row.Field_40 = string.Empty;
                row.Field_41 = string.Empty;
                row.Field_42 = string.Empty;
                row.Field_43 = string.Empty;
                row.Field_44 = string.Empty;
                row.Field_45 = string.Empty;
                row.Field_46 = string.Empty;
                row.Field_47 = string.Empty;
                row.Field_48 = string.Empty;
                row.Field_49 = "x";

                records.Add(row);

                //prepare the second row
                var secondRow = CommonHelper.Clone<XledgerGL2CSVModel>(row);
                if (paymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT
                    || paymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_EN
                    || paymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_LOWERCASE
                    || paymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_EN_LOWERCASE)
                {
                    secondRow.Field_8 = "1500";
                }
                else
                {
                    secondRow.Field_8 = "1513";
                }

                secondRow.Field_13 = customerObj.Custom_Number != null ? customerObj.Custom_Number.ToString() : string.Empty;
                secondRow.Field_14 = customerObj.Name != null ? customerObj.Name : string.Empty;
                secondRow.Field_17 = "9110900000000000";
                secondRow.Field_18 = invoiceObj.Due_Date.Value.ToString("yyyyMMdd");
                secondRow.Field_22 = string.Empty;
                totalInvoice = totalSumRoundedValue;
                totalInvoiceStr = String.Format(CultureInfo.InvariantCulture, "{0:0.00000}", totalInvoice);
                secondRow.Field_24 = totalInvoiceStr;

                exchangeRate = 1;
                if (currencyObj != null && currency != "NOK")
                {
                    exchangeRate = invoiceObj.CurrencyRate;
                }

                invoiceValueInNOK = totalInvoice * (decimal)exchangeRate;
                totalInvoiceStrInNOK = String.Format(CultureInfo.InvariantCulture, "{0:0.00000}", invoiceValueInNOK);


                secondRow.Field_25 = totalInvoiceStrInNOK;

                secondRow.Field_29 = customerAddress.Address1 != null ? customerAddress.Address1 : string.Empty;
                secondRow.Field_31 = customerAddress.PostCode != null ? customerAddress.PostCode : string.Empty;
                secondRow.Field_32 = customerAddress.City != null ? customerAddress.City : string.Empty;
                secondRow.Field_35 = customerAddress.Address1 != null ? customerAddress.Address1 : string.Empty;
                secondRow.Field_37 = customerAddress.PostCode != null ? customerAddress.PostCode : string.Empty;
                secondRow.Field_38 = customerAddress.City != null ? customerAddress.City : string.Empty;
                string email = string.Empty;
                if (!string.IsNullOrEmpty(customerObj.Invoice_Email))
                {
                    email = customerObj.Invoice_Email;
                }
                else if (!string.IsNullOrEmpty(customerObj.Email))
                {
                    email = customerObj.Email;
                }
                secondRow.Field_42 = email;
                records.Add(secondRow);
                //  }
            }

            string tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string fileName = $"xLedger_GL02_{DateTime.Now.ToString("ddMMyyyy")}.csv";
            string filePath = Path.Combine(tempPath, fileName);
            generateCSVFile(filePath, records);

            //set the invoices as exported
            if (invoices != null && invoices.Count > 0)
            {
                foreach (var item in invoices)
                {
                    item.ExportedForXledger = true;
                    await _invoicesRepository.Update(item);
                }
            }

            return filePath;
        }

        public async Task<bool> SharexLedger(xLedgerShareModel model)
        {
            var xledgerConfig = await getXledgerConfiguration();
            string getFile = await CreateImportFile(model.InvoiceIds);

            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (File.Exists(getFile))
            {
                attachments.Add(new AttachmentModel
                {
                    OriginalFileName = Path.GetFileName(getFile),
                    PhysicalPath = getFile
                });
            }
            string subject = xledgerConfig.InvoiceXledgerMail_Subject;
            string body = xledgerConfig.InvoiceXledgerMail_Body;
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, subject, body, attachments);

            //set the invoices as exported
            if (model.InvoiceIds != null && model.InvoiceIds.Count > 0)
            {
                var allInvoices = await _invoicesRepository.GetMultiple(x => model.InvoiceIds.Contains(x.Id));
                foreach (var item in allInvoices)
                {
                    item.ExportedForXledger = true;
                    await _invoicesRepository.Update(item);
                }
            }
            return true;
        }


        private void uploadToXledger(string path)
        {

        }

        private async Task<XledgerConfiguration> getXledgerConfiguration()
        {
            var result = await _xledgerRepository.GetSingle(x => x.Id != 0);
            return result;
        }

        private void generateCSVFile(string path, List<XledgerGL2CSVModel> records)
        {
            var directory = Path.GetDirectoryName(path);

            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            using (StreamWriter sw = new StreamWriter(path, false, Encoding.GetEncoding(1252)))//GetEncoding(1250)
            using (CsvWriter csv = new CsvWriter(sw, CultureInfo.InvariantCulture))
            {
                csv.Configuration.Delimiter = ";";
                foreach (var record in records)
                {
                    csv.WriteRecord<XledgerGL2CSVModel>(record);
                    csv.NextRecord();
                }
            }
        }
    }
}

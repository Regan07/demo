using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class VismaEAccountingServices : IVismaEAccountingServices
    {
        private readonly IVismaEAccountingAPIConfiguration _vismaEAccountingAPIConfiguration;
        private readonly IDBRepository<VismaEAccountingConfiguration> _configRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IPricesCalculationServices _pricesCalculationServices;
        private readonly ILoggerManager _logger;
        private readonly int _fetchRecordsCount = 10000;
        public VismaEAccountingServices(
            IVismaEAccountingAPIConfiguration vismaEAccountingAPIConfiguration,
            IDBRepository<VismaEAccountingConfiguration> configRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Product> productsRepository,
            ILoggerManager logger,
            IPricesCalculationServices pricesCalculationServices
            )
        {
            _vismaEAccountingAPIConfiguration = vismaEAccountingAPIConfiguration;
            _configRepository = configRepository;
            _invoicesRepository = invoicesRepository;
            _customerRepository = customerRepository;
            _productsRepository = productsRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _logger = logger;
        }

        // test environment link
        // https://eaccounting-sandbox.test.vismaonline.com/

        // Documentation link
        // https://developer.vismaonline.com/docs/getting-started

        private async Task<VismaEAccountingConfiguration> getConfiguration()
        {
            var config = await _configRepository.GetSingle(x => x.Id != 0);

            if (config == null)
            {
                throw new Exception("VismaEAccounting Configuration not found");
            }
            if (config.ExpiresIn <= DateTime.Now)
            {
                config = await GetAccessTokenFromRefreshToken(config);
            }
            return config;
        }

        public async Task<VismaEAccountingConfiguration> GetAccessTokenFromCode(VismaEAccountingConfiguration model, string code)
        {

            var client = new HttpClient();
            var requestUri = new Uri($"{_vismaEAccountingAPIConfiguration.AuthUrl}token");

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("grant_type", "authorization_code");
            urlencoded.Add("code", code);
            urlencoded.Add("redirect_uri", _vismaEAccountingAPIConfiguration.RedirectUrl);

            var headerString = $"{_vismaEAccountingAPIConfiguration.ClientId}:{_vismaEAccountingAPIConfiguration.ClientSecret}";
            var base64AuthHeader = CommonHelper.Base64Encode(headerString);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64AuthHeader);

            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            var response = await client.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);
                model = await updateTokenValues(model, tokenResponse);
            }
            else
            {
                throw new Exception("VismaEAccounting Login failed...");
            }

            return model;
        }

        public async Task<VismaEAccountingConfiguration> GetAccessTokenFromRefreshToken(VismaEAccountingConfiguration model)
        {
            if (model.ExpiresIn < DateTime.Now)
            {
                var client = new HttpClient();
                var requestUri = new Uri($"{_vismaEAccountingAPIConfiguration.AuthUrl}token");

                var headerString = $"{_vismaEAccountingAPIConfiguration.ClientId}:{_vismaEAccountingAPIConfiguration.ClientSecret}";
                var base64AuthHeader = CommonHelper.Base64Encode(headerString);

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64AuthHeader);

                var urlencoded = new Dictionary<string, string>();
                urlencoded.Add("grant_type", "refresh_token");
                urlencoded.Add("refresh_token", $"{model.RefreshToken}");
                var content = new FormUrlEncodedContent(urlencoded);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

                var response = await client.PostAsync(requestUri, content);
                var result = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);
                model = await updateTokenValues(model, tokenResponse);
            }
            
            return model;
        }

        public async Task<VismaEAccountingCompanySettings> GetCompanySettings ()
        {
            var response = await MakeAPIRequest("GET", "companysettings");
            var companySettings = JsonConvert.DeserializeObject<VismaEAccountingCompanySettings>(response);
            return companySettings;
        }

        public async Task<List<VismaEAccountingTermsOfPayment>> ReadTermsOfPayments()
        {
            var response = await MakeAPIRequest("GET", "termsofpayments");
            var result = JsonConvert.DeserializeObject<VismaEAccountingPaginationResult<VismaEAccountingTermsOfPayment>>(response);
            return result.Data;
        }

        public async Task<List<VismaEAccountingArticleUnit>> ReadArticleUnits()
        {
            var response = await MakeAPIRequest("GET", "units");
            var result = JsonConvert.DeserializeObject<VismaEAccountingPaginationResult<VismaEAccountingArticleUnit>>(response);
            return result.Data;
        }

        public async Task<List<VismaEAccountingArticleAccountCoding>> ReadArticleAccountCodings()
        {
            var response = await MakeAPIRequest("GET", "articleaccountcodings");
            var result = JsonConvert.DeserializeObject<VismaEAccountingPaginationResult<VismaEAccountingArticleAccountCoding>>(response);
            return result.Data;
        }

        #region Customer
        public async Task<VismaEAccountingCustomer> SyncCustomer(Customer customer)
        {

            string url = "customers";
            string response = string.Empty;
            var postModel = new VismaEAccountingCustomer();
            if (string.IsNullOrEmpty(customer.VismaBusiness_Id))
            {
                var customerObj = CommonHelper.Clone(customer);
                postModel = await mapCustomerToVismaCustomer(new VismaEAccountingCustomer(), customer);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = $"{url}/{customer.VismaBusiness_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", url, null);
                postModel = JsonConvert.DeserializeObject<VismaEAccountingCustomer>(existUniMicroCustomerStr);
                // if customer not exists, reset the value
                if (postModel == null || string.IsNullOrEmpty(postModel.Id)) return new VismaEAccountingCustomer();

                postModel = await mapCustomerToVismaCustomer(postModel, customer);
                response = await MakeAPIRequest("PUT", url, postModel);
            }

            if (!string.IsNullOrEmpty(response))
            {
                postModel = JsonConvert.DeserializeObject<VismaEAccountingCustomer>(response);
            }

            return postModel;
        }

        public async Task DeleteCustomer(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.VismaBusiness_Id) && Guid.Empty.ToString() != customer.VismaBusiness_Id)
            {
                await MakeAPIRequest("DELETE", $"customers/{customer.VismaBusiness_Id}", null);
            }
        }

        private async Task<VismaEAccountingCustomer> mapCustomerToVismaCustomer(VismaEAccountingCustomer vismaCustomer, Customer customer)
        {
            var config = await getConfiguration();

            if (string.IsNullOrEmpty(customer.VismaBusiness_Id))
            {
                customer.VismaBusiness_Id = Guid.Empty.ToString();
            }
            vismaCustomer.Id = customer.VismaBusiness_Id;
            // vismaCustomer.CustomerNumber = customer.Custom_Number != null && customer.Custom_Number > 0 ? customer.Custom_Number.ToString() : string.Empty;
            vismaCustomer.Name = customer.Name;
            vismaCustomer.DeliveryAddress1 = customer.Address;
            vismaCustomer.DeliveryPostalCode = customer.PostCode;
            vismaCustomer.EmailAddress = customer.Email;
            vismaCustomer.MobilePhone = customer.Phone;
            vismaCustomer.IsActive = true;
            vismaCustomer.IsPrivatePerson = customer.IsPrivateCustomer == true;
            vismaCustomer.InvoicePostalCode = string.Empty;

            vismaCustomer.InvoiceAddress1 = customer.Address;
            vismaCustomer.InvoiceCity = customer.City;
            vismaCustomer.InvoicePostalCode = customer.PostCode;

            // 
            vismaCustomer.ReverseChargeOnConstructionServices = false;
            vismaCustomer.DiscountPercentage = 0;
            
            if (string.IsNullOrEmpty(vismaCustomer.TermsOfPaymentId))
            {
                // change the logic read payment terms and set the default here
                if (string.IsNullOrEmpty(config.DefaultCustomerPaytmentTermId))
                {
                    throw new Exception("Please configure default payment term in visma e-accounting settings");
                } 

                vismaCustomer.TermsOfPaymentId = config.DefaultCustomerPaytmentTermId; // Net 10 days
            }

            return vismaCustomer;
        }

        #endregion Customer


        #region Articles
        public async Task<VismaEAccountingArticle> SyncProduct(Product product)
        {

            string url = "articles";
            string response = string.Empty;
            var postModel = new VismaEAccountingArticle();
            if (string.IsNullOrEmpty(product.VismaBusiness_Id))
            {
                var customerObj = CommonHelper.Clone(product);
                postModel = await mapProductToVismaProduct(new VismaEAccountingArticle(), product);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = $"{url}/{product.VismaBusiness_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", url, null);
                postModel = JsonConvert.DeserializeObject<VismaEAccountingArticle>(existUniMicroCustomerStr);
                // if customer not exists, reset the value
                if (postModel == null || string.IsNullOrEmpty(postModel.Id)) return new VismaEAccountingArticle();

                postModel = await mapProductToVismaProduct(postModel, product);
                response = await MakeAPIRequest("PUT", url, postModel);
            }

            if (!string.IsNullOrEmpty(response))
            {
                postModel = JsonConvert.DeserializeObject<VismaEAccountingArticle>(response);
            }

            return postModel;
        }

        public async Task DeleteProduct(Product product)
        {
            if (!string.IsNullOrEmpty(product.VismaBusiness_Id) && Guid.Empty.ToString() != product.VismaBusiness_Id)
            {
                await MakeAPIRequest("DELETE", $"articles/{product.VismaBusiness_Id}", null);
            }
        }

        private async Task<VismaEAccountingArticle> mapProductToVismaProduct(VismaEAccountingArticle vismaProduct, Product product)
        {
            var config = await getConfiguration();

            if (string.IsNullOrEmpty(product.VismaBusiness_Id))
            {
                product.VismaBusiness_Id = Guid.Empty.ToString();
            }
            vismaProduct.Id = product.VismaBusiness_Id;
            vismaProduct.Number = product.Number != null ? product.Number : string.Empty;
            vismaProduct.Name = product.Name;
            vismaProduct.IsActive = true;
            
            vismaProduct.IsStock = product.StockItem == true;
            vismaProduct.ChangedUtc = DateTime.Now;
            vismaProduct.CreatedUtc = product.CreatedAt != null ? product.CreatedAt.Value : DateTime.Now;
            vismaProduct.IsServiceArticle = false;
            vismaProduct.ShowStockInformation = true;
           
            vismaProduct.PurchasePrice = product.CostPrice ?? 0;
            vismaProduct.FreightCosts = 0;
            vismaProduct.StockValue = 0;
            vismaProduct.StockBalance = 0;
            vismaProduct.StockBalanceReserved = 0;
            vismaProduct.DiscountPercentage = 0;

            if (string.IsNullOrEmpty(vismaProduct.CodingId))
            {
                // change the logic read payment terms and set the default here
                if (string.IsNullOrEmpty(config.DefaultArticleAccountCodingId))
                {
                    throw new Exception("Please configure default article account code in visma e-accounting settings");
                }

                vismaProduct.CodingId = config.DefaultArticleAccountCodingId; // Net 10 days
            }

            vismaProduct.NetPrice = product.CostPrice;
            vismaProduct.GrossPrice = product.SalesPriceIncVat; // SalesHelper.CalculateInclusiveVAT(vismaProduct.NetPrice ?? 0, 25); // have to change dynamically
            vismaProduct.NetPriceWithDiscount = 0;

            if (string.IsNullOrEmpty(vismaProduct.UnitId))
            {
                // change the logic read payment terms and set the default here
                if (string.IsNullOrEmpty(config.DefaultArticleUnitId))
                {
                    throw new Exception("Please configure default article unit in visma e-accounting settings");
                }

                vismaProduct.UnitId = config.DefaultArticleUnitId; // Net 10 days
            }

            return vismaProduct;
        }

        #endregion Customer


        #region Invoice

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            var vismaInvoice = new VismaEAccountingCustomerInvoice();
            try
            {
                var config = await getConfiguration();

                vismaInvoice.Id = Guid.Empty.ToString();
                vismaInvoice.InvoiceNumber = invoice.Number;
                vismaInvoice.CurrencyCode = "NOK";
                vismaInvoice.CurrencyRate = 1;

                if (invoice.Invoice_Date != null)
                {
                    vismaInvoice.InvoiceDate = invoice.Invoice_Date.Value.Date;
                }
                if (invoice.Due_Date != null)
                {
                    vismaInvoice.DueDate = invoice.Due_Date.Value.Date;
                }
                var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                if (customerObj != null)
                {
                    vismaInvoice.CustomerName = customerObj.Name;
                    vismaInvoice.InvoiceCustomerName = customerObj.Name;
                    vismaInvoice.CustomerEmail = customerObj.Email;
                    vismaInvoice.CustomerIsPrivatePerson = customerObj.IsPrivateCustomer == true;
                    if (!string.IsNullOrEmpty(customerObj.VismaBusiness_Id))
                    {
                        vismaInvoice.CustomerId = customerObj.VismaBusiness_Id;
                    }
                    else
                    {
                        //sync the customer
                        var vismaCustomer = await SyncCustomer(customerObj);
                        if (vismaCustomer != null && !string.IsNullOrEmpty(vismaCustomer.Id))
                        {
                            customerObj.VismaBusiness_Id = vismaCustomer.Id;
                            customerObj.Custom_Number = CommonHelper.ParseStringToInt(vismaCustomer.CustomerNumber);
                            customerObj = await _customerRepository.Update(customerObj);
                            vismaInvoice.CustomerId = customerObj.VismaBusiness_Id;
                        }
                    }
                }

                vismaInvoice.OurReference = invoice.OurReferenceName ?? String.Empty;
                vismaInvoice.YourReference = invoice.Your_Reference;
                vismaInvoice.IsCreditInvoice = invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE;
                vismaInvoice.IncludesVat = true;
                vismaInvoice.EuThirdParty = true;
                vismaInvoice.RotReducedInvoicingType = 0;

                if (string.IsNullOrEmpty(vismaInvoice.TermsOfPaymentId))
                {
                    // change the logic read payment terms and set the default here
                    if (string.IsNullOrEmpty(config.DefaultCustomerPaytmentTermId))
                    {
                        throw new Exception("Please configure default payment term in visma e-accounting settings");
                    }

                    vismaInvoice.TermsOfPaymentId = config.DefaultCustomerPaytmentTermId;
                }

                // vismaInvoice.Notes = new List<string>() { CommonHelper.StripHTML(invoice.Comments) };

                vismaInvoice.Rows = new List<VismaEAccountingCustomerInvoiceRow>();

                IEnumerable<int> allInvoiceableIds = invoiceItems.Where(x => x.Product_Id != null && x.Product_Id > 0).Select(x => x.Product_Id ?? 0);
                if (allInvoiceableIds == null) allInvoiceableIds = new List<int>();
                var invoiceProducts = await _productsRepository.GetMultiple(x => allInvoiceableIds.Contains(x.Id));

                var index = 0;

                foreach (var invoiceItem in invoiceItems)
                {
                    var vismaInvoiceItemRow = new VismaEAccountingCustomerInvoiceRow();
                    vismaInvoiceItemRow.Id = Guid.Empty.ToString();
                    vismaInvoiceItemRow.Text = invoiceItem.Description;
                    if (invoiceItem.Product_Id != null)
                    {
                        var productObj = invoiceProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                        if (productObj != null)
                        {
                            if (!string.IsNullOrEmpty(productObj.VismaBusiness_Id))
                            {
                                vismaInvoiceItemRow.ArticleNumber = productObj.Number;
                            }
                            else
                            {
                                //sync the customer
                                var vismaProduct = await SyncProduct(productObj);
                                if (vismaProduct != null && !string.IsNullOrEmpty(vismaProduct.Id))
                                {
                                    productObj.VismaBusiness_Id = vismaProduct.Id;
                                    productObj.Number = vismaProduct.Number;
                                    productObj = await _productsRepository.Update(productObj);

                                    vismaInvoiceItemRow.ArticleNumber = productObj?.Number;
                                }
                            }
                        }
                    }

                    vismaInvoiceItemRow.DiscountPercentage = invoiceItem.Discount ?? 0;
                    vismaInvoiceItemRow.Quantity = invoiceItem.Qty ?? 1;
                    vismaInvoiceItemRow.UnitPrice = invoiceItem.Net_Price ?? 0;
                    vismaInvoiceItemRow.AmountNoVat = invoiceItem.Net_Price ?? 0;
                    vismaInvoiceItemRow.PercentVat = invoiceItem.Vat ?? 0;
                    vismaInvoiceItemRow.IsServiceArticle = false;
                    index++;
                    vismaInvoiceItemRow.LineNumber = index;

                    vismaInvoice.Rows.Add(vismaInvoiceItemRow);
                }

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoice.DontDoTotalRounding, invoice.Grand_Total ?? 0);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

                vismaInvoice.TotalRoundings = roundValue;
                vismaInvoice.TotalVatAmount = (invoice.Grand_Total - invoice.Total_Sum);
                vismaInvoice.TotalAmount = totalSumRoundedValue;


                vismaInvoice.TotalAmountInvoiceCurrency = totalSumRoundedValue;
                vismaInvoice.TotalVatAmountInvoiceCurrency = vismaInvoice.TotalVatAmount;
                vismaInvoice.SetOffAmountInvoiceCurrency = totalSumRoundedValue;

                string url = $"customerinvoices";
                string response = await MakeAPIRequest("POST", url, vismaInvoice);
                var invoiceResponse = JsonConvert.DeserializeObject<VismaEAccountingCustomerInvoice>(response);

                if (invoiceResponse != null && !string.IsNullOrEmpty(invoiceResponse.Id))
                {
                    invoice.VismaBusiness_Id = invoiceResponse.Id;
                    invoice.Number = invoiceResponse.InvoiceNumber;
                    await _invoicesRepository.Update(invoice);
                }
                return invoice;
            }
            catch
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoice.Number = null;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoicesRepository.Update(invoice);

                _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(vismaInvoice)}");

                throw;
            }
        }
        #endregion Invoice
        private async Task<VismaEAccountingConfiguration> updateTokenValues(VismaEAccountingConfiguration model, BoligmappaAuthTokenResponse tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            // model.RefreshToken_ExpiresIn = DateTime.Now.AddSeconds(tokenObj.refresh_expires_in).AddMinutes(-10); // for safety
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-10); // for safety
            return await _configRepository.Update(model);
        }

        private async Task<string> MakeAPIRequest(string method, string url, object formData = null)
        {
            try
            {
                var config = await getConfiguration();
                if (string.IsNullOrEmpty(config.AccessToken))
                {
                    throw new Exception("VismaEAccounting access token is missing...");
                }

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{config.AccessToken}");
                string baseUrl = _vismaEAccountingAPIConfiguration.ApiUrl;

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

                StringContent content = null;

                if (formData != null)
                {
                    var jsonData = JsonConvert.SerializeObject(formData);
                    content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                }

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "PATCH":
                        response = await httpClient.PatchAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }

                var responseText = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                { 
                    return responseText;
                } else
                {
                    var error = JsonConvert.DeserializeObject<VismaEAccountingErrorResponse>(responseText);
                    throw new Exception(error.DeveloperErrorMessage);
                }

            }
            catch (WebException ex)
            {
                throw new Exception("Fiken error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }

        }

    }
}

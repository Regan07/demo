using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class FikenServices : IFikenServices
    {
        private readonly IFikenAPIConfiguration _fikenAPIConfiguration;
        private readonly IDBRepository<FikenConfiguration> _faikenConfigRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<Stock> _stocksRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly ILoggerManager _logger;
        public FikenServices(
            IFikenAPIConfiguration fikenAPIConfiguration,
            IDBRepository<FikenConfiguration> faikenConfigRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<SalesAccount> salesAccountRepository,
            IDBRepository<Stock> stocksRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Invoice> invoicesRepository,
            ILoggerManager logger)
        {
            _fikenAPIConfiguration = fikenAPIConfiguration;
            _faikenConfigRepository = faikenConfigRepository;
            _customersRepository = customersRepository;
            _salesAccountRepository = salesAccountRepository;
            _stocksRepository = stocksRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _ordersRepository = ordersRepository;
            _productsRepository = productsRepository;
            _invoicesRepository = invoicesRepository;
            _logger = logger;
        }

        private async Task<FikenConfiguration> getFikenConfiguration()
        {
            var config = await _faikenConfigRepository.GetSingle(x => x.Id != 0);

            if (config == null)
            {
                throw new Exception("Faiken Configuration not found");
            }
            return config;
        }

        public async Task<FikenConfiguration> GetAccessTokenFromCode(FikenConfiguration model, string code)
        {
            var httpClient = new HttpClient();
            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", _fikenAPIConfiguration.RedirectUrl),
                new KeyValuePair<string, string>("state", new Guid().ToString())
            };

            var content = new FormUrlEncodedContent(pairs);

            var authenticationString = $"{model.ClientId}:{model.ClientSecret}";
            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));


            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
            var url = $"{_fikenAPIConfiguration.AuthUrl}token";
            var result = await httpClient.PostAsync(new Uri(url), content);
            var resposnseText = await result.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
            return await updateTokenValues(model, tokenObj);
        }

        public async Task<FikenConfiguration> GetAccessTokenFromRefreshToken(FikenConfiguration model)
        {
            if (model.ExpiresIn < DateTime.Now)
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token")
                };

                var content = new FormUrlEncodedContent(pairs);
                var authenticationString = $"{model.ClientId}:{model.ClientSecret}";
                var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);

                var result = await httpClient.PostAsync(new Uri($"{_fikenAPIConfiguration.AuthUrl}token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                return await updateTokenValues(model, tokenObj);
            }
            else
            {
                return model;
            }

        }

        private async Task<FikenConfiguration> updateTokenValues(FikenConfiguration model, UniMicroAccessTokenFromCodeModel tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-5); // for safety
            return await _faikenConfigRepository.Update(model);
        }

        public async Task<List<FikenCompany>> GetListOfCompanies()
        {
            var response = await MakeAPIRequest("GET", "companies", new object(), true);
            var companies = JsonConvert.DeserializeObject<List<FikenCompany>>(response);
            return companies;
        }

        public async Task<FikenContact> SyncCustomer(Customer customer)
        {
            string url = $"contacts";
            string method = "POST";
            var fikenContact = new FikenContact();
            if (!string.IsNullOrEmpty(customer.Fiken_Id))
            {
                method = "PUT";
                url = $"contacts/{customer.Fiken_Id}";
                fikenContact = await GetContactById(customer.Fiken_Id);
            }
            var fikenContactObj = mapCustomerToFikenCustomer(fikenContact, customer);
            var response = await MakeAPIRequest(method, url, fikenContactObj);
            var idStr = response.Split('/').Last();

            if (method == "POST")
            {
                fikenContact = await GetContactById(idStr);
            }

            return fikenContact;
        }

        public async Task<FikenContact> GetContactById(string id)
        {
            var response = await MakeAPIRequest("GET", $"contacts/{id}", new object(), true);
            return JsonConvert.DeserializeObject<FikenContact>(response);
        }

        public async Task<FikenContactPerson> GetContactPersonById(string customerId, string id)
        {
            var response = await MakeAPIRequest("GET", $"contacts/{customerId}/contactPerson/{id}", new object(), true);
            return JsonConvert.DeserializeObject<FikenContactPerson>(response);
        }

        public async Task<FikenProduct> GetProductById(string id)
        {
            var response = await MakeAPIRequest("GET", $"products/{id}", new object(), true);
            return JsonConvert.DeserializeObject<FikenProduct>(response);
        }

        public async Task<string> SyncContact(Contact contact)
        {
            var customerObj = await _customersRepository.GetById(contact.Customer_Id);
            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Fiken_Id))
            {
                FikenContactPerson fikenContact = new FikenContactPerson();

                string url = $"contacts/{customerObj.Fiken_Id}/contactPerson";
                string method = "POST";
                if (!string.IsNullOrEmpty(contact.Fiken_Id))
                {
                    method = "PUT";
                    url = url + $"/{contact.Fiken_Id}";
                    fikenContact = await GetContactPersonById(customerObj.Fiken_Id, contact.Fiken_Id);
                }

                fikenContact.name = string.Concat(contact.FirstName ?? String.Empty, " ", contact.LastName ?? String.Empty);
                fikenContact.phoneNumber = contact.MobilePhone;
                fikenContact.email = contact.Email;

                var response = await MakeAPIRequest(method, url, fikenContact);
                var idStr = response.Split('/').Last();
                return idStr;
            }
            return null;
        }

        public async Task<string> SyncProduct(Product product)
        {
            FikenProduct fikenProduct = new FikenProduct();
            string url = $"products";
            string method = "POST";
            if (!string.IsNullOrEmpty(product.Fiken_Id))
            {
                method = "PUT";
                url = url + $"/{product.Fiken_Id}";
                fikenProduct = await GetProductById(product.Fiken_Id);
            }

            fikenProduct.name = product.Name;
            fikenProduct.productNumber = product.Number;
            fikenProduct.unitPrice = product.SalesPrice ?? 0;
            fikenProduct.unitPrice = fikenProduct.unitPrice * 100;//need to do this for fiken
            fikenProduct.active = product.IsActive ?? false;

            if (product.SalesAccountId != null)
            {
                var saleAccountObj = await _salesAccountRepository.GetById(product.SalesAccountId ?? 0);
                if (saleAccountObj != null)
                {
                    fikenProduct.incomeAccount = saleAccountObj.AccountNumber.ToString();
                }
            }
            fikenProduct.note = product.Description ?? product.Comment;
            var allStocks = await _stocksRepository.GetMultiple(x => x.ProductId == product.Id);
            if (allStocks != null)
            {
                fikenProduct.stock = allStocks.Sum(x => x.OnStock);
            }

            if (product.VATId != null)
            {
                var vatType = _fikenAPIConfiguration.VatTypes.FirstOrDefault(x => x.Vat == product.VATId);
                if (vatType != null)
                {
                    fikenProduct.vatType = vatType.Value;
                }
            }

            if (string.IsNullOrEmpty(fikenProduct.vatType))
            {
                fikenProduct.vatType = "none";
            }

            var response = await MakeAPIRequest(method, url, fikenProduct);
            var idStr = response.Split('/').Last();
            return idStr;


        }


        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            string modelPost = string.Empty;
            try
            {
                if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    FikenInvoice fikenInvoice = new FikenInvoice();
                    var invoiceComments = CommonHelper.StripHTML(invoice.Comments);
                    if (!string.IsNullOrEmpty(invoiceComments) && invoiceComments.Length > 500)//Fiken allows only 500 chars
                    {
                        invoiceComments = invoiceComments.Substring(0, 499);
                    }
                    fikenInvoice.invoiceText = invoiceComments;
                    string bankAccountCode = "1920:10001";
                    var fikenConfiguration = await getFikenConfiguration();
                    if (!string.IsNullOrEmpty(fikenConfiguration.BankAccountCode))
                    {
                        bankAccountCode = fikenConfiguration.BankAccountCode;
                    }

                    fikenInvoice.bankAccountCode = bankAccountCode;//need to change this
                    if (invoice.Invoice_Date != null)
                    {
                        fikenInvoice.issueDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                    }
                    if (invoice.Due_Date != null)
                    {
                        fikenInvoice.dueDate = invoice.Due_Date.Value.ToString("yyyy-MM-dd");
                    }
                    var customerObj = await _customersRepository.GetById((int)invoice.Customer_Id);
                    if (customerObj != null)
                    {
                        Int64 customerId = 0;
                        if (Int64.TryParse(customerObj.Fiken_Id, out customerId))
                        {
                            fikenInvoice.customerId = customerId;
                        }
                    }

                    var orderObj = await _ordersRepository.GetById(invoice.Order_Id);
                    if (orderObj != null && orderObj.Number != null)
                    {
                        fikenInvoice.orderReference = orderObj.Number.ToString();
                    }

                    fikenInvoice.ourReference = invoice.OurReferenceName;
                    fikenInvoice.yourReference = invoice.Your_Reference;
                    fikenInvoice.lines = new List<FikenInvoiceLine>();

                    var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedFikenId>();

                    foreach (var invoiceItem in invoiceItems)
                    {
                        FikenInvoiceLine fikenLine = new FikenInvoiceLine();
                        fikenLine.productName = invoiceItem.Description;
                        fikenLine.comment = invoiceItem.Comments;
                        fikenLine.description = invoiceItem.Description;
                        fikenLine.discount = invoiceItem.Discount ?? 0;
                        fikenLine.quantity = invoiceItem.Qty ?? 0;
                        fikenLine.unitPrice = invoiceItem.Base_Price ?? 0;

                        fikenLine.unitPrice = fikenLine.unitPrice * 100;
                        fikenLine.net = Math.Round(fikenLine.unitPrice * fikenLine.quantity, 0, MidpointRounding.AwayFromZero);

                        if (invoiceItem.Product_Id != null)
                        {
                            var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                            if (productObj != null && !string.IsNullOrEmpty(productObj.Fiken_Id))
                            {
                                Int64 productId = 0;
                                if (Int64.TryParse(productObj.Fiken_Id, out productId))
                                {
                                    fikenLine.productId = productId;
                                    fikenLine.productName = null;
                                }
                            }
                        }


                        var vatType = _fikenAPIConfiguration.VatTypes.FirstOrDefault(x => x.Vat == invoiceItem.Vat);
                        if (vatType != null)
                        {
                            fikenLine.vatType = vatType.Value;
                        }
                        if (string.IsNullOrEmpty(fikenLine.vatType))
                        {
                            fikenLine.vatType = "none";
                        }

                        fikenLine.vatInPercent = invoiceItem.Vat ?? 0;
                        if (fikenLine.vatInPercent > 0)
                        {
                            // fikenLine.vat = Math.Round(fikenLine.unitPrice * fikenLine.vatInPercent / 100, 2, MidpointRounding.AwayFromZero);
                        }

                        //fikenLine.gross = invoiceItem.Price ?? 0;
                        fikenLine.incomeAccount = "3000";

                        if (invoiceItem.Vat == 0)
                        {
                            fikenLine.incomeAccount = "3100";//on 22.6.23 hotfix done for 
                        }

                        fikenInvoice.lines.Add(fikenLine);

                    }
                    string url = $"invoices";
                    string method = "POST";

                    modelPost = JsonConvert.SerializeObject(fikenInvoice);

                    var response = await MakeAPIRequest(method, url, fikenInvoice);
                    var idStr = response.Split('/').Last();

                    //need to set invoice as manually sent
                    if (!string.IsNullOrEmpty(idStr))
                    {
                        url = $"invoices/{idStr}";
                        FikenSetInvoiceAsSentModel fikenSetInvoiceAsSentModel = new FikenSetInvoiceAsSentModel();
                        fikenSetInvoiceAsSentModel.sentManually = true;
                        await MakeAPIRequest("PATCH", url, fikenSetInvoiceAsSentModel);

                        var fikenInvoiceResponse = await MakeAPIRequest("GET", url, null, true);
                        var fikenInvoiceObj = JsonConvert.DeserializeObject<FikenInvoice>(fikenInvoiceResponse);

                        invoice.Fiken_Id = idStr;
                        if (fikenInvoiceObj != null) invoice.Number = fikenInvoiceObj.invoiceNumber;
                        await _invoicesRepository.Update(invoice);
                    }
                    return invoice;
                }
                else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    var relatedInvoice = await _invoicesRepository.GetById(invoice.Invoice_Ref ?? 0);
                    if (relatedInvoice != null && !string.IsNullOrEmpty(relatedInvoice.Fiken_Id))
                    {
                        Int64 invoiceId = 0;
                        if (Int64.TryParse(relatedInvoice.Fiken_Id, out invoiceId))
                        {
                            FikenCreditNote fikenCreditNote = new FikenCreditNote();
                            fikenCreditNote.invoiceId = invoiceId;
                            if (invoice.Invoice_Date != null)
                            {
                                fikenCreditNote.issueDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                            }
                            fikenCreditNote.creditNoteText = CommonHelper.StripHTML(invoice.Comments);

                            string url = $"creditNotes/full";
                            string method = "POST";

                            modelPost = JsonConvert.SerializeObject(fikenCreditNote);

                            var response = await MakeAPIRequest(method, url, fikenCreditNote);
                            var idStr = response.Split('/').Last();


                            //need to set invoice as manually sent
                            if (!string.IsNullOrEmpty(idStr))
                            {
                                url = $"creditNotes/{idStr}";

                                var fikenCreditNoteResponse = await MakeAPIRequest("GET", url, null, true);
                                var fikenCreditNoteObj = JsonConvert.DeserializeObject<FikenCreditNoteGetResponse>(fikenCreditNoteResponse);

                                invoice.Fiken_Id = idStr;
                                if (fikenCreditNoteObj != null) invoice.Number = fikenCreditNoteObj.creditNoteNumber;
                                await _invoicesRepository.Update(invoice);
                            }


                            return invoice;

                        }

                    }
                    else
                    {
                        throw new Exception("No related Fiken invoice is found to credit!");
                    }
                }
            }
            catch
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoice.Number = null;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoicesRepository.Update(invoice);

                _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {modelPost}");

                throw;
            }

            throw new Exception("Something went wrong during Fiken sync!");
        }

        private FikenContact mapCustomerToFikenCustomer(FikenContact fikenCustomer, Customer customer)
        {
            fikenCustomer.name = customer.Name;
            fikenCustomer.email = customer.Email;

            int orgNumber = 0;
            if (int.TryParse(customer.OrganizationNumber, out orgNumber))
            {
                fikenCustomer.organizationNumber = orgNumber;
            }

            fikenCustomer.phoneNumber = customer.Phone;

            fikenCustomer.daysUntilInvoicingDueDate = customer.PaymentTerm ?? 0;
            if ((customer.IsCustomer != null && (bool)customer.IsCustomer) || (customer.IsPrivateCustomer != null && (bool)customer.IsPrivateCustomer))
            {
                fikenCustomer.customer = true;
            }

            if (customer.IsSupplier != null && (bool)customer.IsSupplier)
            {
                fikenCustomer.supplier = true;
            }

            if (customer.IsActive != null && (bool)customer.IsActive)
            {
                fikenCustomer.inactive = false;
            }
            else
            {
                fikenCustomer.inactive = true;
            }

            fikenCustomer.email = customer.Email;

            if (string.IsNullOrEmpty(fikenCustomer.email)) fikenCustomer.email = customer.Invoice_Email;

            int postCode = 0;
            if (int.TryParse(customer.PostCode, out postCode))
            {

            }

            fikenCustomer.address = new FikenAddress()
            {
                postCode = postCode,
                city = customer.City,
                streetAddress = customer.Address,
                country = "Norway"
            };


            return fikenCustomer;
        }


        private async Task<string> MakeAPIRequest(string method, string url, object formData, bool returnBodyContent = false)
        {
            try
            {
                var faikenCofigObj = await getFikenConfiguration();
                if (faikenCofigObj.ExpiresIn <= DateTime.Now)
                {
                    var accessTokenResult = await GetAccessTokenFromRefreshToken(faikenCofigObj);
                    faikenCofigObj.AccessToken = accessTokenResult.AccessToken;
                }

                string accessToken = faikenCofigObj.AccessToken;
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                string baseUrl = _fikenAPIConfiguration.ApiUrl;
                if (url != "companies") baseUrl += $"companies/{faikenCofigObj.Slug}/";

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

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

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogInfo("Fiken request body: " + jsonData);
                    _logger.LogError("Fiken error: " + responseBody);
                    try
                    {
                        var errorResonse = JsonConvert.DeserializeObject<FikenErrorResponse>(responseBody);
                        if (errorResonse != null)
                        {
                            throw new Exception(errorResonse.error_description);
                        }
                    }
                    catch (Exception ex)
                    {   
                    }
                    try
                    {
                        var errorResponse = JsonConvert.DeserializeObject<List<FikenErrorResponse2>>(responseBody);
                        if (errorResponse != null && errorResponse.Count > 0)
                        {
                            string errorDescription = string.Join(',', errorResponse.Select(x => x.message));
                            throw new Exception(errorDescription);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    throw new Exception(responseBody);
                }

                if (returnBodyContent) return responseBody;

                if (response.Headers != null && response.Headers.Contains("Location"))
                {
                    var value = response.Headers.FirstOrDefault(x => x.Key == "Location").Value.FirstOrDefault();
                    if (!string.IsNullOrEmpty(value))
                    {
                        return value;
                    }
                }

                throw new Exception(responseBody);
            }
            catch (WebException ex)
            {
                throw new Exception("Fiken error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}
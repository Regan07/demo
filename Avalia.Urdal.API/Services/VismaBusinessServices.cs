using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;
using AutoMapper;
using Microsoft.SqlServer.Management.Smo;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.Services
{
    public class VismaBusinessServices : IVismaBusinessServices
    {
        private readonly IDBRepository<VismaBusinessApiConfiguration> _vismaBusinessApiConfigRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountsRepository;
        private readonly IDBRepository<CostAccount> _costAccountsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IPricesCalculationServices _pricesCalculationServices;
        private readonly ILoggerManager _logger;

        public VismaBusinessServices(
            IDBRepository<VismaBusinessApiConfiguration> vismaBusinessApiConfigRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderCategory> orderCategoryRepository,
            IDBRepository<SalesAccount> saleAccountsRepository,
            IDBRepository<CostAccount> costAccountsRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<Customer> customersRepository,
            IPricesCalculationServices pricesCalculationServices,
            ILoggerManager logger)
        {
            _vismaBusinessApiConfigRepository = vismaBusinessApiConfigRepository;
            _invoiceRepository = invoiceRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _orderRepository = orderRepository;
            _orderCategoryRepository = orderCategoryRepository;
            _saleAccountsRepository = saleAccountsRepository;
            _costAccountsRepository = costAccountsRepository;
            _systemConfigRepository = systemConfigRepository;
            _productTaxRepository = productTaxRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _customersRepository = customersRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _logger = logger;
        }

        public VismaBusinessServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
        ILoggerManager logger,
            Tenant tenant)
        {
            _vismaBusinessApiConfigRepository = new DBRepository<VismaBusinessApiConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _invoiceRepository = new DBRepository<Invoice>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _dBProcedureRepository = new DBProcedureRepository(configuration, connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderCategoryRepository = new DBRepository<OrderCategory>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _saleAccountsRepository = new DBRepository<SalesAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _costAccountsRepository = new DBRepository<CostAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productTaxRepository = new DBRepository<ProductTax>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderEquipmentsRepository = new DBRepository<OrderEquipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _pricesCalculationServices = new PricesCalculationServices(configuration, connectionStringProvider, backgroundActionsManager, logger, tenant);
            _logger = logger;
        }

        // Documentation Link
        // https://vbapi.ecitapps.com/docs/index.html

        private async Task<VismaBusinessApiConfiguration> getVismaBusinessConfiguration()
        {
            var vismaBusinessApiConfig = await _vismaBusinessApiConfigRepository.GetSingle(x => x.Id != 0);

            if (vismaBusinessApiConfig == null)
            {
                vismaBusinessApiConfig = new VismaBusinessApiConfiguration();
            }

            vismaBusinessApiConfig = await GetAccessToken(vismaBusinessApiConfig);
            return vismaBusinessApiConfig;
        }

        public async Task<VismaBusinessApiConfiguration> GetAccessToken(VismaBusinessApiConfiguration model)
        {

            if (string.IsNullOrEmpty(model.DatabaseId) || string.IsNullOrEmpty(model.ClientId) || string.IsNullOrEmpty(model.ClientSecret)) throw new Exception("Invalid visma business configuration");

            if (model.ExpiresAt == null || model.ExpiresAt < DateTime.Now)
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("audience", "https://api.ecitapps.com/vbgw"),
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                };

                var content = new FormUrlEncodedContent(pairs);
                var result = await httpClient.PostAsync(new Uri($"https://xiapps.eu.auth0.com/oauth/token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<VismaBusinessTokenModel>(resposnseText);
                if (tokenObj != null)
                {
                    model.AccessToken = tokenObj.access_token;
                    model.ExpiresAt = DateTime.Now.AddHours(24).AddMinutes(-10); // reducing 10 mins for safety
                    if (model.Id > 0)
                    {
                        model = await _vismaBusinessApiConfigRepository.Update(model);
                    }
                    else
                    {
                        model = await _vismaBusinessApiConfigRepository.Add(model);
                    }
                }
            }

            if (string.IsNullOrEmpty(model.AccessToken))
            {
                throw new Exception("Invalid configuration/missing access token");
            }

            return model;
        }

        public async Task<List<VismaBusinessVoucherTypes>> GetVoucherTypes()
        {
            var response = await MakeAPIRequest("GET", "VoucherTypes");
            var voucherTypes = JsonConvert.DeserializeObject<List<VismaBusinessVoucherTypes>>(response);
            return voucherTypes;
        }

        public async Task<List<VismaBusinessCurrency>> GetCurrencies()
        {
            var response = await MakeAPIRequest("GET", "Currencies");
            var currencies = JsonConvert.DeserializeObject<List<VismaBusinessCurrency>>(response);
            return currencies;
        }


        #region Customer

        public async Task<Customer> SyncCustomer(Customer customer)
        {
            if (customer.IsCustomer == true || customer.IsPrivateCustomer == true)
            {
                var vismaCustomer = mapCustomerToVismaCustomer(customer);

                //var sresponse = await MakeAPIRequest("GET", $"Customers", null);
                //var allVismaCustomer = JsonConvert.DeserializeObject<List<VismaBusinessCustomerModel>>(sresponse);

                if (vismaCustomer.id > 0)
                {
                    var response = await MakeAPIRequest("PUT", $"Customers/{vismaCustomer.id}", vismaCustomer);

                    // no response will return from put method for successful update
                    // to ensure the update for testing
                    response = await MakeAPIRequest("GET", $"Customers/{vismaCustomer.id}", vismaCustomer);
                    vismaCustomer = JsonConvert.DeserializeObject<VismaBusinessCustomerModel>(response);

                }
                else
                {
                    vismaCustomer.customerNo = 0;
                    var response = await MakeAPIRequest("POST", "Customers", vismaCustomer);
                    vismaCustomer = JsonConvert.DeserializeObject<VismaBusinessCustomerModel>(response);
                    if (vismaCustomer != null && vismaCustomer.id > 0)
                    {
                        customer.Custom_Number = vismaCustomer.customerNo;
                        customer.VismaBusiness_Id = vismaCustomer.id.ToString();
                    }
                    else
                    {
                        var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(response);
                        if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                        {
                            throw new Exception(errorObj.detail);
                        }
                    }
                }
            }
            else if (customer.IsSupplier == true)
            {
                var vismaSupplier = mapCustomerToVismaSupplier(customer);

                if (vismaSupplier.id > 0)
                {
                    var response = await MakeAPIRequest("PUT", $"Suppliers/{vismaSupplier.id}", vismaSupplier);

                    // no response will return from put method for successful update
                    // to ensure the update for testing
                    response = await MakeAPIRequest("GET", $"Suppliers/{vismaSupplier.id}", vismaSupplier);
                    vismaSupplier = JsonConvert.DeserializeObject<VismaBusinessSupplierModel>(response);

                }
                else
                {
                    vismaSupplier.supplierNo = 0;
                    var response = await MakeAPIRequest("POST", "Suppliers", vismaSupplier);
                    vismaSupplier = JsonConvert.DeserializeObject<VismaBusinessSupplierModel>(response);
                    if (vismaSupplier != null && vismaSupplier.id > 0)
                    {
                        customer.Custom_Number = vismaSupplier.supplierNo;
                        customer.VismaBusiness_Id = vismaSupplier.id.ToString();
                    }
                    else
                    {
                        var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(response);
                        if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                        {
                            throw new Exception(errorObj.detail);
                        }
                    }
                }
            }

            return customer;
        }

        private VismaBusinessCustomerModel mapCustomerToVismaCustomer(Customer customer)
        {
            VismaBusinessCustomerModel model = new VismaBusinessCustomerModel();
            model.id = CommonHelper.ParseStringToInt(customer.VismaBusiness_Id);
            model.customerNo = customer.Custom_Number ?? 0;
            model.companyNo = customer.OrganizationNumber;
            model.name = customer.Name;
            model.addressLine1 = customer.Address;
            // model.addressLine2 = customer.Address;
            model.postalArea = customer.City;
            model.postCode = customer.PostCode;
            model.countryNo = 47; // 47 -> Norway
            model.paymentTermsForCustomer = customer.PaymentTerm ?? 0;
            model.phone = customer.Phone;
            // model.mobilePhone = customer.Phone;
            model.emailAddress = customer.Email;

            return model;
        }

        private VismaBusinessSupplierModel mapCustomerToVismaSupplier(Customer customer)
        {
            VismaBusinessSupplierModel model = new VismaBusinessSupplierModel();
            model.id = CommonHelper.ParseStringToInt(customer.VismaBusiness_Id);
            model.supplierNo = customer.Custom_Number ?? 0;
            model.companyNo = customer.OrganizationNumber;
            model.name = customer.Name;
            model.addressLine1 = customer.Address;
            // model.addressLine2 = customer.Address;
            model.postalArea = customer.City;
            model.postCode = customer.PostCode;
            // model.countryNo = customer.Country;
            model.phone = customer.Phone;
            model.emailAddress = customer.Email;

            return model;
        }

        #endregion Customer

        //public async Task<VismaBusinessOrderModel> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        //{
        //    var vismaOrder = mapInvoiceToVismaOrder(invoice);

        //    return vismaOrder;
        //}

        public async Task<Invoice> SyncInvoiceBatch(Invoice invoice)
        {
            VismaBusinessBatch vismaOrder = new VismaBusinessBatch();
            try
            {
                Customer customerObj = null;
                if (invoice.CustomerData != null)
                {
                    var orderCustomerObj = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
                    if (orderCustomerObj != null && string.IsNullOrEmpty(orderCustomerObj.VismaBusiness_Id))
                    {
                        // Sync the customer first! since we use customernumber as voucher Debit account number.
                        orderCustomerObj = await SyncCustomer(orderCustomerObj);
                        customerObj = await _customersRepository.Update(orderCustomerObj);
                    }
                }

                var configModel = await getVismaBusinessConfiguration();
                var orderObj = await _orderRepository.GetById(invoice.Order_Id);
                var orderCategory = new OrderCategory();
                if (orderObj != null && orderObj.Category_Id != null)
                {
                    orderCategory = await _orderCategoryRepository.GetById(orderObj.Category_Id ?? 0);
                }
                vismaOrder = await mapInvoiceToVismaOrder(invoice, configModel, orderCategory, customerObj);

                var response = await MakeAPIRequest("POST", "Batches?updateBatch=false", vismaOrder);
                vismaOrder = JsonConvert.DeserializeObject<VismaBusinessBatch>(response);
                if (vismaOrder != null && vismaOrder.id > 0)
                {
                    invoice.VismaBusiness_Id = vismaOrder.id.ToString();
                    await _invoiceRepository.Update(invoice);
                }
                else
                {
                    _logger.LogInfo("Payload to VB: " + JsonConvert.SerializeObject(vismaOrder));
                    _logger.LogInfo("Response: " + response);
                    var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(response);
                    if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                    {
                        throw new Exception(errorObj.detail);
                    }
                    else
                    {
                        throw new Exception(response);
                    }
                }

                return invoice;
            }
            catch
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoice.Number = null;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoiceRepository.Update(invoice);

                _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(vismaOrder)}");

                throw;
            }
        }

        private async Task<VismaBusinessBatch> mapInvoiceToVismaOrder(Invoice invoice, VismaBusinessApiConfiguration configModel,
            OrderCategory orderCategory, Customer newCustomerSyncedWithVisma = null)
        {

            var allSaleAccounts = await _saleAccountsRepository.GetAll();
            //var defaultSaleAccount = allSaleAccounts.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultSaleAccount == null)
            //{
            //    defaultSaleAccount = allSaleAccounts.FirstOrDefault();
            //}
            var allCostAccounts = await _costAccountsRepository.GetAll();
            //var defaultCostAccount = allCostAccounts.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
            //if (defaultCostAccount == null)
            //{
            //    defaultCostAccount = allCostAccounts.FirstOrDefault();
            //}

            var allProductTaxes = await _productTaxRepository.GetAll();

            var parameters = new DynamicParameters();
            parameters.Add("@invoice_id", invoice.Id);
            var getInvoice = await _dBProcedureRepository.GetInvoiceEHFResult(parameters);

            decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = getInvoice.GetInvoiceMVA.Value;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            //decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            //decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoice.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@invoice_id", invoice.Id);

            var invoiceItems = await _dBProcedureRepository.GetInvoiceItemsForERPSync(dynamicParameters);
            //as Kent said, we dont need this now - 1.6.2024
            //foreach (var item in invoiceItems)
            //{
            //    if (item.SaleAccountNumber == null || item.SaleAccountNumber == 0)
            //    {
            //        throw new Exception("Cannot proceed. Invoice line found without konto set!");
            //    }
            //    if (item.CostAccountNumber == null || item.CostAccountNumber == 0)
            //    {
            //        throw new Exception("Cannot proceed.Invoice line found without Cost Account set!");
            //    }
            //}

            var vismaBatch = new VismaBusinessBatch();
            vismaBatch.origin = 1; // Manual register
            if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
            {
                vismaBatch.voucherSeriesNo = configModel.InvoiceVoucherSeriesNo ?? 0;
            }
            else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
            {
                vismaBatch.voucherSeriesNo = configModel.CreditNoteVoucherSeriesNo ?? 0;
            }
            vismaBatch.valueDate = (DateTime)invoice.Invoice_Date;


            var orderEquipments = new List<EquipmentData>();
            // var invoiceEquipmentsList = new InvoiceEquipmentModel();
            var allOrderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == invoice.Order_Id);
            IEnumerable<Equipment> allEquipments = null;
            if (allOrderEquipments != null && allOrderEquipments.Count() > 0)
            {
                var equipmentIds = allOrderEquipments.Select(x => x.Equipment_Id);
                allEquipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
            }

            foreach (var orderEquipment in allOrderEquipments)
            {
                var isExistingAlready = orderEquipments.Find(x => x.Equipment_Id == orderEquipment.Equipment_Id);
                if (isExistingAlready == null)
                {
                    var rawOrderEquipmentData = JsonConvert.SerializeObject(orderEquipment);
                    var orderEquipmentModel = JsonConvert.DeserializeObject<EquipmentData>(rawOrderEquipmentData);

                    var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == orderEquipment.Equipment_Id);
                    if (equipmentObj != null)
                    {
                        orderEquipmentModel.Equipment_Machine = equipmentObj.Machine;
                        orderEquipmentModel.Equipment_Number = equipmentObj.Serial_Number;

                        if (equipmentObj.Model_Id != null)
                        {
                            var equipmentModelObj = await _equipmentModelRepository.GetById((int)equipmentObj.Model_Id);
                            if (equipmentModelObj != null)
                            {
                                orderEquipmentModel.EquipmentModelName = equipmentModelObj.Name;
                            }
                            else
                            {
                                //if model is not found, take the value from model_details field
                                orderEquipmentModel.EquipmentModelName = equipmentObj.Model_Details;
                            }
                        }
                        else
                        {//if model is not found, take the value from model_details field
                            orderEquipmentModel.EquipmentModelName = equipmentObj.Model_Details;
                        }
                    }
                    orderEquipments.Add(orderEquipmentModel);
                }
            }

            string singleSerialNumberForOrgNo7 = string.Empty;
            string equipmentModelName = string.Empty;
            string serialNumbers = string.Empty;
            if (orderEquipments != null && orderEquipments.Count > 0)
            {
                var equipmentObjWithSerialNumber = orderEquipments.FirstOrDefault(x => !string.IsNullOrEmpty(x.Equipment_Number));
                if (equipmentObjWithSerialNumber != null)
                {
                    singleSerialNumberForOrgNo7 = equipmentObjWithSerialNumber.Equipment_Number;
                    equipmentModelName = equipmentObjWithSerialNumber.EquipmentModelName;
                }
                var listOfMachineNumbers = orderEquipments.Where(x => !string.IsNullOrEmpty(x.Equipment_Number)).Select(x => x.Equipment_Number).ToList();
                serialNumbers = string.Join(", ", listOfMachineNumbers);
            }

            //make sure the serial number exists on OrgNum7 on Visma
            if (!string.IsNullOrEmpty(singleSerialNumberForOrgNo7))
            {
                singleSerialNumberForOrgNo7 = singleSerialNumberForOrgNo7.Trim();
                await Sync_EquipmentSerialNumberOn_Orgnum7(singleSerialNumberForOrgNo7, equipmentModelName);
            }

            string description = string.Empty;
            if (string.IsNullOrEmpty(invoice.Comments))
            {
                description = $"{((invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) ? "Invoice" : "Creditnote")} from Digitool - {invoice.Number}.";
            }
            else
            {
                description = CommonHelper.StripHTML(invoice.Comments.Trim());
            }

            if (!string.IsNullOrEmpty(serialNumbers) && !string.IsNullOrWhiteSpace(serialNumbers))
            {
                description = $"EQ num: {serialNumbers}. {description}";
            }

            var projectLeadName = invoice.OurReferenceName;

            if (!string.IsNullOrEmpty(projectLeadName) && !string.IsNullOrWhiteSpace(projectLeadName))
            {
                description = $"Project lead: {projectLeadName}. {description}";
            }

            if (description.Length > 79)
            {
                description = description.Substring(0, 79);
            }

            vismaBatch.description = description;
            vismaBatch.period = DateTime.Now.Month;
            vismaBatch.year = DateTime.Now.Year;
            vismaBatch.vouchers = new List<VismaBusinessVocher>();

            int orderCustomerNumber = 0;
            int orderCategoryForCreditAccount = 0;

            if (newCustomerSyncedWithVisma != null)
            {
                orderCustomerNumber = newCustomerSyncedWithVisma.Custom_Number ?? 0;
            }
            else if (invoice.CustomerData != null)
            {
                Customer orderCustomerData = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
                if (orderCustomerData != null)
                {
                    orderCustomerNumber = orderCustomerData.Custom_Number ?? 0;
                }
            }

            if (orderCategory != null)
            {
                int creditNumber = 0;

                if (Int32.TryParse(orderCategory.Name, out creditNumber))
                {
                    orderCategoryForCreditAccount = creditNumber;
                }
            }
            string invoiceNumber = invoice.Number != null ? invoice.Number.ToString() : string.Empty;
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);

            string kidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, orderCustomerNumber.ToString(), systemConfig);
            {
                var invoiceVocher = new VismaBusinessVocher();
                invoiceVocher.invoiceNo = invoice.Number.ToString();
                invoiceVocher.voucherDate = (DateTime)invoice.Invoice_Date;
                invoiceVocher.valueDate = (DateTime)invoice.Invoice_Date;
                invoiceVocher.dueDate = (DateTime)invoice.Due_Date;
                invoiceVocher.cid = kidNumber;
                invoiceVocher.debitTaxCode = 0;
                invoiceVocher.creditTaxCode = 0;

                if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    invoiceVocher.voucherType = configModel.InvoiceVoucherType ?? 0;
                    invoiceVocher.text = configModel.InvoiceVoucherName;

                    invoiceVocher.debitAccountNo = orderCustomerNumber;
                }
                else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    invoiceVocher.voucherType = configModel.CreditNoteVoucherType ?? 0;
                    invoiceVocher.text = configModel.CreditNoteVoucherName;

                    invoiceVocher.creditAccountNo = orderCustomerNumber;// orderCategoryForCreditAccount;

                    totalSumRoundedValue = totalSumRoundedValue * -1;
                }
                invoiceVocher.currencyNo = configModel.CurrencyNo ?? 0;
                invoiceVocher.amountDomestic = totalSumRoundedValue;
                invoiceVocher.orgUnit7 = singleSerialNumberForOrgNo7;
                vismaBatch.vouchers.Add(invoiceVocher);
            }
            //lines by saleaccounts
            {
                var groupedBySaleAccountList = invoiceItems.Where(x => x.SaleAccountNumber != null && x.SaleAccountNumber != 0).GroupBy(x => x.SaleAccountNumber);
                foreach (var item in groupedBySaleAccountList)
                {
                    int saleAccountNumber = item.Key ?? 3000;
                    //find the taxcode
                    int creditVatCode = 0;
                    var taxCodeObj = item.Where(x => x.VatCode != null).FirstOrDefault();
                    if (taxCodeObj != null)
                    {
                        creditVatCode = (int)taxCodeObj.VatCode;
                    }
                    else
                    {
                        var firstLineWithVat = item.Where(x => x.Vat != null).FirstOrDefault();
                        if (firstLineWithVat != null)
                        {
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == saleAccountNumber);
                            if (saleAccountObj != null)
                            {
                                List<int> vatIds = new List<int>();
                                if (saleAccountObj.VatId != null)
                                {
                                    vatIds.Add((int)saleAccountObj.VatId);
                                }
                                if (!string.IsNullOrEmpty(saleAccountObj.RelatedVatCodes))
                                {
                                    var relatedVatCodes = JsonConvert.DeserializeObject<List<int>>(saleAccountObj.RelatedVatCodes);
                                    if (relatedVatCodes != null && relatedVatCodes.Count > 0)
                                    {
                                        vatIds.AddRange(relatedVatCodes);
                                    }
                                }
                                if (vatIds.Count > 0)
                                {
                                    var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == firstLineWithVat.Vat && vatIds.Contains(x.Id));
                                    if (taxObj != null && taxObj.VatCode != null)
                                    {
                                        creditVatCode = (int)taxObj.VatCode;
                                    }
                                }
                            }
                        }
                    }

                    var saleAccountLine = new VismaBusinessVocher();
                    saleAccountLine.invoiceNo = invoice.Number.ToString();
                    saleAccountLine.voucherDate = (DateTime)invoice.Invoice_Date;
                    saleAccountLine.valueDate = (DateTime)invoice.Invoice_Date;
                    saleAccountLine.dueDate = (DateTime)invoice.Due_Date;
                    saleAccountLine.cid = kidNumber;
                    saleAccountLine.creditTaxCode = 0;
                    saleAccountLine.debitTaxCode = 0;

                    var totalPerSaleAccount = item.Sum(x => x.Price ?? 0);

                    if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                    {
                        saleAccountLine.voucherType = configModel.InvoiceVoucherType ?? 0;
                        saleAccountLine.text = configModel.InvoiceVoucherName;

                        saleAccountLine.creditAccountNo = saleAccountNumber;
                        saleAccountLine.creditTaxCode = creditVatCode;

                    }
                    else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                    {
                        saleAccountLine.voucherType = configModel.CreditNoteVoucherType ?? 0;
                        saleAccountLine.text = configModel.CreditNoteVoucherName;

                        saleAccountLine.debitAccountNo = saleAccountNumber;
                        saleAccountLine.debitTaxCode = creditVatCode;

                        totalPerSaleAccount = totalPerSaleAccount * -1;
                    }
                    saleAccountLine.currencyNo = configModel.CurrencyNo ?? 0;
                    saleAccountLine.amountDomestic = totalPerSaleAccount;
                    vismaBatch.vouchers.Add(saleAccountLine);
                }
            }

            // lines by costaccount
            {
                var groupedByCostAccountList = invoiceItems.Where(x => x.CostAccountNumber != null && x.CostAccountNumber != 0).GroupBy(x => x.CostAccountNumber);
                foreach (var item in groupedByCostAccountList)
                {
                    int costAccountNumber = (int)item.Key;
                    //find the taxcode
                    int creditVatCode = 0;
                    var taxCodeObj = item.Where(x => x.VatCode != null).FirstOrDefault();
                    if (taxCodeObj != null)
                    {
                        creditVatCode = (int)taxCodeObj.VatCode;
                    }
                    else
                    {
                        var firstLineWithVat = item.Where(x => x.Vat != null).FirstOrDefault();
                        if (firstLineWithVat != null)
                        {
                            var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == costAccountNumber);
                            if (costAccountObj != null)
                            {
                                List<int> vatIds = new List<int>();
                                if (costAccountObj.VatId != null)
                                {
                                    vatIds.Add((int)costAccountObj.VatId);
                                }
                                if (!string.IsNullOrEmpty(costAccountObj.RelatedVatCodes))
                                {
                                    var relatedVatCodes = JsonConvert.DeserializeObject<List<int>>(costAccountObj.RelatedVatCodes);
                                    if (relatedVatCodes != null && relatedVatCodes.Count > 0)
                                    {
                                        vatIds.AddRange(relatedVatCodes);
                                    }
                                }
                                if (vatIds.Count > 0)
                                {
                                    var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == firstLineWithVat.Vat && vatIds.Contains(x.Id));
                                    if (taxObj != null && taxObj.VatCode != null)
                                    {
                                        creditVatCode = (int)taxObj.VatCode;
                                    }
                                }
                            }
                        }
                    }

                    var costAccountLine = new VismaBusinessVocher();
                    costAccountLine.invoiceNo = invoice.Number.ToString();
                    costAccountLine.voucherDate = (DateTime)invoice.Invoice_Date;
                    costAccountLine.valueDate = (DateTime)invoice.Invoice_Date;
                    costAccountLine.dueDate = (DateTime)invoice.Due_Date;
                    costAccountLine.cid = kidNumber;
                    costAccountLine.creditTaxCode = 0;
                    costAccountLine.debitTaxCode = 0;

                    var totalPerCostAccount = item.Sum(x => (x.Qty ?? 0) * (x.Net_Price ?? 0));

                    if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                    {
                        costAccountLine.voucherType = configModel.InvoiceVoucherType ?? 0;
                        costAccountLine.text = configModel.InvoiceVoucherName;

                        costAccountLine.debitAccountNo = costAccountNumber;
                        // costAccountLine.debitTaxCode = creditVatCode;

                    }
                    else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                    {

                        costAccountLine.voucherType = configModel.CreditNoteVoucherType ?? 0;
                        costAccountLine.text = configModel.CreditNoteVoucherName;

                        costAccountLine.creditAccountNo = costAccountNumber;
                        // costAccountLine.creditTaxCode = creditVatCode;

                        totalPerCostAccount = totalPerCostAccount * -1;
                    }
                    costAccountLine.currencyNo = configModel.CurrencyNo ?? 0;
                    costAccountLine.amountDomestic = totalPerCostAccount;
                    vismaBatch.vouchers.Add(costAccountLine);
                }
            }

            // lines by costaccount2 (warehouse cost account)
            {
                var groupedByCostAccountList = invoiceItems.Where(x => x.WarehouseCostAccountNumber != null && x.WarehouseCostAccountNumber != 0).GroupBy(x => x.WarehouseCostAccountNumber);
                foreach (var item in groupedByCostAccountList)
                {
                    int costAccountNumber = (int)item.Key;
                    //find the taxcode
                    int creditVatCode = 0;
                    var taxCodeObj = item.Where(x => x.VatCode != null).FirstOrDefault();
                    if (taxCodeObj != null)
                    {
                        creditVatCode = (int)taxCodeObj.VatCode;
                    }
                    else
                    {
                        var firstLineWithVat = item.Where(x => x.Vat != null).FirstOrDefault();
                        if (firstLineWithVat != null)
                        {
                            var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == costAccountNumber);
                            if (costAccountObj != null)
                            {
                                List<int> vatIds = new List<int>();
                                if (costAccountObj.VatId != null)
                                {
                                    vatIds.Add((int)costAccountObj.VatId);
                                }
                                if (!string.IsNullOrEmpty(costAccountObj.RelatedVatCodes))
                                {
                                    var relatedVatCodes = JsonConvert.DeserializeObject<List<int>>(costAccountObj.RelatedVatCodes);
                                    if (relatedVatCodes != null && relatedVatCodes.Count > 0)
                                    {
                                        vatIds.AddRange(relatedVatCodes);
                                    }
                                }
                                if (vatIds.Count > 0)
                                {
                                    var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == firstLineWithVat.Vat && vatIds.Contains(x.Id));
                                    if (taxObj != null && taxObj.VatCode != null)
                                    {
                                        creditVatCode = (int)taxObj.VatCode;
                                    }
                                }
                            }
                        }
                    }

                    var costAccountLine = new VismaBusinessVocher();
                    costAccountLine.invoiceNo = invoice.Number.ToString();
                    costAccountLine.voucherDate = (DateTime)invoice.Invoice_Date;
                    costAccountLine.valueDate = (DateTime)invoice.Invoice_Date;
                    costAccountLine.dueDate = (DateTime)invoice.Due_Date;
                    costAccountLine.cid = kidNumber;
                    costAccountLine.creditTaxCode = 0;
                    costAccountLine.debitTaxCode = 0;

                    var totalPerCostAccount = item.Sum(x => (x.Qty ?? 0) * (x.Net_Price ?? 0));

                    if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                    {
                        costAccountLine.voucherType = configModel.InvoiceVoucherType ?? 0;
                        costAccountLine.text = configModel.InvoiceVoucherName;

                        costAccountLine.debitAccountNo = costAccountNumber;
                        // costAccountLine.debitTaxCode = creditVatCode;

                    }
                    else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                    {

                        costAccountLine.voucherType = configModel.CreditNoteVoucherType ?? 0;
                        costAccountLine.text = configModel.CreditNoteVoucherName;

                        costAccountLine.creditAccountNo = costAccountNumber;
                        // costAccountLine.creditTaxCode = creditVatCode;

                        totalPerCostAccount = totalPerCostAccount * -1;
                    }
                    costAccountLine.currencyNo = configModel.CurrencyNo ?? 0;
                    costAccountLine.amountDomestic = totalPerCostAccount;
                    vismaBatch.vouchers.Add(costAccountLine);
                }
            }

            //rounding line
            if (roundValue != 0)
            {
                var roundingAccountLine = new VismaBusinessVocher();
                roundingAccountLine.invoiceNo = invoice.Number.ToString();
                roundingAccountLine.voucherDate = (DateTime)invoice.Invoice_Date;
                roundingAccountLine.valueDate = (DateTime)invoice.Invoice_Date;
                roundingAccountLine.dueDate = (DateTime)invoice.Due_Date;
                roundingAccountLine.cid = kidNumber;
                roundingAccountLine.creditTaxCode = 0;
                roundingAccountLine.debitTaxCode = 0;

                if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    roundingAccountLine.voucherType = configModel.InvoiceVoucherType ?? 0;
                    roundingAccountLine.text = configModel.InvoiceVoucherName;
                }
                else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    roundingAccountLine.voucherType = configModel.CreditNoteVoucherType ?? 0;
                    roundingAccountLine.text = configModel.CreditNoteVoucherName;
                }

                if (roundValue > 0)
                {
                    roundingAccountLine.creditAccountNo = configModel.RoundingLineSaleAccount ?? 0;
                    roundingAccountLine.creditTaxCode = 0;

                }
                else if (roundValue < 0)
                {
                    roundingAccountLine.debitAccountNo = configModel.RoundingLineSaleAccount ?? 0;
                    roundingAccountLine.debitTaxCode = 0;

                    roundValue = roundValue * -1;
                }
                roundingAccountLine.currencyNo = configModel.CurrencyNo ?? 0;
                roundingAccountLine.amountDomestic = roundValue;
                vismaBatch.vouchers.Add(roundingAccountLine);
            }

            return vismaBatch;
        }

        public async Task<List<VismaBusinessOrgUnitModel>> GetAllOrgUnit7Values()
        {
            var response = await MakeAPIRequest("GET", $"OrgUnits7");
            List<VismaBusinessOrgUnitModel> units = new List<VismaBusinessOrgUnitModel>();
            if (!string.IsNullOrEmpty(response))
            {
                units = JsonConvert.DeserializeObject<List<VismaBusinessOrgUnitModel>>(response);
            }

            if (units == null)
            {
                units = new List<VismaBusinessOrgUnitModel>();
            }
            return units;
        }

        public async Task Sync_EquipmentSerialNumberOn_Orgnum7(string number, string name, bool doVismaLiveCheck = true)
        {
            if (!string.IsNullOrEmpty(number))
            {
                var existingRecord = await _equipmentRepository.GetSingle(x => x.VismaBusinessOrg7Id == number);
                if (existingRecord != null)
                {
                    //the record is in sync already
                    return;
                }

                if(doVismaLiveCheck)
                {
                    var units = await GetAllOrgUnit7Values();

                    if (units.Any(x => x.id == number))
                    {
                        return;
                    }
                }

                //create a new one
                VismaBusinessOrgUnitModel vismaBusinessOrgUnitModel = new VismaBusinessOrgUnitModel();
                vismaBusinessOrgUnitModel.id = number;
                vismaBusinessOrgUnitModel.name = name;
                var responseStr = await MakeAPIRequest("POST", "OrgUnits7", vismaBusinessOrgUnitModel);
                var responseModel = JsonConvert.DeserializeObject<VismaBusinessOrgUnitModel>(responseStr);
                if (responseModel != null && !string.IsNullOrEmpty(responseModel.id))
                {
                    return;
                }
                else
                {
                    _logger.LogInfo("Payload to VB: " + JsonConvert.SerializeObject(vismaBusinessOrgUnitModel));
                    _logger.LogInfo("Response: " + responseStr);
                    var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(responseStr);
                    if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                    {
                        throw new Exception(errorObj.detail);
                    }
                    else
                    {
                        throw new Exception(responseStr);
                    }
                }
            }
        }

        private async Task<string> MakeAPIRequest(string method, string url, object formData = null)
        {
            try
            {
                var vismaBusinessApiConfig = await getVismaBusinessConfiguration();

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{vismaBusinessApiConfig.AccessToken}");

                HttpResponseMessage response = new HttpResponseMessage();
                var instance = 1;
                var uri = new Uri($"https://vbapi.ecitapps.com/api/{instance}/{vismaBusinessApiConfig.DatabaseId}/" + url);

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
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}



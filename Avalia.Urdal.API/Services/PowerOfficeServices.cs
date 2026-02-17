using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using GoApi;
using GoApi.Common;
using GoApi.Core;
using GoApi.Party;
using GoApi.Voucher;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GoApi.Core.Global;
using GoApi.Dimension;
using Avalia.Urdal.DAL.AdminModels;
using GoApi.Invoices;
using GoApi.TimeTracking;
using System.Text;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using OfficeOpenXml;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Services
{
    public class PowerOfficeServices : IPowerOfficeServices
    {
        private readonly IDBRepository<PowerOfficeConfiguration> _powerOfficeConfigRepository;
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<WorkType> _workTypeManipulations;
        /*private readonly IDBRepository<DAL.Models.ProductUnit> _unitManipulations;*/
        private readonly IDBRepository<DAL.Models.Customer> _customerManipulations;
        private readonly IDBRepository<CustomerAddress> _customerAddressManipulations;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<CostAccount> _costAccountsRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IInvoicePdfServices _invoicePdfServices;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<PowerOfficeDepartmentCode> _powerOfficeDepartmentCodeRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<UserIntegrationReference> _userIntegrationReferenceRepository;
        private readonly IDBRepository<HourCostMatrix> _hourCostMatrixRepository;
        private readonly IDBRepository<HourIntegrationReference> _hourIntegrationReferenceRepository;
        private readonly IDBRepository<OrderOverviewIntegrationReference> _orderOverviewIntegrationReferenceRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IPricesCalculationServices _pricesCalculationServices;

        private readonly string _domain;

        public PowerOfficeServices(
            IDBRepository<PowerOfficeConfiguration> powerOfficeConfigRepository,
            IDBRepository<Product> productManipulations,
            IDBRepository<Contact> contactManipulations,
            IDBRepository<DAL.Models.Customer> customerManipulations,
            IDBRepository<CustomerAddress> customerAddressManipulations,
            IDBRepository<Invoice> invoiceManipulations,
            IDBRepository<WorkType> workTypeManipulations,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<SalesAccount> salesAccountRepository,
            IDBRepository<CostAccount> costAccountsRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Currency> currencyRepository,
            IInvoicePdfServices invoicePdfServices,
            ILoggerManager logger,
            IConfiguration configuration,
            IAuthServices authServices,
            IDBRepository<PowerOfficeDepartmentCode> powerOfficeDepartmentCodeRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<UserIntegrationReference> userIntegrationReferenceRepository,
            IDBRepository<HourCostMatrix> hourCostMatrixRepository,
            IDBRepository<HourIntegrationReference> hourIntegrationReferenceRepository,
            IDBRepository<OrderOverviewIntegrationReference> orderOverviewIntegrationReferenceRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
        IPricesCalculationServices pricesCalculationServices
            )
        {
            _customerManipulations = customerManipulations;
            _powerOfficeConfigRepository = powerOfficeConfigRepository;
            _productManipulations = productManipulations;
            _customerAddressManipulations = customerAddressManipulations;
            _ordersRepository = ordersRepository;
            _invoicesRepository = invoicesRepository;
            _usersRepository = usersRepository;
            _workTypeManipulations = workTypeManipulations;
            _systemConfigurationRepository = systemConfigurationRepository;
            _salesAccountRepository = salesAccountRepository;
            _costAccountsRepository = costAccountsRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _productTaxRepository = productTaxRepository;
            _invoicePdfServices = invoicePdfServices;
            _currencyListRepository = currencyListRepository;
            _currencyRepository = currencyRepository;
            _logger = logger;
            _configuration = configuration;
            _authServices = authServices;
            _powerOfficeDepartmentCodeRepository = powerOfficeDepartmentCodeRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _equipmentRepository = equipmentRepository;
            _projectsRepository = projectsRepository;
            _userIntegrationReferenceRepository = userIntegrationReferenceRepository;
            _hourCostMatrixRepository = hourCostMatrixRepository;
            _hourIntegrationReferenceRepository = hourIntegrationReferenceRepository;
            _orderOverviewIntegrationReferenceRepository = orderOverviewIntegrationReferenceRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _translationRepository = translationRepository;
            _domain = _authServices.GetDomain();
            //TestPO();
        }

        public PowerOfficeServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
        ILoggerManager logger,
            Tenant tenant)
        {
            _domain = tenant.Domain;

            _customerManipulations = new DBRepository<DAL.Models.Customer>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _powerOfficeConfigRepository = new DBRepository<PowerOfficeConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productManipulations = new DBRepository<Product>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _customerAddressManipulations = new DBRepository<CustomerAddress>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _ordersRepository = new DBRepository<Order>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _invoicesRepository = new DBRepository<Invoice>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _workTypeManipulations = new DBRepository<WorkType>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _systemConfigurationRepository = new DBRepository<SystemConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _salesAccountRepository = new DBRepository<SalesAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _costAccountsRepository = new DBRepository<CostAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _dBProcedureRepository = new DBProcedureRepository(configuration, connectionStringProvider, tenant);
            _productTaxRepository = new DBRepository<ProductTax>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<Currency>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _logger = logger;
            _configuration = configuration;
            _powerOfficeDepartmentCodeRepository = new DBRepository<PowerOfficeDepartmentCode>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderEquipmentsRepository = new DBRepository<OrderEquipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _projectsRepository = new DBRepository<Project>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _userIntegrationReferenceRepository = new DBRepository<UserIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _hourCostMatrixRepository = new DBRepository<HourCostMatrix>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _hourIntegrationReferenceRepository = new DBRepository<HourIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _orderOverviewIntegrationReferenceRepository = new DBRepository<OrderOverviewIntegrationReference>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _pricesCalculationServices = new PricesCalculationServices(configuration, connectionStringProvider, backgroundActionsManager, logger, tenant);
        }
        //public bool IsPowerOffice_Active()//TODO we need to make this from DB or with best way
        //{
        //    return _powerOfficeConfiguration.Has_PowerOffice;
        //}

        private async Task<PowerOfficeConfiguration> getPowerOfficeConfiguration()
        {
            var _powerOfficeConfiguration = await _powerOfficeConfigRepository.GetSingle(x => x.Id != 0);

            if (_powerOfficeConfiguration == null)
            {
                _powerOfficeConfiguration = new PowerOfficeConfiguration();
            }
            return _powerOfficeConfiguration;
        }

        //public async Task<bool> TestPO()
        //{
        //    return await Test();
        //}

        public async Task<PowerOfficeCustomerSaveResponse> CreateCustomer(DAL.Models.Customer customer)
        {
            try
            {
                var tenantDomain = _authServices.GetDomain();
                if ((tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "alphamaskin_no" || tenantDomain == "fossmoas_no") && customer.IsSupplier == true)
                {
                    return null;
                }
                return await createOrUpdateCustomerOnPo(customer);
            }
            catch (GoApi.Core.ApiException exception)
            {
                if (!string.IsNullOrEmpty(exception.Message) && exception.Message.ToLower().Contains("no data"))
                {
                    throw new Exception("The record is not found on PowerOffice. It could be it is converted to other type or deleted.");
                }
                else
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PowerOfficeCustomerSaveResponse> UpdateCustomer(DAL.Models.Customer customer)
        {
            try
            {
                var tenantDomain = _authServices.GetDomain();
                if ((tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "alphamaskin_no" || tenantDomain == "fossmoas_no") && customer.IsSupplier == true)
                {
                    return null;
                }
                return await createOrUpdateCustomerOnPo(customer);
            }
            catch (GoApi.Core.ApiException exception)
            {
                if (!string.IsNullOrEmpty(exception.Message) && exception.Message.ToLower().Contains("no data"))
                {
                    throw new Exception("The record is not found on PowerOffice. It could be it is converted to other type or deleted.");
                }
                else
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteCustomer(DAL.Models.Customer customer)
        {
            try
            {
                var tenantDomain = _authServices.GetDomain();
                if ((tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "alphamaskin_no" || tenantDomain == "fossmoas_no") && customer.IsSupplier == true)
                {
                    return true;
                }
                return await deleteCustomerOnPo(customer);
            }
            catch (GoApi.Core.ApiException exception)
            {
                if (!string.IsNullOrEmpty(exception.Message) && exception.Message.ToLower().Contains("no data"))
                {
                    throw new Exception("The record is not found on PowerOffice. It could be it is converted to other type or deleted.");
                }
                else
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteCustomers(List<DAL.Models.Customer> customers)
        {
            var tenantDomain = _authServices.GetDomain();

            List<DAL.Models.Customer> recordsTobeDeleted = customers;
            if (tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "alphamaskin_no" || tenantDomain == "fossmoas_no")
            {
                recordsTobeDeleted = customers.Where(x => x.IsSupplier != true).ToList();
            }
            return await DeleteCustomersOnPo(recordsTobeDeleted);
        }


        public async Task<string> CreateOrUpdateProject(Order order)
        {
            return await createOrUpdateProject(order);
        }

        public async Task DeleteProject(Order order)
        {
            var api = await Authenticate();

            long projectPoId = CommonHelper.ParseStringToLong(order.PowerOfficeId ?? string.Empty);
            if (projectPoId != 0)
            {
                var newProject = api.Project.Get(projectPoId);
                if (newProject != null)
                {
                    await api.Project.DeleteAsync(newProject);
                }
            }
        }

        public async Task<string> CreateOrUpdateContactPerson(Contact contact)
        {
            var result = await createOrUpdateContactPerson(contact);
            if (result != null)
            {
                return result.Id.ToString();
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteContactPerson(Contact contact)
        {
            return await deleteContactPerson(contact);
        }

        //public async Task<bool> ReadProducts()
        //{
        //    return await GetProducts();
        //}
        public async Task<bool> checkProductNumberExist(string productnumber)
        {
            return await checkProductNumberIsExist(productnumber);
        }

        public async Task<GoApi.Products.Product> CreateProduct(DAL.Models.Product product)
        {
            return await AddNewProduct(product);
        }

        public async Task<GoApi.Products.Product> UpdateProduct(DAL.Models.Product product)
        {
            if(string.IsNullOrEmpty(product.External_Id))
            {
                return await CreateProduct(product);
            }
            else
            {
                return await EditProduct(product);
            }
        }

        public async Task<bool> DeleteProduct(DAL.Models.Product product)
        {
            return await RemoveProduct(product);
        }

        public async Task<bool> DeleteProducts(List<DAL.Models.Product> products)
        {
            return await RemoveProducts(products);
        }

        //public async Task<OutgoingInvoice> AddInvoice(Invoice invoice)
        //{
        //    return await CreateInvoice(invoice);
        //}

        //public async Task<OutgoingInvoice> UpdateInvoice(Invoice invoice)
        //{
        //    return await EditInovice(invoice);
        //}

        //public async Task<bool> DeleteInvoice(Invoice invoice)
        //{
        //    return await RemoveInvoice(invoice);
        //}

        //public async Task<bool> DeleteInvoices(List<Invoice> invoices)
        //{
        //    return await RemoveInvoices(invoices);
        //}

        //public async Task<bool> AddJournal(Invoice invoice, string reportContent)
        //{
        //    return await CreateAJournalEntry(invoice, reportContent);
        //}

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
            if (_powerOfficeConfiguration.CreateOnlyDraftInvoiceOnPO != null && (bool)_powerOfficeConfiguration.CreateOnlyDraftInvoiceOnPO)
            {
                return await CreateDraftInvoice(invoice, invoiceItems);
            }
            else
            {
                return await CreateOutgoingInvoiceAndReverse(invoice, invoiceItems);
            }
        }

        public async Task<List<string>> DownloadSupplierInoiceImage(long voucherNo, string baseFolderPath)
        {
            return await downloadSupplierInvoiceImage(voucherNo, baseFolderPath);
        }

        public async Task<string> PrepareHourReportHLTFile(List<HourReportsByEmployee> hours)
        {
            var api = await Authenticate();
            var poClient = api.Client.Get();

            string tempPath = CommonHelper.GetTempFolderPath(_domain);
            string filePath = Path.Combine(tempPath, $"UT{poClient.VatNumber}TRS.HLT");

            if (hours == null || hours.Count == 0)
            {
                throw new Exception("No hours records found!");
            }
            // var usersIntegrationReferences = await _userIntegrationReferenceRepository.GetAll();
            var powerOfficeDepartments = await _powerOfficeDepartmentCodeRepository.GetAll();
            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithPowerOfficeDepartment>();
            var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
            StringBuilder stringBuilder = new StringBuilder();
            foreach (HourReportsByEmployee hourReport in hours)
            {
                var userObj = allUsers.FirstOrDefault(x => x.Id == hourReport.EmployeeId);
                if (userObj == null)
                {
                    throw new Exception("User is not found!");
                }
                //var userIntegrationRefObj = usersIntegrationReferences.FirstOrDefault(x => x.UserId == hourReport.EmployeeId);
                if (string.IsNullOrEmpty(userObj.Employee_Number))
                {
                    throw new Exception($"PowerOffice code not found for the user {hourReport.EmployeeName}");
                }
                string userDepartmentCode = string.Empty;
                if (userObj.PowerOfficeDepartmentCodeId != null)
                {
                    var powerOfficeDepartmentObj = powerOfficeDepartments.FirstOrDefault(x => x.Id == userObj.PowerOfficeDepartmentCodeId);
                    if (powerOfficeDepartmentObj != null)
                    {
                        userDepartmentCode = powerOfficeDepartmentObj.Code;
                    }
                }
                if (string.IsNullOrEmpty(userDepartmentCode))
                {
                    throw new Exception($"PO deparment code is not found for the user {hourReport.EmployeeName}");
                }

                string userPONumber = userObj.Employee_Number;

                foreach (var hourReportPerOrder in hourReport.Orders)
                {
                    foreach (var hourEntry in hourReportPerOrder.Hours)
                    {
                        StringBuilder currentLine = new StringBuilder();
                        //employee number, length = 6
                        currentLine.Append(HLT_FileHelper.FormatString(userPONumber, 6, '0'));

                        //salary type, length = 5
                        currentLine.Append(HLT_FileHelper.FormatString(hourEntry.WorkType_Ext_Salary_Code, 5, '0'));

                        //deparment, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(userDepartmentCode, 12, '0'));

                        //order number, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(hourEntry.OrderNumber, 12, '0'));

                        //blank 1, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(string.Empty, 12, '0'));

                        //blank 2, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(string.Empty, 12, '0'));

                        //blank 3, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(string.Empty, 12, '0'));

                        //blank 4, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(string.Empty, 12, '0'));

                        //blank 5, length = 12
                        currentLine.Append(HLT_FileHelper.FormatString(string.Empty, 12, '0'));

                        //date from timelog, length = 6
                        string dateString = string.Empty;
                        if (hourEntry.Start_Date != null)
                        {
                            dateString = hourEntry.Start_Date.Value.ToString("ddMMyy");
                        }
                        currentLine.Append(HLT_FileHelper.FormatString(dateString, 6, '0'));

                        //antall, length = 10
                        currentLine.Append(HLT_FileHelper.FormatDecimalWithoutDecimalPlaces(hourEntry.Amount ?? 0, 10, '0'));

                        //costprice, length = 10
                        decimal? costPrice = 0;
                        var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hourEntry.User_Id && x.WorktypeId == hourEntry.Work_Id);
                        if (hourCostMartix != null)
                        {
                            costPrice = hourCostMartix.CostPrice;
                        }
                        currentLine.Append(HLT_FileHelper.FormatDecimalWithoutDecimalPlaces(costPrice ?? 0, 10, '0'));

                        //Sum kostpris
                        decimal? sumCostPrice = (hourEntry.Amount ?? 0) * (costPrice ?? 0);
                        currentLine.Append(HLT_FileHelper.FormatDecimalWithoutDecimalPlaces(sumCostPrice ?? 0, 13, '0'));

                        //filler, length = 30
                        currentLine.Append(new string(' ', 30));

                        //carrigae return, length = 1, ascii = 13
                        currentLine.Append(((char)13).ToString());

                        //new line feeder return, ascii = 10
                        currentLine.Append(((char)10).ToString());

                        stringBuilder.Append(currentLine.ToString());
                    }
                }
            }

            // Create the file
            File.WriteAllText(filePath, stringBuilder.ToString(), Encoding.UTF8);

            return filePath;
        }

        public async Task<string> PrepareHourReportEXCELFile(List<HourReportsByEmployee> hours, bool groupedBySalaryCode = false)
        {
            var api = await Authenticate();
            var poClient = api.Client.Get();

            var lang = _authServices.GetSystemLang();
            var allTranslations = await _translationRepository.GetAll();

            string tempPath = CommonHelper.GetTempFolderPath(_domain);

            if (hours == null || hours.Count == 0)
            {
                throw new Exception("No hours records found!");
            }

            string filePath = Path.Combine(tempPath, "SalaryBasis_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // var usersIntegrationReferences = await _userIntegrationReferenceRepository.GetAll();
            var powerOfficeDepartments = await _powerOfficeDepartmentCodeRepository.GetAll();
            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithPowerOfficeDepartment>();
            var hourCostMatrices = await _hourCostMatrixRepository.GetAll();

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Eksempelfil lønnsgrunnlag");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "[SalaryBasis]";

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scEmployeeNo", lang, allTranslations);

                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scDepartmentCode", lang, allTranslations);

                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scProjectCode", lang, allTranslations);

                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scPayItemCode", lang, allTranslations);

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scRate", lang, allTranslations);

                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scAmount", lang, allTranslations);

                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scQuantity", lang, allTranslations);

                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scComment", lang, allTranslations);

                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.scPersonType", lang, allTranslations);

                foreach (HourReportsByEmployee hourReport in hours)
                {
                    var userObj = allUsers.FirstOrDefault(x => x.Id == hourReport.EmployeeId);
                    if (userObj == null)
                    {
                        throw new Exception("User is not found!");
                    }
                    // var userIntegrationRefObj = usersIntegrationReferences.FirstOrDefault(x => x.UserId == hourReport.EmployeeId);
                    if (string.IsNullOrEmpty(userObj.Employee_Number))
                    {
                        throw new Exception($"PowerOffice code not found for the user {hourReport.EmployeeName}");
                    }
                    string userDepartmentCode = string.Empty;
                    if (userObj.PowerOfficeDepartmentCodeId != null)
                    {
                        var powerOfficeDepartmentObj = powerOfficeDepartments.FirstOrDefault(x => x.Id == userObj.PowerOfficeDepartmentCodeId);
                        if (powerOfficeDepartmentObj != null)
                        {
                            userDepartmentCode = powerOfficeDepartmentObj.Code;
                        }
                    }
                    if (string.IsNullOrEmpty(userDepartmentCode))
                    {
                        throw new Exception($"PO deparment code is not found for the user {hourReport.EmployeeName}");
                    }

                    string userPONumber = userObj.Employee_Number;

                    foreach (var hourReportPerOrder in hourReport.Orders)
                    {
                        if (groupedBySalaryCode == true)
                        {
                            row++;

                            decimal? gCostPrice = 0;
                            decimal? gAmount = 0;
                            decimal? gQuantity = 0;

                            foreach (var hourEntry in hourReportPerOrder.Hours)
                            {
                                //Rate
                                decimal? costPrice = 0;
                                var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hourEntry.User_Id && x.WorktypeId == hourEntry.Work_Id);
                                if (hourCostMartix != null)
                                {
                                    costPrice = hourCostMartix.CostPrice;
                                    gCostPrice += costPrice;
                                }
                                
                                //Amount
                                decimal? sumCostPrice = (hourEntry.Amount ?? 0) * (costPrice ?? 0);
                                gAmount += sumCostPrice;

                                //Quantity
                                gQuantity += hourEntry.Amount ?? 0;
                            }

                            worksheet.Cells[$"A{row}"].Value = userPONumber;

                            worksheet.Cells[$"B{row}"].Value = userDepartmentCode;

                            worksheet.Cells[$"C{row}"].Value = string.Empty;

                            worksheet.Cells[$"D{row}"].Value = hourReportPerOrder.WorkType_Ext_Salary_Code;

                            //Rate
                            worksheet.Cells[$"E{row}"].Value = gCostPrice;

                            //Amount
                            worksheet.Cells[$"F{row}"].Value = gAmount;

                            //Quantity
                            worksheet.Cells[$"G{row}"].Value = gQuantity;

                            //Comments
                            worksheet.Cells[$"H{row}"].Value = string.Empty;
                        }
                        else
                        {
                            foreach (var hourEntry in hourReportPerOrder.Hours)
                            {
                                row++;

                                worksheet.Cells[$"A{row}"].Value = userPONumber;

                                worksheet.Cells[$"B{row}"].Value = userDepartmentCode;

                                worksheet.Cells[$"C{row}"].Value = hourEntry.OrderNumber;

                                worksheet.Cells[$"D{row}"].Value = hourEntry.WorkType_Ext_Salary_Code;

                                //Rate
                                decimal? costPrice = 0;
                                var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hourEntry.User_Id && x.WorktypeId == hourEntry.Work_Id);
                                if (hourCostMartix != null)
                                {
                                    costPrice = hourCostMartix.CostPrice;
                                }
                                worksheet.Cells[$"E{row}"].Value = costPrice;

                                //Amount
                                decimal? sumCostPrice = (hourEntry.Amount ?? 0) * (costPrice ?? 0);
                                worksheet.Cells[$"F{row}"].Value = sumCostPrice;

                                //Quantity
                                worksheet.Cells[$"G{row}"].Value = hourEntry.Amount ?? 0;

                                //Comments
                                worksheet.Cells[$"H{row}"].Value = hourEntry.Comments;

                            }
                        }
                            
                    }
                }

                package.Save(); //Save the workbook.
            }

            return filePath;
        }

        #region PrivateMethods

        private async Task<bool> Test()
        {
            var api = await Authenticate();
            var customerList = api.Voucher.OutgoingInvoice.Get().ToList();

            var invoiceswithTerms = customerList.Where(x => x.DeliveryTerm != null);
            return true;
        }

        private async Task<Go> Authenticate()
        {
            var _powerOfficeConfiguration = await getPowerOfficeConfiguration();

            var authorizationSettings = new AuthorizationSettings
            {
                ApplicationKey = _powerOfficeConfiguration.ApplicationKey,
                ClientKey = _powerOfficeConfiguration.ClientKey,
                TokenStore = new BasicTokenStore($"my.tokenstore")
            };

            if (_powerOfficeConfiguration.Environment == Constants.PO_ENV_DEMO)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Demo;
            }
            else if (_powerOfficeConfiguration.Environment == Constants.PO_ENV_TEST)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Test;
            }
            else if (_powerOfficeConfiguration.Environment == Constants.PO_ENV_PRODUCTION)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Production;
            }

            var authorization = await Go.CreateAsync(authorizationSettings);
            return authorization;
        }


        private async Task<List<string>> downloadSupplierInvoiceImage(long voucherNo, string baseFolderPath)
        {
            var api = await Authenticate();
            var voucherDocumentations = api.Blob.GetVoucherDocumentationList(voucherNo);
            var pageNumber = 1;
            var filePaths = new List<string>();
            foreach (var voucher in voucherDocumentations)
            {
                var imgStream = api.Blob.GetVoucherImage(voucherNo, pageNumber);
                var imgFilePath = Path.Combine(baseFolderPath, $"{voucher.VoucherNo}_{voucher.FileName}");
                filePaths.Add(imgFilePath);

                using (var fileStream = File.Create(imgFilePath))
                {
                    imgStream.Seek(0, SeekOrigin.Begin);
                    imgStream.CopyTo(fileStream);
                }
                pageNumber++;
            }
            return filePaths;
        }

        #region CustomerHandlers


        private async Task<PowerOfficeCustomerSaveResponse> createOrUpdateCustomerOnPo(DAL.Models.Customer customer)
        {
            PowerOfficeCustomerSaveResponse response = new PowerOfficeCustomerSaveResponse();
            var api = await Authenticate();
            if (customer.External_Id == null)
            {
                //for the first time, check for customer or supplier and create the respective
                if (customer.IsSupplier != null && (bool)customer.IsSupplier)
                {
                    Supplier _supplier = await mapSupplier(customer, null);
                    var newObj = api.Supplier.Save(_supplier);
                    response.Id = newObj.Id.ToString();
                    response.Code = newObj.Code;
                }
                else
                {

                    GoApi.Party.Customer _customer = await mapCustomer(customer, null);
                    var newObj = api.Customer.Save(_customer);
                    response.Id = newObj.Id.ToString();
                    response.Code = newObj.Code;
                }
            }
            else
            {
                //if it is already synced, then need to find the object 
                long poId = CommonHelper.ParseStringToLong(customer.External_Id);
                if (poId != 0)
                {
                    bool isCustomer = false;
                    try
                    {
                        var customerObj = api.Customer.Get(poId);
                        if (customerObj != null)
                        {

                            //then this customer
                            isCustomer = true;
                            customerObj = await mapCustomer(customer, customerObj);
                            var newObj = api.Customer.Save(customerObj);
                            response.Id = newObj.Id.ToString();
                            response.Code = newObj.Code;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (isCustomer)
                        {//if isCustomer == true, it means the error is coming from Save method and did not occur in Get method, so we need to throw it
                            throw ex;
                        }
                    }

                    if (!isCustomer)
                    {
                        //check if this is a supplier
                        var supplierObj = api.Supplier.Get(poId);
                        if (supplierObj != null)
                        {
                            supplierObj = await mapSupplier(customer, supplierObj);
                            var newObj = api.Supplier.Save(supplierObj);
                            response.Id = newObj.Id.ToString();
                            response.Code = newObj.Code;
                        }
                    }
                }
            }
            return response;
        }

        private async Task<bool> deleteCustomerOnPo(DAL.Models.Customer customer)
        {
            var api = await Authenticate();
            long poId = CommonHelper.ParseStringToLong(customer.External_Id);
            if (poId != 0)
            {
                bool isCustomer = false;
                try
                {
                    var customerObj = api.Customer.Get(poId);
                    if (customerObj != null)
                    {
                        isCustomer = true;
                        return api.Customer.Delete(customerObj);
                    }
                }
                catch
                {

                }

                if (!isCustomer)
                {
                    //check if this is a supplier
                    var supplierObj = api.Supplier.Get(poId);
                    if (supplierObj != null)
                    {
                        return api.Supplier.Delete(supplierObj);
                    }
                }
            }
            return false;
        }

        private async Task<bool> DeleteCustomersOnPo(List<DAL.Models.Customer> customers)
        {
            var api = await Authenticate();
            foreach (var customer in customers)
            {
                if (!string.IsNullOrEmpty(customer.External_Id))
                {
                    var poId = CommonHelper.ParseStringToLong(customer.External_Id);
                    if (poId != 0)
                    {
                        bool isDeleted = false;
                        try
                        {
                            GoApi.Party.Customer deleteCustomerObj = api.Customer.Get(poId);
                            if (deleteCustomerObj != null)
                            {
                                api.Customer.Delete(deleteCustomerObj);
                                isDeleted = true;
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                        if (!isDeleted)
                        {
                            try
                            {
                                GoApi.Party.Supplier deleteSupplierObj = api.Supplier.Get(poId);
                                if (deleteSupplierObj != null)
                                {
                                    api.Supplier.Delete(deleteSupplierObj);
                                    isDeleted = true;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                }

            }
            return true;
        }

        private async Task<GoApi.Party.Customer> mapCustomer(DAL.Models.Customer customerFromDb, GoApi.Party.Customer _customer)
        {
            if (_customer == null)
            {
                _customer = new GoApi.Party.Customer();
            }
            _customer.Name = customerFromDb.Name ?? "";
            if (customerFromDb.IsActive != null && (bool)customerFromDb.IsActive == true)
            {
                _customer.IsArchived = false;
            }
            else
            {
                _customer.IsArchived = true;
            }

            var tenantDomain = _authServices.GetDomain();
            if (tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no")
            {
                _customer.Code = customerFromDb.Custom_Number ?? 0;
            }

            var contactAddresses = await _customerAddressManipulations.GetMultiple(x => x.Customer_Id == customerFromDb.Id);
            if (contactAddresses != null && contactAddresses.Count() > 0)
            {
                var defaultAddress = contactAddresses.FirstOrDefault(x => x.Type != null && x.Type == Constants.CUSTOMER_POSTAL_ADDRESS);
                if (defaultAddress != null)
                {
                    Address address = new Address();
                    address.Address1 = defaultAddress.Address1;
                    address.Address2 = defaultAddress.Address2;
                    address.City = defaultAddress.City;
                    address.ZipCode = defaultAddress.PostCode;
                    address.IsPrimary = true;
                    _customer.MailAddress = address;
                }
                var otherAddresses = contactAddresses.Where(x => x.Type != Constants.CUSTOMER_POSTAL_ADDRESS).ToList();
                if (otherAddresses != null && otherAddresses.Count > 0)
                {
                    List<Address> addresses = new List<Address>();
                    foreach (var item in otherAddresses)
                    {
                        Address address = new Address();
                        address.Address1 = item.Address1;
                        address.Address2 = item.Address2;
                        address.City = item.City;
                        address.ZipCode = item.PostCode;
                        if (item.IsDefault != null && (bool)item.IsDefault)
                        {
                            address.IsPrimary = true;
                        }

                        addresses.Add(address);
                    }
                    _customer.StreetAddresses = addresses;
                }
            }

            _customer.WebsiteUrl = customerFromDb.Website;
            _customer.EmailAddress = customerFromDb.Email;
            _customer.InvoiceEmailAddress = customerFromDb.Invoice_Email ?? customerFromDb.Email;
            _customer.ReminderEmailAddress = _customer.InvoiceEmailAddress;
            if (string.IsNullOrEmpty(_customer.ReminderEmailAddress))
            {
                _customer.ReminderEmailAddress = _customer.EmailAddress;
            }
            _customer.PhoneNumber = customerFromDb.Phone;
            _customer.PaymentTerms = customerFromDb.PaymentTerm;

            if(customerFromDb.PaymentMethod != null && customerFromDb.PaymentMethod != 0)
            {
               if(customerFromDb.PaymentMethod == Constants.CUSTOMER_PAYMENT_METHOD_EMAIL)
               {
                   _customer.InvoiceDeliveryType = InvoiceDeliveryType.PdfByEmail;
               }
               else if(customerFromDb.PaymentMethod == Constants.CUSTOMER_PAYMENT_METHOD_EHF)
               {
                   _customer.InvoiceDeliveryType = InvoiceDeliveryType.EHF;
               }
            }

            _customer.VatNumber = customerFromDb.OrganizationNumber;
            if (customerFromDb.IsPrivateCustomer != null && (bool)customerFromDb.IsPrivateCustomer)
            {
                _customer.IsPerson = true;
                string firstName = string.Empty;
                string lastName = string.Empty;
                CommonHelper.GetFirstAndLastNameFromName(customerFromDb.Name, out firstName, out lastName);

                _customer.FirstName = firstName;
                _customer.LastName = lastName;
            }
            else
            {
                _customer.IsPerson = false;
                _customer.FirstName = null;
                _customer.LastName = null;
                _customer.Name = customerFromDb.Name ?? "";
            }
            return _customer;
        }


        private async Task<Supplier> mapSupplier(DAL.Models.Customer supplierFromDb, Supplier supplier)
        {
            Supplier _supplier = supplier != null ? supplier : new Supplier();
            _supplier.Name = (supplierFromDb.Name ?? "");
            if (supplierFromDb.IsActive != null && (bool)supplierFromDb.IsActive == true)
            {
                _supplier.IsArchived = false;
            }
            else
            {
                _supplier.IsArchived = true;
            }
            var contactAddresses = await _customerAddressManipulations.GetMultiple(x => x.Customer_Id == supplierFromDb.Id);
            if (contactAddresses != null && contactAddresses.Count() > 0)
            {
                var defaultAddress = contactAddresses.FirstOrDefault(x => x.Type != null && x.Type == Constants.CUSTOMER_POSTAL_ADDRESS);
                if (defaultAddress != null)
                {
                    Address address = new Address();
                    address.Address1 = defaultAddress.Address1;
                    address.Address2 = defaultAddress.Address2;
                    address.City = defaultAddress.City;
                    address.ZipCode = defaultAddress.PostCode;
                    address.IsPrimary = true;
                    _supplier.MailAddress = address;
                }
                var otherAddresses = contactAddresses.Where(x => x.Type != Constants.CUSTOMER_POSTAL_ADDRESS).ToList();
                if (otherAddresses != null && otherAddresses.Count > 0)
                {
                    List<Address> addresses = new List<Address>();
                    foreach (var item in otherAddresses)
                    {
                        Address address = new Address();
                        address.Address1 = item.Address1;
                        address.Address2 = item.Address2;
                        address.City = item.City;
                        address.ZipCode = item.PostCode;
                        if (item.IsDefault != null && (bool)item.IsDefault)
                        {
                            address.IsPrimary = true;
                        }

                        addresses.Add(address);
                    }
                    _supplier.StreetAddresses = addresses;
                }
            }

            _supplier.WebsiteUrl = supplierFromDb.Website;
            _supplier.EmailAddress = supplierFromDb.Email;
            _supplier.PhoneNumber = supplierFromDb.Phone;
            _supplier.VatNumber = supplierFromDb.OrganizationNumber;
            if (supplierFromDb.Customer_Type != null && supplierFromDb.Customer_Type == Constants.CUSTOMER_TYPE_PRIVATE.ToString())
            {
                _supplier.IsPerson = true;
                _supplier.FirstName = ""; // customerFromDb.FirstName ??
                string lastName = string.Empty;
                if (supplierFromDb.Name.Contains(' '))
                {
                    lastName = supplierFromDb.Name.Split(' ').Last().Trim();
                    _supplier.FirstName = supplierFromDb.Name.Split(lastName).FirstOrDefault().Trim();
                }
                else
                {
                    lastName = supplierFromDb.Name;
                }
                _supplier.LastName = ""; //customerFromDb.LastName ??
            }
            return _supplier;
        }

        #endregion CustomerHandlers

        #region ProjectsHandling

        private async Task<string> createOrUpdateProject(Order order)
        {
            var api = await Authenticate();
            GoApi.Projects.Project newProject = null;

            long projectPoId = CommonHelper.ParseStringToLong(order.PowerOfficeId ?? string.Empty);
            if (projectPoId != 0)
            {
                try
                {
                    newProject = api.Project.Get(projectPoId);
                    _logger.LogInfo("getting new project was called for id " + projectPoId);
                }
                catch
                {

                }
            }

            //get by number
            if (newProject == null)
            {
                try
                {
                    // _logger.LogInfo("get by number section is executing..");
                    string projectCode = order.Number.ToString();
                    newProject = api.Project.Get().FirstOrDefault(x => x.Code == projectCode);
                    //_logger.LogInfo(JsonConvert.SerializeObject(newProject));
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error when trying to get project by number : " + ex.ToString());
                }
            }

            if (newProject == null)
            {
                newProject = new GoApi.Projects.Project();
            }

            if (order.Number != null)
            {
                newProject.Code = order.Number.ToString();
            }

            //set parent project code
            if (order != null && order.Project_Id != null && order.Project_Id != 0)
            {
                var digitoolProjectObj = await _projectsRepository.GetById((int)order.Project_Id);
                if (digitoolProjectObj != null && !string.IsNullOrEmpty(digitoolProjectObj.PowerOfficeId))
                {
                    var poProjectId = CommonHelper.ParseStringToLong(digitoolProjectObj.PowerOfficeId);
                    if (poProjectId != 0)
                    {
                        try
                        {
                            var poProject = api.Project.Get(poProjectId);
                            if (poProject != null)
                            {
                                newProject.ParentProjectCode = poProject.Code;
                            }
                        }
                        catch { }
                    }
                }
            }

            string orderName = order.Name;
            if (string.IsNullOrEmpty(orderName) && order.Number != null)
            {
                //if the name is empty then set the order's number as the name
                orderName = order.Number.ToString();
            }
            if (string.IsNullOrEmpty(orderName))
            {
                orderName = "(no name)";
            }
            newProject.Name = orderName;
            newProject.StartDate = order.StartDate;
            newProject.EndDate = order.EndDate;

            //#24662 set project lead
            if (order.ProjectLead_Id != null && order.ProjectLead_Id != 0)
            {
                var userIntegrationRefObj = await _userIntegrationReferenceRepository.GetSingle(x => x.UserId == (int)order.ProjectLead_Id);
                if (userIntegrationRefObj != null && !string.IsNullOrEmpty(userIntegrationRefObj.PowerOfficeId))
                {
                    var powerOfficeCode = CommonHelper.ParseStringToLong(userIntegrationRefObj.PowerOfficeId);
                    if (powerOfficeCode != 0)
                    {
                        newProject.ProjectManagerCode = powerOfficeCode;
                    }
                }
            }

            if (order.CustomerId != 0)
            {
                var customerObj = await _customerManipulations.GetById(order.CustomerId);

                if (customerObj != null)
                {
                    long poId = CommonHelper.ParseStringToLong(customerObj.External_Id);
                    if (poId != 0)
                    {
                        var poCustomer = api.Customer.Get(poId);
                        if (poCustomer != null)
                        {
                            newProject.CustomerCode = poCustomer.Code;
                        }
                    }
                }
            }
            //newProject.DepartmentCode = 
            _logger.LogInfo("order payload: " + JsonConvert.SerializeObject(newProject));
            return api.Project.Save(newProject).Id.ToString();
        }

        public async Task<string> CreateOrUpdateProjectFromEquipment(Equipment equipment)
        {
            var powerOfficeConfig = await getPowerOfficeConfiguration();
            if (equipment.SyncToPO != null && equipment.SyncToPO == true && powerOfficeConfig != null && powerOfficeConfig.SyncEquipmentAsProject != null && (bool)powerOfficeConfig.SyncEquipmentAsProject == true)
            {
                var api = await Authenticate();
                GoApi.Projects.Project newProject = null;

                long projectPoId = CommonHelper.ParseStringToLong(equipment.PowerOfficeProjectId ?? string.Empty);
                if (projectPoId != 0)
                {
                    try
                    {
                        newProject = api.Project.Get(projectPoId);
                        _logger.LogInfo("getting new project was called for id " + projectPoId);
                    }
                    catch
                    {

                    }
                }

                //get by number
                if (newProject == null)
                {
                    try
                    {
                        // _logger.LogInfo("get by number section is executing..");
                        string projectCode = equipment.Number.ToString();
                        newProject = api.Project.Get().FirstOrDefault(x => x.Code == projectCode);
                        //_logger.LogInfo(JsonConvert.SerializeObject(newProject));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("Error when trying to get project by number : " + ex.ToString());
                    }
                }

                if (newProject == null)
                {
                    newProject = new GoApi.Projects.Project();
                }

                if (equipment.Number != null)
                {
                    newProject.Code = equipment.Number;
                }

                string orderName = $"{equipment.Number ?? string.Empty} {equipment.Machine ?? string.Empty}, serienr.: {equipment.Serial_Number ?? string.Empty}";
                if (string.IsNullOrEmpty(orderName) && equipment.Number != null)
                {
                    //if the name is empty then set the order's number as the name
                    orderName = equipment.Number.ToString();
                }
                if (string.IsNullOrEmpty(orderName))
                {
                    orderName = "(no name)";
                }
                newProject.Name = orderName;

                //#24662 set project lead
                if (equipment.Responsible_Id != null && equipment.Responsible_Id != 0)
                {
                    var userIntegrationRefObj = await _userIntegrationReferenceRepository.GetSingle(x => x.UserId == (int)equipment.Responsible_Id);
                    if (userIntegrationRefObj != null && !string.IsNullOrEmpty(userIntegrationRefObj.PowerOfficeId))
                    {
                        var powerOfficeCode = CommonHelper.ParseStringToLong(userIntegrationRefObj.PowerOfficeId);
                        if (powerOfficeCode != 0)
                        {
                            newProject.ProjectManagerCode = powerOfficeCode;
                        }
                    }
                }

                if (equipment.Customer_Id != 0)
                {
                    var customerObj = await _customerManipulations.GetById((int)equipment.Customer_Id);

                    if (customerObj != null)
                    {
                        long poId = CommonHelper.ParseStringToLong(customerObj.External_Id);
                        if (poId != 0)
                        {
                            var poCustomer = api.Customer.Get(poId);
                            if (poCustomer != null)
                            {
                                newProject.CustomerCode = poCustomer.Code;
                            }
                        }
                    }
                }
                //newProject.DepartmentCode = 
                _logger.LogInfo("equipment payload: " + JsonConvert.SerializeObject(newProject));
                return api.Project.Save(newProject).Id.ToString();
            }
            return null;
        }

        #endregion ProjectsHandling

        #region ContactPerson

        private async Task<ContactPerson> createOrUpdateContactPerson(Contact contact)
        {
            var customerObj = await _customerManipulations.GetById(contact.Customer_Id);
            if (customerObj != null)
            {
                var api = await Authenticate();
                long poCustomerId = CommonHelper.ParseStringToLong(customerObj.External_Id);
                if (poCustomerId != 0)
                {
                    bool isCustomer = false;
                    try
                    {
                        var poCustomerObj = api.Customer.Get(poCustomerId);
                        if (poCustomerObj != null)
                        {
                            isCustomer = true;
                            ContactPerson contactPerson = null;
                            long poContactId = CommonHelper.ParseStringToLong(contact.PowerOffice_Id);
                            if (poCustomerObj != null && poContactId != 0)
                            {
                                contactPerson = api.Customer.ContactPerson.Get(poCustomerObj, poContactId);
                            }

                            var mappedPoContact = mapContactPerson(contact, contactPerson);
                            return api.Customer.ContactPerson.Save(poCustomerObj, mappedPoContact);
                        }
                    }
                    catch
                    {

                    }

                    if (!isCustomer)
                    {//if the customer obj is empty then try with supplier
                        var poSupplierObj = api.Supplier.Get(poCustomerId);
                        if (poSupplierObj != null)
                        {
                            ContactPerson contactPerson = null;
                            long poContactId = CommonHelper.ParseStringToLong(contact.PowerOffice_Id);
                            if (poSupplierObj != null && poContactId != 0)
                            {
                                contactPerson = api.Supplier.ContactPerson.Get(poSupplierObj, poContactId);
                            }

                            var mappedPoContact = mapContactPerson(contact, contactPerson);
                            return api.Supplier.ContactPerson.Save(poSupplierObj, mappedPoContact);
                        }
                    }
                }
            }
            return null;
        }

        private async Task<bool> deleteContactPerson(Contact contact)
        {
            var customerObj = await _customerManipulations.GetById(contact.Customer_Id);
            if (customerObj != null)
            {
                var api = await Authenticate();
                long poCustomerId = CommonHelper.ParseStringToLong(customerObj.External_Id);
                if (poCustomerId != 0)
                {

                    long poContactId = CommonHelper.ParseStringToLong(contact.PowerOffice_Id);
                    if (poContactId != 0)
                    {
                        bool isCustomer = false;
                        try
                        {
                            var poCustomerObj = api.Customer.Get(poCustomerId);
                            if (poCustomerObj != null)
                            {
                                isCustomer = true;
                                ContactPerson contactPerson = api.Customer.ContactPerson.Get(poCustomerObj, poContactId);
                                if (contactPerson != null)
                                {
                                    return api.Customer.ContactPerson.Delete(poCustomerObj, contactPerson);
                                }
                            }
                        }
                        catch
                        {

                        }

                        if (!isCustomer)
                        {
                            var poSupplierObj = api.Supplier.Get(poCustomerId);
                            if (poSupplierObj != null)
                            {
                                ContactPerson contactPerson = api.Supplier.ContactPerson.Get(poSupplierObj, poContactId);
                                if (contactPerson != null)
                                {
                                    return api.Supplier.ContactPerson.Delete(poSupplierObj, contactPerson);
                                }
                            }
                        }
                    }
                }

            }
            return false;
        }

        private ContactPerson mapContactPerson(Contact contact, ContactPerson contactPerson)
        {
            if (contactPerson == null)
            {
                contactPerson = new ContactPerson();
            }
            contactPerson.FirstName = contact.FirstName;
            contactPerson.LastName = contact.LastName;
            contactPerson.PhoneNumber = contact.MobilePhone;
            contactPerson.EmailAddress = contact.Email;
            contactPerson.IsActive = contact.IsActive;

            return contactPerson;
        }

        #endregion

        //#region InvoiceHandlers
        //private async Task<OutgoingInvoice> CreateInvoice(Invoice invoice)//, OutgoingInvoiceStatus status
        //{
        //    var api = await Authenticate();
        //    var customerList = api.Customer.Get().ToList();
        //    OutgoingInvoice outgoingInvoice = new OutgoingInvoice();
        //    outgoingInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
        //    if (invoice.Customer_Id != null)
        //    {
        //        var contactObj = await _customerManipulations.GetById(invoice.Customer_Id ?? 0); // contactId changed into customerId
        //        if (contactObj != null)
        //        {
        //            var customerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
        //            if (customerObj != null)
        //            {
        //                var customerCode = customerObj.Code;
        //                outgoingInvoice.CustomerCode = customerCode ?? 0;
        //                outgoingInvoice.OrderDate = DateTime.Now;
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception("No Customer found!");
        //        }
        //    }
        //    return api.OutgoingInvoice.Save(outgoingInvoice);
        //}

        //private async Task<OutgoingInvoice> EditInovice(Invoice invoice)
        //{
        //    var api = await Authenticate();
        //    var getInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
        //    getInvoice.Status = GetOutgoingInvoiceStatus(invoice.Status);
        //    getInvoice.PaymentTerms = invoice.Payment_Term != null ? invoice.Payment_Term : getInvoice.PaymentTerms;
        //    if (invoice.Customer_Id != null)
        //    {
        //        var contactObj = await _customerManipulations.GetById(invoice.Customer_Id ?? 0);  // contactId changed into customerId
        //        if (contactObj != null)
        //        {
        //            var customerList = api.Customer.Get().ToList();
        //            var customerObj = customerList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
        //            if (customerObj != null)
        //            {
        //                var customerCode = customerObj.Code;
        //                getInvoice.CustomerCode = customerCode ?? 0;
        //            }
        //        }
        //    }
        //    return api.OutgoingInvoice.Save(getInvoice);
        //}

        //private async Task<bool> RemoveInvoice(Invoice invoice)
        //{
        //    var api = await Authenticate();
        //    OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
        //    if (outgoingInvoice != null)
        //    {
        //        return api.OutgoingInvoice.Delete(outgoingInvoice);
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        //private async Task<bool> RemoveInvoices(List<Invoice> invoices)
        //{
        //    var api = await Authenticate();
        //    foreach (var invoice in invoices)
        //    {
        //        OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
        //        if (outgoingInvoice != null)
        //        {
        //            api.OutgoingInvoice.Delete(outgoingInvoice);
        //        }
        //    }
        //    return true;
        //}
        //#endregion InvoiceHandlers

        //#region InvoiceItemsHandlers
        //private async Task<List<InvoiceItem>> CreateInvoiceItem(string invoiceId, List<InvoiceItem> items)
        //{
        //    var api = await Authenticate();
        //    OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoiceId));

        //    if (items != null && items.Count > 0 && outgoingInvoice != null)
        //    {
        //        var products = await _productManipulations.GetAll();
        //        var powerOfficeProducts = api.Product.Get().ToList();
        //        int itemIndex = 0;
        //        if (outgoingInvoice.OutgoingInvoiceLines != null)
        //        {
        //            itemIndex = outgoingInvoice.OutgoingInvoiceLines.Count;
        //        }
        //        foreach (var item in items)
        //        {

        //            if (item.External_Id == null)
        //            {
        //                OutgoingInvoiceLine invoiceItem = new OutgoingInvoiceLine();

        //                var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
        //                if (productObj != null)
        //                {
        //                    var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
        //                    if (powerOfficeProductObj != null)
        //                    {
        //                        invoiceItem.ProductCode = powerOfficeProductObj.Code;
        //                        invoiceItem.Description = item.Description;
        //                        invoiceItem.LineType = VoucherLineType.Normal;
        //                    }
        //                }
        //                else if (!string.IsNullOrEmpty(item.Description))
        //                {
        //                    invoiceItem.Description = item.Description;
        //                    invoiceItem.LineType = VoucherLineType.Text;
        //                }

        //                invoiceItem.UnitPrice = item.Base_Price != null ? (decimal)item.Base_Price : 0; // Price Changed into Base_Price
        //                invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
        //                invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;

        //                outgoingInvoice.OutgoingInvoiceLines.Add(invoiceItem);
        //                outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);
        //                itemIndex++;
        //                //set external id to item
        //                item.External_Id = ((int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id).ToString(); // converted into string to avoid issues
        //            }
        //            else
        //            {
        //                OutgoingInvoiceLine invoiceItem = outgoingInvoice.OutgoingInvoiceLines.FirstOrDefault(x => x.Id.ToString() == item.External_Id); // ToString Method
        //                if (invoiceItem != null)
        //                {
        //                    var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
        //                    if (productObj != null)
        //                    {
        //                        var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
        //                        if (powerOfficeProductObj != null)
        //                        {
        //                            invoiceItem.LineType = VoucherLineType.Normal;
        //                            invoiceItem.ProductCode = powerOfficeProductObj.Code;
        //                            invoiceItem.Description = item.Description;
        //                        }
        //                    }
        //                    else if (!string.IsNullOrEmpty(item.Description))
        //                    {
        //                        invoiceItem.Description = item.Description;
        //                        invoiceItem.LineType = VoucherLineType.Text;
        //                    }
        //                    invoiceItem.UnitPrice = item.Price != null ? (decimal)item.Price : 0;
        //                    invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
        //                    invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;
        //                }
        //                else
        //                {
        //                    invoiceItem = new OutgoingInvoiceLine();

        //                    var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
        //                    if (productObj != null)
        //                    {
        //                        var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id.ToString() == productObj.External_Id);
        //                        if (powerOfficeProductObj != null)
        //                        {
        //                            invoiceItem.ProductCode = powerOfficeProductObj.Code;
        //                            invoiceItem.Description = item.Description;
        //                            invoiceItem.LineType = VoucherLineType.Normal;
        //                        }
        //                    }
        //                    else if (!string.IsNullOrEmpty(item.Description))
        //                    {
        //                        invoiceItem.Description = item.Description;
        //                        invoiceItem.LineType = VoucherLineType.Text;
        //                    }
        //                    invoiceItem.UnitPrice = item.Price != null ? (decimal)item.Price : 0;
        //                    invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
        //                    invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;
        //                    outgoingInvoice.OutgoingInvoiceLines.Add(invoiceItem);
        //                    outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);
        //                    itemIndex++;

        //                    //set external id to item
        //                    item.External_Id = ((int)outgoingInvoice.OutgoingInvoiceLines[itemIndex - 1].Id).ToString();
        //                }
        //            }
        //        }
        //    }
        //    outgoingInvoice = api.OutgoingInvoice.Save(outgoingInvoice);

        //    return items;
        //}

        //private async Task<bool> RemoveInvoiceItem(Invoice invoice, long itemId)
        //{
        //    var api = await Authenticate();
        //    OutgoingInvoice outgoingInvoice = api.OutgoingInvoice.Get(new Guid(invoice.External_Id));
        //    if (outgoingInvoice != null)
        //    {
        //        var item = outgoingInvoice.OutgoingInvoiceLines.FirstOrDefault(x => x.Id == itemId);
        //        if (item != null)
        //        {
        //            outgoingInvoice.OutgoingInvoiceLines.Remove(item);
        //        }
        //    }
        //    api.OutgoingInvoice.Save(outgoingInvoice);
        //    return true;
        //}
        //#endregion InvoiceItemsHandlers

        #region CustomDimension

        public async Task<string> MakSureCustomDimensionExists(Equipment equipment, int? dimensionOrdinal, bool multipleDimAllowed = false)
        {
            var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
            if (dimensionOrdinal == null || dimensionOrdinal == 0)
            {
                dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
            }


            if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
            {
                string equipmentNumber = equipment.Number;
                bool setSerialNumberAsDimValue = _powerOfficeConfiguration.SetEquipmentSerialNumberForDimSetting ?? false;
                if (setSerialNumberAsDimValue)
                {
                    equipmentNumber = equipment.Serial_Number;
                }

                //for #26417
                if (!string.IsNullOrEmpty(_domain) && _domain == "seabrokers_no")
                {
                    equipmentNumber = $"{equipment.Number ?? string.Empty}";
                    if(!string.IsNullOrEmpty(equipment.Machine))
                    {
                        equipmentNumber = equipmentNumber + $"-{equipment.Machine ?? string.Empty}";
                    }
                }

                if (!string.IsNullOrEmpty(equipmentNumber))
                {
                    var api = await Authenticate();

                    if (!multipleDimAllowed)//DO this only when multi DIM setting is not setup
                    {
                        if (equipment.PowerOffice_Dimension_Id != null && equipment.PowerOffice_Dimension_Id != 0)
                        {
                            //check if the dimension exists
                            try
                            {
                                var dimensionObj = api.CustomDimensionValues.Get((long)equipment.PowerOffice_Dimension_Id);
                                if (dimensionObj != null && dimensionObj.Name != equipmentNumber)
                                {
                                    //update the dimension name
                                    dimensionObj.Name = equipmentNumber;
                                    dimensionObj = api.CustomDimensionValues.Save(dimensionObj);
                                    return dimensionObj.Code;
                                }
                                else
                                {
                                    return dimensionObj.Code;
                                }
                            }
                            catch (Exception ex)
                            {
                                //if it throws error it means the dimension must be missing

                            }
                        }
                    }


                    //check if the dimension already exists, if yes take it
                    var existingDimensionObj = api.CustomDimensionValues.Get().FirstOrDefault(x => x.Name == equipmentNumber && x.CustomDimensionOrdinal == (int)dimensionOrdinal);
                    if (existingDimensionObj != null)
                    {
                        //save the dimension id on the equipment
                        equipment.PowerOffice_Dimension_Id = existingDimensionObj.Id;
                        await _equipmentRepository.Update(equipment);

                        return existingDimensionObj.Code;
                    }

                    //if above code did not return the code, then create the dimension
                    CustomDimensionValue customDimensionValue = new CustomDimensionValue();
                    customDimensionValue.Name = equipmentNumber;
                    customDimensionValue.CustomDimensionOrdinal = (int)dimensionOrdinal;
                    customDimensionValue.IsActive = true;
                    customDimensionValue.Code = equipment.Id.ToString();
                    customDimensionValue = api.CustomDimensionValues.Save(customDimensionValue);

                    //save the dimension id on the equipment
                    equipment.PowerOffice_Dimension_Id = customDimensionValue.Id;
                    await _equipmentRepository.Update(equipment);

                    return customDimensionValue.Code;
                }
            }
            return string.Empty;
        }

        #endregion

        #region JournalHandlers

        private async Task<Invoice> CreateOutgoingInvoiceAndReverse(Invoice invoiceObj, IEnumerable<InvoiceItem> invoiceItemsNotNeeded)
        {
            OutgoingInvoiceVoucher invoicenNew;
            OutgoingInvoiceVoucher outgoingInvoice = new OutgoingInvoiceVoucher();
            try
            {
                var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
                var api = await Authenticate();

                var allSaleAccounts = await _salesAccountRepository.GetAll();
                var defaultSaleAccount = allSaleAccounts.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultSaleAccount == null)
                {
                    defaultSaleAccount = allSaleAccounts.FirstOrDefault();
                }

                var allCostAccounts = await _costAccountsRepository.GetAll();

                var allProductTaxes = await _productTaxRepository.GetAll();

                //var section = _configuration.GetSection("PowerOfficeVatIdAndPercentageMapping");
                //var vatIdAndPercentageMappings = section.Get<List<VatIdAndPercentageMapping>>();

                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@invoice_id", invoiceObj.Id);

                var invoiceItems = await _dBProcedureRepository.GetInvoiceItemsForERPSync(dynamicParameters);
                foreach (var item in invoiceItems)
                {
                    //make sure the saleaccount number is set
                    if (item.SaleAccountNumber == null || item.SaleAccountNumber == 0)
                    {
                        if (defaultSaleAccount != null)
                        {
                            item.SaleAccountNumber = defaultSaleAccount.AccountNumber;
                        }
                        else
                        {
                            throw new Exception("Cannot proceed. No default Konto found to be set!");
                        }
                    }
                }


                var orderObj = await _ordersRepository.GetById(invoiceObj.Order_Id);

                //Get the rounding value
                var getInvoice = await _dBProcedureRepository.GetInvoiceEHFResult(dynamicParameters);

                decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                //decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                //decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);
                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

                int customerNumber = 0;

                //set equipment references
                if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                {
                    if (_powerOfficeConfiguration.SyncMultipleEquipments != null && _powerOfficeConfiguration.SyncMultipleEquipments == true)
                    {
                        //sync equipments in all 3 Dims as mentioned in #25743

                        // Sync up to the first 3 equipments
                        var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == invoiceObj.Order_Id);
                        if (orderEquipments != null && orderEquipments.Any())
                        {
                            var equipmentIds = orderEquipments
                                .Select(x => x.Equipment_Id)
                                .ToList();

                            int index = 1;

                            var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

                            foreach (var equipment in equipments)
                            {
                                if (index > 3) break; // Only assign up to 3 dimension codes

                                var dimensionCode = await MakSureCustomDimensionExists(equipment, index, true);
                                if (string.IsNullOrEmpty(dimensionCode)) continue;

                                if (index == 1)
                                {
                                    outgoingInvoice.Dim1Code = dimensionCode;
                                }
                                else if (index == 2)
                                {
                                    outgoingInvoice.Dim2Code = dimensionCode;
                                }
                                else if (index == 3)
                                {
                                    outgoingInvoice.Dim3Code = dimensionCode;
                                }

                                index++;
                            }
                        }
                    }
                    else
                    {
                        //sync only the first equipment
                        var orderEquipmentObj = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == invoiceObj.Order_Id);
                        if (orderEquipmentObj != null)
                        {
                            var equipment = await _equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                            if (equipment != null)
                            {
                                var dimensionCode = await MakSureCustomDimensionExists(equipment, _powerOfficeConfiguration.DimensionOrdinal);
                                if (!string.IsNullOrEmpty(dimensionCode))
                                {
                                    var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                    if (dimensionOrdinal == 1)
                                    {
                                        outgoingInvoice.Dim1Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 2)
                                    {
                                        outgoingInvoice.Dim2Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 3)
                                    {
                                        outgoingInvoice.Dim3Code = dimensionCode;
                                    }

                                }
                            }
                        }
                    }

                }

                var contactObj = await _customerManipulations.GetSingle(x => x.Id == invoiceObj.Customer_Id);
                if (contactObj != null)
                {
                    customerNumber = contactObj.Custom_Number ?? 0;

                    long customerCode = 0;
                    string phoneNumber = string.Empty;

                    if (string.IsNullOrEmpty(contactObj.External_Id))
                    {
                        //sync to PO
                        var poCustomerObj = await createOrUpdateCustomerOnPo(contactObj);
                        if (poCustomerObj != null && !string.IsNullOrEmpty(poCustomerObj.Id))
                        {
                            contactObj.External_Id = poCustomerObj.Id;
                            contactObj.Custom_Number = (int)poCustomerObj.Code;
                            contactObj.Supplier_Number = (int)poCustomerObj.Code;

                            customerNumber = contactObj.Custom_Number ?? 0;
                            contactObj = await _customerManipulations.Update(contactObj);
                        }
                    }
                    long poId = CommonHelper.ParseStringToLong(contactObj.External_Id);
                    if (poId != 0)
                    {
                        bool isCustomer = false;
                        try
                        {
                            var customerObj = api.Customer.Get(poId);
                            if (customerObj != null)
                            {
                                customerCode = customerObj.Code ?? 0;
                                phoneNumber = customerObj.PhoneNumber;
                                isCustomer = true;
                            }
                        }
                        catch
                        {

                        }

                        if (!isCustomer)
                        {
                            //check if this is a supplier
                            var supplierObj = api.Supplier.Get(poId);
                            if (supplierObj != null)
                            {
                                customerCode = supplierObj.Code ?? 0;
                                phoneNumber = supplierObj.PhoneNumber;
                            }
                        }
                    }
                    if (customerCode != 0)
                    {
                        _logger.LogInfo("Code from PO = " + JsonConvert.SerializeObject(customerCode));
                        outgoingInvoice.CustomerCode = customerCode;
                        outgoingInvoice.ContractNo = phoneNumber;
                    }
                    else
                    {
                        throw new Exception($"The customer is not found on PO! External id = {invoiceObj.External_Id}");
                    }
                }
                else
                {
                    throw new Exception("No Customer found!");
                }
                outgoingInvoice.CurrencyRate = 0;

                string currencyCode = _powerOfficeConfiguration.CurrencyCode;

                double currencyExchangeRate = 1;

                if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId != 0)
                {
                    var currencyListObj = await _currencyListRepository.GetById((int)orderObj.InvoiceCurrencyId);
                    if (currencyListObj != null)
                    {
                        currencyCode = currencyListObj.Name ?? currencyCode;

                        //get currency exchange rate
                        var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRateObj != null)
                        {
                            currencyExchangeRate = (double)currencyExchangeRateObj.ExchangeRate;
                        }
                    }
                }

                outgoingInvoice.CurrencyCode = currencyCode;

                outgoingInvoice.CurrencyRate = currencyExchangeRate;

                outgoingInvoice.InvoiceNo = invoiceObj.Number ?? 0;
                outgoingInvoice.DueDate = invoiceObj.Due_Date;

                string departmentCode = _powerOfficeConfiguration.DepartmentCode;
                if (orderObj != null && orderObj.PowerOfficeDepartmentCodeId != null && orderObj.PowerOfficeDepartmentCodeId != 0)
                {
                    var powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)orderObj.PowerOfficeDepartmentCodeId);
                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                    {
                        departmentCode = powerOfficeDepartmentCodeObj.Code;
                    }
                }
                outgoingInvoice.DepartmentCode = departmentCode;

                outgoingInvoice.VoucherDate = invoiceObj.Invoice_Date != null ? invoiceObj.Invoice_Date.Value.Date : DateTime.Today;

                outgoingInvoice.Cid = InvoiceHelper.CreateInvoiceKIDNumber(invoiceObj.Number.ToString(), customerNumber.ToString(), await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
                outgoingInvoice.CustomerReference = invoiceObj.Your_Reference ?? String.Empty;

                if (invoiceObj.Our_Reference != null && invoiceObj.Our_Reference != 0)
                {
                    var userRefObj = await _userIntegrationReferenceRepository.GetSingle(x => x.UserId == (int)invoiceObj.Our_Reference);
                    if (userRefObj != null && !string.IsNullOrEmpty(userRefObj.PowerOfficeId))
                    {
                        outgoingInvoice.OurReferenceEmployeeCode = CommonHelper.ParseStringToLong(userRefObj.PowerOfficeId);
                    }
                }

                if (invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    outgoingInvoice.CustomMatchingReference = invoiceObj.Number.ToString();
                }
                else if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    var referenceInvoiceObj = await _invoicesRepository.GetById(invoiceObj.Invoice_Ref ?? 0);
                    if (referenceInvoiceObj != null)
                    {
                        outgoingInvoice.CustomMatchingReference = referenceInvoiceObj.Number.ToString();
                    }
                }

                if (invoiceObj.Order_Id != 0)
                {
                    if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                    {
                        var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                        if (poId != 0)
                        {
                            try
                            {
                                var poProject = api.Project.Get(poId);
                                if (poProject != null)
                                {
                                    outgoingInvoice.ProjectCode = poProject.Code;
                                }
                            }
                            catch { }
                        }
                    }
                }
                outgoingInvoice.Lines = new List<OutgoingInvoiceVoucherLine>();
                var lines = new List<OutgoingInvoiceVoucherLine>();
                if (invoiceItems != null && invoiceItems.Count() > 0 && outgoingInvoice != null)
                {
                    // var products = _productManipulations.GetAll();
                    var powerOfficeProducts = api.Product.Get();

                    foreach (var item in invoiceItems)
                    {
                        Equipment equipmentObjForInvoiceItem = null;
                        PowerOfficeDepartmentCode powerOfficeDepartmentCodeObj = null;
                        string dimensionCode = string.Empty;
                        if (item.DepartmentIdFromOrderLine != null && item.DepartmentIdFromOrderLine != 0)
                        {
                            powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)item.DepartmentIdFromOrderLine);
                        }
                        if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                        {
                            if (item.EquipmentIdFromOrderLine != null && item.EquipmentIdFromOrderLine != 0)
                            {
                                equipmentObjForInvoiceItem = await _equipmentRepository.GetById((int)item.EquipmentIdFromOrderLine);
                                dimensionCode = await MakSureCustomDimensionExists(equipmentObjForInvoiceItem, _powerOfficeConfiguration.DimensionOrdinal);
                            }
                        }
                        OutgoingInvoiceVoucherLine saleAccountLineInvoiceItem = new OutgoingInvoiceVoucherLine();

                        //set sale account line
                        {

                            string External_Id = await getInvoiceItemExternal_IdFromProductOrWorkType(item.Product_Id);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var poProductId = CommonHelper.ParseStringToLong(External_Id);
                                if (poProductId != 0)
                                {
                                    var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id == poProductId);
                                    if (powerOfficeProductObj != null)
                                    {
                                        saleAccountLineInvoiceItem.ProductCode = powerOfficeProductObj.Code;
                                        saleAccountLineInvoiceItem.Description = item.Description;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            var poProduct = api.Product.Get(poProductId);
                                            if (poProduct != null)
                                            {
                                                saleAccountLineInvoiceItem.ProductCode = poProduct.Code;
                                                saleAccountLineInvoiceItem.Description = item.Description;
                                            }
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }

                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                saleAccountLineInvoiceItem.Description = item.Description;
                            }

                            saleAccountLineInvoiceItem.UnitCostPrice = item.Net_Price ?? 0;
                            saleAccountLineInvoiceItem.Amount = item.Price ?? 0;// Price Changed into Base_Price
                            saleAccountLineInvoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                            if (item.Discount == 100)
                            {
                                //if only the discount is = 100 % then do this, since it creates issue while syncing
                                saleAccountLineInvoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;
                            }
                            else
                            {
                                saleAccountLineInvoiceItem.DiscountPercent = item.Discount ?? 0;
                            }
                            long accountCode = item.SaleAccountNumber ?? 0;
                            //string vatCode = _powerOfficeConfiguration.VatCode;

                            //if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                            //{
                            //    //accountCode = _powerOfficeConfiguration.CreditAccountCode ?? 0;
                            //    vatCode = _powerOfficeConfiguration.CreditVatCode;
                            //}
                            saleAccountLineInvoiceItem.AccountCode = accountCode;//
                            if (item.VatCode != null)
                            {
                                saleAccountLineInvoiceItem.VatCode = item.VatCode.ToString();
                            }
                            else if (item.Vat != null)
                            {
                                var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == accountCode);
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
                                        var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == item.Vat && vatIds.Contains(x.Id));
                                        if (taxObj != null && taxObj.VatCode != null)
                                        {
                                            saleAccountLineInvoiceItem.VatCode = taxObj.VatCode.ToString();
                                        }
                                    }
                                }
                            }

                            // Set dimensions for invoice items based on equipment
                            if (!string.IsNullOrEmpty(dimensionCode))
                            {
                                var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                if (dimensionOrdinal == 1)
                                {
                                    saleAccountLineInvoiceItem.Dim1Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 2)
                                {
                                    saleAccountLineInvoiceItem.Dim2Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 3)
                                {
                                    saleAccountLineInvoiceItem.Dim3Code = dimensionCode;
                                }
                            }

                            // Set department code for invoice items based on order line department
                            if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                            {
                                saleAccountLineInvoiceItem.DepartmentCode = powerOfficeDepartmentCodeObj.Code;
                            }

                            lines.Add(saleAccountLineInvoiceItem);
                        }

                        if (_powerOfficeConfiguration.SyncCostAccountOnInvoice != null && (bool)_powerOfficeConfiguration.SyncCostAccountOnInvoice)
                        {
                            if (item.CostAccountId != null && item.CostAccountId != 0 && item.WarehouseCostAccountNumber != null && item.WarehouseCostAccountNumber != 0)
                            {
                                //set cost account line 1
                                {
                                    OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();

                                    invoiceItem.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                                    invoiceItem.Description = saleAccountLineInvoiceItem.Description;

                                    invoiceItem.Amount = (item.Cost ?? 0) * -1;// set the value in negative for costaccount
                                    invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                    long accountCode = item.CostAccountNumber ?? 0;
                                    invoiceItem.AccountCode = accountCode;//
                                    invoiceItem.VatCode = "0";

                                    // Set dimensions for invoice items based on equipment
                                    if (!string.IsNullOrEmpty(dimensionCode))
                                    {
                                        var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                        if (dimensionOrdinal == 1)
                                        {
                                            invoiceItem.Dim1Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 2)
                                        {
                                            invoiceItem.Dim2Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 3)
                                        {
                                            invoiceItem.Dim3Code = dimensionCode;
                                        }
                                    }

                                    // Set department code for invoice items based on order line department
                                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                                    {
                                        invoiceItem.DepartmentCode = powerOfficeDepartmentCodeObj.Code;
                                    }

                                    lines.Add(invoiceItem);
                                }

                                //set cost account line 2
                                {
                                    OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();

                                    invoiceItem.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                                    invoiceItem.Description = saleAccountLineInvoiceItem.Description;

                                    invoiceItem.Amount = item.Cost ?? 0;// set the value in positive for costaccount 2
                                    invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                    long accountCode = item.WarehouseCostAccountNumber ?? 0;
                                    invoiceItem.AccountCode = accountCode;//
                                    invoiceItem.VatCode = "0";

                                    // Set dimensions for invoice items based on equipment
                                    if (!string.IsNullOrEmpty(dimensionCode))
                                    {
                                        var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                        if (dimensionOrdinal == 1)
                                        {
                                            invoiceItem.Dim1Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 2)
                                        {
                                            invoiceItem.Dim2Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 3)
                                        {
                                            invoiceItem.Dim3Code = dimensionCode;
                                        }
                                    }

                                    // Set department code for invoice items based on order line department
                                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                                    {
                                        invoiceItem.DepartmentCode = powerOfficeDepartmentCodeObj.Code;
                                    }

                                    lines.Add(invoiceItem);
                                }
                            }
                        }
                    }
                }

                //Need to add the rounding line as well
                if (roundValue != 0)
                {
                    OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();
                    invoiceItem.UnitCostPrice = roundValue;
                    invoiceItem.Amount = roundValue;// Price Changed into Base_Price
                    invoiceItem.Quantity = 1;
                    invoiceItem.DiscountPercent = 0;
                    long standardRoundingAccountCode = 7740;

                    invoiceItem.AccountCode = _powerOfficeConfiguration.RoundingAccountCode ?? standardRoundingAccountCode;//
                    lines.Add(invoiceItem);
                }

                outgoingInvoice.Lines = lines;//outgoingInvoice.ExternalImportReference = 
                
                invoicenNew = api.Voucher.OutgoingInvoice.Save(outgoingInvoice);

                invoiceObj.External_Id = invoicenNew.Id.ToString(); // converted into string to avoid issues
                invoiceObj = await _invoicesRepository.Update(invoiceObj);
            }
            catch
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoiceObj.Number = null;
                invoiceObj.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoicesRepository.Update(invoiceObj);

                _logger.LogInfo($"Invoice id: {invoiceObj.Id} , Model posted : {JsonConvert.SerializeObject(outgoingInvoice)}");

                throw;
            }

            //if (_configuration["AppMode"] == "1")
            //{
            //    string jsonObject = Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice);
            //    _errorTrackerService.LogError(Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice), "Payload for " + invoiceObj.Number.ToString() + " invoice", ErrorPriority.Log);
            //}

            // upload inovice as voucher documentation

            //CALL this after try catch, so even if this fails, the invoice sync is still in place
            if (invoicenNew != null && invoicenNew.Id != null)
            {
                await uploadInvoicePdfAsVoucherDocument(invoiceObj, invoicenNew.Id.Value);
            }

            return invoiceObj;
        }


        private async Task<Invoice> CreateDraftInvoice(Invoice invoiceObj, IEnumerable<InvoiceItem> invoiceItemsNotNeeded)
        {
            OutgoingInvoice invoicenNew;
            OutgoingInvoice outgoingInvoice = new OutgoingInvoice();
            try
            {
                var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
                var api = await Authenticate();


                var allSaleAccounts = await _salesAccountRepository.GetAll();
                var defaultSaleAccount = allSaleAccounts.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultSaleAccount == null)
                {
                    defaultSaleAccount = allSaleAccounts.FirstOrDefault();
                }

                var allCostAccounts = await _costAccountsRepository.GetAll();

                var allProductTaxes = await _productTaxRepository.GetAll();

                //var section = _configuration.GetSection("PowerOfficeVatIdAndPercentageMapping");
                //var vatIdAndPercentageMappings = section.Get<List<VatIdAndPercentageMapping>>();

                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@invoice_id", invoiceObj.Id);

                var invoiceItems = await _dBProcedureRepository.GetInvoiceItemsForERPSync(dynamicParameters);
                foreach (var item in invoiceItems)
                {
                    //make sure the saleaccount number is set
                    if (item.SaleAccountNumber == null || item.SaleAccountNumber == 0)
                    {
                        if (defaultSaleAccount != null)
                        {
                            item.SaleAccountNumber = defaultSaleAccount.AccountNumber;
                        }
                        else
                        {
                            throw new Exception("Cannot proceed. No default Konto found to be set!");
                        }
                    }
                }


                var orderObj = await _ordersRepository.GetById(invoiceObj.Order_Id);


                outgoingInvoice.PurchaseOrderNo = orderObj.InvoiceReference;

                //Get the rounding value
                var getInvoice = await _dBProcedureRepository.GetInvoiceEHFResult(dynamicParameters);

                decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                //decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                //decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);
                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

                int customerNumber = 0;

                //set equipment references
                if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                {
                    var orderEquipmentObj = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == invoiceObj.Order_Id);
                    if (orderEquipmentObj != null)
                    {
                        var equipment = await _equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                        if (equipment != null)
                        {
                            var dimensionCode = await MakSureCustomDimensionExists(equipment, _powerOfficeConfiguration.DimensionOrdinal);
                            if (!string.IsNullOrEmpty(dimensionCode))
                            {
                                var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                if (dimensionOrdinal == 1)
                                {
                                    outgoingInvoice.Dim1Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 2)
                                {
                                    outgoingInvoice.Dim2Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 3)
                                {
                                    outgoingInvoice.Dim3Code = dimensionCode;
                                }

                            }
                        }
                    }
                }

                var contactObj = await _customerManipulations.GetSingle(x => x.Id == invoiceObj.Customer_Id); // contactId changed into customerId
                if (contactObj != null)
                {
                    customerNumber = contactObj.Custom_Number ?? 0;

                    long customerCode = 0;
                    string phoneNumber = string.Empty;

                    if (string.IsNullOrEmpty(contactObj.External_Id))
                    {
                        //sync to PO
                        var poCustomerObj = await createOrUpdateCustomerOnPo(contactObj);
                        if (poCustomerObj != null && !string.IsNullOrEmpty(poCustomerObj.Id))
                        {
                            contactObj.External_Id = poCustomerObj.Id;
                            if (poCustomerObj.Code != null) contactObj.Custom_Number = (int)poCustomerObj.Code;
                            contactObj = await _customerManipulations.Update(contactObj);
                        }
                    }

                    long poId = CommonHelper.ParseStringToLong(contactObj.External_Id);
                    if (poId != 0)
                    {
                        bool isCustomer = false;
                        try
                        {
                            var customerObj = api.Customer.Get(poId);
                            if (customerObj != null)
                            {
                                customerCode = customerObj.Code ?? 0;
                                phoneNumber = customerObj.PhoneNumber;
                                isCustomer = true;
                            }
                        }
                        catch
                        {

                        }

                        if (!isCustomer)
                        {
                            //check if this is a supplier
                            var supplierObj = api.Supplier.Get(poId);
                            if (supplierObj != null)
                            {
                                customerCode = supplierObj.Code ?? 0;
                                phoneNumber = supplierObj.PhoneNumber;
                            }
                        }
                    }
                    if (customerCode != 0)
                    {
                        _logger.LogInfo("Code from PO = " + JsonConvert.SerializeObject(customerCode));
                        outgoingInvoice.CustomerCode = customerCode;
                        outgoingInvoice.ContractNo = phoneNumber;
                    }
                    else
                    {
                        throw new Exception($"The customer is not found on PO! External id = {invoiceObj.External_Id}");
                    }
                }
                else
                {
                    throw new Exception("No Customer found!");
                }
                outgoingInvoice.CurrencyExchangeRate = 0;

                string currencyCode = _powerOfficeConfiguration.CurrencyCode;

                double currencyExchangeRate = 1;

                if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId != 0)
                {
                    var currencyListObj = await _currencyListRepository.GetById((int)orderObj.InvoiceCurrencyId);
                    if (currencyListObj != null)
                    {
                        currencyCode = currencyListObj.Name ?? currencyCode;

                        //get currency exchange rate
                        var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRateObj != null)
                        {
                            currencyExchangeRate = (double)currencyExchangeRateObj.ExchangeRate;
                        }
                    }
                }

                outgoingInvoice.CurrencyCode = currencyCode;

                outgoingInvoice.CurrencyExchangeRate = currencyExchangeRate;

                outgoingInvoice.InvoiceNo = invoiceObj.Number ?? 0;
                outgoingInvoice.PaymentTerms = invoiceObj.Payment_Term ?? 0;

                string departmentCode = _powerOfficeConfiguration.DepartmentCode;
                if (orderObj != null && orderObj.PowerOfficeDepartmentCodeId != null && orderObj.PowerOfficeDepartmentCodeId != 0)
                {
                    var powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)orderObj.PowerOfficeDepartmentCodeId);
                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                    {
                        departmentCode = powerOfficeDepartmentCodeObj.Code;
                    }
                }
                outgoingInvoice.DepartmentCode = departmentCode;

                outgoingInvoice.CustomerReference = invoiceObj.Your_Reference ?? String.Empty;

                if (invoiceObj.Our_Reference != null && invoiceObj.Our_Reference != 0)
                {
                    var userRefObj = await _userIntegrationReferenceRepository.GetSingle(x => x.UserId == (int)invoiceObj.Our_Reference);
                    if (userRefObj != null && !string.IsNullOrEmpty(userRefObj.PowerOfficeId))
                    {
                        outgoingInvoice.OurReferenceEmployeeCode = CommonHelper.ParseStringToLong(userRefObj.PowerOfficeId);
                    }
                }

                if (invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    outgoingInvoice.CustomMatchingReference = invoiceObj.Number.ToString();
                }
                else if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    var referenceInvoiceObj = await _invoicesRepository.GetById(invoiceObj.Invoice_Ref ?? 0);
                    if (referenceInvoiceObj != null)
                    {
                        outgoingInvoice.CustomMatchingReference = referenceInvoiceObj.Number.ToString();
                    }
                }

                if (invoiceObj.Order_Id != 0)
                {
                    if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                    {
                        var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                        if (poId != 0)
                        {
                            try
                            {
                                var poProject = api.Project.Get(poId);
                                if (poProject != null)
                                {
                                    outgoingInvoice.ProjectCode = poProject.Code;
                                }
                            }
                            catch { }
                        }
                    }
                }

                var lines = new List<OutgoingInvoiceLine>();
                if (invoiceItems != null && invoiceItems.Count() > 0 && outgoingInvoice != null)
                {
                    // var products = _productManipulations.GetAll();
                    var powerOfficeProducts = api.Product.Get();

                    foreach (var item in invoiceItems)
                    {
                        OutgoingInvoiceLine saleAccountLineInvoiceItem = new OutgoingInvoiceLine();

                        //set sale account line
                        {

                            string External_Id = await getInvoiceItemExternal_IdFromProductOrWorkType(item.Product_Id);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var poProductId = CommonHelper.ParseStringToLong(External_Id);
                                if (poProductId != 0)
                                {
                                    var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id == poProductId);
                                    if (powerOfficeProductObj != null)
                                    {
                                        saleAccountLineInvoiceItem.ProductCode = powerOfficeProductObj.Code;
                                        saleAccountLineInvoiceItem.Description = item.Description;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            var poProduct = api.Product.Get(poProductId);
                                            if (poProduct != null)
                                            {
                                                saleAccountLineInvoiceItem.ProductCode = poProduct.Code;
                                                saleAccountLineInvoiceItem.Description = item.Description;
                                            }
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }

                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                saleAccountLineInvoiceItem.Description = item.Description;
                            }

                            saleAccountLineInvoiceItem.UnitCost = item.Net_Price ?? 0;
                            saleAccountLineInvoiceItem.UnitPrice = item.Base_Price ?? 0;// Price Changed into Base_Price
                            saleAccountLineInvoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;

                            if(item.Discount != null && item.Discount != 0)
                            {
                                saleAccountLineInvoiceItem.DiscountPercent = Math.Round((decimal)item.Discount / 100, 2);
                            }
                           // long accountCode = item.SaleAccountNumber ?? 0;
                           // //string vatCode = _powerOfficeConfiguration.VatCode;

                           // //if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                           // //{
                           // //    //accountCode = _powerOfficeConfiguration.CreditAccountCode ?? 0;
                           // //    vatCode = _powerOfficeConfiguration.CreditVatCode;
                           // //}
                           //// saleAccountLineInvoiceItem.SalesAccount = accountCode;//
                           // if (item.VatCode != null)
                           // {
                           //     //saleAccountLineInvoiceItem.VatCode = item.VatCode.ToString();
                           // }
                           // else if (item.Vat != null)
                           // {
                           //     var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == accountCode);
                           //     if (saleAccountObj != null)
                           //     {
                           //         List<int> vatIds = new List<int>();
                           //         if (saleAccountObj.VatId != null)
                           //         {
                           //             vatIds.Add((int)saleAccountObj.VatId);
                           //         }
                           //         if (!string.IsNullOrEmpty(saleAccountObj.RelatedVatCodes))
                           //         {
                           //             var relatedVatCodes = JsonConvert.DeserializeObject<List<int>>(saleAccountObj.RelatedVatCodes);
                           //             if (relatedVatCodes != null && relatedVatCodes.Count > 0)
                           //             {
                           //                 vatIds.AddRange(relatedVatCodes);
                           //             }
                           //         }
                           //         if (vatIds.Count > 0)
                           //         {
                           //             var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == item.Vat && vatIds.Contains(x.Id));
                           //             if (taxObj != null && taxObj.VatCode != null)
                           //             {
                           //                 //saleAccountLineInvoiceItem.VatCode = taxObj.VatCode.ToString();
                           //             }
                           //         }
                           //     }
                           // }

                            lines.Add(saleAccountLineInvoiceItem);
                        }

                        //if (_powerOfficeConfiguration.SyncCostAccountOnInvoice != null && (bool)_powerOfficeConfiguration.SyncCostAccountOnInvoice)
                        //{
                        //    if (item.CostAccountId != null && item.CostAccountId != 0 && item.WarehouseCostAccountNumber != null && item.WarehouseCostAccountNumber != 0)
                        //    {
                        //        //set cost account line 1
                        //        {
                        //            OutgoingInvoiceLine invoiceItem = new OutgoingInvoiceLine();

                        //            invoiceItem.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                        //            invoiceItem.Description = saleAccountLineInvoiceItem.Description;

                        //            invoiceItem.UnitCost = (item.Cost ?? 0) * -1;// set the value in negative for costaccount
                        //            invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                        //            long accountCode = item.CostAccountNumber ?? 0;
                        //           // invoiceItem.AccountCode = accountCode;//
                        //          //  invoiceItem.VatCode = "0";

                        //            lines.Add(invoiceItem);
                        //        }

                        //        //set cost account line 2
                        //        {
                        //            OutgoingInvoiceLine invoiceItem = new OutgoingInvoiceLine();

                        //            invoiceItem.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                        //            invoiceItem.Description = saleAccountLineInvoiceItem.Description;

                        //            invoiceItem.Amount = item.Cost ?? 0;// set the value in positive for costaccount 2
                        //            invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                        //            long accountCode = item.WarehouseCostAccountNumber ?? 0;
                        //            invoiceItem.AccountCode = accountCode;//
                        //            invoiceItem.VatCode = "0";

                        //            lines.Add(invoiceItem);
                        //        }
                        //    }
                        //}
                    }
                }

                //Need to add the rounding line as well
                //if (roundValue != 0)
                //{
                //    OutgoingInvoiceLine invoiceItem = new OutgoingInvoiceLine();
                //    invoiceItem.UnitCostPrice = roundValue;
                //    invoiceItem.Amount = roundValue;// Price Changed into Base_Price
                //    invoiceItem.Quantity = 1;
                //    invoiceItem.DiscountPercent = 0;
                //    long standardRoundingAccountCode = 7740;

                //    invoiceItem.AccountCode = _powerOfficeConfiguration.RoundingAccountCode ?? standardRoundingAccountCode;//
                //    lines.Add(invoiceItem);
                //}

                outgoingInvoice.OutgoingInvoiceLines.AddRange(lines);//outgoingInvoice.ExternalImportReference = 

                invoicenNew = api.OutgoingInvoice.Save(outgoingInvoice);

                invoiceObj.External_Id = invoicenNew.Id.ToString(); // converted into string to avoid issues
                invoiceObj = await _invoicesRepository.Update(invoiceObj);
            }
            catch
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoiceObj.Number = null;
                invoiceObj.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoicesRepository.Update(invoiceObj);

                _logger.LogInfo($"Invoice id: {invoiceObj.Id} , Model posted : {JsonConvert.SerializeObject(outgoingInvoice)}");

                throw;
            }

            return invoiceObj;
        }

        public async Task<Invoice> BulkSync_CreateOutgoingInvoiceAndReverse(Invoice invoiceObj)
        {
            OutgoingInvoiceVoucher invoicenNew;
            OutgoingInvoiceVoucher outgoingInvoice = new OutgoingInvoiceVoucher();
            try
            {
                var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
                var api = await Authenticate();

                var allSaleAccounts = await _salesAccountRepository.GetAll();
                var defaultSaleAccount = allSaleAccounts.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultSaleAccount == null)
                {
                    defaultSaleAccount = allSaleAccounts.FirstOrDefault();
                }
                var allProductTaxes = await _productTaxRepository.GetAll();

                //var section = _configuration.GetSection("PowerOfficeVatIdAndPercentageMapping");
                //var vatIdAndPercentageMappings = section.Get<List<VatIdAndPercentageMapping>>();

                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@invoice_id", invoiceObj.Id);

                var invoiceItems = await _dBProcedureRepository.GetInvoiceItemsForERPSync(dynamicParameters);
                foreach (var item in invoiceItems)
                {
                    if ((item.SaleAccountNumber == null || item.SaleAccountNumber == 0))
                    {
                        if (defaultSaleAccount != null)
                        {
                            item.SaleAccountNumber = defaultSaleAccount.AccountNumber;
                        }
                        else
                        {
                            throw new Exception("Cannot proceed. No default Konto found to be set!");
                        }
                    }
                }


                var orderObj = await _ordersRepository.GetById(invoiceObj.Order_Id);

                //Get the rounding value
                var getInvoice = await _dBProcedureRepository.GetInvoiceEHFResult(dynamicParameters);

                decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                //decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                //decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);
                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

                int customerNumber = 0;

                //set equipment references
                if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                {
                    var orderEquipmentObj = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == invoiceObj.Order_Id);
                    if (orderEquipmentObj != null)
                    {
                        var equipment = await _equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                        if (equipment != null)
                        {
                            var dimensionCode = await MakSureCustomDimensionExists(equipment, _powerOfficeConfiguration.DimensionOrdinal);
                            if (!string.IsNullOrEmpty(dimensionCode))
                            {
                                var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                if (dimensionOrdinal == 1)
                                {
                                    outgoingInvoice.Dim1Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 2)
                                {
                                    outgoingInvoice.Dim2Code = dimensionCode;
                                }
                                else if (dimensionOrdinal == 3)
                                {
                                    outgoingInvoice.Dim3Code = dimensionCode;
                                }

                            }
                        }
                    }
                }

                var contactObj = await _customerManipulations.GetSingle(x => x.Id == invoiceObj.Customer_Id); // contactId changed into customerId
                if (contactObj != null)
                {
                    customerNumber = contactObj.Custom_Number ?? 0;

                    long customerCode = 0;
                    string phoneNumber = string.Empty;

                    if (string.IsNullOrEmpty(contactObj.External_Id))
                    {
                        //sync to PO
                        var poCustomerObj = await createOrUpdateCustomerOnPo(contactObj);
                        if (poCustomerObj != null && !string.IsNullOrEmpty(poCustomerObj.Id))
                        {
                            contactObj.External_Id = poCustomerObj.Id;
                            contactObj.Custom_Number = (int)poCustomerObj.Code;
                            contactObj.Supplier_Number = (int)poCustomerObj.Code;

                            customerNumber = contactObj.Custom_Number ?? 0;

                            contactObj = await _customerManipulations.Update(contactObj);
                        }
                    }

                    long poId = CommonHelper.ParseStringToLong(contactObj.External_Id);
                    if (poId != 0)
                    {
                        bool isCustomer = false;
                        try
                        {
                            var customerObj = api.Customer.Get(poId);
                            if (customerObj != null)
                            {
                                customerCode = customerObj.Code ?? 0;
                                phoneNumber = customerObj.PhoneNumber;
                                isCustomer = true;
                            }
                        }
                        catch
                        {

                        }

                        if (!isCustomer)
                        {
                            //check if this is a supplier
                            var supplierObj = api.Supplier.Get(poId);
                            if (supplierObj != null)
                            {
                                customerCode = supplierObj.Code ?? 0;
                                phoneNumber = supplierObj.PhoneNumber;
                            }
                        }
                    }
                    if (customerCode != 0)
                    {
                        _logger.LogInfo("Code from PO = " + JsonConvert.SerializeObject(customerCode));
                        outgoingInvoice.CustomerCode = customerCode;
                        outgoingInvoice.ContractNo = phoneNumber;
                    }
                    else
                    {
                        throw new Exception($"The customer is not found on PO! External id = {invoiceObj.External_Id}");
                    }
                }
                else
                {
                    throw new Exception("No Customer found!");
                }
                outgoingInvoice.CurrencyRate = 0;

                string currencyCode = _powerOfficeConfiguration.CurrencyCode;

                double currencyExchangeRate = 1;

                if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId != 0)
                {
                    var currencyListObj = await _currencyListRepository.GetById((int)orderObj.InvoiceCurrencyId);
                    if (currencyListObj != null)
                    {
                        currencyCode = currencyListObj.Name ?? currencyCode;

                        //get currency exchange rate
                        var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRateObj != null)
                        {
                            currencyExchangeRate = (double)currencyExchangeRateObj.ExchangeRate;
                        }
                    }
                }

                outgoingInvoice.CurrencyCode = currencyCode;

                outgoingInvoice.CurrencyRate = currencyExchangeRate;

                outgoingInvoice.InvoiceNo = invoiceObj.Number ?? 0;
                outgoingInvoice.DueDate = invoiceObj.Due_Date;

                string departmentCode = _powerOfficeConfiguration.DepartmentCode;
                if (orderObj != null && orderObj.PowerOfficeDepartmentCodeId != null && orderObj.PowerOfficeDepartmentCodeId != 0)
                {
                    var powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)orderObj.PowerOfficeDepartmentCodeId);
                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                    {
                        departmentCode = powerOfficeDepartmentCodeObj.Code;
                    }
                }
                outgoingInvoice.DepartmentCode = departmentCode;

                outgoingInvoice.VoucherDate = invoiceObj.Invoice_Date != null ? invoiceObj.Invoice_Date.Value.Date : DateTime.Today;

                outgoingInvoice.Cid = InvoiceHelper.CreateInvoiceKIDNumber(invoiceObj.Number.ToString(), customerNumber.ToString(), await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
                outgoingInvoice.CustomerReference = invoiceObj.Your_Reference ?? String.Empty;

                if (invoiceObj.Our_Reference != null && invoiceObj.Our_Reference != 0)
                {
                    var userRefObj = await _userIntegrationReferenceRepository.GetSingle(x => x.UserId == (int)invoiceObj.Our_Reference);
                    if (userRefObj != null && !string.IsNullOrEmpty(userRefObj.PowerOfficeId))
                    {
                        outgoingInvoice.OurReferenceEmployeeCode = CommonHelper.ParseStringToLong(userRefObj.PowerOfficeId);
                    }
                }

                if (invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    outgoingInvoice.CustomMatchingReference = invoiceObj.Number.ToString();
                }
                else if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                    var referenceInvoiceObj = await _invoicesRepository.GetById(invoiceObj.Invoice_Ref ?? 0);
                    if (referenceInvoiceObj != null)
                    {
                        outgoingInvoice.CustomMatchingReference = referenceInvoiceObj.Number.ToString();
                    }
                }

                if (invoiceObj.Order_Id != 0)
                {
                    if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                    {
                        var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                        if (poId != 0)
                        {
                            try
                            {
                                var poProject = api.Project.Get(poId);
                                if (poProject != null)
                                {
                                    outgoingInvoice.ProjectCode = poProject.Code;
                                }
                            }
                            catch { }
                        }
                    }
                }
                outgoingInvoice.Lines = new List<OutgoingInvoiceVoucherLine>();
                var lines = new List<OutgoingInvoiceVoucherLine>();
                if (invoiceItems != null && invoiceItems.Count() > 0 && outgoingInvoice != null)
                {
                    // var products = _productManipulations.GetAll();
                    var powerOfficeProducts = api.Product.Get();

                    foreach (var item in invoiceItems)
                    {
                        OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();

                        string External_Id = await getInvoiceItemExternal_IdFromProductOrWorkType(item.Product_Id);
                        if (!string.IsNullOrEmpty(External_Id))
                        {
                            var poProductId = CommonHelper.ParseStringToLong(External_Id);
                            if (poProductId != 0)
                            {
                                var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id == poProductId);
                                if (powerOfficeProductObj != null)
                                {
                                    invoiceItem.ProductCode = powerOfficeProductObj.Code;
                                    invoiceItem.Description = item.Description;
                                }
                                else
                                {
                                    try
                                    {
                                        var poProduct = api.Product.Get(poProductId);
                                        if (poProduct != null)
                                        {
                                            invoiceItem.ProductCode = poProduct.Code;
                                            invoiceItem.Description = item.Description;
                                        }
                                    }
                                    catch
                                    {

                                    }
                                }
                            }

                        }
                        else if (!string.IsNullOrEmpty(item.Description))
                        {
                            invoiceItem.Description = item.Description;
                        }

                        invoiceItem.UnitCostPrice = item.Net_Price ?? 0;
                        invoiceItem.Amount = item.Price ?? 0;// Price Changed into Base_Price
                        invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                        if (item.Discount == 100)
                        {
                            //if only the discount is = 100 % then do this, since it creates issue while syncing
                            invoiceItem.DiscountPercent = item.Discount != null ? (decimal)item.Discount / 100 : 0;
                        }
                        else
                        {
                            invoiceItem.DiscountPercent = item.Discount ?? 0;
                        }
                        long accountCode = item.SaleAccountNumber ?? 0;
                        //string vatCode = _powerOfficeConfiguration.VatCode;

                        //if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                        //{
                        //    //accountCode = _powerOfficeConfiguration.CreditAccountCode ?? 0;
                        //    vatCode = _powerOfficeConfiguration.CreditVatCode;
                        //}
                        invoiceItem.AccountCode = accountCode;//
                        if (item.VatCode != null)
                        {
                            invoiceItem.VatCode = item.VatCode.ToString();
                        }
                        else if (item.Vat != null)
                        {
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == accountCode);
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
                                    var taxObj = allProductTaxes.FirstOrDefault(x => x.Percentage == item.Vat && vatIds.Contains(x.Id));
                                    if (taxObj != null && taxObj.VatCode != null)
                                    {
                                        invoiceItem.VatCode = taxObj.VatCode.ToString();
                                    }
                                }
                            }
                        }

                        lines.Add(invoiceItem);
                    }
                }

                //Need to add the rounding line as well
                if (roundValue != 0)
                {
                    OutgoingInvoiceVoucherLine invoiceItem = new OutgoingInvoiceVoucherLine();
                    invoiceItem.UnitCostPrice = roundValue;
                    invoiceItem.Amount = roundValue;// Price Changed into Base_Price
                    invoiceItem.Quantity = 1;
                    invoiceItem.DiscountPercent = 0;
                    long standardRoundingAccountCode = 7740;

                    invoiceItem.AccountCode = _powerOfficeConfiguration.RoundingAccountCode ?? standardRoundingAccountCode;//
                    lines.Add(invoiceItem);
                }

                outgoingInvoice.Lines = lines;//outgoingInvoice.ExternalImportReference = 
                invoicenNew = api.Voucher.OutgoingInvoice.Save(outgoingInvoice);

                invoiceObj.External_Id = invoicenNew.Id.ToString(); // converted into string to avoid issues
                invoiceObj = await _invoicesRepository.Update(invoiceObj);
            }
            catch
            {
                _logger.LogInfo($"Invoice id: {invoiceObj.Id} , Model posted : {JsonConvert.SerializeObject(outgoingInvoice)}");

                throw;
            }

            //if (_configuration["AppMode"] == "1")
            //{
            //    string jsonObject = Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice);
            //    _errorTrackerService.LogError(Newtonsoft.Json.JsonConvert.SerializeObject(outgoingInvoice), "Payload for " + invoiceObj.Number.ToString() + " invoice", ErrorPriority.Log);
            //}

            // upload inovice as voucher documentation

            //CALL this after try catch, so even if this fails, the invoice sync is still in place
            if (invoicenNew != null && invoicenNew.Id != null)
            {
                await uploadInvoicePdfAsVoucherDocument(invoiceObj, invoicenNew.Id.Value);
            }

            return invoiceObj;
        }

        private async Task<bool> uploadInvoicePdfAsVoucherDocument(Invoice invoice, Guid powerofficeInvoiceRef)
        {
            var api = await Authenticate();

            var voucherDoc = new VoucherDocumentation();
            voucherDoc.FileType = DocumentationFileType.Pdf;
            voucherDoc.FileName = $"Faktura_{invoice.Number}_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";
            voucherDoc.VoucherId = powerofficeInvoiceRef;

            var fileWithContent = await _invoicePdfServices.GenerateInvoicePdf(invoice, voucherDoc.FileName);
            string pdfPath = string.Empty;
            if (fileWithContent != null) pdfPath = fileWithContent.FilePath;
            voucherDoc.Base64EncodedData = await CommonHelper.ConvertFileToBase64(pdfPath);

            try
            {
                api.VoucherDocumentation.Save(voucherDoc);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogInfo($"First attempt to upload invoice PDF failed for invoice {invoice.Number}. Error: {ex.Message}. Retrying in 5 seconds...");
                
                // Wait for 5 seconds before retrying
                await Task.Delay(5000);
                
                try
                {
                    // Re-authenticate and retry
                    api = await Authenticate();
                    api.VoucherDocumentation.Save(voucherDoc);
                    _logger.LogInfo($"Second attempt to upload invoice PDF succeeded for invoice {invoice.Number}");
                    return true;
                }
                catch (Exception retryEx)
                {
                    _logger.LogError($"Second attempt to upload invoice PDF failed for invoice {invoice.Number}. Error: {retryEx.Message}");
                }
            }
            return true;
        }

        public async Task<int> GetLastInvoiceNumber(int lastInvoiceNumberInDigitool)
        {
            var tenantDomain = _authServices.GetDomain();

            if (tenantDomain == "dfgroup_as")
            {
                lastInvoiceNumberInDigitool = 10420;
            }

            var api = await Authenticate();
            var voucher = new List<OutgoingInvoiceVoucher>();
            if (tenantDomain == "dfgroup_as")
            {
                voucher = api.Voucher.OutgoingInvoice.Get().Where(x => x.InvoiceNo >= lastInvoiceNumberInDigitool && x.InvoiceNo < 30001).ToList();
            }
            else
            {
                voucher = api.Voucher.OutgoingInvoice.Get().Where(x => x.InvoiceNo >= lastInvoiceNumberInDigitool).ToList();
            }
            if (voucher != null && voucher.Count > 0)
            {
                return (int)voucher.Max(x => x.InvoiceNo);
            }

            return 0;
        }

        private async Task<string> getInvoiceItemExternal_IdFromProductOrWorkType(int? Id)
        {

            string External_Id = string.Empty;
            try
            {
                if (Id == null)
                {
                    return null;
                }
                var productObj = await _productManipulations.GetById(Id ?? 0);
                if (productObj != null)
                {
                    External_Id = productObj.External_Id;

                    if (string.IsNullOrEmpty(External_Id))
                    {
                        //then try sync the product now
                        var poProduct = await CreateProduct(productObj);
                        if (poProduct != null)
                        {
                            External_Id = poProduct.Id.ToString();
                            productObj.External_Id = External_Id;
                            productObj = await _productManipulations.Update(productObj);
                        }
                    }
                }
                if (string.IsNullOrEmpty(External_Id))
                {
                    var workItem = await _workTypeManipulations.GetById(Id ?? 0);
                    if (workItem != null)
                    {
                        External_Id = workItem.External_Id;
                    }
                }

                return External_Id;

            }
            catch
            {

                return External_Id;
            }
        }
        //private async Task<bool> CreateAJournalEntry(Invoice invoice, string reportContent)
        //{
        //    var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
        //    var api = await Authenticate();
        //    var supplierList = api.Supplier.Get().ToList();

        //    JournalEntryVoucher journalEntry = new JournalEntryVoucher();
        //    var fileName = "Faktura";
        //    decimal grandTotal = 0;
        //    if (invoice.Type == Constants.INVOICE_TYPE_INVOICE)
        //    {
        //        journalEntry.InvoiceNo = invoice.Number.ToString();
        //        journalEntry.VoucherType = JournalEntryVoucherType.SupplierInvoice;
        //        grandTotal = ((invoice.Grand_Total ?? 0) + (invoice.Rounding_Value ?? 0));
        //    }
        //    else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
        //    {
        //        journalEntry.CreditNoteNo = invoice.Number.ToString();
        //        journalEntry.VoucherType = JournalEntryVoucherType.SupplierCreditNote;
        //        fileName = "Kreditnota";
        //        grandTotal = Math.Abs(((invoice.Grand_Total ?? 0) + (invoice.Rounding_Value ?? 0)));
        //    }
        //    journalEntry.CurrencyCode = "NOK";
        //    journalEntry.DueDate = invoice.Due_Date;
        //    if (invoice.Customer_Id != null)
        //    {
        //        var contactObj = await _customerManipulations.GetById(invoice.Customer_Id ?? 0); // contactId changed into customerId
        //        if (contactObj != null)
        //        {
        //            var supplierObj = supplierList.FirstOrDefault(x => x.Id.ToString() == contactObj.External_Id);
        //            if (supplierObj != null)
        //            {
        //                var supplierCode = supplierObj.Code;
        //                journalEntry.SupplierCode = supplierCode ?? 0;
        //            }
        //        }
        //    }
        //    journalEntry.TotalAmount = grandTotal;
        //    journalEntry.VoucherDate = DateTime.Now;
        //    var vat = invoice.Grand_Total + invoice.Rounding_Value - invoice.Total_Sum;
        //    string vatCode = string.Empty;
        //    if (vat > 0)
        //    {
        //        vatCode = vat.Value.ToString();
        //    }
        //    journalEntry.File = new JournalEntryFile { Base64EncodedData = reportContent, FileName = $"{fileName}_{invoice.Number}.pdf", FileType = JournalEntryFileType.Pdf };
        //    var voucherLines = new List<JournalEntryVoucherLine>();
        //    voucherLines.Add(new JournalEntryVoucherLine
        //    {
        //        Date = DateTime.Now,
        //        DebitAccountCode = _powerOfficeConfiguration.DebitAccountCode,
        //        CreditAccountCode = _powerOfficeConfiguration.CreditAccountCode,
        //        Amount = grandTotal,
        //        DebitVatCode = _powerOfficeConfiguration.DebitVatCode,
        //        CreditVatCode = _powerOfficeConfiguration.CreditVatCode
        //    });
        //    journalEntry.VoucherLines = voucherLines;
        //    api.JournalEntryVoucher.Save(journalEntry);
        //    return true;
        //}
        #endregion JournalHandlers


        #region  ManualJournal

        public async Task<bool> CreateManualJournalEntry(Order orderObj, IEnumerable<OrderOverviewForERPSync> orderLines, DateTime? journalDate)
        {
            if (orderLines == null || !orderLines.Any())
            {
                return false;
            }

            //check if all orderLines are set with CostAccount, if not throw error
            var linesWithoutCostAccount = orderLines.Where(x => x.CostAccountNumber == null || x.CostAccountNumber == 0).ToList();
            if (linesWithoutCostAccount != null && linesWithoutCostAccount.Count > 0)
            {
                throw new Exception("Cannot proceed. Some of the order lines are not set with Kostnadssted!");
            }

            //also check if all orderLines are set with WarehouseCostAccountNumber
            var linesWithoutWarehouseCostAccount = orderLines.Where(x => x.WarehouseCostAccountNumber == null || x.WarehouseCostAccountNumber == 0).ToList();
            if (linesWithoutWarehouseCostAccount != null && linesWithoutWarehouseCostAccount.Count > 0)
            {
                throw new Exception("Cannot proceed. Some of the order lines are not set with Lagerkostnadssted!");
            }

            ManualJournalVoucher manualJournal = new ManualJournalVoucher();
            try
            {
                
                var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
                var api = await Authenticate();

                var allCostAccounts = await _costAccountsRepository.GetAll();

                var allProductTaxes = await _productTaxRepository.GetAll();

                //Get the rounding value

              //  decimal sumIncVat = orderLines.Sum(x => x.Price ?? 0);
               // sumIncVat = Math.Round(sumIncVat, 2, MidpointRounding.AwayFromZero);

                //set equipment references
                if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                {
                    if (_powerOfficeConfiguration.SyncMultipleEquipments != null && _powerOfficeConfiguration.SyncMultipleEquipments == true)
                    {
                        //sync equipments in all 3 Dims as mentioned in #25743

                        // Sync up to the first 3 equipments
                        var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                        if (orderEquipments != null && orderEquipments.Any())
                        {
                            var equipmentIds = orderEquipments
                                .Select(x => x.Equipment_Id)
                                .ToList();

                            int index = 1;

                            var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

                            foreach (var equipment in equipments)
                            {
                                if (index > 3) break; // Only assign up to 3 dimension codes

                                var dimensionCode = await MakSureCustomDimensionExists(equipment, index, true);
                                if (string.IsNullOrEmpty(dimensionCode)) continue;

                                if (index == 1)
                                {
                                    manualJournal.Dim1Code = dimensionCode;
                                }
                                else if (index == 2)
                                {
                                    manualJournal.Dim2Code = dimensionCode;
                                }
                                else if (index == 3)
                                {
                                    manualJournal.Dim3Code = dimensionCode;
                                }

                                index++;
                            }
                        }
                    }
                    else
                    {
                        //sync only the first equipment
                        var orderEquipmentObj = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == orderObj.Id);
                        if (orderEquipmentObj != null)
                        {
                            var equipment = await _equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                            if (equipment != null)
                            {
                                var dimensionCode = await MakSureCustomDimensionExists(equipment, _powerOfficeConfiguration.DimensionOrdinal);
                                if (!string.IsNullOrEmpty(dimensionCode))
                                {
                                    var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                    if (dimensionOrdinal == 1)
                                    {
                                        manualJournal.Dim1Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 2)
                                    {
                                        manualJournal.Dim2Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 3)
                                    {
                                        manualJournal.Dim3Code = dimensionCode;
                                    }

                                }
                            }
                        }
                    }
                }

                string currencyCode = _powerOfficeConfiguration.CurrencyCode;

                double currencyExchangeRate = 1;

                if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId != 0)
                {
                    var currencyListObj = await _currencyListRepository.GetById((int)orderObj.InvoiceCurrencyId);
                    if (currencyListObj != null)
                    {
                        currencyCode = currencyListObj.Name ?? currencyCode;

                        //get currency exchange rate
                        var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRateObj != null)
                        {
                            currencyExchangeRate = (double)currencyExchangeRateObj.ExchangeRate;
                        }
                    }
                }

                manualJournal.CurrencyCode = currencyCode;

                string departmentCode = _powerOfficeConfiguration.DepartmentCode;
                if (orderObj != null && orderObj.PowerOfficeDepartmentCodeId != null && orderObj.PowerOfficeDepartmentCodeId != 0)
                {
                    var powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)orderObj.PowerOfficeDepartmentCodeId);
                    if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                    {
                        departmentCode = powerOfficeDepartmentCodeObj.Code;
                    }
                }
                manualJournal.DepartmentCode = departmentCode;

                DateTime voucherDate = DateTime.Today;

                if(journalDate != null && journalDate.HasValue)
                {
                    voucherDate = journalDate.Value.Date;
                }

                manualJournal.VoucherDate = voucherDate;

                if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                {
                    var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                    if (poId != 0)
                    {
                        try
                        {
                            var poProject = api.Project.Get(poId);
                            if (poProject != null)
                            {
                                manualJournal.ProjectCode = poProject.Code;
                            }
                        }
                        catch { }
                    }
                }
                manualJournal.Lines = new List<ManualJournalVoucherLine>();
                var lines = new List<ManualJournalVoucherLine>();
                if (orderLines != null && orderLines.Count() > 0 && manualJournal != null)
                {
                    // var products = _productManipulations.GetAll();
                    var powerOfficeProducts = api.Product.Get();

                    foreach (var item in orderLines)
                    {
                        Equipment equipmentObjForInvoiceItem = null;
                        PowerOfficeDepartmentCode powerOfficeDepartmentCodeObj = null;
                        string dimensionCode = string.Empty;
                        if (item.DepartmentIdFromOrderLine != null && item.DepartmentIdFromOrderLine != 0)
                        {
                            powerOfficeDepartmentCodeObj = await _powerOfficeDepartmentCodeRepository.GetById((int)item.DepartmentIdFromOrderLine);
                        }
                        if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                        {
                            if (item.EquipmentIdFromOrderLine != null && item.EquipmentIdFromOrderLine != 0)
                            {
                                equipmentObjForInvoiceItem = await _equipmentRepository.GetById((int)item.EquipmentIdFromOrderLine);
                                dimensionCode = await MakSureCustomDimensionExists(equipmentObjForInvoiceItem, _powerOfficeConfiguration.DimensionOrdinal);
                            }
                        }
                        string productCode = null;
                        string description = null;
                        if (item.CostAccountId != null && item.CostAccountId != 0 && item.WarehouseCostAccountNumber != null && item.WarehouseCostAccountNumber != 0)
                        {

                            string External_Id = await getInvoiceItemExternal_IdFromProductOrWorkType(item.Product_Id);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var poProductId = CommonHelper.ParseStringToLong(External_Id);
                                if (poProductId != 0)
                                {
                                    var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id == poProductId);
                                    if (powerOfficeProductObj != null)
                                    {
                                        productCode = powerOfficeProductObj.Code;
                                        description = item.Description;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            var poProduct = api.Product.Get(poProductId);
                                            if (poProduct != null)
                                            {
                                                productCode = poProduct.Code;
                                                description = item.Description;
                                            }
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }

                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                description = item.Description;
                            }

                            //set cost account line 1
                            {
                                ManualJournalVoucherLine invoiceItem = new ManualJournalVoucherLine();

                                invoiceItem.ProductCode = productCode;
                                invoiceItem.Description = description;

                                invoiceItem.Date = voucherDate;

                                invoiceItem.Amount = item.Cost ?? 0;// set the value in positive for costaccount
                                invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                long accountCode = item.CostAccountNumber ?? 0;
                                invoiceItem.AccountCode = accountCode;//
                                invoiceItem.VatCode = "0";

                                // Set dimensions for invoice items based on equipment
                                if (!string.IsNullOrEmpty(dimensionCode))
                                {
                                    var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                    if (dimensionOrdinal == 1)
                                    {
                                        invoiceItem.Dim1Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 2)
                                    {
                                        invoiceItem.Dim2Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 3)
                                    {
                                        invoiceItem.Dim3Code = dimensionCode;
                                    }
                                }

                                // Set department code for invoice items based on order line department
                                if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                                {
                                    invoiceItem.DepartmentCode = powerOfficeDepartmentCodeObj.Code;
                                }

                                lines.Add(invoiceItem);
                            }

                            //set cost account line 2
                            {
                                ManualJournalVoucherLine invoiceItem = new ManualJournalVoucherLine();

                                invoiceItem.ProductCode = productCode;
                                invoiceItem.Description = description;

                                invoiceItem.Date = voucherDate;

                                invoiceItem.Amount = (item.Cost ?? 0) * -1;// set the value in negative for costaccount 2
                                invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                long accountCode = item.WarehouseCostAccountNumber ?? 0;
                                invoiceItem.AccountCode = accountCode;//
                                invoiceItem.VatCode = "0";

                                // Set dimensions for invoice items based on equipment
                                if (!string.IsNullOrEmpty(dimensionCode))
                                {
                                    var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                    if (dimensionOrdinal == 1)
                                    {
                                        invoiceItem.Dim1Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 2)
                                    {
                                        invoiceItem.Dim2Code = dimensionCode;
                                    }
                                    else if (dimensionOrdinal == 3)
                                    {
                                        invoiceItem.Dim3Code = dimensionCode;
                                    }
                                }

                                // Set department code for invoice items based on order line department
                                if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                                {
                                    invoiceItem.DepartmentCode = powerOfficeDepartmentCodeObj.Code;
                                }

                                lines.Add(invoiceItem);
                            }
                        }
                        else
                        {
                            throw new Exception($"Cannot proceed. {item.Number}-{item.Description} is not set with Kostnadssted or Lagerkostnadssted!");
                        }
                    }
                }
                manualJournal.Lines = lines;//outgoingInvoice.ExternalImportReference = 
                manualJournal = api.Voucher.ManualJournal.Save(manualJournal);
                
                // Insert OrderOverviewIntegrationReference records for all synced order lines
                if (manualJournal?.Id != null && orderLines != null && orderLines.Any())
                {
                    var integrationRecords = orderLines.Select(ol => new OrderOverviewIntegrationReference
                    {
                        OrderOverviewId = ol.Id,
                        PowerOfficeId = manualJournal.Id.ToString()
                    }).ToList();

                    await _orderOverviewIntegrationReferenceRepository.AddMultiple(integrationRecords);
                }

            }
            catch
            {
                _logger.LogInfo($"order id: {orderObj.Id} , Model posted : {JsonConvert.SerializeObject(manualJournal)}");

                throw;
            }

            return true;
        }

        public async Task<bool> ReverseManualJournalEntry(Order orderObj, List<int> orderLinesIds)
        {
            if (orderLinesIds == null || !orderLinesIds.Any())
            {
                return false;
            }

            try
            {
                var api = await Authenticate();

                // Get all PowerOffice IDs from the order lines that have been synced
                var integrationReferences = await _orderOverviewIntegrationReferenceRepository.GetMultiple(x => orderLinesIds.Contains(x.OrderOverviewId) && !string.IsNullOrEmpty(x.PowerOfficeId));

                if (!integrationReferences.Any())
                {
                    throw new Exception("No manual journal entries found for the provided order lines!");
                }

                // Group by PowerOfficeId to handle multiple order lines that might belong to the same voucher
                var voucherIds = integrationReferences.Select(x => x.PowerOfficeId).Distinct().ToList();

                foreach (var voucherId in voucherIds)
                {
                    if (Guid.TryParse(voucherId, out Guid voucherGuid))
                    {
                        try
                        {
                            // Get the manual journal voucher
                            var manualJournal = api.Voucher.ManualJournal.Reverse(voucherGuid);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Failed to reverse manual journal with ID: {voucherId} for order: {orderObj.Id}. Error: {ex.Message}");
                            throw new Exception($"Failed to reverse manual journal with ID: {voucherId}. Error: {ex.Message}");
                        }
                    }
                    else
                    {
                        _logger.LogError($"Invalid PowerOffice ID format: {voucherId} for order: {orderObj.Id}");
                        throw new Exception($"Invalid PowerOffice ID format: {voucherId}");
                    }
                }

                //remove the integration references since the vouchers have been reversed
                await _orderOverviewIntegrationReferenceRepository.DeleteMultiple(x => orderLinesIds.Contains(x.OrderOverviewId) && !string.IsNullOrEmpty(x.PowerOfficeId));

            }
            catch
            {
                _logger.LogInfo($"Failed to reverse manual journal for order id: {orderObj.Id}");
                throw;
            }

            return true;
        }

        #endregion ManualJournal


        #region ProductHandlers
        private async Task<bool> GetProducts()
        {
            var api = await Authenticate();
            var productList = api.Product.Get();
            return true;
        }

        private async Task<bool> checkProductNumberIsExist(string productnumber)
        {
            var api = await Authenticate();
            var productList = api.Product.Get().FirstOrDefault(x => x.Code == productnumber);
            if (productList == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task<GoApi.Products.Product> AddNewProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            GoApi.Products.Product _product = await mapProduct(product, null);
            return api.Product.Save(_product);
        }

        private async Task<bool> RemoveProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            var productList = api.Product.Get();
            var poProductId = CommonHelper.ParseStringToLong(product.External_Id);
            if (poProductId != 0)
            {
                var getProduct = productList.FirstOrDefault(x => x.Id == poProductId);
                if (getProduct != null)
                {
                    return api.Product.Delete(getProduct);
                }
            }
            return false;
        }

        private async Task<bool> RemoveProducts(List<DAL.Models.Product> products)
        {
            var api = await Authenticate();
            var productList = api.Product.Get();
            foreach (var product in products)
            {
                var poProductId = CommonHelper.ParseStringToLong(product.External_Id);
                if (poProductId != 0)
                {
                    var getProduct = productList.FirstOrDefault(x => x.Id == poProductId);
                    if (getProduct != null)
                    {
                        api.Product.Delete(getProduct);
                    }
                }
            }
            return true;
        }

        private async Task<GoApi.Products.Product> EditProduct(DAL.Models.Product product)
        {
            var api = await Authenticate();
            var poProductId = CommonHelper.ParseStringToLong(product.External_Id);
            if (poProductId != 0)
            {
                var productList = api.Product.Get();
                var getProduct = productList.FirstOrDefault(x => x.Id == poProductId);
                if (getProduct == null && !string.IsNullOrEmpty(product.Number))
                {
                    getProduct = productList.FirstOrDefault(x => x.Code == product.Number);
                }
                var updateProduct = await mapProduct(product, getProduct);
                var resultProduct = await api.Product.SaveAsync(updateProduct);
                return resultProduct;
            }
            return null;
        }

        private async Task<GoApi.Products.Product> mapProduct(DAL.Models.Product product, GoApi.Products.Product poProduct)
        {
            GoApi.Products.Product _product = poProduct != null ? poProduct : new GoApi.Products.Product();
            _product.Name = product.Name;
            /*_product.Unit = */
            _product.Code = product.Number;
            _product.CostPrice = product.CostPrice != null ? (decimal)product.CostPrice : 0;
            _product.SalesPrice = product.SalesPrice != null ? (decimal)product.SalesPrice : 0;
            _product.Description = product.Description;
            _product.IsActive = true;

            if (product.SalesAccountId != null && product.SalesAccountId != 0)
            {
                var saleAccountObj = await _salesAccountRepository.GetById((int)product.SalesAccountId);
                if (saleAccountObj != null && saleAccountObj.AccountNumber != 0)
                {
                    _product.SalesAccount = saleAccountObj.AccountNumber;
                }
            }
            //if
            //var unitObj = _productUnitsRepository.GetById(product.UnitId);

            //_product.Unit = 
            return _product;
        }
        #endregion ProductHandlers

        //private OutgoingInvoiceStatus GetOutgoingInvoiceStatus(string invoiceStatus)
        //{
        //    OutgoingInvoiceStatus status = new OutgoingInvoiceStatus();
        //    switch (invoiceStatus)
        //    {
        //        case "draft":
        //            status = OutgoingInvoiceStatus.Draft;
        //            break;
        //        case "approved":
        //            status = OutgoingInvoiceStatus.Approved;
        //            break;
        //        case "sent":
        //            status = OutgoingInvoiceStatus.Sent;
        //            break;
        //        case "paid":
        //            status = OutgoingInvoiceStatus.Paid;
        //            break;
        //        default:
        //            status = OutgoingInvoiceStatus.Draft;
        //            break;
        //    }
        //    return status;
        //}
        #endregion PrivateMethods

        #region  Hours_Syncing
        
        /// <summary>
        /// Synchronizes hour entries to PowerOffice using TimeTracking API
        /// </summary>
        /// <param name="hours">List of hour records to sync</param>
        /// <returns>List of successfully synced hour IDs</returns>
        public async Task<List<int>> SyncHoursToPowerOffice(List<Hour> hours)
        {
            if (hours == null || !hours.Any())
            {
                _logger.LogInfo("SyncHoursToPowerOffice: No hours provided for sync");
                return new List<int>();
            }

            // Check if hour synchronization is enabled
            var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
            if (_powerOfficeConfiguration.SyncHours != true)
            {
                _logger.LogInfo("SyncHoursToPowerOffice: Hour synchronization is disabled in PowerOffice configuration");
                return new List<int>();
            }

            var successfulSyncIds = new List<int>();
            var syncErrors = new List<string>();
            var hasLockedPeriodError = false;
            var api = await Authenticate();

            // Get lookup data similar to PrepareHourReportEXCELFile
            var powerOfficeDepartments = await _powerOfficeDepartmentCodeRepository.GetAll();
            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithPowerOfficeDepartment>();
            var allOrders = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithPowerOfficeId>();
            var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithExternalId>();
            var allWorkTypes = await _workTypeManipulations.GetAll();
            var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
            var poProjectQuery = api.Project.Get();
            try
            {
                foreach (var hour in hours)
                {
                    if(!string.IsNullOrEmpty(hour.Type) && hour.Type.ToLower() == "non_working")
                    {
                        continue;
                    }
                    
                    try
                    {
                        // Get user data for employee information
                        var userObj = allUsers.FirstOrDefault(x => x.Id == hour.User_Id);
                        if (userObj == null || string.IsNullOrEmpty(userObj.Employee_Number))
                        {
                            var errorMsg = $"Employee not found or Employee_Number missing for hour {hour.Id}";
                            _logger.LogError(errorMsg);
                            syncErrors.Add(errorMsg);
                            continue;
                        }

                        // Get department code
                        string userDepartmentCode = null;
                        if (userObj.PowerOfficeDepartmentCodeId != null)
                        {
                            var powerOfficeDepartmentObj = powerOfficeDepartments.FirstOrDefault(x => x.Id == userObj.PowerOfficeDepartmentCodeId);
                            if (powerOfficeDepartmentObj != null)
                            {
                                userDepartmentCode = powerOfficeDepartmentObj.Code;
                            }
                        }

                        // Get order and customer information
                        var orderObj = allOrders.FirstOrDefault(x => x.Id == hour.Order_Id);
                        GoApi.Projects.Project poProjectObj = null;
                        if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                        {
                            var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                            if (poId != 0)
                            {
                                poProjectObj = poProjectQuery.FirstOrDefault(x => x.Id == poId);
                            }
                        }
                        // GoApi.Party.Customer poCustomerObj = null;
                        // if (orderObj != null && orderObj.CustomerId != null)
                        // {
                        //     var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                        //     if (customerObj != null && !string.IsNullOrEmpty(customerObj.External_Id))
                        //     {
                        //         var customerPOId = CommonHelper.ParseStringToLong(customerObj.External_Id);
                        //         poCustomerObj = poCustomersQuery.FirstOrDefault(x => x.Id == customerPOId);
                        //     }
                        // }

                        // Get work type for activity code
                        var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hour.Work_Id);

                        // Check if hour already has integration reference
                        var existingReference = await _hourIntegrationReferenceRepository
                            .GetSingle(x => x.HourId == hour.Id);

                        if (existingReference != null && !string.IsNullOrEmpty(existingReference.PowerOfficeId))
                        {
                            // Update existing entry
                            var existingEntryId = CommonHelper.ParseStringToLong(existingReference.PowerOfficeId);
                            var existingEntry = api.TimeTracking.TimeTrackingEntry.Get(existingEntryId);

                            if (existingEntry != null)
                            {
                                // Map Hour properties to existing TimeTrackingEntry
                                MapHourToTimeTrackingEntry(hour, existingEntry, userObj, userDepartmentCode, poProjectObj, workTypeObj, hourCostMatrices);
                                _logger.LogInfo($"Updating existing TimeTrackingEntry for hour {hour.Id}: {JsonConvert.SerializeObject(existingEntry)}");
                                var savedEntry = api.TimeTracking.TimeTrackingEntry.Save(existingEntry);

                                // Update the reference timestamp
                                existingReference.UpdatedOn = DateTime.UtcNow;
                                await _hourIntegrationReferenceRepository.Update(existingReference);

                                successfulSyncIds.Add(hour.Id);
                                _logger.LogInfo($"Successfully updated hour {hour.Id} in PowerOffice with ID {savedEntry.Id}");
                            }
                        }
                        else
                        {
                            // Create new entry
                            var newEntry = new TimeTrackingEntry();

                            // Map Hour properties to new TimeTrackingEntry
                            MapHourToTimeTrackingEntry(hour, newEntry, userObj, userDepartmentCode, poProjectObj, workTypeObj, hourCostMatrices);
                            _logger.LogInfo($"Creating new TimeTrackingEntry for hour {hour.Id}: {JsonConvert.SerializeObject(newEntry)}");
                            var savedEntry = api.TimeTracking.TimeTrackingEntry.Save(newEntry);

                            // Create or update integration reference
                            if (existingReference == null)
                            {
                                var newReference = new HourIntegrationReference
                                {
                                    HourId = hour.Id,
                                    PowerOfficeId = savedEntry.Id.ToString(),
                                    CreatedOn = DateTime.UtcNow
                                };
                                await _hourIntegrationReferenceRepository.Add(newReference);
                            }
                            else
                            {
                                existingReference.PowerOfficeId = savedEntry.Id.ToString();
                                existingReference.UpdatedOn = DateTime.UtcNow;
                                await _hourIntegrationReferenceRepository.Update(existingReference);
                            }

                            successfulSyncIds.Add(hour.Id);
                            _logger.LogInfo($"Successfully created hour {hour.Id} in PowerOffice with ID {savedEntry.Id}");
                        }
                    }
                    catch(GoApi.Core.ApiValidationException goEx)
                    {
                        // Check if the error is about locked period
                        if (goEx.Message != null && goEx.Message.Contains("This day is locked") && 
                            (goEx.Message.Contains("submitted") || goEx.Message.Contains("approved")))
                        {
                            hasLockedPeriodError = true;
                            _logger.LogError($"Hour {hour.Id} failed due to locked period in PowerOffice: {goEx.Message}");
                        }
                        else
                        {
                            var errorMsg = $"PowerOffice API error while syncing hour {hour.Id}: {goEx.Message}";
                            _logger.LogError($"{errorMsg}, fullstack: {goEx.ToString()}");
                            syncErrors.Add(errorMsg);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Check if the error is about locked period
                        if (ex.Message != null && ex.Message.Contains("This day is locked") && 
                            (ex.Message.Contains("submitted") || ex.Message.Contains("approved")))
                        {
                            hasLockedPeriodError = true;
                            _logger.LogError($"Hour {hour.Id} failed due to locked period in PowerOffice: {ex.Message}");
                        }
                        else
                        {
                            var errorMsg = $"Failed to sync hour {hour.Id} to PowerOffice: {ex.Message}";
                            _logger.LogError($"Failed to sync hour {hour.Id} to PowerOffice: {ex.ToString()}");
                            syncErrors.Add(errorMsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"Critical error during hours sync to PowerOffice: {ex.Message}";
                _logger.LogError($"Critical error during hours sync to PowerOffice: {ex.ToString()}");
                syncErrors.Add(errorMsg);
            }

            // Check if we have any errors and throw an exception with detailed information
            if (hasLockedPeriodError || syncErrors.Any())
            {
                // If we have locked period error, show only that simple message
                if (hasLockedPeriodError && !syncErrors.Any())
                {
                    var errorMessage = "Noen timer ble ikke synkronisert til POGO. Periode er låst i POGO.";
                    _logger.LogError(errorMessage);
                    throw new Exception(errorMessage);
                }
                // If we have only other errors (no locked period error), show detailed message
                else if (!hasLockedPeriodError && syncErrors.Any())
                {
                    var totalHours = hours.Count;
                    var successfulHours = successfulSyncIds.Count;
                    var failedHours = totalHours - successfulHours;
                    
                    var errorSummary = $"PowerOffice Hours Sync completed with {failedHours} errors out of {totalHours} hours. " +
                                     $"Successfully synced: {successfulHours}, Failed: {failedHours}. " +
                                     $"Failed hour IDs: [{string.Join(", ", hours.Where(h => !successfulSyncIds.Contains(h.Id)).Select(h => h.Id))}]. " +
                                     $"Errors: {string.Join("; ", syncErrors)}";
                    
                    _logger.LogError(errorSummary);
                    throw new Exception(errorSummary);
                }
                // If we have both locked period error and other errors, show simple locked period message
                else
                {
                    var errorMessage = "Noen timer ble ikke synkronisert til POGO. Periode er låst i POGO.";
                    _logger.LogError(errorMessage);
                    throw new Exception(errorMessage);
                }
            }

            return successfulSyncIds;
        }

        /// <summary>
        /// Removes hour entries from PowerOffice using TimeTracking API
        /// </summary>
        /// <param name="hours">List of hour records to remove</param>
        /// <returns>List of successfully removed hour IDs</returns>
        public async Task<List<int>> RemoveHoursFromPowerOffice(List<Hour> hours)
        {
            if (hours == null || !hours.Any())
            {
                _logger.LogInfo("RemoveHoursFromPowerOffice: No hours provided for removal");
                return new List<int>();
            }

            // Check if hour synchronization is enabled
            var _powerOfficeConfiguration = await getPowerOfficeConfiguration();
            if (_powerOfficeConfiguration.SyncHours != true)
            {
                _logger.LogInfo("RemoveHoursFromPowerOffice: Hour synchronization is disabled in PowerOffice configuration");
                return new List<int>();
            }

            var successfulRemovalIds = new List<int>();
            var removalErrors = new List<string>();
            var hasLockedPeriodError = false;
            var api = await Authenticate();

            try
            {
                foreach (var hour in hours)
                {
                    try
                    {
                        // Find integration reference for this hour
                        var integrationReference = await _hourIntegrationReferenceRepository
                            .GetSingle(x => x.HourId == hour.Id);

                        if (integrationReference?.PowerOfficeId != null)
                        {
                            // Get the entry from PowerOffice TimeTracking API
                            var entryId = CommonHelper.ParseStringToLong(integrationReference.PowerOfficeId);
                            var timeTrackingEntry = api.TimeTracking.TimeTrackingEntry.Get(entryId);
                            
                            if (timeTrackingEntry != null)
                            {
                                // Delete the entry using PowerOffice API
                                var deleteResult = api.TimeTracking.TimeTrackingEntry.Delete(timeTrackingEntry);
                                if (deleteResult)
                                {
                                    _logger.LogInfo($"Successfully removed hour {hour.Id} from PowerOffice");
                                    
                                    // Remove the integration reference from our database
                                    await _hourIntegrationReferenceRepository.Delete(integrationReference);
                                    successfulRemovalIds.Add(hour.Id);
                                }
                                else
                                {
                                    var errorMsg = $"Failed to delete hour {hour.Id} from PowerOffice - delete operation returned false";
                                    _logger.LogError(errorMsg);
                                    removalErrors.Add(errorMsg);
                                }
                            }
                            else
                            {
                                // Entry not found in PowerOffice, but we should still clean up our reference
                                await _hourIntegrationReferenceRepository.Delete(integrationReference);
                                var warningMsg = $"Hour {hour.Id} not found in PowerOffice but integration reference cleaned up";
                                _logger.LogInfo(warningMsg);
                                successfulRemovalIds.Add(hour.Id);
                            }
                        }
                        else
                        {
                            var warningMsg = $"No PowerOffice integration reference found for hour {hour.Id} - may already be removed";
                            _logger.LogInfo(warningMsg);
                            // Consider this successful since the hour is not in PowerOffice
                            successfulRemovalIds.Add(hour.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Check if the error is about locked period
                        if (ex.Message != null && ex.Message.Contains("This day is locked") && 
                            (ex.Message.Contains("submitted") || ex.Message.Contains("approved")))
                        {
                            hasLockedPeriodError = true;
                            _logger.LogError($"Hour {hour.Id} failed to remove due to locked period in PowerOffice: {ex.Message}");
                        }
                        else
                        {
                            var errorMsg = $"Failed to remove hour {hour.Id} from PowerOffice: {ex.Message}";
                            _logger.LogError(errorMsg);
                            removalErrors.Add(errorMsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"Critical error during hours removal from PowerOffice: {ex.Message}";
                _logger.LogError(errorMsg);
                removalErrors.Add(errorMsg);
            }

            // Check if we have any errors and throw an exception with detailed information
            if (hasLockedPeriodError || removalErrors.Any())
            {
                // If we have locked period error, show only that simple message
                if (hasLockedPeriodError && !removalErrors.Any())
                {
                    var errorMessage = "Noen timer ble ikke fjernet fra POGO. Periode er låst i POGO.";
                    _logger.LogError(errorMessage);
                    throw new Exception(errorMessage);
                }
                // If we have only other errors (no locked period error), show detailed message
                else if (!hasLockedPeriodError && removalErrors.Any())
                {
                    var totalHours = hours.Count;
                    var successfulHours = successfulRemovalIds.Count;
                    var failedHours = totalHours - successfulHours;
                    
                    var errorSummary = $"PowerOffice Hours Removal completed with {failedHours} errors out of {totalHours} hours. " +
                                     $"Successfully removed: {successfulHours}, Failed: {failedHours}. " +
                                     $"Failed hour IDs: [{string.Join(", ", hours.Where(h => !successfulRemovalIds.Contains(h.Id)).Select(h => h.Id))}]. " +
                                     $"Errors: {string.Join("; ", removalErrors)}";
                    
                    _logger.LogError(errorSummary);
                    throw new Exception(errorSummary);
                }
                // If we have both locked period error and other errors, show simple locked period message
                else
                {
                    var errorMessage = "Noen timer ble ikke fjernet fra POGO. Periode er låst i POGO.";
                    _logger.LogError(errorMessage);
                    throw new Exception(errorMessage);
                }
            }

            return successfulRemovalIds;
        }

        /// <summary>
        /// Maps Hour entity properties to PowerOffice TimeTrackingEntry
        /// </summary>
        /// <param name="hour">Source Hour entity</param>
        /// <param name="timeTrackingEntry">Target TimeTrackingEntry</param>
        /// <param name="userObj">User information</param>
        /// <param name="departmentCode">Department code</param>
        /// <param name="orderObj">Order information</param>
        /// <param name="customerObj">Customer information</param>
        /// <param name="workTypeObj">Work type information</param>
        private void MapHourToTimeTrackingEntry(Hour hour, TimeTrackingEntry timeTrackingEntry,
            DTO_UserSimplifiedModelWithPowerOfficeDepartment userObj, string departmentCode,
            GoApi.Projects.Project poProjectObj, WorkType workTypeObj, IEnumerable<HourCostMatrix> hourCostMatrices)
        {
            // Required fields
            timeTrackingEntry.EmployeeCode = CommonHelper.ParseStringToLong(userObj.Employee_Number);

            timeTrackingEntry.Hours = null; // Deprecated field in PowerOffice API, So always set to null, as it is creating issue during update

            if (hour.Start_Date != null)
            {
                // Use only the date part for Date field
                timeTrackingEntry.Date = hour.Start_Date.Value.Date;
            }
            else
            {
                timeTrackingEntry.Date = DateTime.Now.Date;
            }

            // Activity Code - WorkType external salary code (similar to PrepareHourReportEXCELFile)
            if (workTypeObj != null && !string.IsNullOrEmpty(workTypeObj.Ext_Salary_Code))
            {
                timeTrackingEntry.ActivityCode = workTypeObj.Ext_Salary_Code;
            }

            // Department Code
            if (!string.IsNullOrEmpty(departmentCode))
            {
                timeTrackingEntry.DepartmentCode = departmentCode;
            }

            // Customer Code - from PowerOffice integration
           // if (customerObj != null)
          //  {
            //    timeTrackingEntry.CustomerCode = customerObj.Code;
          //  }

            // Project Code - Order number (similar to PrepareHourReportEXCELFile approach)
            if (poProjectObj != null)
            {
                timeTrackingEntry.ProjectCode = poProjectObj.Code;
            }

            // Time tracking fields
            if (hour.Amount.HasValue)
            {
                var totalHours = hour.Amount.Value;
                var breakHours = hour.Break_Hr ?? 0;
                
                // Calculate net working hours by deducting break time
                var netWorkingHours = totalHours - breakHours;
                
                // Ensure net working hours is not negative
                if (netWorkingHours < 0)
                {
                    netWorkingHours = 0;
                }
                
                // Only use Minutes field as Hours/BillableHours is deprecated in PowerOffice API
                timeTrackingEntry.Minutes = (long)Math.Round(netWorkingHours * 60, 0, MidpointRounding.AwayFromZero);
                // Do not set BillableHours as it conflicts with Minutes field
            }

            // Break time
          //  if (hour.Break_Hr.HasValue)
          //  {
               // timeTrackingEntry.BreakTime = (long)Math.Round(hour.Break_Hr.Value * 60, 2, MidpointRounding.AwayFromZero);
          //  }

            // Comments
            timeTrackingEntry.Comment = hour.Comments;
            timeTrackingEntry.InternalComment = hour.InternalComments;

            // Time range (if available)
            // if (hour.Start_Date.HasValue)
            // {
            //     timeTrackingEntry.FromTime = hour.Start_Date.Value.TimeOfDay;
            // }
            // if (hour.End_Date.HasValue)
            // {
            //     timeTrackingEntry.ToTime = hour.End_Date.Value.TimeOfDay;
            // }

            // External reference for duplicate checking
            timeTrackingEntry.ExternalImportReference = $"Digitool_Hour_{hour.Id}";

            // Invoice related fields
            if (hour.Invoice_Id.HasValue)
            {
                timeTrackingEntry.IsInvoiced = true;
                // Note: OutgoingInvoiceLineId would need to be mapped if we have that relationship
            }

            // Payroll exclusion based on hour state or type
            if (!string.IsNullOrEmpty(hour.Type) && hour.Type.ToLower().Contains("non_working"))
            {
                timeTrackingEntry.ExcludedFromPayroll = true;
            }

            // Cost and rate information
            // Note: HourlyCost and HourlyRate would need to come from HourCostMatrix or other pricing logic
            decimal? costPrice = 0;
            var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hour.User_Id && x.WorktypeId == hour.Work_Id);
            if (hourCostMartix != null && hourCostMartix.Price != null && hourCostMartix.Price != 0)
            {
                costPrice = hourCostMartix.Price;
            }
            else if(workTypeObj != null)
            {
                costPrice = workTypeObj.Sale_Price != null ? (decimal)workTypeObj.Sale_Price : 0;
            }

            if (costPrice.HasValue && costPrice.Value > 0)
            {
                timeTrackingEntry.HourlyRate = Math.Round(costPrice.Value, 2, MidpointRounding.AwayFromZero);
            }
        }

        #endregion Hours_Syncing
    }
}

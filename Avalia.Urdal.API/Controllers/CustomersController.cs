using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DigitoolCommonModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Azure.Core;
using Dapper;
using GenFu;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static Avalia.Urdal.BLL.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IDBRepository<Customer> _dBRepository;
        private readonly IDBRepository<CustomerHistory> _customerHistoryRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrdersRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly ICustomerService _customerServices;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        private readonly IBookingServices _bookingServices;

        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<CustomerHistory> customerHistoryRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            ISyncForIntegrations syncForIntegrations,
            ILoggerManager loggerManager,
            IModuleFolderServices moduleFolderServices,
            ICustomerService customerServices,
            IAuthServices authServices,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IBookingServices bookingServices)
        {
            _customerAddressRepository = customerAddressRepository;
            _loggerManager = loggerManager;
            _dBRepository = dBRepository;
            _ordersRepository = ordersRepository;
            _buildingsRepository = buildingsRepository;
            _equipmentsRepository = equipmentsRepository;
            _productSupplierRepository = productSupplierRepository;
            _warehouseOrdersRepository = warehouseOrdersRepository;
            _syncForIntegrations = syncForIntegrations;
            _customerServices = customerServices;
            _customerHistoryRepository = customerHistoryRepository; 
            _warehouseOrdersRepository = warehouseOrdersRepository;
            _moduleFolderServices = moduleFolderServices;
            _authServices = authServices;
            _dbAuditLogRepo = dbAuditLogRepo;
            _bookingServices = bookingServices;
        }


        [PublicEndpoint]
        [HttpGet]
        public async Task<IEnumerable<Customer>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Name).ToList();
        }


        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpGet("get_view/{id}")]
        public async Task<ActionResult<CustomerViewModel>> GetView(
            [FromServices] IDBRepository<Equipment> equipmentRepo,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<CustomerViewModel>(JsonConvert.SerializeObject(obj));

                var customerActiveEquipments = await equipmentRepo.GetSingle(x => x.Customer_Id == obj.Id && x.IsActive == true);
                if (customerActiveEquipments != null)
                {
                    result.HaveActiveEquipments = true;
                }

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpGet("check_unpaid_dued_invoice_exists/{customer_id}")]
        public async Task<ActionResult<bool>> CheckUnPaidInvoicesExists(
            [FromServices] IDBRepository<Invoice> invoiceRepo,
            int customer_id)
        {
            var obj = await _dBRepository.GetById(customer_id);
            if (obj != null)
            {
                var todaysDate = DateTime.Now.Date;
                var unpaidInvoice = await invoiceRepo.GetSingle(x => x.Customer_Id == obj.Id 
                                                                        && x.IsPaid == false 
                                                                        && x.Due_Date != null && x.Due_Date.Value.Date < todaysDate);
                var havingPendindDue = unpaidInvoice != null;

                return havingPendindDue;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Customer> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpGet]
        [Route("get_customers_with_address")]
        public async Task<IEnumerable<CustomQuery_CustomerWithAddress>> GetCustomersWithAddress(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            string searchTerm, int id, bool onlyCustomers)
        {

            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
	                            Id,
	                            Name,
	                            Custom_Number,
	                            Address,
	                            IIF(ca.MainAddress IS NOT NULL AND ca.MainAddress != '', ca.MainAddress, ca.FirstCreatedAddress) AS CustomerAddress_Address1
                                
                                from (
	                                SELECT TOP (50) 
			                                Customer.Id, 
			                                Customer.Name, 
			                                Customer.Custom_Number,
			                                Customer.Address
		                                FROM [dbo].Customer
		                                WHERE 
		                                ((@id = 0 AND (
                                            Customer.Name LIKE '%'+@term+'%'
                                            OR Customer.Custom_Number LIKE '%'+@term+'%'
                                         ))
		                                 OR (@id != 0 AND @id = Customer.Id))
                                        AND (@onlyCustomers = 0 OR Customer.IsCustomer = 1)
		                                ORDER BY Customer.Name
                                    ) As Customers
                                    LEFT JOIN ( 
	                                    -- Subquery for CustomerAddress
	                                    SELECT 
		                                    ra.Customer_Id,
		                                    MAX(CASE WHEN ra.IsDefault = 1 THEN ra.Address1 ELSE NULL END) AS MainAddress,
		                                    MIN(CASE WHEN ra.AddressRank = 1 THEN ra.Address1 ELSE NULL END) AS FirstCreatedAddress
	                                    FROM (
		                                    -- Subquery for ranking addresses
		                                    SELECT 
			                                    Customer_Id,
			                                    Address1,
			                                    ROW_NUMBER() OVER (PARTITION BY Customer_Id ORDER BY Id) AS AddressRank,
			                                    IsDefault
		                                    FROM [dbo].CustomerAddress
	                                    ) ra
	                                    GROUP BY ra.Customer_Id
                                    ) ca ON Customers.Id = ca.Customer_Id";

            parameters.Add("@id", id);
            parameters.Add("@onlyCustomers", onlyCustomers ? 1 : 0);
            parameters.Add("@term", searchTerm);

            var results = await dBProcedureRepository.ExecuteCustomScript<CustomQuery_CustomerWithAddress>(query, parameters);

            return results;
        }

        [HttpPost]
        [Route("search_customers")]
        public async Task<IEnumerable<CustomQuery_CustomerWithAddress>> GetCustomersWithAddress(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            CustomerSearch searchModel)
        {

            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select Top(50) * from Customer
                        Where Customer.IsActive = 1
	                        AND 
	                        (IsCustomer = 1 OR IsPrivateCustomer = 1)
	                        AND
	                        Name Like '%'+@searchTerm+'%'";
            parameters.Add("@searchTerm", searchModel.SearchTerm ?? string.Empty);
            if (searchModel.UserId > 0) query += $"AND (ResponsibleId = {searchModel.UserId} OR SecondaryResponsibleId = {searchModel.UserId})";
            var results = await dBProcedureRepository.ExecuteCustomScript<CustomQuery_CustomerWithAddress>(query, parameters);
            return results;
        }

        [HttpGet]
        [Route("bulk_insert_dummy_data/{count}")]
        public async Task<ActionResult<bool>> BulkInsertDummyData(int count = 50)
        {
            var dummyCustomers = A.ListOf<Customer>(count);
            var allCustomers = await _dBRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>(x => x.Custom_Number != null && x.Custom_Number > 0);
            var lastCustomNumber = allCustomers.Max(x => x.Custom_Number);
            lastCustomNumber += 1;
            foreach (var customer in dummyCustomers)
            {
                customer.Id = 0;
                customer.Custom_Number = lastCustomNumber++;
                customer.Tripletex_Id = string.Empty;
                customer.Tripletex_Url = string.Empty;
                customer.External_Id = string.Empty;
                customer.Opencart_Id = 0;
                customer.Shopbox_Id = 0;
                customer.PcKasse_Id = 0;
                customer.Duett_Id = 0;
                customer.TwentyFour7Id = 0;
                customer.Fiken_Id = string.Empty;
            }
            await _dBRepository.AddMultiple(dummyCustomers);
            return true;
        }

        [HttpPost]
        [Route("add_history")]
        public async Task<ActionResult<bool>> AddHistory(AddHistoryForCustomer obj)
        {
            if (obj != null)
            {
                await addHistoryWithCommnets(obj);
                return true;
            }
            return false;
        }

        [HttpPost]
        [Route("export_duplicates_list")]
        public async Task<ActionResult<string>> ExportDuplicatesAsExcel(
            [FromServices] ILeadService leadService,
            DuplicateNames duplicateNames)
        {
            string filePath = await leadService.ExportDuplicateRecordNamesAsExcel("Crm_duplicate_records", duplicateNames.Names);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("bulk_add_history")]
        public async Task<ActionResult<bool>> BulkAddHistory(BulkAddHistoryForLeadOrCustomer obj)
        {
            if (obj != null)
            {
                await bulkAddHistoryWithCommnets(obj);
                return true;
            }
            return false;
        }

        [HttpGet("get_phonenumbers/{customer_id}")]
        public async Task<ActionResult<List<CustomerPhoneNumber>>> GetPhoneNumbers(int customer_id,
           [FromServices] IDBRepository<Contact> contactRepo)
        {
            var phoneNumbers = new List<CustomerPhoneNumber>();
            if (customer_id > 0)
            {
                var obj = await _dBRepository.GetById(customer_id);
                if (obj != null)
                {
                    if (!string.IsNullOrEmpty(obj.Phone))
                    {
                        phoneNumbers.Add(new CustomerPhoneNumber()
                        {
                            Name = obj.Name,
                            PhoneNumber = obj.Phone,
                            DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                            IsCustomer = true
                        });
                    }

                    var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == obj.Id);
                    if (contacts != null && contacts.Any())
                    {
                        foreach (var contact in contacts)
                        {
                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                            {
                                phoneNumbers.Add(new CustomerPhoneNumber()
                                {
                                    Name = contact.FirstName + " " + contact.LastName,
                                    PhoneNumber = contact.MobilePhone,
                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                    IsCustomer = false
                                });
                            }
                        }
                    }
                }
                else
                {
                    return NotFound();
                }
            }
            return phoneNumbers;
        }

        [HttpGet("get_history/{id}")]
        public async Task<ActionResult<List<CustomerHistoryWrapper>>> GetHistoryForLead(int id,
            [FromServices] IDBRepository<User> _usersRepo,
            [FromServices] IDBRepository<CustomerHistory> _customerHistory,
            [FromServices] IDBRepository<FieldCustomization> fieldCustomizationRepository,
            [FromServices] IDBRepository<DBAuditLogArchive> _dbAuditLogArchiveRepository,
            [FromServices] IAzureBlobServices _azureBlobServices)
        {
            List<CustomerHistoryWrapper> histories = new List<CustomerHistoryWrapper>();
            if (id > 0)
            {
                var alUsers = await _usersRepo.GetAll();

                var dbAuditLogs = await _dbAuditLogRepo.GetMultiple(x => x.TableName == nameof(Customer) && x.RecordId == id);
                var archivedLogs = await _dbAuditLogArchiveRepository.GetSingle(x => x.TableName == nameof(Customer) && x.RecordId == id);
                if (archivedLogs != null)
                {
                    var archivedAuditLogs = await _azureBlobServices.GetDBAuditLogArchiveAsync(nameof(Customer), id);
                    if (archivedAuditLogs != null && archivedAuditLogs.Any())
                    {
                        //make sure the dbAuditLogs is not null and concat the archived logs
                        if (dbAuditLogs == null || !dbAuditLogs.Any())
                        {
                            dbAuditLogs = new List<DBAuditLog>();
                        }
                        dbAuditLogs = dbAuditLogs.Concat(archivedAuditLogs).ToList();
                    }
                }

                if (dbAuditLogs != null && dbAuditLogs.Any())
                {
                    var emptyValues = new List<string>() { "0", "", "[]" };

                    var crmFields = await fieldCustomizationRepository.GetMultiple(x => x.Module == "customer" && x.Type == "field");

                    var fieldNames = crmFields.Select(x => x.FieldName.ToLower()).ToList();

                    dbAuditLogs = dbAuditLogs.Where(x => fieldNames.Contains(x.PropertyName.ToLower())).ToList();

                    // Group audit logs by user and date (within same minute/second)
                    var groupedAuditLogs = dbAuditLogs
                        .GroupBy(x => new { 
                            x.UserId, 
                            GroupedDate = new DateTime(x.DateOn.Year, x.DateOn.Month, x.DateOn.Day, x.DateOn.Hour, x.DateOn.Minute, x.DateOn.Second) 
                        })
                        .OrderByDescending(g => g.Key.GroupedDate);

                    foreach (var auditGroup in groupedAuditLogs)
                    {
                        var auditLogsInGroup = auditGroup.Where(auditLog => 
                            !(emptyValues.Contains(auditLog.OldValue ?? string.Empty) && 
                            emptyValues.Contains(auditLog.NewValue ?? string.Empty))).ToList();

                        if (auditLogsInGroup.Any())
                        {
                            // If same property is updated multiple times, take only the latest record for each property
                            var latestLogsPerProperty = auditLogsInGroup
                                .GroupBy(x => x.PropertyName.ToLower())
                                .Select(group => group.OrderByDescending(x => x.Id).First())
                                .ToList();

                            // Create a single history entry for the group
                            CustomerHistoryWrapper history = new CustomerHistoryWrapper();
                            var firstAuditLog = latestLogsPerProperty.First();
                            
                            history.Id = firstAuditLog.Id;
                            history.UpdatedOn = firstAuditLog.DateOn;
                            history.UpdatedBy = firstAuditLog.UserId;
                            history.IsDBAudit = true;

                            User updatedBy = alUsers.FirstOrDefault(x => x.Id == firstAuditLog.UserId);
                            history.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;

                            // Add the list of related DB audit logs
                            history.DBAuditLogs = latestLogsPerProperty;

                            histories.Add(history);
                        }
                    }
                }

                var recordHistories = (await _customerHistoryRepository.GetMultiple(x => x.CustomerId == id)).ToList();
                if (recordHistories != null && recordHistories.Any())
                {
                    foreach (var recordHistory in recordHistories)
                    {
                        CustomerHistoryWrapper history = new CustomerHistoryWrapper();

                        history.Id = recordHistory.Id;
                        history.UpdatedOn = recordHistory.CreatedOn;
                        history.UpdatedBy = recordHistory.CreatedBy;
                        history.IsDBAudit = false;

                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == recordHistory.CreatedBy);
                        history.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;

                        history.Comments = recordHistory.Comments;
                        history.MailSentId = recordHistory.MailSentId;
                        history.NoteId = recordHistory.NoteId;
                        history.Type = recordHistory.Type;

                        histories.Add(history);
                    }
                }
            }
            histories = histories.OrderByDescending(x => x.UpdatedOn).ToList();

            return histories;
        }

        [HttpGet]
        [Route("get_next_customer_number")]
        public async Task<ActionResult<int>> GetNextNumber()
        {
            return await _customerServices.GetNextCustomerNumber();
        }

        [HttpGet]
        [Route("get_shopbox_customers")]
        public async Task<ActionResult<List<ShopboxCustomerViewModel>>> GetShopboxCustomers([FromServices] IShopboxServices shopboxServices)
        {
            return await shopboxServices.GetCustomers();
        }


        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<Customer>> Post(
            [FromBody] Customer obj, bool createBuiliding = false, bool from2WaySync = false)
        {

            if (obj.IsPrivateCustomer != null && obj.IsPrivateCustomer == true)
            {
                //set those hidden fields to empty, so to avoid issues
                obj.Invoice_Email = null;
                obj.OrganizationNumber = null;
                obj.Agreement_Number = null;
                obj.Website = null;
            }

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            if (enabledIntegrations != null && (enabledIntegrations.Contains(Integrations.POWEROFFICE) 
                                                    || enabledIntegrations.Contains(Integrations.TRIPLETEX)
                                                    || enabledIntegrations.Contains(Integrations.UNIMICRO)
                                                    ) 
                            && obj.IsSupplier.GetValueOrDefault() && (obj.IsCustomer.GetValueOrDefault() || obj.IsPrivateCustomer.GetValueOrDefault()))
            {
                var sObj = CommonHelper.Clone(obj);
                sObj.IsSupplier = true;
                sObj.IsCustomer = false;

                var supplierObj = await _customerServices.CreateAsync(sObj, isFromImport: false, createBuiliding, from2WaySync);
                await AddCustomerHistory(supplierObj.Id, Constants.CUSTOMER_CREATED);

                obj.IsSupplier = false;
                obj.IsCustomer = true;
            }

            var customerObj = await _customerServices.CreateAsync(obj, isFromImport: false, createBuiliding, from2WaySync);
            await AddCustomerHistory(customerObj.Id, Constants.CUSTOMER_CREATED);
            return customerObj;
        }


        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<Customer>> Put(
            [FromServices] IDBRepository<Contact> contactRepo,
            [FromServices] IDBRepository<Equipment> equipmentRepo,
            [FromBody] Dictionary<string, object> parameters, int id, bool deacitvateEqupments, bool from2WaySync = false)
        {
            var obj = await _dBRepository.GetById(id);
            var oldObj = CommonHelper.Clone<Customer>(obj);
            if (obj != null)
            {

                // Validation: Prevent changing between customer and supplier types when accounting integrations are enabled
                var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
                if (enabledIntegrations != null && (enabledIntegrations.Contains(Integrations.POWEROFFICE) 
                                                        || enabledIntegrations.Contains(Integrations.TRIPLETEX)
                                                        || enabledIntegrations.Contains(Integrations.UNIMICRO)))
                {
                    // Check if parameters are trying to change IsSupplier or IsCustomer (case-insensitive)
                    var paramKey_IsSupplier = parameters.Keys.FirstOrDefault(k => k.Equals("IsSupplier", StringComparison.OrdinalIgnoreCase));
                    var paramKey_IsCustomer = parameters.Keys.FirstOrDefault(k => k.Equals("IsCustomer", StringComparison.OrdinalIgnoreCase));
                    var paramKey_IsPrivateCustomer = parameters.Keys.FirstOrDefault(k => k.Equals("IsPrivateCustomer", StringComparison.OrdinalIgnoreCase));
                    
                    bool newIsSupplier = paramKey_IsSupplier != null && Convert.ToBoolean(parameters[paramKey_IsSupplier]);
                    bool newIsCustomer = paramKey_IsCustomer != null && Convert.ToBoolean(parameters[paramKey_IsCustomer]);
                    bool newIsPrivateCustomer = paramKey_IsPrivateCustomer != null && Convert.ToBoolean(parameters[paramKey_IsPrivateCustomer]);
                    
                    bool wasOnlySupplier = oldObj.IsSupplier.GetValueOrDefault() && !oldObj.IsCustomer.GetValueOrDefault() && !oldObj.IsPrivateCustomer.GetValueOrDefault();
                    bool wasOnlyCustomer = !oldObj.IsSupplier.GetValueOrDefault() && (oldObj.IsCustomer.GetValueOrDefault() || oldObj.IsPrivateCustomer.GetValueOrDefault());
                    
                    // If was only supplier and trying to become customer, or vice versa - throw error
                    if (wasOnlySupplier && (newIsCustomer || newIsPrivateCustomer))
                    {
                        throw new Exception("Cannot change a supplier record to also be a customer when accounting integration is enabled. These must be maintained as separate records.");
                    }
                    
                    if (wasOnlyCustomer && newIsSupplier)
                    {
                        throw new Exception("Cannot change a customer record to also be a supplier when accounting integration is enabled. These must be maintained as separate records.");
                    }
                }

                bool oldGlobalSettingForMarginAndDiscount = obj.GlobalSettingForMarginAndDiscount ?? false;
                var newObj = await _dBRepository.Update(obj, parameters);

                if (obj.IsPrivateCustomer == true)
                {
                    
                    var currentContactDetails = await contactRepo.GetMultiple(x => (x.FirstName + " " + x.LastName) == obj.Name);
                    if (currentContactDetails != null && currentContactDetails.Any())
                    {
                        foreach (var contactDetail in currentContactDetails)
                        {
                            var nameParts = newObj.Name.Split(' ');
                            contactDetail.FirstName = nameParts[0];
                            contactDetail.LastName = string.Join(" ", nameParts.Skip(1));
                            contactDetail.MobilePhone = newObj.Phone;
                            contactDetail.Phone_Dialcode = newObj.Phone_Dialcode;
                            contactDetail.Email = newObj.Email;
                            var newContactObj = await contactRepo.Update(contactDetail);
                        }
                    }
                }

                var currentCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == obj.Id && x.IsDefault == true);
                if (currentCustomerAddress != null)
                {
                    if (currentCustomerAddress.IsDefault == true)
                    {
                        currentCustomerAddress.Address1 = obj.Address;
                        currentCustomerAddress.PostCode = obj.PostCode;
                        currentCustomerAddress.City = obj.City;
                        currentCustomerAddress.Country = obj.Country;
                        var newAddress = await _customerAddressRepository.Update(currentCustomerAddress);
                    }
                }

                bool isCustomNumberUpdated = false;
                if (newObj.Custom_Number == null || newObj.Custom_Number == 0)
                {
                    newObj.Custom_Number = await _customerServices.GetNextCustomerNumber();
                    isCustomNumberUpdated = true;
                }

                newObj.UpdatedAt = DateTime.Now;
                newObj.UpdatedBy = _authServices.GetUserId();

                if (newObj.IsPrivateCustomer != null && newObj.IsPrivateCustomer == true)
                {
                    //set those hidden fields to empty, so to avoid issues
                    newObj.Invoice_Email = null;
                    newObj.OrganizationNumber = null;
                    newObj.Agreement_Number = null;
                    newObj.Website = null;
                }

                newObj = await _dBRepository.Update(newObj);
                if (isCustomNumberUpdated)
                {
                    await _customerServices.UpdateLastCustomerNumberOnAutoGenerateNumberTable(newObj.Custom_Number ?? 0);
                }

                if (deacitvateEqupments)
                {
                    var customerActiveEquipments = await equipmentRepo.GetMultiple(x => x.Customer_Id == newObj.Id && x.IsActive == true);
                    if (customerActiveEquipments != null && customerActiveEquipments.Any())
                    {
                        foreach (var equipment in customerActiveEquipments)
                        {
                            equipment.IsActive = false;
                            await equipmentRepo.Update(equipment);
                        }
                    }
                }

                //sync to sharepoint
                newObj = await _moduleFolderServices.SyncCustomerFolder(newObj);

                var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == newObj.Id);

                if (customerAddresses == null || !customerAddresses.Any())
                {
                    await _customerServices.CreateMainAddressAndFacilityAddress(newObj);
                }

                //sync to integrations
                if(!from2WaySync)
                {
                    //sync to integrations
                    newObj = await _syncForIntegrations.On_CustomerUpdate(newObj);
                }

                if (newObj.GlobalSettingForMarginAndDiscount == true && oldGlobalSettingForMarginAndDiscount == false)
                {
                    //if the setting is changed then copy the discount and margin from setting and update
                    await _customerServices.ClearCustomerEarningAndMarginAndCopyFromGlobal(newObj);
                }

                await findCustomerAddressAndMakeItAsDefault(newObj);
                await AddCustomerHistory(newObj.Id, Constants.CUSTOMER_UPDATED);

                if(!from2WaySync)
                {
                    // check if the ProductEarningGroup is modified, if yes then consider to update it on Shopify discount sync!
                    var oldPriorityId = oldObj.Priority;
                    var newPriorityId = newObj.Priority;
                    if (oldPriorityId != newPriorityId)
                    {
                        if (oldPriorityId != null && oldPriorityId != 0)
                        {
                            await _syncForIntegrations.On_CustomerPriorityUpdate(newObj.ShopifyId ?? 0, oldPriorityId ?? 0, newPriorityId ?? 0);
                        }
                        else
                        {
                            await _syncForIntegrations.On_CustomerPriorityUpdate(newObj.ShopifyId ?? 0, 0, newPriorityId ?? 0);
                        }
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("check_organization_exists")]
        public async Task<ActionResult<PeppolLookupMatch>> CheckOrganizationExists(
            [FromServices] IDigitoolCommonDBRepository<PeppolOffline> peppolOfflineRepository,
            string orgNumber)
        {
            // First check offline repository
            var offlineRecord = await peppolOfflineRepository.GetSingle(x => x.OrganizationNumber == orgNumber);
            if (offlineRecord != null)
            {
                // Construct response from offline data matching PeppolLookupMatch format
                var offlineMatch = new PeppolLookupMatch
                {
                    participantID = new PeppolLookupParticipantID
                    {
                        scheme = "iso6523-actorid-upis",
                        value = $"0192:{orgNumber}",
                        isoffline = true
                    },
                    docTypes = new List<PeppolLookupDocType>
                    {
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2::CreditNote##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        },
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        }
                    },
                    entities = new List<PeppolLookupEntity>
                    {
                        new PeppolLookupEntity
                        {
                            name = new List<PeppolLookupName>
                            {
                                new PeppolLookupName
                                {
                                    name = offlineRecord.OrganizationName
                                }
                            },
                            countryCode = "NO",
                            regDate = "2021-01-01" // Static valid date since we don't store this
                        }
                    }
                };
                
                return offlineMatch;
            }

            //try
            //{
            //    // If not found offline, proceed with live API check
            //    var httpClient = new HttpClient();
            //    var requestUri = new Uri($"https://directory.peppol.eu/search/1.0/json?q={orgNumber}");

            //    var response = await httpClient.GetAsync(requestUri);

            //    if (response.IsSuccessStatusCode)
            //    {
            //        var result = await response.Content.ReadAsStringAsync();
            //        if (!string.IsNullOrEmpty(result))
            //        {
            //            var responseObj = JsonConvert.DeserializeObject<PeppolLookupModel>(result);
            //            if (responseObj != null && responseObj.matches != null && responseObj.matches.Any())
            //            {
            //                foreach (var matchobj in responseObj.matches)
            //                {
            //                    if (matchobj.docTypes != null && matchobj.docTypes.Any())
            //                    {
            //                        if (matchobj.docTypes.Any(x => !string.IsNullOrEmpty(x.value) && x.value.ToLower().Contains("poacc:billing")))//if only this term is available in the doctype value, we can consider this.
            //                        {
            //                            var match = responseObj.matches.FirstOrDefault(x => !string.IsNullOrEmpty(x.participantID?.value) &&
            //                                        x.participantID.value.Contains(':') &&
            //                                        x.participantID.value.Split(':').Length == 2 &&
            //                                        x.participantID.value.Split(':')[1] == orgNumber);

            //                            return match;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
                
            //}

            return null;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<CustomerPaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         [FromServices] ICustomerHangfireServices customerHangfireServices,
         CustomerPaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var userId = _authServices.GetUserId();

            var parameters = customerHangfireServices.ConstructPaginationParams(paginationRequest, userId);

            PaginationResponse<CustomerPaginationModel> paginationResult = new PaginationResponse<CustomerPaginationModel>();

            paginationResult.items = await dBProcedureRepository.PaginateCustomers(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.FirstOrDefault().Total : 0;

            var paginateItemsCount = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                paginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = paginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                paginationResult.items = list.AsEnumerable();
            }

            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] ICustomerHangfireServices customerHangfireServices,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            CustomerPaginationRequest paginationRequest)
        {

            var userId = _authServices.GetUserId();

            var parameters = customerHangfireServices.ConstructPaginationParams(paginationRequest, userId);

            return await dBProcedureRepository.GetPaginateCustomersCount(parameters);
        }


        [HttpPost]
        [Route("sync_to_po")]
        public async Task<ActionResult<bool>> SyncToPowerOffice()
        {
            await syncAllUnSyncedToPO();
            return true;
        }

        [HttpPost]
        [Route("have_active_booking")]
        public async Task<ActionResult<bool>> HaveActiveBooking(ModuleHaveBookingRequest request)
        {
            return await _bookingServices.HaveActiveBooking((int)ModuleIdConstants.CUSTOMER, request.CustomerId, 0, request.ZipCode);
        }

        [HttpPost]
        [Route("cancel_active_booking/{id}")]
        public async Task<ActionResult<bool>> CancelActiveBooking(int id)
        {
            return await _bookingServices.CancelActiveBooking((int)ModuleIdConstants.CUSTOMER, id);
        }

        private async Task syncAllUnSyncedToPO()
        {
            var contacts = await _dBRepository.GetMultiple(x => string.IsNullOrEmpty(x.External_Id));
            foreach (var obj in contacts)
            {
                try
                {
                    var newObj = await _syncForIntegrations.On_CustomerCreate(obj);
                    await _dBRepository.Update(newObj, new Dictionary<string, object>());
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"syncAllUnSyncedToPO() - {obj.Name ?? ""} : " + ex.ToString());
                }
            }
        }


        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (!await canDeleteCustomer(obj))
                {
                    throw new Exception("Record cannot be deleted. You can deactivate in stead.");
                }

                await _syncForIntegrations.On_CustomerDelete(obj);
                var result = await _dBRepository.Delete(obj, true);

                await dBProcedureRepository.DeleteCustomerFromPaginationView(obj.Id);

                return result;
            }
            else
            {
                return NotFound();
            }
        }


        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var customers = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in customers)
                {
                    if (!await canDeleteCustomer(obj))
                    {
                        throw new Exception("Record cannot be deleted. You can deactivate in stead.");
                    }
                    await _dBRepository.Delete(obj, true);
                    await dBProcedureRepository.DeleteCustomerFromPaginationView(obj.Id);
                }

                try
                {
                    await _syncForIntegrations.On_CustomerDelete(customers.ToList());
                }
                catch
                {
                    //
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<ProductExportResultModel>> Export(
            [FromServices] ICustomerHangfireServices customerHangfireServices,
            CustomerPaginationRequest paginationRequest)
        {
            var userId = _authServices.GetUserId();

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var lang = _authServices.GetSystemLang();
            //
            return await customerHangfireServices.ExportCustomersAsXlsx(_authServices.GetDbName(), userId, paginationRequest, lang);

        }

        [HttpGet]
        [Route("read_all_cities")]
        public async Task<ActionResult<IEnumerable<string>>> GetUniqueCities()
        {
            var cities = await _dBRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCity>(x => !string.IsNullOrEmpty(x.City));
            
            var uniqueCities = cities
                .Select(x => x.City.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToList();
                
            return uniqueCities;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel(bool importOnlyNew)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        await _customerServices.ImportCustomers(fullPath, importOnlyNew);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(BulkUpdateOnProperty bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0 && !string.IsNullOrEmpty(bulkUpdate.PropertyKey))
            {
                var updateableRecords = await _dBRepository.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Count() > 0)
                {
                    var userId = _authServices.GetUserId();
                    foreach (var model in updateableRecords)
                    {
                        var oldObj = CommonHelper.Clone(model);
                        if (bulkUpdate.PropertyKey == "ResponsibleId".ToLower()) oldObj.ResponsibleId = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "SecondaryResponsibleId".ToLower()) oldObj.SecondaryResponsibleId = bulkUpdate.PropertyIntValue;

                        oldObj.UpdatedAt = DateTime.Now;
                        oldObj.UpdatedBy = _authServices.GetUserId();

                        var newObj = await _dBRepository.Update(oldObj);
                    }
                }
                return true;
            }
            return false;
        }

        [HttpPost]
        [Route("send_sms_to_customers")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            if (model.ids != null && model.ids.Any())
            {
                var objs = await _dBRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPhone>(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Any())
                {
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        if (!string.IsNullOrEmpty(obj.Phone))
                        {

                            // smsModel.SmsContent = defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, )

                            var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.Phone}" };
                            // smsModel.SmsContent = model.Body;
                            smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.CUSTOMER, obj.Id);
                            smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                            smsModel.RecordId = obj.Id;
                            smsModel.ScheduleType = model.ScheduleType;
                            smsModel.SendAfterHours = model.SendAfterHours;
                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                            smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Any())
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("copy_prices_from_another_customer/{dest_customer_id}/{source_customer_id}")]
        public async Task<ActionResult<Customer>> CopyPricesFromAnotherCustomer(
            [FromServices] IDBRepository<CustomerFixedPricing> customerFixedPricingRepo,
            [FromServices] IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepo,
            int dest_customer_id, int source_customer_id)
        {
            var destCustomer = await _dBRepository.GetById(dest_customer_id);
            var sourceCustomer = await _dBRepository.GetById(source_customer_id);

            bool updateCustomer = false;

            var fixedPrices = await customerFixedPricingRepo.GetMultiple(x => x.CustomerId == source_customer_id);
            if (fixedPrices.Any())
            {
                var destCustomerFixedPrices = await customerFixedPricingRepo.GetMultiple(x => x.CustomerId == dest_customer_id);
                if (destCustomerFixedPrices.Any())
                {
                    //remove the old records
                    foreach (var item in destCustomerFixedPrices)
                    {
                        await customerFixedPricingRepo.Delete(item);
                    }
                }

                //copy from source to dest
                foreach (var item in fixedPrices)
                {
                    var clonedObj = CommonHelper.Clone(item);
                    clonedObj.Id = 0;
                    clonedObj.CustomerId = dest_customer_id;
                    await customerFixedPricingRepo.Add(clonedObj);
                }

                // update order
                if (destCustomer != null && sourceCustomer != null)
                {
                    destCustomer.HasFixedPrice = sourceCustomer.HasFixedPrice;
                    updateCustomer = true;
                }
            }

            var discountAndEarnings = await customerEarningAndDiscountRepo.GetMultiple(x => x.CustomerId == source_customer_id);
            if (discountAndEarnings.Any())
            {
                var destCustomerEarningAndDiscounts = await customerEarningAndDiscountRepo.GetMultiple(x => x.CustomerId == dest_customer_id);
                if (destCustomerEarningAndDiscounts.Any())
                {
                    //remove the old records
                    foreach (var item in destCustomerEarningAndDiscounts)
                    {
                        await customerEarningAndDiscountRepo.Delete(item);
                    }
                }

                //copy from source to dest
                foreach (var item in discountAndEarnings)
                {
                    var clonedObj = CommonHelper.Clone(item);
                    clonedObj.Id = 0;
                    clonedObj.CustomerId = dest_customer_id;
                    await customerEarningAndDiscountRepo.Add(clonedObj);
                }

                // update order
                if (destCustomer != null && sourceCustomer != null)
                {
                    destCustomer.IsHourlyBased = sourceCustomer.IsHourlyBased;
                    updateCustomer = true;
                }
            }
            if (updateCustomer)
            {
                await _dBRepository.Update(destCustomer);
            }
            return destCustomer;
        }

        private async Task<bool> canDeleteCustomer(Customer customer)
        {
            /* Can be replaced with this SP query 
             * With Records AS(SELECT
	            (Select COUNT(Id) FROM [Urdal].[dbo].[Order] WHERE CustomerId = 56) As TotalOrderCustomers,
	            (Select COUNT(Id) FROM [Urdal].[dbo].[CustomerBuilding] WHERE Customer_Id = 56) As TotalBuildingCustomers,
	            (Select COUNT(Id) FROM [Urdal].[dbo].[Equipment] WHERE Customer_Id = 56) As TotalEquipmentCustomers
            )
            Select
	            (TotalBuildingCustomers + TotalEquipmentCustomers + TotalOrderCustomers) As Total
            From Records

            -*/
            var orders = await _ordersRepository.GetSingle(x => x.CustomerId == customer.Id);
            if (orders != null)
            {
                return false;
            }

            var buildings = await _buildingsRepository.GetSingle(x => x.Customer_Id == customer.Id && x.Building_Id != 0);
            if (buildings != null)
            {
                return false;
            }

            var equipments = await _equipmentsRepository.GetSingle(x => x.Customer_Id == customer.Id);
            if (equipments != null)
            {
                return false;
            }

            var productSupplierCount = await _productSupplierRepository.GetTotalCount(x =>x.SupplierId == customer.Id);
            if(productSupplierCount > 0)
            {
                throw new Exception("Supplier is used in products as supplier.");
            }

            var supplierOrdersCount = await _warehouseOrdersRepository.GetTotalCount(x => x.SupplierId != 0 && x.SupplierId == customer.Id);
            if(supplierOrdersCount > 0)
            {
                throw new Exception("Supplier is used on supplier order.");
            }

            return true;
        }

        private async Task addHistoryWithCommnets(AddHistoryForCustomer obj)
        {
            CustomerHistory cstomerHistory = new CustomerHistory();
            cstomerHistory.CustomerId = obj.CustomerId;
            cstomerHistory.Comments = obj.Comments;
            cstomerHistory.Content = obj.Content;
            cstomerHistory.Type = obj.Type;
            cstomerHistory.MailSentId = obj.MailSentId;
            cstomerHistory.CreatedOn = DateTime.Now;
            cstomerHistory.CreatedBy = _authServices.GetUserId();
            await _customerHistoryRepository.Add(cstomerHistory);
        }

        private async Task AddCustomerHistory(int customerId, string type)
        {
            CustomerHistory cstomerHistory = new CustomerHistory();
            cstomerHistory.CustomerId = customerId;
            cstomerHistory.Type = type;
            if (type == Constants.CUSTOMER_CREATED) cstomerHistory.Comments = "customer.customerCreated";
            else if (type == Constants.CUSTOMER_UPDATED) cstomerHistory.Comments = "customer.customerUpdated";
            cstomerHistory.CreatedOn = DateTime.Now;
            cstomerHistory.CreatedBy = _authServices.GetUserId();
            await _customerHistoryRepository.Add(cstomerHistory);
        }

        private async Task bulkAddHistoryWithCommnets(BulkAddHistoryForLeadOrCustomer obj)
        {
            if (obj != null && obj.RecordData != null)
            {
                foreach (var item in obj.RecordData)
                {
                    CustomerHistory cstomerHistory = new CustomerHistory();
                    cstomerHistory.MailSentId = item.Key; // mailsentid
                    cstomerHistory.Comments = obj.Comments;
                    cstomerHistory.Content = obj.Content;
                    cstomerHistory.Type = obj.Type;
                    cstomerHistory.CustomerId = item.Value; // customerid
                    cstomerHistory.CreatedOn = DateTime.Now;
                    cstomerHistory.CreatedBy = _authServices.GetUserId();
                    await _customerHistoryRepository.Add(cstomerHistory);
                }
            }
        }

        private async Task findCustomerAddressAndMakeItAsDefault(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.Address))
            {
                // sync customer address to customer's default address
                var custoemrAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);

                if (custoemrAddresses != null && custoemrAddresses.Any())
                {
                    var matchingCustomerAddress = custoemrAddresses.FirstOrDefault(x => !string.IsNullOrEmpty(x.Address1) && x.Address1.ToLower().Trim() == customer.Address.ToLower().Trim());
                    if (matchingCustomerAddress != null)
                    {
                        foreach (var address in custoemrAddresses)
                        {
                            address.IsDefault = address.Id == matchingCustomerAddress.Id;

                            await _customerAddressRepository.Update(address);
                        }
                    }
                }
            }
        }
    }
}
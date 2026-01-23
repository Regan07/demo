using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using OfficeOpenXml;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<AutoGenerateNumber> _autoGenerateNumberRepository;
        private readonly IDBRepository<CustomerBuilding> _customerBuildingsRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ChangeLog> _changeLogRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriortyRepository;
        private readonly IDBRepository<DiscountGroup> _productDiscountEarningRepository;
        private readonly IDBRepository<HourWorktypeDiscountEarning> _hourDiscountEarningRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly IDBRepository<ListConfiguration> _listConfigurationRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IAuthServices _authServices;
        private readonly ICustomerHangfireServices _customerHangfireServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        public CustomerService(IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CustomerBuilding> customerBuildingsRepository,
            IDBRepository<CustomerPriority> customerPriortyRepository,
            IDBRepository<AutoGenerateNumber> autoGenerateNumberRepository,
            IDBRepository<User> userRepository,
            IDBRepository<ChangeLog> changeLogRepository,
            ISyncForIntegrations syncForIntegrations,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<Contact> contactRepository,
            IDBRepository<DiscountGroup> productDiscountEarningRepository,
            IDBRepository<HourWorktypeDiscountEarning> hourDiscountEarningRepository,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository,
            IDBRepository<ListConfiguration> listConfigurationRepository,
            IAuthServices authServices,
            ICustomerHangfireServices customerHangfireServices,
            IDBProcedureRepository dBProcedureRepository)
        {
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _buildingsRepository = buildingsRepository;
            _translationRepository = translationRepository;
            _customerBuildingsRepository = customerBuildingsRepository;
            _syncForIntegrations = syncForIntegrations;
            _customerPriortyRepository = customerPriortyRepository;
            _userRepository = userRepository;
            _changeLogRepository = changeLogRepository;
            _autoGenerateNumberRepository = autoGenerateNumberRepository;
            _contactRepository = contactRepository;
            _productDiscountEarningRepository = productDiscountEarningRepository;
            _hourDiscountEarningRepository = hourDiscountEarningRepository;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _listConfigurationRepository = listConfigurationRepository;
            _sharePointFolderServices = sharePointFolderServices;
            _authServices = authServices;
            _customerHangfireServices = customerHangfireServices;
            _dBProcedureRepository = dBProcedureRepository;
        }

        public async Task<Customer> CreateAsync(Customer obj, bool isFromImport = false, bool createBuiliding = false, bool dontTriggerBackgroundActions = false, bool from2WaySync = false) 
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj = await AssignCustomerAndSupplierNumbers(obj);
            }
            else
            {
                // Ensure Supplier_Number is also set if Custom_Number is provided
                if (obj.Supplier_Number == null || obj.Supplier_Number == 0)
                {
                    obj.Supplier_Number = obj.Custom_Number;
                }
            }

            var userId = _authServices.GetUserId();

            obj.CreatedAt = DateTime.Now;
            obj.CreatedBy = userId;
            obj.UpdatedAt = DateTime.Now;
            obj.UpdatedBy = userId;

            var newObj = await _customerRepository.Add(obj, dontTriggerBackgroundActions);

            createBuiliding = createBuiliding || newObj.CustomerType == "private" || newObj.IsPrivateCustomer == true; // #25291

            await CreateMainAddressAndFacilityAddress(newObj, createBuiliding, dontTriggerBackgroundActions);

            if(!from2WaySync)
            {
                // sync to integrations
                newObj = await _syncForIntegrations.On_CustomerCreate(newObj);
            }

            // check if custoemr has type set then check and set earning and discounts
            if (newObj.Priority != null && newObj.Priority > 0)
            {
                newObj.GlobalSettingForMarginAndDiscount = true;
                await AddEarningAndDiscountsOfCustomerType(newObj.Id, newObj.Priority ?? 0);
            }

            if(!isFromImport)
            {
                newObj = await _sharePointFolderServices.SyncCustomerFolder(newObj);
            }

            newObj.Phone = CommonHelper.RemoveEmptySpacesFromPhone(newObj.Phone);
            
            newObj = await _customerRepository.Update(newObj);
            
            //
            await UpdateLastCustomerNumberOnAutoGenerateNumberTable(newObj.Custom_Number ?? 0);

            // If the customer is a private customer, create/update private contact and store reference
            if (newObj.IsPrivateCustomer == true)
            {
                newObj = await SyncPrivateCustomerContact(newObj);
            }

            return await _customerRepository.GetById(newObj.Id);
        }

        public async Task CreateMainAddressAndFacilityAddress(Customer customer, bool createBuiliding = false, bool dontTriggerBackgroundActions = false)
        {
            if (!string.IsNullOrEmpty(customer.Address))
            {
                //need to add main address
                CustomerAddress customerAddress = new CustomerAddress();
                customerAddress.Address1 = customer.Address;
                customerAddress.PostCode = customer.PostCode;
                customerAddress.City = customer.City;
                customerAddress.Country = customer.Country;
                customerAddress.IsMain = true;
                customerAddress.IsDefault = true;
                customerAddress.Customer_Id = customer.Id;
                customerAddress.UniMicro_Id = customer.UniMicro_Id;
                customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                customerAddress = await _customerAddressRepository.Add(customerAddress, dontTriggerBackgroundActions);

                if (createBuiliding)
                {
                    //need to add main address as facility address   // this is not needed anymore
                    Building building = new Building
                    {
                        Address = customerAddress.Address1,
                        City = customerAddress.City,
                        Zip = customerAddress.PostCode,
                        CustomerAddressId = customerAddress.Id
                    };
                    building = await _buildingsRepository.Add(building, dontTriggerBackgroundActions);

                    CustomerBuilding customerBuilding = new CustomerBuilding
                    {
                        Customer_Id = customer.Id,
                        Building_Id = building.Id,
                        IsMainBuilding = true
                    };
                    await _customerBuildingsRepository.Add(customerBuilding, dontTriggerBackgroundActions);
                }
            }
        }


        public async Task ImportCustomers(string filePath, bool importOnlyNew)
        {
            var dbName = _authServices.GetDbName();
            var customers = await _customerHangfireServices.ExtractDataFromXlsx(dbName, filePath);
            
            await importCustomers(customers, importOnlyNew);
        }
        public async Task Hangfire_InsertChangeLogAndRunProcedureToUpdateCustomerPaginationView(List<int> customerIds)
        {
            if (customerIds == null || customerIds.Count == 0)
            {
                var allEqs = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                if (allEqs != null)
                {
                    customerIds = allEqs.Select(x => x.Id).ToList();
                }
            }

            if (customerIds != null && customerIds.Any())
            {
                foreach (var id in customerIds)
                {
                    ChangeLog changeLog = new ChangeLog();
                    changeLog.PrimaryKeyValue = id;
                    changeLog.TableName = "Customer";
                    changeLog.OperationType = 'U';
                    changeLog.ChangeTimestamp = DateTime.Now;
                    changeLog.Processed = false;
                    changeLog.Purpose = "customer_pagination";
                    await _changeLogRepository.Add(changeLog);
                }

                await _dBProcedureRepository.UpdateCustomerPaginationView();
            }
        }

        private async Task importCustomers(List<CustomerPaginationModel> customers, bool importOnlyNew)
        {
            var userId = _authServices.GetUserId();
            var lastCustomNumber = await GetNextCustomerNumber();
            var existingCustomers = await _customerRepository.GetAll();
            var allUsers = await _userRepository.GetAll();
            
            var allPriorites = await _customerPriortyRepository.GetAll();
            var allPrioritesList = allPriorites.ToList();

            // 
            bool dontTriggerBackgroundActions = true;
            var importedRecords = new List<ImportedCustomerWithAddress>();

            foreach (var item in customers)
            {
                try
                {
                    var existingObj = existingCustomers.FirstOrDefault(x => x.Id == item.Id);

                    if (importOnlyNew && existingObj != null) continue; // Skip this existing customer when importing only new!

                    if (existingObj == null) existingObj = new Customer();

                    existingObj.Name = item.Name;
                    existingObj.OrganizationNumber = item.OrganizationNumber;

                    if (existingObj.Custom_Number != null && existingObj.Custom_Number > 0)
                    {

                    }
                    else
                    {
                        if (item.Id == 0 && (item.Custom_Number == null || item.Custom_Number == 0))
                        {
                            item.Custom_Number = lastCustomNumber;
                            item.Supplier_Number = lastCustomNumber;
                            lastCustomNumber++;
                        }
                        existingObj.Custom_Number = item.Custom_Number;
                    }

                    existingObj.ResponsibleId = item.ResponsibleId;
                    existingObj.SecondaryResponsibleId = item.SecondaryResponsibleId;

                    existingObj.Agreement_Number = item.Agreement_Number;

                    existingObj.Industry = item.Industry;

                    existingObj.Phone_Dialcode = string.IsNullOrEmpty(item.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : item.Phone_Dialcode;
                    var phone = item.Phone;
                    if (string.IsNullOrEmpty(phone))
                    {
                        existingObj.Phone = string.Empty;
                    }
                    else
                    {
                        if (CommonHelper.IsValidMobileNumber(phone))
                        {
                            existingObj.Phone = item.Phone;
                        }
                    }

                    existingObj.Email = item.Email;
                    existingObj.Invoice_Email = item.Invoice_Email;
                    existingObj.Website = item.Website;
                    existingObj.Company_Id = item.Company_Id;

                    existingObj.PaymentMethod = item.PaymentMethod;
                    existingObj.PaymentMethod1 = item.PaymentMethod1;
                    existingObj.PaymentTerm = item.PaymentTerm;
                    existingObj.CurrencyId = item.CurrencyId;

                    existingObj.Description = item.Description;
                    existingObj.Hours_Discount_Rate = item.Hours_Discount_Rate;

                    existingObj.IsCustomer = item.IsCustomer;
                    existingObj.IsSupplier = item.IsSupplier;
                    existingObj.IsPrivateCustomer = item.IsPrivateCustomer;

                    existingObj.IsActive = item.IsActive;
                    existingObj.IsFavourite = item.IsFavourite;
                    existingObj.IsBlacklisted = item.IsBlacklisted;
                    existingObj.CustomerClub = item.CustomerClub;

                    existingObj.Address = item.Address;
                    existingObj.PostCode = item.PostCode;
                    existingObj.City = item.City;
                    existingObj.Country = item.Country;

                    existingObj.LastServiceDate = item.LastServiceDate;
                    existingObj.NextServiceDate = item.NextServiceDate;


                    existingObj.SaleTypeId = item.SaleTypeId;
                    existingObj.Priority = item.Priority;
                    existingObj.Customer_Industry = item.Customer_Industry;
                    existingObj.ShipmentId = item.ShipmentId;

                    existingObj.State = item.State;
                    existingObj.Language = item.Language;
                    existingObj.RentalInvoicePeriod = item.RentalInvoicePeriod;
                    existingObj.NoOfEmployees = item.NoOfEmployees;

                    existingObj.Location = item.Location;
                    existingObj.Leadtime = item.Leadtime;

                    existingObj.CustomerType = Constants.CUSTOMER_BUSINESS;

                    // #26540 - fix
                    if (existingObj.IsPrivateCustomer != null && existingObj.IsPrivateCustomer == true)
                    {
                        existingObj.CustomerType = Constants.CUSTOMER_PRIVATE;
                    }

                    if (existingObj.Id == 0)
                    {
                        existingObj = await CreateAsync(existingObj, isFromImport: true, createBuiliding: true, dontTriggerBackgroundActions);
                    }
                    else
                    {
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = userId;

                        existingObj = await _customerRepository.Update(existingObj, dontTriggerBackgroundActions);
                    }
                    ////sync to integrations
                    //try
                    //{
                    //    await _syncForIntegrations.On_CustomerUpdate(existingObj, dontTriggerBackgroundActions);
                    //}
                    //catch 
                    //{
                    //}

                    // customerIds.Add(existingObj.Id);
                    var _address = await _customerAddressRepository.GetSingle(x => x.Address1 == item.Address && x.PostCode == item.PostCode && x.Customer_Id == existingObj.Id);

                    _address ??= new CustomerAddress();

                    _address.Address1 = item.Address;
                    _address.Address2 = string.Empty;
                    _address.PostCode = item.PostCode;
                    _address.City = item.City;
                    _address.Country = item.Country;
                    _address.Customer_Id = existingObj.Id;
                    if (_address.Id == 0)
                    {
                        _address.Type = 1;
                        _address = await _customerAddressRepository.Add(_address, dontTriggerBackgroundActions);

                    }
                    else
                    {
                        _address = await _customerAddressRepository.Update(_address, dontTriggerBackgroundActions);
                    }

                    var importedRecord = new ImportedCustomerWithAddress()
                    {
                        Customer = existingObj,
                        CustomerAddress = _address
                    };

                    importedRecords.Add(importedRecord);
                    
                    // //sync to integrations
                    // try
                    // {
                    //     await _syncForIntegrations.On_CustomerAddressUpdate(existingObj, _address, dontTriggerBackgroundActions);
                    // }
                    // catch { }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            await SyncCustomerFoldersAndErp(importedRecords, dontTriggerBackgroundActions);
        }

        private async Task SyncCustomerFoldersAndErp (List<ImportedCustomerWithAddress> importedRecords, bool dontTriggerBackgroundActions)
        {
            if (importedRecords != null && importedRecords.Any())
            {
                // sync pagaintion view
                var customerIds = importedRecords.Select(x => x.Customer.Id).ToList();
                await Hangfire_InsertChangeLogAndRunProcedureToUpdateCustomerPaginationView(customerIds);
                bool syncToSharepointAndErp = false;
                if (syncToSharepointAndErp)
                {
                    foreach (var record in importedRecords)
                    {
                        try
                        {
                            await _sharePointFolderServices.SyncCustomerFolder(record.Customer);
                        }
                        catch { }
                        try
                        {
                            await _syncForIntegrations.On_CustomerUpdate(record.Customer, dontTriggerBackgroundActions);
                        }
                        catch { }

                        try
                        {
                            await _syncForIntegrations.On_CustomerAddressUpdate(record.Customer, record.CustomerAddress, dontTriggerBackgroundActions);
                        }
                        catch { }

                    }
                }

            }
        }

        public async Task<int> GetNextCustomerNumber()
        {
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            var domain = _authServices.GetDomain();
            IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords = null;
            if (domain == "holtenmontasje_no")
            {
                allRecords = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>(x => (
                                                                                                                                        (x.IsCustomer != null && x.IsCustomer == true) || 
                                                                                                                                        (x.IsPrivateCustomer != null && x.IsPrivateCustomer == true)
                                                                                                                                    )
                                                                                                                                    && (x.IsSupplier == null || x.IsSupplier == false));
            }
            else
            {
                allRecords = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
            }
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
            return CustomerHelper.GetNextCustomerNumber(domain, enabledIntegrations, allRecords, autoGenerateNumberObj);
        }

        public async Task<Customer> AssignCustomerAndSupplierNumbers(Customer customer)
        {
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            var domain = _authServices.GetDomain();
            IEnumerable<DTO_CustomerSimplifiedModelWithCustomNumber> allRecords = null;
            if (domain == "holtenmontasje_no")
            {
                allRecords = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>(x => (
                                                                                                                                        (x.IsCustomer != null && x.IsCustomer == true) || 
                                                                                                                                        (x.IsPrivateCustomer != null && x.IsPrivateCustomer == true)
                                                                                                                                    )
                                                                                                                                    && (x.IsSupplier == null || x.IsSupplier == false));
            }
            else
            {
                allRecords = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
            }
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
            return CustomerHelper.AssignCustomerAndSupplierNumbers(customer, domain, enabledIntegrations, allRecords, autoGenerateNumberObj);
        }

        public async Task<AutoGenerateNumber> UpdateLastCustomerNumberOnAutoGenerateNumberTable(int customerNumber)
        {
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);

            if (autoGenerateNumberObj == null) autoGenerateNumberObj = new AutoGenerateNumber() { LastUsedCustomerNumber = 0 };

            autoGenerateNumberObj.LastUsedCustomerNumber = customerNumber;

            if (autoGenerateNumberObj.Id == 0)
            {
                autoGenerateNumberObj = await _autoGenerateNumberRepository.Add(autoGenerateNumberObj);
            }
            else
            {
                autoGenerateNumberObj = await _autoGenerateNumberRepository.Update(autoGenerateNumberObj);
            }

            return autoGenerateNumberObj;
        }

        public async Task<Customer> SyncPrivateCustomerContact(Customer customer)
        {
            if (customer == null) return customer;
            if (customer.IsPrivateCustomer == null || customer.IsPrivateCustomer == false) return customer;

            Contact contact = null;

            if (customer.PrivateContactId != null && customer.PrivateContactId > 0)
            {
                contact = await _contactRepository.GetById(customer.PrivateContactId ?? 0);
            }

            string firstName = string.Empty;
            string lastName = string.Empty;
            CommonHelper.GetFirstAndLastNameFromName(customer.Name, out firstName, out lastName);

            if (contact == null)
            {
                contact = new Contact();
                contact.Customer_Id = customer.Id;
                contact.FirstName = firstName;
                contact.LastName = lastName;
                contact.Email = customer.Email;
                contact.Phone_Dialcode = customer.Phone_Dialcode;
                contact.Telephone = customer.Phone;
                contact.MobilePhone = customer.Phone;
                contact.IsActive = true;
                contact.IsMain = true;
                contact = await _contactRepository.Add(contact);

            }
            else
            {
                // Only update a limited set of fields on an existing private contact
                contact.FirstName = firstName;
                contact.LastName = lastName;
                contact.MobilePhone = customer.Phone;
                contact.Telephone = customer.Phone;
                contact.Phone_Dialcode = customer.Phone_Dialcode;
                contact.Email = customer.Email;
                contact.IsActive = true;
                contact = await _contactRepository.Update(contact);
            }

            // store the newly created contact id on customer
            customer.PrivateContactId = contact.Id;
            customer = await _customerRepository.Update(customer);

            return customer;
        }

        public void UpdateDiscountAndEarning(string moduleType)
        {
            var dbName = _authServices.GetDbName();
            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => _customerHangfireServices.UpdateDiscountAndEarningWithHangfire(dbName, moduleType)),
                new Hangfire.States.EnqueuedState("critical")
            );
        }

        

        //public async Task UpdateDiscountAndEarning(List<ProdcutHourDiscountEarningCommonModel> listOfItems, string moduleType)
        //{
        //    var allCustomers = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPriority>(x => x.Priority > 0 && x.GlobalSettingForMarginAndDiscount == true);
        //    var allCustomerEarningAndDiscounts = await _customerEarningAndDiscountRepository.GetAll();
        //    List<CustomerEearningAndDiscount> listToUpdate = new List<CustomerEearningAndDiscount>();
        //    foreach (var discountAndEarning in listOfItems)
        //    {
        //        var customerIdsWithCustomerTypesSelected = allCustomers.Where(x => x.Priority == discountAndEarning.CustomerPriority_Id).Select(x => x.Id);
        //        if (customerIdsWithCustomerTypesSelected != null && customerIdsWithCustomerTypesSelected.Any())
        //        {
        //            var earningAndDiscountByCustomerType = allCustomerEarningAndDiscounts.Where(x => customerIdsWithCustomerTypesSelected.Contains(x.CustomerId) && (x.ModuleType == moduleType));
        //            if (earningAndDiscountByCustomerType != null && earningAndDiscountByCustomerType.Any())
        //            {
        //                var discountsList = earningAndDiscountByCustomerType.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
        //                foreach (var discountItem in discountsList)
        //                {
        //                    if(!string.IsNullOrEmpty(discountItem.GroupIds))
        //                    {
        //                        if (discountItem.PercentageValue != discountAndEarning.Discount)
        //                        {
        //                            var listOfGroupIds = JsonConvert.DeserializeObject<List<int>>(discountItem.GroupIds);
        //                            var isGroupIdExists = false;
        //                            if (moduleType == Constants.PRODUCT)
        //                            {
        //                                isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Group_Id);
        //                            }
        //                            else if (moduleType == Constants.HOUR)
        //                            {
        //                                isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Worktype_Id);
        //                            }
        //                            if (isGroupIdExists)
        //                            {
        //                                discountItem.PercentageValue = discountAndEarning.Discount;
        //                            }
        //                            listToUpdate.Add(discountItem);
        //                        }
        //                    }
        //                }

        //                var earningsList= earningAndDiscountByCustomerType.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);
        //                foreach (var earningItem in earningsList)
        //                {
        //                    if(!string.IsNullOrEmpty(earningItem.GroupIds))
        //                    {
        //                        if (earningItem.PercentageValue != discountAndEarning.Margin)
        //                        {
        //                            var listOfGroupIds = JsonConvert.DeserializeObject<List<int>>(earningItem.GroupIds);
        //                            var isGroupIdExists = false;
        //                            if (moduleType == Constants.PRODUCT)
        //                            {
        //                                isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Group_Id);
        //                            }
        //                            else if (moduleType == Constants.HOUR)
        //                            {
        //                                isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Worktype_Id);
        //                            }
        //                            if (isGroupIdExists)
        //                            {
        //                                earningItem.PercentageValue = discountAndEarning.Margin;
        //                            }
        //                            listToUpdate.Add(earningItem);
        //                        }
        //                    }

        //                }
        //            }
        //            else
        //            {
        //                //if nothing is found then add the new records


        //            }
        //        }
        //    }
        //    if (listToUpdate != null && listToUpdate.Count > 0)
        //    {
        //        await _customerEarningAndDiscountRepository.UpdateMultiple(listToUpdate, new Dictionary<string, object>());
        //    }
        //}

        public async Task ClearCustomerEarningAndMarginAndCopyFromGlobal(Customer customer)
        {
            //clean the values first
            await _customerEarningAndDiscountRepository.DeleteMultiple(x => x.CustomerId == customer.Id);

            //then add the values from settings
            await AddEarningAndDiscountsOfCustomerType(customer.Id, customer.Priority ?? 0);
        }

        private async Task AddEarningAndDiscountsOfCustomerType(int customerId, int customerType) // priority
        {
            var allProductDiscountAndEarningsOfCustomerType = await _productDiscountEarningRepository.GetMultiple(x => x.CustomerPriority_Id == customerType);
            var allHourDiscountAndEarningsOfCustomerType = await _hourDiscountEarningRepository.GetMultiple(x => x.CustomerPriority_Id == customerType);
            List<CustomerEearningAndDiscount> allEarningAndDiscounts = new List<CustomerEearningAndDiscount>();
            // Add product earning and discounts
            if (allProductDiscountAndEarningsOfCustomerType != null && allProductDiscountAndEarningsOfCustomerType.Count() > 0)
            {
                foreach (var productEarningAndDiscount in allProductDiscountAndEarningsOfCustomerType)
                {
                    // add earning
                    if (productEarningAndDiscount.Margin != null && productEarningAndDiscount.Margin >= 0)
                    {
                        CustomerEearningAndDiscount customerEarning = new CustomerEearningAndDiscount();
                        customerEarning.CustomerId = customerId;
                        customerEarning.ModuleType = Constants.PRODUCT;
                        customerEarning.EarningOrDiscountType = Constants.PRICING_MARGIN;
                        customerEarning.PercentageValue = productEarningAndDiscount.Margin;
                        List<int> groupIds = new List<int>();
                        groupIds.Add(productEarningAndDiscount.Group_Id);
                        customerEarning.GroupIds = JsonConvert.SerializeObject(groupIds);
                        allEarningAndDiscounts.Add(customerEarning);
                    }

                    // add discount
                    if (productEarningAndDiscount.Discount != null && productEarningAndDiscount.Discount >= 0)
                    {
                        CustomerEearningAndDiscount customerDiscount = new CustomerEearningAndDiscount();
                        customerDiscount.CustomerId = customerId;
                        customerDiscount.ModuleType = Constants.PRODUCT;
                        customerDiscount.EarningOrDiscountType = Constants.DISCOUNT;
                        customerDiscount.PercentageValue = productEarningAndDiscount.Discount;
                        List<int> groupIds = new List<int>();
                        groupIds.Add(productEarningAndDiscount.Group_Id);
                        customerDiscount.GroupIds = JsonConvert.SerializeObject(groupIds);
                        allEarningAndDiscounts.Add(customerDiscount);
                    }
                }
            }

            //// Add hour earning and discounts
            //if (allHourDiscountAndEarningsOfCustomerType != null && allHourDiscountAndEarningsOfCustomerType.Count() > 0)
            //{
            //    foreach (var hourEarningAndDiscount in allHourDiscountAndEarningsOfCustomerType)
            //    {
            //        // add earning
            //        if (hourEarningAndDiscount.Earning_Percentage != null && hourEarningAndDiscount.Earning_Percentage >= 0)
            //        {
            //            CustomerEearningAndDiscount customerEarning = new CustomerEearningAndDiscount();
            //            customerEarning.CustomerId = customerId;
            //            customerEarning.ModuleType = Constants.HOUR;
            //            customerEarning.EarningOrDiscountType = Constants.PRICING_MARGIN;
            //            customerEarning.PercentageValue = hourEarningAndDiscount.Earning_Percentage;
            //            List<int> groupIds = new List<int>();
            //            groupIds.Add(hourEarningAndDiscount.Worktype_Id);
            //            customerEarning.GroupIds = JsonConvert.SerializeObject(groupIds);
            //            allEarningAndDiscounts.Add(customerEarning);
            //        }

            //        // add discount
            //        if (hourEarningAndDiscount.Discount >= 0)
            //        {
            //            CustomerEearningAndDiscount customerDiscount = new CustomerEearningAndDiscount();
            //            customerDiscount.CustomerId = customerId;
            //            customerDiscount.ModuleType = Constants.HOUR;
            //            customerDiscount.EarningOrDiscountType = Constants.DISCOUNT;
            //            customerDiscount.PercentageValue = hourEarningAndDiscount.Discount;
            //            List<int> groupIds = new List<int>();
            //            groupIds.Add(hourEarningAndDiscount.Worktype_Id);
            //            customerDiscount.GroupIds = JsonConvert.SerializeObject(groupIds);
            //            allEarningAndDiscounts.Add(customerDiscount);
            //        }
            //    }
            //}

            if (allEarningAndDiscounts != null && allEarningAndDiscounts.Count > 0)
            {
                var isAdded = await _customerEarningAndDiscountRepository.AddMultiple(allEarningAndDiscounts);
            }
        }
    }
}

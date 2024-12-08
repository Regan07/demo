using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.DAL.ViewModels;

namespace Avalia.Urdal.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CustomerBuilding> _customerBuildingsRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<DiscountGroup> _productDiscountEarningRepository;
        private readonly IDBRepository<HourWorktypeDiscountEarning> _hourDiscountEarningRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IAuthServices _authServices;
        private readonly ICustomerHangfireServices _customerHangfireServices;

        public CustomerService(IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CustomerBuilding> customerBuildingsRepository,
            ISyncForIntegrations syncForIntegrations,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<Contact> contactRepository,
            IDBRepository<DiscountGroup> productDiscountEarningRepository,
            IDBRepository<HourWorktypeDiscountEarning> hourDiscountEarningRepository,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository,
            IAuthServices authServices,
            ICustomerHangfireServices customerHangfireServices)
        {
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _buildingsRepository = buildingsRepository;
            _translationRepository = translationRepository;
            _customerBuildingsRepository = customerBuildingsRepository;
            _syncForIntegrations = syncForIntegrations;
            _contactRepository = contactRepository;
            _productDiscountEarningRepository = productDiscountEarningRepository;
            _hourDiscountEarningRepository = hourDiscountEarningRepository;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _sharePointFolderServices = sharePointFolderServices;
            _authServices = authServices;
            _customerHangfireServices = customerHangfireServices;
        }

        public async Task<Customer> CreateAsync(Customer obj, bool isFromImport = false, bool createBuiliding = false)
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj.Custom_Number = await GetNextCustomerNumber();
            }

            var userId = _authServices.GetUserId();

            obj.CreatedAt = DateTime.Now;
            obj.CreatedBy = userId;
            obj.UpdatedAt = DateTime.Now;
            obj.UpdatedBy = userId;

            var newObj = await _customerRepository.Add(obj);

            // sync to integrations
            newObj = await _syncForIntegrations.On_CustomerCreate(newObj);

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

            newObj = await _customerRepository.Update(newObj);

            await CreateMainAddressAndFacilityAddress(newObj, createBuiliding);

            //if the customer is a private customer, create a contact for the customer with same name as mentioned in the task #19528
            if (newObj.IsPrivateCustomer != null && (bool)newObj.IsPrivateCustomer)
            {
                Contact contact = new Contact();
                contact.Customer_Id = newObj.Id;

                string firstName = string.Empty;
                string lastName = string.Empty;
                CommonHelper.GetFirstAndLastNameFromName(newObj.Name, out firstName, out lastName);
                contact.FirstName = firstName;
                contact.LastName = lastName;
                contact.Email = newObj.Email;
                contact.Phone_Dialcode = newObj.Phone_Dialcode;
                contact.Telephone = newObj.Phone;
                contact.MobilePhone = newObj.Phone;
                contact.IsActive = true;
                contact.IsMain = true;
                await _contactRepository.Add(contact);
            }

            return await _customerRepository.GetById(newObj.Id);
        }

        public async Task CreateMainAddressAndFacilityAddress(Customer customer, bool createBuiliding = false)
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
                customerAddress = await _customerAddressRepository.Add(customerAddress);


                //sync to po
                await _syncForIntegrations.On_CustomerAddressUpdate(customer, customerAddress);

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
                    building = await _buildingsRepository.Add(building);

                    CustomerBuilding customerBuilding = new CustomerBuilding
                    {
                        Customer_Id = customer.Id,
                        Building_Id = building.Id,
                        IsMainBuilding = true
                    };
                    await _customerBuildingsRepository.Add(customerBuilding);
                }
            }
        }

        public async Task<string> ExportCustomers(IEnumerable<CustomerPaginationModel> customers, string lang)
        {
            string tempDir = CommonHelper.GetTempFolderPath();

            var allCompanyIds = customers.Select(x => x.Company_Id ?? 0);
            var allCompanies = await _customerRepository.GetMultiple(x => allCompanyIds.Contains(x.Id));

            var translations = await _translationRepository.GetAll();

            string filePath = tempDir + "Kunder_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.name", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumber", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.unimicro.customerNumber", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.agreementNumber", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.category", lang, translations); ;
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.website", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Faktura til";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Faktura e-post";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = "Betalingsmetode";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = "Betalingsbetingelser";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"N{row}"].Value = "Beskrivelse";
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"O{row}"].Value = "Rabatt timer";
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"P{row}"].Value = "Er leverandør";
                worksheet.Cells[$"P{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Q{row}"].Value = "Er kunde";
                worksheet.Cells[$"Q{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"R{row}"].Value = "Er Privatkunde";
                worksheet.Cells[$"R{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"S{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.isActive", lang, translations);
                worksheet.Cells[$"S{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"T{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.employee.address", lang, translations);
                worksheet.Cells[$"T{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"U{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.zip", lang, translations);
                worksheet.Cells[$"U{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"V{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.city", lang, translations);
                worksheet.Cells[$"V{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"W{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.country", lang, translations);
                worksheet.Cells[$"W{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"X{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerClub", lang, translations);
                worksheet.Cells[$"X{row}"].Style.Font.Bold = true;

                foreach (var item in customers)
                {
                    var phoneDialCode = !string.IsNullOrEmpty(item.Phone_Dialcode) ? item.Phone_Dialcode : Constants.DEFAULT_PHONE_DIAL_CODE;
                    var phoneWithDialCode = string.Empty;
                    if (!string.IsNullOrEmpty(item.Phone))
                    {
                        phoneWithDialCode = phoneDialCode + " " + item.Phone;
                    }

                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.Name;
                    worksheet.Cells[$"C{row}"].Value = item.OrganizationNumber ?? String.Empty;
                    worksheet.Cells[$"D{row}"].Value = item.Custom_Number;
                    worksheet.Cells[$"E{row}"].Value = item.Agreement_Number ?? String.Empty;
                    worksheet.Cells[$"F{row}"].Value = item.Industry ?? String.Empty;
                    worksheet.Cells[$"G{row}"].Value = phoneWithDialCode; // item.Phone;
                    worksheet.Cells[$"H{row}"].Value = item.Email;
                    worksheet.Cells[$"I{row}"].Value = item.Website;
                    var companyObj = allCompanies.FirstOrDefault(x => x.Id == item.Company_Id);
                    if (companyObj != null)
                    {
                        worksheet.Cells[$"J{row}"].Value = companyObj.Name; // need to set the invoice to
                    }
                    worksheet.Cells[$"K{row}"].Value = item.Invoice_Email ?? String.Empty;
                    worksheet.Cells[$"L{row}"].Value = item.PaymentMethod;
                    worksheet.Cells[$"M{row}"].Value = item.PaymentTerm;
                    worksheet.Cells[$"N{row}"].Value = item.Description;
                    worksheet.Cells[$"O{row}"].Value = item.Hours_Discount_Rate;
                    worksheet.Cells[$"P{row}"].Value = item.IsSupplier;
                    worksheet.Cells[$"Q{row}"].Value = item.IsCustomer;
                    worksheet.Cells[$"R{row}"].Value = item.IsPrivateCustomer;
                    worksheet.Cells[$"S{row}"].Value = item.IsActive;
                    worksheet.Cells[$"T{row}"].Value = item.Address ?? String.Empty;
                    worksheet.Cells[$"U{row}"].Value = item.PostCode ?? String.Empty;
                    worksheet.Cells[$"V{row}"].Value = item.City ?? String.Empty;
                    worksheet.Cells[$"W{row}"].Value = item.Country ?? string.Empty;
                    worksheet.Cells[$"X{row}"].Value = item.CustomerClub;
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task ImportCustomers(string filePath, bool importOnlyNew)
        {
            var existingCustomers = await _customerRepository.GetAll();

            var customers = ExtractDataFromXlsx(filePath, existingCustomers);
            await importCustomers(customers, existingCustomers, importOnlyNew);
        }

        private List<Customer> ExtractDataFromXlsx(string filePath, IEnumerable<Customer> allCustomers)
        {
            List<Customer> models = new List<Customer>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row


                while (read)
                {
                    row++;
                    string name = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        Customer model = new Customer();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);

                        model.Name = cells[$"B{row}"].Text;

                        model.OrganizationNumber = cells[$"C{row}"].Text;

                        model.Custom_Number = CommonHelper.ParseStringToInt(cells[$"D{row}"].Text);

                        model.Agreement_Number = cells[$"E{row}"].Text;

                        model.Industry = cells[$"F{row}"].Text;

                        var phoneWithDialCode = cells[$"G{row}"].Text;

                       var phoneNumberModel = CommonHelper.SplitPhoneNumber(phoneWithDialCode);

                        if (phoneNumberModel != null)
                        {
                            model.Phone_Dialcode = phoneNumberModel.DialCode;
                            model.Phone = phoneNumberModel.PhoneNumber;

                        } else
                        {
                            model.Phone = phoneWithDialCode;
                        }

                        model.Email = cells[$"H{row}"].Text;

                        model.Website = cells[$"I{row}"].Text;

                        // Customer
                        var companyName = cells[$"J{row}"].Text;
                        if (!string.IsNullOrEmpty(companyName))
                        {
                            var companyObj = allCustomers.FirstOrDefault(x => x.Name == companyName);
                            model.Company_Id = companyObj != null ? companyObj.Id : 0;
                        }

                        model.Invoice_Email = cells[$"K{row}"].Text;

                        model.PaymentMethod = CommonHelper.ParseStringToInt(cells[$"L{row}"].Text);

                        model.PaymentTerm = CommonHelper.ParseStringToInt(cells[$"M{row}"].Text);

                        model.Description = cells[$"N{row}"].Text;

                        model.Hours_Discount_Rate = CommonHelper.ParseStringToDecimal(cells[$"O{row}"].Text);

                        model.IsSupplier = CommonHelper.ParseStringToBoolean(cells[$"P{row}"].Text);

                        model.IsCustomer = CommonHelper.ParseStringToBoolean(cells[$"Q{row}"].Text);

                        model.IsPrivateCustomer = CommonHelper.ParseStringToBoolean(cells[$"R{row}"].Text);

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"S{row}"].Text);

                        model.Address = cells[$"T{row}"].Text;

                        model.PostCode = cells[$"U{row}"].Text;

                        model.City = cells[$"V{row}"].Text;

                        model.Country = cells[$"W{row}"].Text;

                        model.CustomerClub = CommonHelper.ParseStringToBoolean(cells[$"X{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }

        private async Task importCustomers(List<Customer> customers, IEnumerable<Customer> existingCustomers, bool importOnlyNew)
        {
            var lastCustomNumber = await GetNextCustomerNumber();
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
                            lastCustomNumber++;
                        }
                        existingObj.Custom_Number = item.Custom_Number;
                    }

                    existingObj.Agreement_Number = item.Agreement_Number;
                    existingObj.Industry = item.Industry;
                    existingObj.Phone = item.Phone;
                    existingObj.Phone_Dialcode = string.IsNullOrEmpty(item.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : existingObj.Phone_Dialcode;
                    existingObj.Email = item.Email;
                    existingObj.Invoice_Email = item.Invoice_Email;
                    existingObj.Website = item.Website;
                    existingObj.Company_Id = item.Company_Id;
                    existingObj.PaymentMethod = item.PaymentMethod;
                    existingObj.PaymentTerm = item.PaymentTerm;
                    existingObj.Description = item.Description;
                    existingObj.Hours_Discount_Rate = item.Hours_Discount_Rate;
                    existingObj.IsCustomer = item.IsCustomer;
                    existingObj.IsSupplier = item.IsSupplier;
                    existingObj.IsPrivateCustomer = item.IsPrivateCustomer;
                    existingObj.IsActive = item.IsActive;
                    existingObj.Address = item.Address;
                    existingObj.PostCode = item.PostCode;
                    existingObj.City = item.City;

                    existingObj.Country = item.Country;
                    existingObj.CustomerClub = item.CustomerClub;

                    existingObj.CustomerType = string.IsNullOrEmpty(existingObj.OrganizationNumber) ? Constants.CUSTOMER_PRIVATE : Constants.CUSTOMER_BUSINESS;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await CreateAsync(existingObj, false, true);

                    }
                    else
                    {
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = _authServices.GetUserId();

                        existingObj = await _customerRepository.Update(existingObj);
                    }
                    //sync to integrations
                    try
                    {
                        await _syncForIntegrations.On_CustomerUpdate(existingObj);
                    }
                    catch { }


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
                        _address = await _customerAddressRepository.Add(_address);

                    }
                    else
                    {
                        await _customerAddressRepository.Update(_address);
                    }
                    //sync to integrations
                    try
                    {
                        await _syncForIntegrations.On_CustomerAddressUpdate(existingObj, _address);
                    }
                    catch { }



                    /* var _contact= _contactRepository.GetMultiple(x => x.FirstName == item.ContactFirstName && x.LastName == item.ContactLastName && x.Email == item.Email && x.Customer_Id == existingObj.Id).FirstOrDefault();

                     if (_contact ==null) _contact = new Contact();
                     _contact.FirstName = item.ContactFirstName;
                     _contact.LastName = item.ContactLastName;
                     _contact.Email = item.Email;
                     _contact.MobilePhone = item.Phone;
                     _contact.Telephone = item.ContactPhone;
                     _contact.Customer_Id = existingObj.Id;

                     if (_contact.Id == 0)
                     {
                         _contact = _contactRepository.Add(_contact);
                     } else
                     {
                         _contactRepository.Update(_contact);
                     }
                     // sync to integrations
                     try
                     {
                         _syncForIntegrations.On_ContactUpdate(_contact);
                     }
                     catch { }*/



                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<int> GetNextCustomerNumber()
        {
            var allRecords = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            return CustomerHelper.GetNextCustomerNumber(_authServices.GetDomain(), enabledIntegrations, allRecords);
        }

        public void UpdateDiscountAndEarning(string moduleType)
        {
            var dbName = _authServices.GetDbName();
            Hangfire.BackgroundJob.Enqueue(() => _customerHangfireServices.UpdateDiscountAndEarningWithHangfire(dbName, moduleType));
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

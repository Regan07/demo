using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<CustomerBuilding> _customerBuildingsRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<DiscountGroup> _productDiscountEarningRepository;
        private readonly IDBRepository<HourWorktypeDiscountEarning> _hourDiscountEarningRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IModuleFolderServices _sharePointFolderServices;
        public CustomerService(IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<CustomerBuilding> customerBuildingsRepository,
            ISyncForIntegrations syncForIntegrations,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<Contact> contactRepository,
            IDBRepository<DiscountGroup> productDiscountEarningRepository,
            IDBRepository<HourWorktypeDiscountEarning> hourDiscountEarningRepository,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository)
        {
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _buildingsRepository = buildingsRepository;
            _customerBuildingsRepository = customerBuildingsRepository;
            _syncForIntegrations = syncForIntegrations;
            _contactRepository = contactRepository;
            _productDiscountEarningRepository = productDiscountEarningRepository;
            _hourDiscountEarningRepository = hourDiscountEarningRepository;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _sharePointFolderServices = sharePointFolderServices;
        }

        public async Task<Customer> CreateAsync(Customer obj)
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj.Custom_Number = await GetNextCustomerNumber();
            }

            var newObj = await _customerRepository.Add(obj);

            // sync to integrations
            newObj = await _syncForIntegrations.On_CustomerCreate(newObj);

            // check if custoemr has type set then check and set earning and discounts
            if (newObj.Priority != null && newObj.Priority > 0)
            {
                await AddEarningAndDiscountsOfCustomerType(newObj.Id, newObj.Priority ?? 0);
            }

            newObj = await _sharePointFolderServices.SyncCustomerFolder(newObj);

            newObj = await _customerRepository.Update(newObj);

            await CreateMainAddressAndFacilityAddress(newObj);

            return await _customerRepository.GetById(newObj.Id);
        }

        public async Task CreateMainAddressAndFacilityAddress(Customer customer)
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

                //need to add main address as facility address   // this is not needed anymore
                //Building building = new Building();
                //building.Address = customer.Address;
                //building.City = customer.City;
                //building.Zip = customer.PostCode;
                //building = _buildingsRepository.Add(building);

                //CustomerBuilding customerBuilding = new CustomerBuilding();
                //customerBuilding.Customer_Id = customer.Id;
                //customerBuilding.Building_Id = building.Id;
                //_customerBuildingsRepository.Add(customerBuilding);
            }
        }

        public async Task<string> ExportCustomers(List<int> customerIds)
        {
            var allCustomers = await _customerRepository.GetAll();
            List<Customer> customers = new List<Customer>();
            if (customerIds != null && customerIds.Count() > 0)
            {
                customers = allCustomers.Where(x => customerIds.Contains(x.Id)).ToList();
            }
            else
            {
                customers = allCustomers.ToList();
            }

            string tempDir = CommonHelper.GetTempFolderPath();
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
                worksheet.Cells[$"B{row}"].Value = "Navn";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Organisasjonsnummer";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Kundenummer";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Avtalenummer";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Industri";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Telefon";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "E-post";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Nettsted";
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
                worksheet.Cells[$"S{row}"].Value = "Er aktiv";
                worksheet.Cells[$"S{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"T{row}"].Value = " Adresse";
                worksheet.Cells[$"T{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"U{row}"].Value = "Postnummer";
                worksheet.Cells[$"U{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"V{row}"].Value = "Poststed";
                worksheet.Cells[$"V{row}"].Style.Font.Bold = true;

                foreach (var item in customers)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.Name;
                    worksheet.Cells[$"C{row}"].Value = item.OrganizationNumber ?? String.Empty;
                    worksheet.Cells[$"D{row}"].Value = item.Custom_Number;
                    worksheet.Cells[$"E{row}"].Value = item.Agreement_Number ?? String.Empty;
                    worksheet.Cells[$"F{row}"].Value = item.Industry ?? String.Empty;
                    worksheet.Cells[$"G{row}"].Value = item.Phone;
                    worksheet.Cells[$"H{row}"].Value = item.Email;
                    worksheet.Cells[$"I{row}"].Value = item.Website;
                    var companyObj = allCustomers.FirstOrDefault(x => x.Id == item.Company_Id);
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
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task ImportCustomers(string filePath)
        {
            var customers = await ExtractDataFromXlsx(filePath);
            await importCustomers(customers);
        }

        private async Task<List<Customer>> ExtractDataFromXlsx(string filePath)
        {
            List<Customer> models = new List<Customer>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                var allCustomers = await _customerRepository.GetAll();

                while (read)
                {
                    row++;
                    var id = cells[$"A{row}"].Text;
                    string name = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        Customer model = new Customer();
                        {
                            // Id
                            int number = 0;
                            if (int.TryParse(id, out number))
                            {
                                model.Id = number;
                            }
                        }
                        {
                            //Name
                            model.Name = cells[$"B{row}"].Text;
                        }
                        {
                            //OrganizationNumber
                            model.OrganizationNumber = cells[$"C{row}"].Text;
                        }
                        {
                            // Custom Number
                            var value = cells[$"D{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.Custom_Number = parsedValue;
                        }
                        {
                            // Agreement Number
                            model.Agreement_Number = cells[$"E{row}"].Text;
                        }
                        {
                            // Industry
                            model.Industry = cells[$"F{row}"].Text;
                        }
                        {
                            // Phone
                            model.Phone = cells[$"G{row}"].Text; ;
                        }
                        {
                            //Email
                            model.Email = cells[$"H{row}"].Text; ;
                        }
                        {
                            //Website
                            model.Website = cells[$"I{row}"].Text; ;
                        }
                        {
                            // Customer
                            var companyName = cells[$"J{row}"].Text;
                            model.Company_Id = allCustomers.Count() > 0 ? allCustomers.FirstOrDefault(x => x.Name == companyName)?.Id : 0;
                        }
                        {
                            //Invoice Email
                            model.Invoice_Email = cells[$"K{row}"].Text; ;
                        }
                        {
                            //Payment Method
                            var value = cells[$"L{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.PaymentMethod = parsedValue;
                        }
                        {
                            //Payment Term
                            var value = cells[$"M{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.PaymentTerm = parsedValue;
                        }
                        {
                            //Description
                            model.Description = cells[$"N{row}"].Text;
                        }
                        {
                            //Hours Discount Rate
                            var value = cells[$"O{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.Hours_Discount_Rate = parsedValue;
                        }
                        {
                            //Is Supplier
                            var value = cells[$"P{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.IsSupplier = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.IsSupplier = parsedIntValue == 1;
                            }
                        }
                        {
                            //Is Customer
                            var value = cells[$"Q{row}"].Text;
                            bool parsedValue = false;
                            if (bool.TryParse(value, out parsedValue))
                            {
                            }
                            model.IsCustomer = parsedValue;
                        }
                        {
                            //Is Private Customer
                            var value = cells[$"R{row}"].Text;
                            bool parsedValue = false;
                            if (bool.TryParse(value, out parsedValue))
                            {
                            }
                            model.IsPrivateCustomer = parsedValue;
                        }
                        {
                            //Is Active
                            var value = cells[$"S{row}"].Text;
                            bool parsedValue = false;
                            if (bool.TryParse(value, out parsedValue))
                            {
                            }
                            model.IsActive = parsedValue;
                        }

                        {
                            //Address
                            model.Address = cells[$"T{row}"].Text; ;
                        }
                        {
                            //PostCode
                            model.PostCode = cells[$"U{row}"].Text; ;
                        }
                        {
                            //City
                            model.City = cells[$"V{row}"].Text; ;
                        }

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

        private async Task importCustomers(List<Customer> customers)
        {
            var existingObjs = await _customerRepository.GetAll();
            foreach (var item in customers)
            {

                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);

                    if (existingObj == null) existingObj = new Customer();

                    existingObj.Name = item.Name;
                    existingObj.OrganizationNumber = item.OrganizationNumber;
                    existingObj.Custom_Number = item.Custom_Number == null || item.Custom_Number == 0 ? await GetNextCustomerNumber() : item.Custom_Number;
                    existingObj.Agreement_Number = item.Agreement_Number;
                    existingObj.Industry = item.Industry;
                    existingObj.Phone = item.Phone;
                    existingObj.Email = item.Email;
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

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _customerRepository.Add(existingObj);

                        await CreateMainAddressAndFacilityAddress(existingObj);
                    }
                    else
                    {
                        existingObj = await _customerRepository.Update(existingObj);
                    }
                    //sync to integrations
                    try
                    {
                        await _syncForIntegrations.On_CustomerUpdate(existingObj);
                    }
                    catch { }


                    var _address = await _customerAddressRepository.GetSingle(x => x.Address1 == item.Address && x.PostCode == item.PostCode && x.Customer_Id == existingObj.Id);



                    if (_address == null) _address = new CustomerAddress();

                    _address.Address1 = item.Address;
                    _address.Address2 = string.Empty;
                    _address.PostCode = item.PostCode;
                    _address.City = item.City;
                    _address.Country = string.Empty;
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
            var allRecords = await _customerRepository.GetAll();
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            return CustomerHelper.GetNextCustomerNumber(enabledIntegrations, allRecords);
        }

        public async Task UpdateDiscountAndEarning(List<ProdcutHourDiscountEarningCommonModel> listOfItems, string moduleType)
        {
            var allCustomers = await _customerRepository.GetMultiple(x => x.Priority > 0);
            var allCustomerEarningAndDiscounts = await _customerEarningAndDiscountRepository.GetAll();
            List<CustomerEearningAndDiscount> listToUpdate = new List<CustomerEearningAndDiscount>();
            foreach (var discountAndEarning in listOfItems)
            {
                var customerIdsWithCustomerTypesSelected = allCustomers.Where(x => x.Priority == discountAndEarning.CustomerPriority_Id).Select(x => x.Id);
                if (customerIdsWithCustomerTypesSelected != null && customerIdsWithCustomerTypesSelected.Count() > 0)
                {
                    var earningAndDiscountByCustomerType = allCustomerEarningAndDiscounts.Where(x => customerIdsWithCustomerTypesSelected.Contains(x.CustomerId) && (x.ModuleType == moduleType));
                    if (earningAndDiscountByCustomerType != null && earningAndDiscountByCustomerType.Count() > 0)
                    {
                        var discountsList = earningAndDiscountByCustomerType.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                        foreach (var discountItem in discountsList)
                        {
                            if (discountItem.PercentageValue != discountAndEarning.Discount)
                            {
                                var listOfGroupIds = JsonConvert.DeserializeObject<List<int>>(discountItem.GroupIds);
                                var isGroupIdExists = false;
                                if (moduleType == Constants.PRODUCT)
                                {
                                    isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Group_Id);
                                }
                                else if (moduleType == Constants.HOUR)
                                {
                                    isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Worktype_Id);
                                }
                                if (isGroupIdExists)
                                {
                                    discountItem.PercentageValue = discountAndEarning.Discount;
                                }
                                listToUpdate.Add(discountItem);
                            }
                        }


                        var earningsList= earningAndDiscountByCustomerType.Where(x => x.EarningOrDiscountType == Constants.EARNING);
                        foreach (var earningItem in earningsList)
                        {
                            if(earningItem.PercentageValue != discountAndEarning.Earning_Percentage)
                            {
                                var listOfGroupIds = JsonConvert.DeserializeObject<List<int>>(earningItem.GroupIds);
                                var isGroupIdExists = false;
                                if (moduleType == Constants.PRODUCT)
                                {
                                    isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Group_Id);
                                }
                                else if (moduleType == Constants.HOUR)
                                {
                                    isGroupIdExists = listOfGroupIds.Contains(discountAndEarning.Worktype_Id);
                                }
                                if (isGroupIdExists)
                                {
                                    earningItem.PercentageValue = discountAndEarning.Earning_Percentage;
                                }
                                listToUpdate.Add(earningItem);
                            }
                        }
                    }
                }
            }
            if (listToUpdate != null && listToUpdate.Count() > 0)
            {
                await _customerEarningAndDiscountRepository.UpdateMultiple(listToUpdate, new Dictionary<string, object>());
            }
        }

        private async Task AddEarningAndDiscountsOfCustomerType(int customerId, int customerType) // priority
        {
            var allProductDiscountAndEarningsOfCustomerType = await _productDiscountEarningRepository.GetMultiple(x => x.CustomerPriority_Id == customerType);
            var allHourDiscountAndEarningsOfCustomerType = await _hourDiscountEarningRepository.GetMultiple(x => x.CustomerPriority_Id == customerType);
            List<CustomerEearningAndDiscount> allEarningAndDiscounts = new List<CustomerEearningAndDiscount>();
            // Add product earning and discounts
            if (allProductDiscountAndEarningsOfCustomerType != null && allProductDiscountAndEarningsOfCustomerType.Count() > 0)
            {
                foreach(var productEarningAndDiscount in allProductDiscountAndEarningsOfCustomerType)
                {
                    // add earning
                    if (productEarningAndDiscount.Earning_Percentage != null && productEarningAndDiscount.Earning_Percentage >= 0)
                    {
                        CustomerEearningAndDiscount customerEarning = new CustomerEearningAndDiscount();
                        customerEarning.CustomerId = customerId;
                        customerEarning.ModuleType = Constants.PRODUCT;
                        customerEarning.EarningOrDiscountType = Constants.EARNING;
                        customerEarning.PercentageValue = productEarningAndDiscount.Earning_Percentage;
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

            // Add hour earning and discounts
            if (allHourDiscountAndEarningsOfCustomerType != null && allHourDiscountAndEarningsOfCustomerType.Count() > 0)
            {
                foreach (var hourEarningAndDiscount in allHourDiscountAndEarningsOfCustomerType)
                {
                    // add earning
                    if (hourEarningAndDiscount.Earning_Percentage != null && hourEarningAndDiscount.Earning_Percentage >= 0)
                    {
                        CustomerEearningAndDiscount customerEarning = new CustomerEearningAndDiscount();
                        customerEarning.CustomerId = customerId;
                        customerEarning.ModuleType = Constants.HOUR;
                        customerEarning.EarningOrDiscountType = Constants.EARNING;
                        customerEarning.PercentageValue = hourEarningAndDiscount.Earning_Percentage;
                        List<int> groupIds = new List<int>();
                        groupIds.Add(hourEarningAndDiscount.Worktype_Id);
                        customerEarning.GroupIds = JsonConvert.SerializeObject(groupIds);
                        allEarningAndDiscounts.Add(customerEarning);
                    }

                    // add discount
                    if (hourEarningAndDiscount.Discount >= 0)
                    {
                        CustomerEearningAndDiscount customerDiscount = new CustomerEearningAndDiscount();
                        customerDiscount.CustomerId = customerId;
                        customerDiscount.ModuleType = Constants.HOUR;
                        customerDiscount.EarningOrDiscountType = Constants.DISCOUNT;
                        customerDiscount.PercentageValue = hourEarningAndDiscount.Discount;
                        List<int> groupIds = new List<int>();
                        groupIds.Add(hourEarningAndDiscount.Worktype_Id);
                        customerDiscount.GroupIds = JsonConvert.SerializeObject(groupIds);
                        allEarningAndDiscounts.Add(customerDiscount);
                    }
                }
            }

            if (allEarningAndDiscounts != null && allEarningAndDiscounts.Count > 0)
            {
                var isAdded = await _customerEarningAndDiscountRepository.AddMultiple(allEarningAndDiscounts);
            }
        }
    }
}

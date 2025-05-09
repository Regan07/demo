
using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ContactServices : IContactServices
    {

        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IAuthServices _authServices;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IAdminDBRepository<SystemUser> _systemUserRepository;
        private readonly IPasswordResetServices _passwordResetServices;
        private readonly IShopifyCustomerServices _shopifyCustomerServices;
        private readonly IMapper _mapper;
        // Customer portal
        private readonly ICustomerPortalDBRepository<PortalUserLogin> _customerPortalUserRepository;
        public ContactServices(
                                IDBRepository<User> usersRepository,
                                IDBRepository<Contact> contactRepository,
                                IDBRepository<Customer> customerRepository,
                                IDBRepository<DAL.Models.Translation> translationRepository,
                                IAuthServices authServices,
                                IAdminDBRepository<Tenant> tenantsRepository,
                                IPasswordResetServices passwordResetServices,
                                IAdminDBRepository<SystemUser> systemUserRepository,
                                IShopifyCustomerServices shopifyCustomerServices,
                                IMapper mapper,
                                ICustomerPortalDBRepository<PortalUserLogin> customerPortalUserRepository
                                )
        {
            _usersRepository = usersRepository;
            _authServices = authServices;
            _contactRepository = contactRepository;
            _customerRepository = customerRepository;
            _tenantsRepository = tenantsRepository;
            _translationRepository = translationRepository;
            _passwordResetServices = passwordResetServices;
            _systemUserRepository = systemUserRepository;
            _shopifyCustomerServices = shopifyCustomerServices;
            _mapper = mapper;
            _customerPortalUserRepository = customerPortalUserRepository;
        }

        public async Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj)
        {
            if (contactObj == null) return false;

            if (string.IsNullOrEmpty(contactObj.Email)) return false;

            var isUserCreated = false;


            string domain = _authServices.GetDomain();
            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            var email = contactObj.Email.ToLower().Trim();

            if (tenant == null) return false;

            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);

            var sendPasswordResetMail = false;

            if (customerPortalUser != null)
            {
                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                var customerPortalAvailableTenantsClone = CommonHelper.Clone(customerPortalAvailableTenants);

                var activeTenantIndex = customerPortalAvailableTenants.FindIndex(x => x.TenantSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower());

                if (activeTenantIndex >= 0)
                {
                    var customerIds = customerPortalAvailableTenants[activeTenantIndex].CustomerIds;

                    if (customerIds == null) customerIds = new List<int>();

                    if (customerIds != null && !customerIds.Contains(contactObj.Customer_Id))
                    {
                        customerIds.Add(contactObj.Customer_Id);
                    }

                }
                else
                {
                    customerPortalAvailableTenants.Add(new PortalUserAvailableTenant()
                    {
                        TenantSubDomain = tenant.CustomerSubDomain,
                        CustomerIds = new List<int> { contactObj.Customer_Id }
                    });
                }

                customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(customerPortalAvailableTenants);
                customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);

                // #25437
                sendPasswordResetMail = canSendPasswordResetMail(customerPortalAvailableTenantsClone);
            }
            else
            {
                customerPortalUser = new PortalUserLogin()
                {
                    Name = $"{contactObj.FirstName} {contactObj.LastName}",
                    UserName = email,
                    Email = email,
                    Phone = contactObj.MobilePhone,
                    Password = CommonHelper.GenerateCode(),
                    IsActive = true
                };

                if (string.IsNullOrEmpty(customerPortalUser.Phone) && !string.IsNullOrEmpty(contactObj.Telephone)) customerPortalUser.Phone = contactObj.Telephone;

                if (customerPortalUser != null && !string.IsNullOrEmpty(customerPortalUser.UserName))
                {
                    var tenants = new List<PortalUserAvailableTenant>();
                    tenants.Add(new PortalUserAvailableTenant()
                    {
                        TenantSubDomain = tenant.CustomerSubDomain,
                        CustomerIds = new List<int> { contactObj.Customer_Id }
                    });
                    customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(tenants);

                    customerPortalUser = await _customerPortalUserRepository.Add(customerPortalUser);

                    isUserCreated = true;

                }
                
                sendPasswordResetMail = true;
            }

            var systemUserObj = await syncSystemUser(email, tenant.CustomerSubDomain, customerPortalUser, sendPasswordResetMail);

            var user = await syncUser(email, systemUserObj);

            return isUserCreated;
        }

        private async Task<SystemUser> syncSystemUser(string email, string customerSubDomain, PortalUserLogin customerPortalUser, bool sendPasswordResetMail)
        {
            // check the username in system user and user table and throw exception
            var systemUser = await _systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);
            if (systemUser != null)
            {
                systemUser.IsCustomerUser = true;

                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                var customerPortalUserTenants = customerPortalAvailableTenants.Select(x => x.TenantSubDomain).ToList();

                var systemUserTenants = parseListOfObject<string>(systemUser.Tenants);

                if (customerPortalUserTenants != null && customerPortalUserTenants.Any())
                {
                    foreach (var customerPortalUserTenant in customerPortalUserTenants)
                    {
                        if (!systemUserTenants.Contains(customerPortalUserTenant))
                        {
                            systemUserTenants.Add(customerPortalUserTenant);
                        }
                    }
                }

                systemUser.Tenants = JsonConvert.SerializeObject(systemUserTenants);

                systemUser = await _systemUserRepository.Update(systemUser);

                // #25437
                if (sendPasswordResetMail)
                {
                    await generateAndSendNewPassword(customerPortalUser);
                }
            }
            else
            {
                var systemUserObj = _mapper.Map<SystemUser>(customerPortalUser);

                await _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);

                systemUserObj.Tenants = JsonConvert.SerializeObject(new List<string>() { customerSubDomain });

                systemUserObj.IsCustomerUser = true;

                systemUser = await _systemUserRepository.Add(systemUserObj);
            }

            return systemUser;
        }

        public async Task<bool> ReassignContactToNewCompany(int contactId)
        {
            var contactObj = await _contactRepository.GetSingle(x => x.Id == contactId);
            if (contactObj != null)
            {
                var existingShopifyContact = await _contactRepository.GetSingle(x => x.Id != contactId & x.Email == contactObj.Email && x.ShopifyId != null && x.ShopifyCompanyContactId != null);
                if (existingShopifyContact != null)
                {
                    await _shopifyCustomerServices.ReassignContactToNewCompany(existingShopifyContact, contactObj);
                    return true;
                }
            }
            return false;
        }

        public async Task<List<ContactDuplicateEmail>> GetCustomerContactEmailDuplicates(int customerId)
        {
            List<ContactDuplicateEmail> contactList = new List<ContactDuplicateEmail>();

            var contacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customerId);
            if (contacts != null)
            {
                foreach (var contact in contacts)
                {
                    ContactDuplicateEmail contactDuplicateEmail = new ContactDuplicateEmail();
                    contactDuplicateEmail.ContactId = contact.Id;
                    var existingShopifyContact = await _contactRepository.GetSingle(x => x.Id != contact.Id && x.Email == contact.Email && x.ShopifyId != null && x.ShopifyCompanyContactId != null);
                    if (existingShopifyContact != null)
                    {
                        var mappedModel = _mapper.Map<ContactSimplifiedModel>(existingShopifyContact);
                        var existingCustomerModel = await _customerRepository.GetSingle(x => x.Id == existingShopifyContact.Customer_Id);
                        if (existingCustomerModel != null)
                        {
                            mappedModel.CustomerName = existingCustomerModel.Name;
                        }
                        contactDuplicateEmail.ExistingContact = mappedModel;
                    }
                    if (!string.IsNullOrEmpty(contact.IntegrationErrorMessage))
                    {
                        contactDuplicateEmail.HasDuplicate = _shopifyCustomerServices.CheckForEmailConflictOnShopify(contact.IntegrationErrorMessage);
                    }
                    contactList.Add(contactDuplicateEmail);
                }
            }
            return contactList;
        }

        private bool canSendPasswordResetMail(List<PortalUserAvailableTenant> availableTenants)
        {
            var generateAndSendNewPassword = false;
            if (availableTenants != null && availableTenants.Any())
            {

                var hasAtleastOneCustomerInAnyTenant = availableTenants.Any(x => x.CustomerIds != null && x.CustomerIds.Any());

                generateAndSendNewPassword = hasAtleastOneCustomerInAnyTenant ? false : true;
            }
            else
            {
                generateAndSendNewPassword = true;
            }

            return generateAndSendNewPassword;
        }

        private async Task<bool> generateAndSendNewPassword(PortalUserLogin customerPortalUser)
        {
            customerPortalUser.Password = CommonHelper.GenerateCode();

            customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);

            var systemUserObj = _mapper.Map<SystemUser>(customerPortalUser);

            await _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);

            return true;
        }

        private async Task<User> syncUser(string email, SystemUser systemUserObj)
        {
            var user = await _usersRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);
            if (user == null)
            {
                // Save user in customer domain's user
                var userObj = _mapper.Map<User>(systemUserObj);
                userObj.Is_Active = true;
                userObj.IsCustomerUser = true;
                userObj.IsNotDigitoolUser = true;
                userObj.Initial = CommonHelper.GetInitialFromName(userObj.Name);
                await _usersRepository.Add(userObj);
            }
            else
            {
                user.IsCustomerUser = true;
                user = await _usersRepository.Update(user);
            }

            return user;
        }

        public async Task<bool> RemoveCustomerPortalAccess(Contact contactObj)
        {
            // return false;
            var isUserDeleted = false;
            if (contactObj == null || string.IsNullOrEmpty(contactObj.Email)) return isUserDeleted;

            var email = contactObj.Email.ToLower().Trim();

            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);

            string domain = _authServices.GetDomain();
            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);

            if (customerPortalUser != null)
            {
                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                if (customerPortalAvailableTenants != null && customerPortalAvailableTenants.Any())
                {
                    var activeTenantIndex = customerPortalAvailableTenants.FindIndex(x => x.TenantSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower());

                    if (activeTenantIndex >= 0)
                    {
                        var activeTenant = customerPortalAvailableTenants[activeTenantIndex];

                        var customerIds = activeTenant.CustomerIds;
                        
                        if (customerIds != null && customerIds.Any())
                        {
                            customerIds = customerIds.Where(x => x != contactObj.Customer_Id).ToList();

                            activeTenant.CustomerIds = customerIds;

                            customerPortalAvailableTenants[activeTenantIndex] = activeTenant;

                        }
                    }

                    customerPortalAvailableTenants = customerPortalAvailableTenants.Where(x => x.CustomerIds != null && x.CustomerIds.Any()).ToList();

                    customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(customerPortalAvailableTenants);

                    customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);
                }

                isUserDeleted = true;
            }
            return isUserDeleted;
        }


        public async Task<string> ExportAsXlsx(IEnumerable<ContactPaginationModel> contacts)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            // var internalApprovalList = await _approvalHistoryRepository.GetAll();
            // var usersList = await _userDBRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Contacts_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Contacts");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = "Id"; // "Serial Number";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.customNumber", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.firstname", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.lastname", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.contact.title", lang, translations);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.dialCode", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"J{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.note", lang, translations);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"K{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"L{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.getInvoiceCopy", lang, translations);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"M{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.isMain", lang, translations);
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;


                if (contacts != null && contacts.Any())
                {
                    foreach (var contact in contacts)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = contact.Id;
                        worksheet.Cells[$"B{row}"].Value = contact.Custom_Number; // customer number
                        worksheet.Cells[$"C{row}"].Value = contact.Customer_Name;

                        worksheet.Cells[$"D{row}"].Value = contact.FirstName ?? string.Empty;
                        worksheet.Cells[$"E{row}"].Value = contact.LastName ?? string.Empty;

                        worksheet.Cells[$"F{row}"].Value = contact.Title ?? string.Empty;

                        worksheet.Cells[$"G{row}"].Value = contact.Email ?? string.Empty;

                        worksheet.Cells[$"H{row}"].Value = !string.IsNullOrEmpty(contact.Phone_Dialcode) ? contact.Phone_Dialcode : Constants.DEFAULT_PHONE_DIAL_CODE; ;
                        worksheet.Cells[$"I{row}"].Value = contact.MobilePhone;

                        worksheet.Cells[$"J{row}"].Value = contact.Note ?? string.Empty;
                        worksheet.Cells[$"K{row}"].Value = contact.IsActive ?? false;
                        worksheet.Cells[$"L{row}"].Value = contact.GetInvoiceCopy ?? false;
                        worksheet.Cells[$"M{row}"].Value = contact.IsMain ?? false;
                    }
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }


        public async Task ImportContactsFromExcel(string filePath)
        {
            var projects = await ExtractContactsFromExcel(filePath);
            await importContacts(projects);
        }

        private async Task<List<Contact>> ExtractContactsFromExcel(string filePath)
        {
            List<Contact> models = new List<Contact>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithNameAndCustomNumber>();

                while (read)
                {
                    row++;
                    Contact model = new Contact();


                    var columnIndex = 0;

                    // A
                    model.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text); ;
                    columnIndex++;

                    // B
                    {
                        // Name
                        var customerNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        if (customerNumber > 0)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Custom_Number == customerNumber);
                            model.Customer_Id = (customerObj?.Id) ?? 0;
                        }
                        columnIndex++;
                    }


                    // C
                    {
                        // Name
                        if ((model.Customer_Id == 0))
                        {
                            var customerName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(customerName))
                            {
                                var customerObj = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == customerName.ToLower());
                                model.Customer_Id = (customerObj?.Id) ?? 0;
                            }
                        }
                        columnIndex++;
                    }

                    // D
                    model.FirstName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;


                    // E
                    model.LastName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // F
                    model.Title = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // G
                    model.Email = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // H
                    model.Phone_Dialcode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;
                    // I
                    model.MobilePhone = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // J
                    model.Note = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // K
                    model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    // L
                    model.GetInvoiceCopy = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;


                    // M
                    model.IsMain = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;


                    if ((!string.IsNullOrEmpty(model.FirstName) || !string.IsNullOrEmpty(model.LastName)) && model.Customer_Id > 0)
                    {
                        models.Add(model);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(model.FirstName) && string.IsNullOrEmpty(model.LastName))
                        {
                            read = false;
                        }
                    }

                }
            }
            return models;
        }

        private async Task importContacts(IEnumerable<Contact> contacts)
        {
            var existingObjs = await _contactRepository.GetAll();
            List<Contact> resultSet = new List<Contact>();
            foreach (var item in contacts)
            {
                try
                {
                    Contact existingObj = new Contact();
                    if (item.Id > 0)
                    {
                        existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj == null)
                        {
                            existingObj.Id = 0;
                        }
                    }

                    existingObj.Customer_Id = item.Customer_Id;
                    existingObj.FirstName = item.FirstName;
                    existingObj.LastName = item.LastName;
                    existingObj.Title = item.Title;
                    existingObj.Email = item.Email;
                    existingObj.Phone_Dialcode = item.Phone_Dialcode;
                    
                    var phone = item.MobilePhone;
                    if (string.IsNullOrEmpty(phone))
                    {
                        existingObj.MobilePhone = string.Empty;
                    }
                    else
                    {
                        if (CommonHelper.IsValidMobileNumber(phone))
                        {
                            existingObj.MobilePhone = item.MobilePhone;
                        }
                    }

                    existingObj.Note = item.Note;
                    existingObj.IsActive = item.IsActive;
                    existingObj.GetInvoiceCopy = item.GetInvoiceCopy;
                    existingObj.IsMain = item.IsMain;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _contactRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _contactRepository.Update(existingObj);
                    }

                    await UpdateDefaultListItem(existingObj);

                    resultSet.Add(existingObj);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        private List<T> parseListOfObject<T>(string value)
        {
            var customerPortalAvailableTenants = new List<T>();
            try
            {
                if (!string.IsNullOrEmpty(value))
                {
                    customerPortalAvailableTenants = JsonConvert.DeserializeObject<List<T>>(value);
                }
            }
            catch
            {
                customerPortalAvailableTenants = new List<T>();
            }

            return customerPortalAvailableTenants;
        }


        public async Task UpdateDefaultListItem(Contact obj)
        {
            if (obj.IsMain == true)
            {
                var allRecords = await _contactRepository.GetMultiple(x => x.Customer_Id == obj.Customer_Id && x.IsMain == true);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        await _contactRepository.Update(item, param);
                    }
                }
            }
        }


    }
}
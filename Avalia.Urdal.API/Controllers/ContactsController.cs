using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Helpers;
using Newtonsoft.Json;
using System.IO;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.DTO.Projections;
using System.Net.Http.Headers;
using OfficeOpenXml;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IDBRepository<Contact> _dBRepository;
        private readonly IDBRepository<Customer> _customerRepo;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IContactServices _contactServices;
        private readonly IAuthServices _authServices;
        public ContactsController(IDBRepository<Contact> dBRepository,
            IDBRepository<Customer> customerRepo,
            IDBRepository<DAL.Models.Translation> translationRepository,
            ISyncForIntegrations syncForIntegrations,
            IAuthServices authServices,
            IContactServices contactServices)
        {
            _dBRepository = dBRepository;
            _customerRepo = customerRepo;
            _syncForIntegrations = syncForIntegrations;
            _contactServices = contactServices;
            _authServices = authServices;
            _translationRepository = translationRepository;
        }

        [PublicEndpoint]
        [HttpGet]
        public async Task<IEnumerable<Contact>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.FirstName).ToList();
        }

        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<Contact>> Get(int id)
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
        [HttpPost]
        [Route("get_by_customers")]
        public async Task<IEnumerable<Contact>> GetByCustomers(
            [FromBody] List<int> customer_ids)
        {
            var result = await _dBRepository.GetMultiple(x => customer_ids.Contains(x.Customer_Id));
            return result.OrderBy(x => x.FirstName).ToList();
        }

        [PublicEndpoint]
        [HttpGet]
        [Route("get_by_equipment_building/{equipment_id}")]
        public async Task<IEnumerable<Contact>> GetByEquipmentBuilding(
            [FromServices] IDBRepository<Equipment> equipmentRepo, int equipment_id)
        {
            var equipmentObj = await equipmentRepo.GetById(equipment_id);
            var contacts = new List<Contact>();
            if (equipmentObj != null && equipmentObj.Customer_Id != null && equipmentObj.Customer_Id > 0)
            {
                var allContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == equipmentObj.Customer_Id);
                if (equipmentObj.Building_Id != null && equipmentObj.Building_Id > 0)
                {
                    contacts = allContacts.Where(x => !string.IsNullOrEmpty(x.Building_Ids) && JsonConvert.DeserializeObject<List<int>>(x.Building_Ids).Contains(equipmentObj.Building_Id ?? 0)).ToList();
                }

                if (!contacts.Any())
                {
                    contacts = allContacts.ToList();
                }
            }

            return contacts;
        }

        [PublicEndpoint]
        [HttpPost]
        [Route("copy_contacts_another_customer/{customer_id}")]
        public async Task<ActionResult<bool>> CopyContactsToAnotherCustomer(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromBody] List<int> contact_ids, int customer_id)
        {
            var customerObj = await customerRepo.GetById(customer_id);
            if (customerObj == null)
            {
                throw new Exception("Customer not found...");
            }

            if (contact_ids != null && contact_ids.Any())
            {
                var contacts = await _dBRepository.GetMultiple(x => contact_ids.Contains(x.Id));
                if (contacts != null && contacts.Any())
                {
                    var existingContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                    foreach (var contact in contacts) 
                    {
                        var sameEmailContactAlreadyExists = false;
                        if (!string.IsNullOrEmpty(contact.Email) && existingContacts != null && existingContacts.Any())
                        {
                            sameEmailContactAlreadyExists = existingContacts.Any(x => !string.IsNullOrEmpty(x.Email) && x.Email == contact.Email);
                        }

                        if (contact.Customer_Id != customer_id && !sameEmailContactAlreadyExists) // avoid duplications
                        {
                            var clonedContact = CommonHelper.Clone(contact);
                            clonedContact.Id = 0;
                            clonedContact.Customer_Id = customer_id;

                            clonedContact = await _dBRepository.Add(clonedContact);
                        }
                    }
                }
            }


            return true;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Contact> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<PaginationResponse<ContactPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ContactPaginationRequest paginationRequest)
        {
            DynamicParameters parameters = constructPaginationParams(paginationRequest);

            PaginationResponse<ContactPaginationModel> contactPaginationResult = new PaginationResponse<ContactPaginationModel>();
            contactPaginationResult.items = await dBProcedureRepository.PaginateContacts(parameters);
            contactPaginationResult.total = contactPaginationResult.items != null && contactPaginationResult.items.Count() > 0 ? (int)contactPaginationResult.items.FirstOrDefault().Total : 0;
            return contactPaginationResult;
        }

        private DynamicParameters constructPaginationParams(ContactPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;

            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (start * rowsPerPage) - rowsPerPage;
            if (offset < 0)
            {
                offset = 0;
            }

            if (paginationRequest.SyncStatus == null)
            {
                paginationRequest.SyncStatus = string.Empty;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);
            parameters.Add("@syncStatus", paginationRequest.SyncStatus);

            var ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Count > 0)
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);


            return parameters;
        }


        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<Contact>> Post(Contact obj, [FromServices] IDBRepository<Customer> customerRepo)
        {
            if (obj.IsMain == true)
            {
                var currentCustomerContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == obj.Customer_Id);
                if (currentCustomerContacts != null && currentCustomerContacts.Any())
                {
                    foreach (var contact in currentCustomerContacts)
                    {
                        if (contact.IsMain == true)
                        {
                            contact.IsMain = false;
                            await _dBRepository.Update(contact);
                        }
                    }
                }
                var customerDetail = await customerRepo.GetSingle(x => x.Name == obj.FirstName);
                if (customerDetail != null)
                {
                    customerDetail.Email = obj.Email;
                    customerDetail.Name = obj.FirstName;
                    customerDetail.Phone = obj.MobilePhone;
                    customerDetail.Phone_Dialcode = obj.Phone_Dialcode;
                    var newCustomerDetail = await customerRepo.Update(customerDetail);
                }
            }
            var newObj = await _dBRepository.Add(obj);
            newObj = await _syncForIntegrations.On_ContactCreate(newObj);
            newObj = await _dBRepository.Update(newObj);

            if (newObj.AllowCustomerPortalAccess != null && (bool)newObj.AllowCustomerPortalAccess)
            {
                await _contactServices.CreateOrUpdateCustomerPortalUser(newObj);
            }

            await UpdateDefaultListItem(newObj);

            return newObj;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<Contact>> Put(int id, Contact contactObj, [FromServices] IDBRepository<Customer> customerRepo)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(contactObj);

                await UpdateDefaultListItem(newObj);

                var customerObj = await customerRepo.GetSingle(x => x.Name == (newObj.FirstName + " " +newObj.LastName));
                if (customerObj != null && customerObj.IsPrivateCustomer == true)
                {
                    customerObj.Email = newObj.Email;
                    customerObj.Name = newObj.FirstName+ " " +newObj.LastName;
                    customerObj.Phone = newObj.MobilePhone;
                    customerObj.Phone_Dialcode = newObj.Phone_Dialcode;
                    await customerRepo.Update(customerObj);
                }
                //sync to tripletex
                newObj = await _syncForIntegrations.On_ContactUpdate(newObj);
                if ((obj.AllowCustomerPortalAccess != null && (bool)obj.AllowCustomerPortalAccess) && (contactObj.AllowCustomerPortalAccess == null || !(bool)contactObj.AllowCustomerPortalAccess))
                {
                    await _contactServices.RemoveCustomerPortalAccess(newObj);
                }
                else if (newObj.AllowCustomerPortalAccess != null && (bool)newObj.AllowCustomerPortalAccess)
                {
                    await _contactServices.CreateOrUpdateCustomerPortalUser(newObj);
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_sync_for_visma_lakks")]
        public async Task<VismaContactSyncStatus> BulkSyncForVismaLakks(
            [FromServices] ISyncForIntegrations syncForIntegration,
            [FromServices] IVismaLakksServices vismaLakksServices,
            [FromServices] IVismaLakksHangfireServices vismaLakksHangfireServices,
            [FromServices] IAuthServices authServices,
            [FromBody] List<int> contact_ids, string status)
        {
            VismaContactSyncStatus vismaContactSyncStatus = new VismaContactSyncStatus();
            if (contact_ids != null && contact_ids.Any())
            {
                var _enabledIntegrations = await syncForIntegration.GetEnabledIntegrations();
                var contacts = await _dBRepository.GetMultiple(x => contact_ids.Contains(x.Id));
                if(contacts != null && contacts.Count() > 0)
                {
                    if (status == Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_APPROVED)
                    {
                        if(contacts.Count() <= 10)
                        {   
                            //if only <= 10 records were selected, then sync them directly
                            vismaContactSyncStatus = await vismaLakksServices.SyncContacts(contacts.ToList());
                            vismaContactSyncStatus.Status = "ok";
                        }
                        else
                        {
                            //if more than 10 records were selected then process the sync in background
                            vismaContactSyncStatus.Status = "inprogress";
                            Hangfire.BackgroundJob.Enqueue(() => vismaLakksHangfireServices.SyncContactsFromHangfire(authServices.GetDomain(), authServices.GetUserId(), contact_ids));
                        }
                    }
                    else
                    {
                        vismaContactSyncStatus.Status = "ok";
                        foreach (var item in contacts)
                        {
                            item.SyncStatus = status;
                            await _dBRepository.Update(item);
                        }
                    }
                }
                
            }
            return vismaContactSyncStatus;
        }




        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ContactPaginationRequest paginationRequest)
        {

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var parameters = constructPaginationParams(paginationRequest);
            var items = await dBProcedureRepository.PaginateContacts(parameters);

            var filePath = await ConstructXlsx(items);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel()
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

                        await importContactsFromExcel(fullPath);
                    }
                }
            }
            return true;
        }

        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
                await _contactServices.RemoveCustomerPortalAccess(obj);
                await _syncForIntegrations.On_ContactDelete(obj);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var contacts = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (contacts != null && contacts.Count() > 0)
                {
                    foreach (var contact in contacts)
                    {
                        await _dBRepository.Delete(contact);
                        await _contactServices.RemoveCustomerPortalAccess(contact);
                        await _syncForIntegrations.On_ContactDelete(contact);
                    }

                    return true;
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }

        private async Task UpdateDefaultListItem(Contact obj)
        {
            if (obj.IsMain == true)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.Customer_Id == obj.Customer_Id && x.IsMain == true);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        await _dBRepository.Update(item, param);
                    }
                }
            }
        }

        private async Task<string> ConstructXlsx(IEnumerable<ContactPaginationModel> contacts)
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
                
                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                
                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.note", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                
                worksheet.Cells[$"J{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"K{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.getInvoiceCopy", lang, translations);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"L{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.isMain", lang, translations);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;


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

                        var phoneDialCode = !string.IsNullOrEmpty(contact.Phone_Dialcode) ? contact.Phone_Dialcode : Constants.DEFAULT_PHONE_DIAL_CODE;
                        var phoneWithDialCode = string.Empty;
                        if (!string.IsNullOrEmpty(contact.MobilePhone))
                        {
                            phoneWithDialCode = phoneDialCode + " " + contact.MobilePhone;
                        }

                        worksheet.Cells[$"H{row}"].Value = phoneWithDialCode;

                        worksheet.Cells[$"I{row}"].Value = contact.Note ?? string.Empty;
                        worksheet.Cells[$"J{row}"].Value = contact.IsActive ?? false;
                        worksheet.Cells[$"K{row}"].Value = contact.GetInvoiceCopy ?? false;
                        worksheet.Cells[$"L{row}"].Value = contact.IsMain ?? false;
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


        public async Task importContactsFromExcel(string filePath)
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

                var allCustomers = await _customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModelWithNameAndCustomNumber>();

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
                    var phoneWithDialCode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    var phoneNumberModel = CommonHelper.SplitPhoneNumber(phoneWithDialCode);
                    if (phoneNumberModel != null)
                    {
                        model.Phone_Dialcode = phoneNumberModel.DialCode;
                        model.MobilePhone = phoneNumberModel.PhoneNumber;
                    }
                    else
                    {
                        model.MobilePhone = phoneWithDialCode;
                    }
                    columnIndex++;


                    // I
                    model.Note = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // J
                    model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    // K
                    model.GetInvoiceCopy = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;


                    // K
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
            var existingObjs = await _dBRepository.GetAll();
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
                    existingObj.MobilePhone = item.MobilePhone;
                    existingObj.Note = item.Note;
                    existingObj.IsActive = item.IsActive;
                    existingObj.GetInvoiceCopy = item.GetInvoiceCopy;
                    existingObj.IsMain = item.IsMain;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _dBRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _dBRepository.Update(existingObj);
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
    }
}

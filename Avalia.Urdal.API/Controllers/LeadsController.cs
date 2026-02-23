using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading.Tasks;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class LeadsController : Controller
    {
        private readonly IDBRepository<Customer> _customerManipulations;
        private readonly IDBRepository<Lead> _commonManipulations;
        private readonly IDBRepository<LeadHistory> _leadHistoryRepo;
        private readonly IAuthServices _authServices;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly ILeadService _leadServices;
        private readonly IDBRepository<LeadAddress> _leadAddressRepository;

        public LeadsController(IDBRepository<Lead> commonManipulations,
            IDBRepository<LeadHistory> leadHistoryRepo,
            IDBRepository<Customer> customerManipulations,
            IModuleFolderServices moduleFolderServices,
            IAuthServices authServices,
            ILeadService leadServices,
            IDBRepository<LeadAddress> leadAddressRepository)
        {
            _commonManipulations = commonManipulations;
            _customerManipulations = customerManipulations;
            _leadHistoryRepo = leadHistoryRepo;
            _moduleFolderServices = moduleFolderServices;
            _authServices = authServices;
            _leadServices = leadServices;
            _leadAddressRepository = leadAddressRepository;
        }

        [PublicEndpoint]
        [HttpGet]
        public async Task<ActionResult<List<Lead>>> Get()
        {
            var listOfLeads = await _commonManipulations.GetAll();
            return listOfLeads.OrderBy(x => x.Name).ToList();
        }

        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<Lead>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    // sync to sharepoint
                    obj = await _moduleFolderServices.SyncLeadFolder(obj);
                }

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Lead> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<Lead>> Post(Lead obj)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = _authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();
            }
            var newObj = await _commonManipulations.Add(obj);

            await _leadServices.CreateMainAddress(newObj); // Create main address from lead

            newObj = await _moduleFolderServices.SyncLeadFolder(newObj);


            await _leadServices.AddHistoryAsync(newObj, new Lead(), "Added!");

            return newObj;
        }

        [HttpPost]
        [Route("add_history")]
        public async Task<ActionResult<bool>> AddHistory(AddHistoryForLead obj)
        {
            if (obj != null)
            {
                await addHistoryWithCommnets(obj);
                return true;
            }
            return false;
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

        [HttpPost]
        [Route("bulksave_for_1881lookup")]
        public async Task<IEnumerable<Lead>> BulkSaveFor1881(List<Lead> leadData)
        {
            List<Lead> result = new List<Lead>();
            if (leadData != null && leadData.Count > 0)
            {
                foreach (var item in leadData)
                {
                    Lead leadDetail = new Lead();

                    bool isCustomerExists = await _leadServices.IsCustomerNameExists(0, item.Name);
                    if (isCustomerExists) throw new Exception($"{item.Name} already exists!");

                    item.CreatedOn = DateTime.Now;
                    item.CreatedBy = _authServices.GetUserId();
                    item.UpdatedOn = DateTime.Now;
                    item.UpdatedBy = _authServices.GetUserId();

                    await _commonManipulations.Add(item);

                    result.Add(leadDetail);
                }
            }
            return result;
        }

        [HttpGet("get_phonenumbers/{lead_id}")]
        public async Task<ActionResult<List<LeadPhoneNumber>>> GetPhoneNumbers(int lead_id,
           [FromServices] IDBRepository<LeadContact> leadContactRepo)
        {
            var phoneNumbers = new List<LeadPhoneNumber>();
            if (lead_id > 0)
            {
                var obj = await _commonManipulations.GetById(lead_id);
                if (obj != null)
                {
                    if (!string.IsNullOrEmpty(obj.Phone))
                    {
                        phoneNumbers.Add(new LeadPhoneNumber()
                        {
                            Name = obj.Name,
                            PhoneNumber = obj.Phone,
                            DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                            IsLead = true
                        });
                    }

                    var contacts = await leadContactRepo.GetMultiple(x => x.LeadId == obj.Id);
                    if (contacts != null && contacts.Any())
                    {
                        foreach (var contact in contacts)
                        {
                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                            {
                                phoneNumbers.Add(new LeadPhoneNumber()
                                {
                                    Name = contact.FirstName + " " + contact.LastName,
                                    PhoneNumber = contact.MobilePhone,
                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                    IsLead = false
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

        [HttpPost]
        [Route("export_duplicates_list")]
        public async Task<ActionResult<string>> ExportDuplicatesAsExcel(DuplicateNames duplicateNames)
        {
            string filePath = await _leadServices.ExportDuplicateRecordNamesAsExcel("Leads_duplicate_records", duplicateNames.Names);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("read_cites_from_all_lead")]
        public async Task<ActionResult<List<string>>> ReadCitiesFromAllLeads([FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var result = await dBProcedureRepository.ReadCitiesFromAllLeads();
            return result.OrderBy(x => x).ToList();
        }

        [HttpPost]
        [Route("read_industrycodes_from_all_lead")]
        public async Task<ActionResult<List<LeadIndustryCodesListModel>>> ReadIndustryCodeFromAllLeads([FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var result = await dBProcedureRepository.ReadIndustryCodeFromAllLeads();
            return result.OrderBy(x => x.IndustryCodeWithText).ToList();
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export(LeadPaginationRequest paginationRequest,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IMapper mapper)
        {
            List<LeadPaginationModel> leadsListToExport = new List<LeadPaginationModel>();
            if (paginationRequest.LeadIds != null && paginationRequest.LeadIds.Count > 0)
            {
                var selectedLeadsToExport = await _commonManipulations.GetMultiple(x => paginationRequest.LeadIds.Contains(x.Id));
                if (selectedLeadsToExport != null && selectedLeadsToExport.Any())
                {
                    leadsListToExport = mapper.Map<List<LeadPaginationModel>>(selectedLeadsToExport.ToList());
                }
            }
            else
            {
                if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;
                var parameters = constructPaginationParams(paginationRequest, true);
                var result = await dBProcedureRepository.PaginateLeads(parameters);
                if (result != null && result.Any())
                {
                    leadsListToExport = result.ToList();
                }
            }

            string filePath = await _leadServices.ExportLeads(leadsListToExport);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<Dictionary<string, List<string>>>> ImportExcel(bool importOnlyNew)
        {
            Dictionary<string, List<string>> duplicates = new Dictionary<string, List<string>>();
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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

                        duplicates = await _leadServices.ImportLeads(fullPath, importOnlyNew);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return duplicates;
        }



        [HttpGet("get_history/{id}")]
        public async Task<ActionResult<List<LeadHistoryWrapper>>> GetHistoryForLead(int id,
            [FromServices] IDBRepository<LeadHistory> _leadHistoryRepo,
            [FromServices] IDBRepository<LeadStatus> _leadStatusRepo,
            [FromServices] IDBRepository<User> _usersRepo)
        {
            if (id > 0)
            {
                var alUsers = await _usersRepo.GetAll();
                var allStatus = await _leadStatusRepo.GetAll();
                List<LeadHistoryWrapper> leadHistories = new List<LeadHistoryWrapper>();
                var lists = await _leadHistoryRepo.GetMultiple(x => x.LeadId == id);
                if (lists != null)
                {
                    foreach (var obj in lists)
                    {
                        LeadHistoryWrapper leadHistory = new LeadHistoryWrapper();
                        var stringObj = JsonConvert.SerializeObject(obj);
                        leadHistory = JsonConvert.DeserializeObject<LeadHistoryWrapper>(stringObj);

                        User createdBy = alUsers.FirstOrDefault(x => x.Id == obj.CreatedBy);
                        leadHistory.CreatedByName = createdBy != null ? createdBy.Name : string.Empty;

                        LeadStatus oldLeadStatus = allStatus.FirstOrDefault(x => x.Id == leadHistory.OldStatus);
                        leadHistory.OldStatusName = oldLeadStatus != null ? oldLeadStatus.Name : string.Empty;

                        LeadStatus newLeadStatus = allStatus.FirstOrDefault(x => x.Id == leadHistory.NewStatus);
                        leadHistory.NewStatusName = newLeadStatus != null ? newLeadStatus.Name : string.Empty;

                        leadHistories.Add(leadHistory);
                    }
                    return leadHistories.OrderByDescending(x => x.CreatedOn).ToList();
                }
            }
            return new List<LeadHistoryWrapper>();
        }

        [HttpPost("is_customer_exists/{id}")]
        public async Task<ActionResult<bool>> IsCustomerExists(int id, CustomerExistsModel model)
        {
            bool customerExists = await _leadServices.IsCustomerNameExists(id, model.Name);
            return customerExists;
        }

        [PublicEndpoint]
        [HttpPost]
        [Route("convert_to_customer/{id}")]
        public async Task<ActionResult<Customer>> ConvertLeadToCustomer(int id,
            [FromServices] ICustomerService customerServices,
            [FromServices] IDBRepository<Note> notesRepository,
            [FromServices] IDBRepository<Appointment> appointmentRepository,
            [FromServices] IDBRepository<LeadContact> leadContactRepository,
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<Contact> contactRepository,
            [FromServices] IMapper mapper
            )
        {
            if (id == 0) return NotFound("Lead is not found!");

            var leadObj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (leadObj != null)
            {
                Customer customer = new Customer();
                customer = mapper.Map<Customer>(leadObj);
                customer.Industry = $"{leadObj.IndustryCode ?? string.Empty} {leadObj.IndustryText ?? string.Empty}";
                customer.ResponsibleId = leadObj.Responsible;
                customer.IsActive = true;
                customer.IsCustomer = true;
                customer.CreatedFrom = leadObj.Id.ToString();

                var newCustomer = await customerServices.CreateAsync(customer, isFromImport: false, createBuiliding: false);

                await _moduleFolderServices.MoveLeadToCustomerBaseFolder(leadObj, customer);

                var allLeadsNotes = await notesRepository.GetMultiple(x => x.LeadId == id);
                foreach (var noteObj in allLeadsNotes)
                {
                    noteObj.LeadId = 0;
                    noteObj.CustomerId = newCustomer.Id;
                    await notesRepository.Update(noteObj);
                }

                var allLeadsOffers = await offerRepository.GetMultiple(x => x.LeadId == id);
                foreach (var offerObj in allLeadsOffers)
                {
                    offerObj.LeadId = 0;
                    offerObj.Customer_Id = newCustomer.Id;
                    await offerRepository.Update(offerObj);
                }

                var allLeadsAppointments = await appointmentRepository.GetMultiple(x => x.LeadId == id);
                foreach (var appointmentObj in allLeadsAppointments)
                {
                    appointmentObj.LeadId = 0;
                    appointmentObj.CustomerId = newCustomer.Id;
                    await appointmentRepository.Update(appointmentObj);
                }

                // Move all the contacts!
                var leadContacts = await leadContactRepository.GetMultiple(x => x.LeadId == id);
                if (leadContacts != null)
                {
                    foreach (var contact in leadContacts)
                    {
                        Contact customerContact = new Contact();
                        customerContact.Customer_Id = newCustomer.Id;
                        customerContact.FirstName = contact.FirstName;
                        customerContact.LastName = contact.LastName;
                        customerContact.Email = contact.Email;
                        customerContact.MobilePhone = contact.MobilePhone;
                        customerContact.Phone_Dialcode = contact.Phone_Dialcode;
                        customerContact.IsActive = true;
                        await contactRepository.Add(customerContact);

                        // remove from lead contact!
                        await leadContactRepository.Delete(contact);
                    }
                }

                await _commonManipulations.Delete(leadObj);
                return newCustomer;
            }
            return null;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<LeadPaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         LeadPaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var parameters = constructPaginationParams(paginationRequest);

            PaginationResponse<LeadPaginationModel> paginationResult = new PaginationResponse<LeadPaginationModel>();

            paginationResult.items = await dBProcedureRepository.PaginateLeads(parameters);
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
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            LeadPaginationRequest paginationRequest)
        {
            var parameters = constructPaginationParams(paginationRequest);

            return await dBProcedureRepository.GetPaginateLeadsCount(parameters);
        }

        private DynamicParameters constructPaginationParams(LeadPaginationRequest paginationRequest, bool isForExport = false)
        {
            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (isForExport)
            {
                page = 1;
                rowsPerPage = -1;
            }
            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);
            parameters.Add("@search", searchTerm);

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "name";

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            var statusIds = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Any())
            {
                statusIds = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusIds", statusIds);

            var secondaryStatusIds = string.Empty;
            if (paginationRequest.SecondaryStatusIds != null && paginationRequest.SecondaryStatusIds.Any())
            {
                secondaryStatusIds = JsonConvert.SerializeObject(paginationRequest.SecondaryStatusIds);
            }
            parameters.Add("@secondaryStatusIds", secondaryStatusIds);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Any())
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            var cites = string.Empty;
            if (paginationRequest.Cities != null && paginationRequest.Cities.Any())
            {
                cites = JsonConvert.SerializeObject(paginationRequest.Cities);
            }
            parameters.Add("@cites", cites);

            var industryCodes = string.Empty;
            if (paginationRequest.IndustryCodes != null && paginationRequest.IndustryCodes.Any())
            {
                industryCodes = JsonConvert.SerializeObject(paginationRequest.IndustryCodes);
            }
            parameters.Add("@industryCodes", industryCodes);

            var secondaryResponsibleIds= string.Empty;
            if (paginationRequest.SecondaryResponsibleIds != null && paginationRequest.SecondaryResponsibleIds.Any())
            {
                secondaryResponsibleIds = JsonConvert.SerializeObject(paginationRequest.SecondaryResponsibleIds);
            }
            parameters.Add("@secondaryResponsibleIds", secondaryResponsibleIds);

            parameters.Add("@appointmentFrom", paginationRequest.AppointmentFrom);
            parameters.Add("@appointmentTill", paginationRequest.AppointmentTill);

            parameters.Add("@nextVisitFrom", paginationRequest.NextVisitFrom);
            parameters.Add("@nextVisitTill", paginationRequest.NextVisitTill);

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            parameters.Add("@employeescountfrom", paginationRequest.EmployeesCountFrom != null && paginationRequest.EmployeesCountFrom > 0 ? paginationRequest.EmployeesCountFrom : 0);
            parameters.Add("@employeescounttill", paginationRequest.EmployeesCountTill != null && paginationRequest.EmployeesCountTill > 0 ? paginationRequest.EmployeesCountTill : 0);

            parameters.Add("@showAvailable", (bool)paginationRequest.ShowAvailable);
            parameters.Add("@showOnlyAvailable", (bool)paginationRequest.ShowOnlyAvailable);
            parameters.Add("@showRecordsByResponsibleFor", paginationRequest.ShowRecordsByResponsibleFor ?? 0);
            parameters.Add("@userId", _authServices.GetUserId());

            parameters.Add("@lastUpdatedOnFrom", paginationRequest.LastUpdatedOnFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastUpdatedOnFrom) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@lastUpdatedOnTill", paginationRequest.LastUpdatedOnTill != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastUpdatedOnTill) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            /*string leadIds = string.Empty;
            if (paginationRequest.LeadIds != null && paginationRequest.LeadIds.Count > 0)
            {
                leadIds = JsonConvert.SerializeObject(paginationRequest.LeadIds);
            }
            parameters.Add("@leadIds", leadIds);*/

            return parameters;
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(BulkUpdateOnProperty bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0 && !string.IsNullOrEmpty(bulkUpdate.PropertyKey))
            {
                var updateableAllRecords = await _commonManipulations.GetAll();
                var updateableRecords = updateableAllRecords.Where(x => bulkUpdate.RecordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Count() > 0)
                {
                    var userId = _authServices.GetUserId();
                    foreach (var model in updateableRecords)
                    {
                        var oldObj = CommonHelper.Clone(model);

                        if (bulkUpdate.PropertyKey == "Responsible".ToLower()) model.Responsible = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "SecondaryResponsibleId".ToLower()) model.SecondaryResponsibleId = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "Status".ToLower()) model.Status = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "SecondaryStatus".ToLower()) model.SecondaryStatus = bulkUpdate.PropertyIntValue;

                        model.UpdatedBy = userId;
                        model.UpdatedOn = DateTime.Now;
                        var newObj = await _commonManipulations.Update(model);

                        await _leadServices.AddHistoryAsync(newObj, oldObj);
                    }
                }
                return true;
            }
            return false;
        }

        [HttpPost]
        [Route("bulk_update_on_all")]
        public async Task<ActionResult<bool>> BulkUpdateOnAll(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            LeadBulkUpdateOnAllMatched modelObj)
        {
            LeadPaginationRequest paginationRequest = modelObj.PaginationRequest;
            BulkUpdateOnProperty bulkUpdate = modelObj.LeadBulkUpdate;

            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0)
            {
                paginationRequest.rowsPerPage = 0;
                if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

                var parameters = constructPaginationParams(paginationRequest);

                var items = await dBProcedureRepository.PaginateLeads(parameters);

                var recordIds = items.Select(x => x.Id);

                var updateableAllRecords = await _commonManipulations.GetAll();
                var updateableRecords = updateableAllRecords.Where(x => recordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Count() > 0)
                {
                    var userId = _authServices.GetUserId();
                    foreach (var model in updateableRecords)
                    {
                        var oldObj = CommonHelper.Clone(model);

                        if (bulkUpdate.PropertyKey == "Responsible".ToLower()) model.Responsible = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "SecondaryResponsibleId".ToLower()) model.SecondaryResponsibleId = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "Status".ToLower()) model.Status = bulkUpdate.PropertyIntValue;
                        else if (bulkUpdate.PropertyKey == "SecondaryStatus".ToLower()) model.SecondaryStatus = bulkUpdate.PropertyIntValue;

                        model.UpdatedBy = userId;
                        model.UpdatedOn = DateTime.Now;
                        var newObj = await _commonManipulations.Update(model);

                        await _leadServices.AddHistoryAsync(newObj, oldObj);
                    }
                }
                return true;
            }
            return false;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<Lead>> Put(int id, [FromBody] Dictionary<string, object> parameters, [FromServices] ICallHistoryService callHistoryService) // Don't change Parameters to actual object here, we are using this to update only few props
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var oldObj = CommonHelper.Clone(obj);
                var newObj = await _commonManipulations.Update(obj, parameters);
                if (oldObj.Status != newObj.Status)
                {
                    await callHistoryService.UpdateLeadStatusAfter(newObj.Id, (int)newObj.Status);
                }
                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = _authServices.GetUserId();
                
                //sync to sharepoint
                newObj = await _moduleFolderServices.SyncLeadFolder(newObj);

                await _commonManipulations.Update(updateDataModel);

                await findLeadAddressAndMakeItAsDefault(newObj);
                await _leadServices.AddHistoryAsync(newObj, oldObj);

                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("send_sms_to_leads")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            var smsList = new List<SmsSendModel>();

            if (model.Phone_Numbers != null && model.Phone_Numbers.Any())
            {
                var smsModel = new SmsSendModel();
                smsModel.PhoneNumbers = model.Phone_Numbers;
                smsModel.SmsContent = model.Body;
                smsModel.ModuleId = (int)ModuleIdConstants.LEAD;
                smsModel.RecordId = -1;
                smsList.Add(smsModel);
            }
            else if (model.ids != null && model.ids.Any()) // This is the old code block
            {
                var objs = await _commonManipulations.GetMultipleWithProjection<DTO_LeadSimplifiedModelWithPhone>(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Any())
                {
                    foreach (var obj in objs)
                    {
                        if (!string.IsNullOrEmpty(obj.Phone))
                        {
                            var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.Phone}" };
                            smsModel.ModuleId = (int)ModuleIdConstants.LEAD;
                            smsModel.RecordId = obj.Id;
                            smsModel.ScheduleType = model.ScheduleType;
                            smsModel.SendAfterHours = model.SendAfterHours;
                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                            smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                            smsModel.SmsContent = model.Body; // await defaultMailContentServices.GetSmsBodyContent(new MailContentGetModel() { Action = "sms_to_lead", Module = (int)ModuleIdConstants.LEAD, RecordId = obj.Id });
                            smsList.Add(smsModel);
                        }
                    }
                }
            }

            if (smsList.Any())
            {
                await smsServices.SendMessage(smsList);
            }

            return true;
        }
        private async Task addHistoryWithCommnets(AddHistoryForLead obj)
        {
            LeadHistory leadHistory = new LeadHistory();
            leadHistory.LeadId = obj.LeadId;
            leadHistory.Comments = obj.Comments;
            leadHistory.Content = obj.Content;
            leadHistory.Type = obj.Type;
            leadHistory.MailSentId = obj.MailSentId;
            leadHistory.CreatedOn = DateTime.Now;
            leadHistory.CreatedBy = _authServices.GetUserId();
            await _leadHistoryRepo.Add(leadHistory);
        }

        private async Task bulkAddHistoryWithCommnets(BulkAddHistoryForLeadOrCustomer obj)
        {
            if (obj != null && obj.RecordData != null)
            {
                foreach (var item in obj.RecordData)
                {
                    LeadHistory leadHistory = new LeadHistory();
                    leadHistory.MailSentId = item.Key; //  MailSentHistoryId
                    leadHistory.Comments = obj.Comments;
                    leadHistory.Content = obj.Content;
                    leadHistory.Type = obj.Type;
                    leadHistory.LeadId = item.Value; // LeadId
                    leadHistory.CreatedOn = DateTime.Now;
                    leadHistory.CreatedBy = _authServices.GetUserId();
                    await _leadHistoryRepo.Add(leadHistory);
                }
            }
        }

        private async Task findLeadAddressAndMakeItAsDefault(Lead lead)
        {
            if (!string.IsNullOrEmpty(lead.Address))
            {
                // sync customer address to customer's default address
                var custoemrAddresses = await _leadAddressRepository.GetMultiple(x => x.Lead_Id == lead.Id);

                if (custoemrAddresses != null && custoemrAddresses.Any())
                {
                    var matchingLeadAddress = custoemrAddresses.FirstOrDefault(x => !string.IsNullOrEmpty(x.Address1) && x.Address1.ToLower().Trim() == lead.Address.ToLower().Trim());
                    if (matchingLeadAddress != null)
                    {
                        foreach (var address in custoemrAddresses)
                        {
                            address.IsDefault = address.Id == matchingLeadAddress.Id;

                            await _leadAddressRepository.Update(address);
                        }
                    }
                }
            }
        }
    }
}

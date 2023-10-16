using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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

        public LeadsController(IDBRepository<Lead> commonManipulations,
            IDBRepository<LeadHistory> leadHistoryRepo,
            IDBRepository<Customer> customerManipulations,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _customerManipulations = customerManipulations;
            _leadHistoryRepo = leadHistoryRepo;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<Lead>>> Get()
        {
            var listOfLeads = await _commonManipulations.GetAll();
            return listOfLeads.OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Lead>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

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
        public async Task<IEnumerable<Lead>> BulkSaveFor1881(
           [FromBody] List<Lead> leadData,
           [FromServices] ILeadService leadService)
        {
            List<Lead> result = new List<Lead>();
            if (leadData != null && leadData.Count > 0)
            {
                foreach (var item in leadData)
                {
                    Lead leadDetail = new Lead();

                    bool isCustomerExists = await leadService.IsCustomerNameExists(0, item.Name);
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


        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] ILeadService leadService, MultipleIntIds ids)
        {
            string filePath = await leadService.ExportLeads(ids.ids);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<Dictionary<string, List<string>>>> ImportExcel(bool importOnlyNew, [FromServices] ILeadService leadService)
        {
            Dictionary<string, List<string>> duplicates = new Dictionary<string, List<string>>();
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

                        duplicates = await leadService.ImportLeads(fullPath, importOnlyNew);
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
                    return leadHistories;
                }
            }
            return new List<LeadHistoryWrapper>();
        }

        [HttpPost("is_customer_exists/{id}")]
        public async Task<ActionResult<bool>> IsCustomerExists(int id, CustomerExistsModel model,
            [FromServices] ILeadService leadService)
        {
            bool customerExists = await leadService.IsCustomerNameExists(id, model.Name);
            return customerExists;
        }

        [HttpPost]
        [Route("convert_to_customer/{id}")]
        public async Task<ActionResult<Customer>> ConvertLeadToCustomer(int id,
            [FromServices] ICustomerService customerServices,
            [FromServices] IBinServices binServices,
            [FromServices] IDBRepository<Note> notesRepository,
            [FromServices] IDBRepository<Appointment> appointmentRepository,
            [FromServices] IDBRepository<LeadContact> leadContactRepository,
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

                var newCustomer = await customerServices.CreateAsync(customer);

                var allLeadsNotes = await notesRepository.GetMultiple(x => x.LeadId == id);
                foreach (var noteObj in allLeadsNotes)
                {
                    noteObj.LeadId = 0;
                    noteObj.CustomerId = newCustomer.Id;
                    await notesRepository.Update(noteObj);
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

                // remove the lead and it's related data
                await binServices.AddToBin((int)ModuleIdConstants.LEAD, leadObj);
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
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);


            var statusIds = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Count > 0)
            {
                statusIds = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusIds", statusIds);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Count > 0)
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            parameters.Add("@appointmentFrom", paginationRequest.AppointmentFrom);
            parameters.Add("@appointmentTill", paginationRequest.AppointmentTill);
            
            parameters.Add("@nextVisitFrom", paginationRequest.NextVisitFrom);
            parameters.Add("@nextVisitTill", paginationRequest.NextVisitTill);

            PaginationResponse<LeadPaginationModel> leadPaginationResult = new PaginationResponse<LeadPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            leadPaginationResult.items = await dBProcedureRepository.PaginateLeads(parameters);
            leadPaginationResult.total = leadPaginationResult.items != null && leadPaginationResult.items.Count() > 0 ? (int)leadPaginationResult.items.FirstOrDefault().Total : 0;

            return leadPaginationResult;
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(LeadBulkUpdate bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0)
            {
                var updateableRecords = await _commonManipulations.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Count() > 0)
                {
                    var userId = _authServices.GetUserId();
                    if (bulkUpdate.ResponsibleId != 0 || bulkUpdate.StatusId != 0)
                    {
                        foreach (var model in updateableRecords)
                        {
                            var oldObj = CommonHelper.Clone(model);
                            if (bulkUpdate.ResponsibleId != 0) model.Responsible = bulkUpdate.ResponsibleId;
                            if (bulkUpdate.StatusId != 0) model.Status = bulkUpdate.StatusId;
                            model.UpdatedBy = userId;
                            model.UpdatedOn = DateTime.Now;
                            var newObj = await _commonManipulations.Update(model);

                            await addHistoryAsync(newObj, oldObj);
                        }
                    }
                }
                return true;
            }
            return false;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Lead>> Put(int id, [FromBody] Dictionary<string, object> parameters, [FromServices] ICallHistoryService callHistoryService)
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
                await _commonManipulations.Update(updateDataModel);

                await addHistoryAsync(newObj, oldObj);

                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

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
            if (model.ids != null && model.ids.Count > 0)
            {
                var objs = await _commonManipulations.GetMultipleWithProjection<DTO_LeadSimplifiedModelWithPhone>(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Count() > 0)
                {
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        if (!string.IsNullOrEmpty(obj.Phone))
                        {
                            var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? "+47" : obj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.To = $"{dialCode}{obj.Phone}";
                            smsModel.SmsContent = model.Body; // await defaultMailContentServices.GetSmsBodyContent(new MailContentGetModel() { Action = "sms_to_lead", Module = (int)ModuleIdConstants.LEAD, RecordId = obj.Id });
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Count > 0)
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }

        private async Task<bool> addHistoryAsync(Lead newObj, Lead obj)
        {
            if (isStatusChanged(newObj, obj))
            {
                // Status is changed add History!
                LeadHistory leadHistory = new LeadHistory();
                leadHistory.LeadId = newObj.Id;
                leadHistory.OldStatus = obj.Status;
                leadHistory.NewStatus = newObj.Status;
                leadHistory.CreatedOn = DateTime.Now;
                leadHistory.Comments = "Updated!";
                leadHistory.CreatedBy = _authServices.GetUserId();
                await _leadHistoryRepo.Add(leadHistory);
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
                    leadHistory.LeadId = item.Key; // LeadId
                    leadHistory.Comments = obj.Comments;
                    leadHistory.Content = obj.Content;
                    leadHistory.Type = obj.Type;
                    leadHistory.MailSentId = item.Value; // MailSentHistoryId
                    leadHistory.CreatedOn = DateTime.Now;
                    leadHistory.CreatedBy = _authServices.GetUserId();
                    await _leadHistoryRepo.Add(leadHistory);
                }
            }
        }

        private bool isStatusChanged<T>(T model1, T model2)
        {
            Type type = typeof(T);
            PropertyInfo[] properties = type.GetProperties();

            foreach (PropertyInfo property in properties)
            {
                Lead toBeUpdated = (Lead)(object)model2;
                if (property.Name == "Status")
                {
                    Lead savedModel = (Lead)(object)model1;
                    return savedModel.Status != toBeUpdated.Status;
                }
            }
            return false;
        }
    }
}

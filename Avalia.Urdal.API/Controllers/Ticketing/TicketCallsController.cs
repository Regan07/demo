using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketCallsController : ControllerBase
    {
        //private readonly IDBRepository<TicketCall> _dBRepository;
        //private readonly IAuthServices _authServices;
        //private readonly IDataRepository _dataRepository;
        //private readonly IDBProcedureRepository _dbProcedureRepositry;
        //private readonly IDBRepository<Module> _moduleRepository;
        //private readonly IDBRepository<ModuleField> _moduleFieldsRepository;
        //private readonly IDBRepository<UserGroup> _userGroupsRepository;
        //private readonly IDBRepository<UserSetting> _userRepository;
        //private string _userId = string.Empty;
        //IDBRepository<OutlookObjectReference> _outlookObjectRefencesRepository;

        //public TicketCallsController(IDBRepository<TicketCall> callsManipulations,
        //    IAuthServices authServices,
        //    IDataRepository dataRepository,
        //    IDBProcedureRepository dbProcedureRepository,
        //    IDBRepository<Module> moduleRepository,
        //    IDBRepository<ModuleField> moduleFieldsRepository,
        //    IDBRepository<UserSetting> userRepository, IDBRepository<OutlookObjectReference> outlookObjectRefencesRepository)
        //{
        //    _dBRepository = callsManipulations;
        //    _authServices = authServices;
        //    _dataRepository = dataRepository;
        //    _dbProcedureRepositry = dbProcedureRepository;
        //    _userRepository = userRepository;
        //    _moduleRepository = moduleRepository;
        //    _moduleFieldsRepository = moduleFieldsRepository;
        //    _outlookObjectRefencesRepository = outlookObjectRefencesRepository;
        //    _userId = _authServices.GetUserId();

        //}

        //[HttpGet]
        //public async Task<ActionResult<List<TicketCall>>> Get()
        //{
        //    return await _dBRepository.GetAll();
        //}

        //[HttpGet("id")]
        //public async Task<ActionResult<TicketCallWithModuleDataNames>> Get(string id,
        //    [FromServices] IMapper mapper)
        //{
        //    var callobj = await _dBRepository.GetSingle(x => x._id == id);
        //    if (callobj != null)
        //    {
        //        TicketCallWithModuleDataNames callWithModuleInfo = mapper.Map<TicketCallWithModuleDataNames>(callobj);
        //        var moduleObj = await _moduleRepository.GetSingle(x => x._id == callobj.ModuleId);
        //        if (moduleObj != null)
        //        {
        //            callWithModuleInfo.ModuleLabel = moduleObj.Label;
        //            var moduleRecordObj = await _dataRepository.GetSingle(moduleObj.Name, x => x._id == callobj.RecordId);
        //            if (moduleRecordObj != null && moduleRecordObj.Data != null)
        //            {
        //                callWithModuleInfo.ModuleRecordName = moduleRecordObj.Data.ContainsKey("name") && moduleRecordObj.Data["name"] != null ? moduleRecordObj.Data["name"].ToString() : string.Empty;
        //            }
        //        }

        //        return callWithModuleInfo;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //[HttpGet("get_calls_and_events/{ticket_id}")]
        //public async Task<ActionResult<TicketActivitiesResponse>> GetCallsAndEvents(string ticket_id,
        //    [FromServices] IDBRepository<UserGroup> userGroupsRepository,
        //    [FromServices] IMapper mapper
        //    )
        //{
        //    var activitiesResult = new TicketActivitiesResponse();
        //    activitiesResult.Calls = new List<TicketCallWithModuleDataNames>();
        //    activitiesResult.Events = new List<dynamic>();

        //    var allModules = await _moduleRepository.GetAll(); //  (
        //    // Get ticket calls
        //    var listOfCallObjects = await _dBRepository.GetMultiple(x => x.TicketId == ticket_id && !x.Deleted);
        //    if (listOfCallObjects != null && listOfCallObjects.Count() > 0)
        //    {
        //        foreach (var callObject in listOfCallObjects)
        //        {
        //            TicketCallWithModuleDataNames callWithModuleInfo = mapper.Map<TicketCallWithModuleDataNames>(callObject);
        //            var moduleObj = allModules.FirstOrDefault(x => x._id == callObject.ModuleId);
        //            if (moduleObj != null)
        //            {
        //                callWithModuleInfo.ModuleLabel = moduleObj.Label;
        //                var moduleRecordObj = await _dataRepository.GetSingle(moduleObj.Name, x => x._id == callObject.RecordId);
        //                if (moduleRecordObj != null && moduleRecordObj.Data != null)
        //                {
        //                    callWithModuleInfo.ModuleRecordName = moduleRecordObj.Data.ContainsKey("name") && moduleRecordObj.Data["name"] != null ? moduleRecordObj.Data["name"].ToString() : string.Empty;
        //                }
        //                activitiesResult.Calls.Add(callWithModuleInfo);
        //            }
        //        }
        //    }

        //    // Get Ticket events 
        //    var listOfEventObjects = await _dataRepository.GetMultiple(DefaultModules.EVENT, x => x.TicketId == ticket_id);
        //    if (listOfEventObjects != null && listOfEventObjects.Count() > 0)
        //    {
        //        var moduleObj = allModules.FirstOrDefault(x => x.Name == DefaultModules.EVENT);
        //        if (moduleObj != null)
        //        {
        //            for (int i = 0; i < listOfEventObjects.Count; i++)
        //            {
        //                var obj = await _dataRepository.GetSingle(DefaultModules.EVENT, x => x._id == listOfEventObjects[i]._id);
        //                if (obj != null)
        //                {
        //                    var userObj = await _userRepository.GetSingle(x => x._id == _userId);
        //                    var userGroups = new List<UserGroup>();
        //                    if (userObj.Groups != null)
        //                    {
        //                        var userGroupsFromDB = await userGroupsRepository.GetMultiple(x => !x.Deleted && userObj.Groups != null && userObj.Groups.Contains(x._id));
        //                        userGroups = userGroupsFromDB.ToList();
        //                        if (userGroups == null)
        //                        {
        //                            userGroups = new List<UserGroup>();
        //                        }
        //                    }

        //                    var response = await _moduleFieldsRepository.GetMultiple(x => x.Module_Id == moduleObj._id);
        //                    var allModuleFields = response.ToList();
        //                    var moduleLookupFields = constructModuleLookup(moduleObj, allModuleFields);
        //                    var paginationRequest = new ModulePaginationRequest();
        //                    paginationRequest.Id = obj._id;
        //                    dynamic moduleRecordResult;
        //                    if (obj.Deleted == true)
        //                    {
        //                        moduleRecordResult = await _dbProcedureRepositry.RestoreUpgradePaginateModule(DefaultModules.EVENT, userObj, paginationRequest, moduleObj, allModuleFields, moduleLookupFields, userGroups, true);  // GetByIdRestoreUpgrade(module, id, dBProcedureRepository, userGroupsRepository, outlookObjectRefencesRepository, usersRepository);
        //                    }
        //                    else
        //                    {
        //                        List<ModuleField> listOfFields = new List<ModuleField>();
        //                        moduleRecordResult = await _dbProcedureRepositry.UpgradePaginateModule(DefaultModules.EVENT, userObj, paginationRequest, moduleObj, allModuleFields, listOfFields, moduleLookupFields, userGroups, true);
        //                    }

        //                    var recordObj = moduleRecordResult.Data;

        //                    if (moduleObj.Name == DefaultModules.EVENT)
        //                    {
        //                        try
        //                        {
        //                            //check for meeting url
        //                            var outlookObjReferenceObj = await _outlookObjectRefencesRepository.GetSingle(x => x.ModuleId == moduleObj._id && x.ModuleObjId == obj._id);
        //                            if (outlookObjReferenceObj != null)
        //                            {
        //                                recordObj.meetingurl = outlookObjReferenceObj.MeetingUrl;
        //                            }
        //                        }
        //                        catch (Exception ex) { }
        //                    }

        //                    activitiesResult.Events.Add(recordObj);
        //                }

        //            }
        //        }
        //    }

        //    return activitiesResult;
        //}

        //[HttpPost]
        //public async Task<ActionResult<TicketCall>> Post(TicketCall call)
        //{
        //    call.Created_By = _authServices.GetUserId();
        //    call.Created_At = DateTime.Now; // _authServices.GetUserId();
        //    return await _dBRepository.Add(call);
        //}

        //[HttpPut("{id}")]
        //public async Task<ActionResult<TicketCall>> Put(string id, TicketCall call)
        //{
        //    var obj = await _dBRepository.GetSingle(x => x._id == id);
        //    if (obj != null)
        //    {
        //        call.Modified_At = DateTime.Now;
        //        call.Modified_By = _authServices.GetUserId();
        //        var newObj = await _dBRepository.Update(x => x._id == id, call);
        //        return newObj;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}


        //[HttpPut]
        //[Route("update_from_inline/{id}")]
        //public async Task<ActionResult<TicketCall>> Put(string id, [FromBody] Dictionary<string, object> parameters)
        //{
        //    var obj = await _dBRepository.GetSingle(x => x._id == id);
        //    if (obj != null)
        //    {
        //        parameters.Add("Modified_At", DateTime.Now);
        //        parameters.Add("Modified_By", _authServices.GetUserId());
        //        var newObj = await _dBRepository.Update(x => x._id == id, parameters);
        //        return newObj;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //[HttpDelete("{id}")]
        //public async Task<ActionResult<bool>> SoftDelete(string id)
        //{
        //    var obj = await _dBRepository.GetSingle(x => x._id == id);
        //    if (obj != null)
        //    {
        //        obj.Deleted = true;
        //        obj.Modified_At = DateTime.Now;
        //        obj.Modified_By = _authServices.GetUserId();
        //        await _dBRepository.Update(x => x._id == obj._id, obj);
        //        return true;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //[HttpDelete]
        //[Route("delete_multiple")]
        //public async Task<ActionResult<bool>> SoftDeleteMultiple(MultipleIds ids)
        //{
        //    if (ids != null && ids.ids != null)
        //    {
        //        var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x._id));
        //        if (objs != null && objs.Count() > 0)
        //        {
        //            foreach (var obj in objs)
        //            {
        //                obj.Deleted = true;
        //                obj.Modified_At = DateTime.Now;
        //                obj.Modified_By = _authServices.GetUserId();
        //                await _dBRepository.Update(x => x._id == obj._id, obj);
        //            }
        //            return true;
        //        }
        //        return false;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //private List<ModuleFieldForPagination> constructModuleLookup(Module moduleObj, List<ModuleField> allModuleFields)
        //{
        //    //add the module lookup fields as submodules so that they appear on the list page
        //    List<ModuleFieldForPagination> moduleLookupFields = new List<ModuleFieldForPagination>();
        //    if (moduleObj != null)
        //    {
        //        var fieldsAsModule = allModuleFields.Where(x => x.Type == (int)CrmFieldType.SELECT && !string.IsNullOrEmpty(x.Default_Value)).ToList();
        //        foreach (var item in fieldsAsModule)
        //        {
        //            if (!string.IsNullOrEmpty(item.Default_Value))
        //            {
        //                var defaultValue = JsonConvert.DeserializeObject<SelectFieldDefaultValue>(item.Default_Value);
        //                if (defaultValue != null && defaultValue.selectType == "module")
        //                {
        //                    moduleLookupFields.Add(new ModuleFieldForPagination
        //                    {
        //                        FieldName = item.Name,
        //                        Module = defaultValue.selectedModule,
        //                        IsMultiSelect = defaultValue.is_multiselect
        //                    });
        //                }
        //            }
        //        }

        //        //look for user lookup fields
        //        var userFields = allModuleFields.Where(x => x.Type == (int)CrmFieldType.USER);
        //        foreach (var item in userFields)
        //        {
        //            var moduleFieldForPagination = new ModuleFieldForPagination
        //            {
        //                FieldName = item.Name,
        //                Module = "User"
        //            };
        //            if (!string.IsNullOrEmpty(item.Default_Value))
        //            {
        //                try
        //                {
        //                    var defaultValue = JsonConvert.DeserializeObject<SelectFieldDefaultValue>(item.Default_Value);
        //                    if (defaultValue != null)
        //                    {
        //                        moduleFieldForPagination.IsMultiSelect = defaultValue.is_multiselect;
        //                    }
        //                }
        //                catch (JsonReaderException)
        //                {
        //                    var defaultValue = JsonConvert.DeserializeObject<MultiSelectSelectFieldDefaultValue>(item.Default_Value);
        //                    if (defaultValue != null)
        //                    {
        //                        moduleFieldForPagination.IsMultiSelect = defaultValue.is_multiselect;
        //                    }
        //                }
        //            }
        //            moduleLookupFields.Add(moduleFieldForPagination);
        //        }
        //    }
        //    return moduleLookupFields;
        //}
    }
}

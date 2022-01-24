using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.ToDo;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Avalia.Urdal.API.Models.PaginationWrapper;

namespace Avalia.Urdal.API.Controllers
{
   // [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IDBRepository<ToDo> _toDoList;
        private readonly IAuthServices _authServices;
        public ToDoController(IDBRepository<ToDo> toDoList, IAuthServices authServices)
        {
            _toDoList = toDoList;
            _authServices = authServices;
        }
        [HttpGet]
        public ActionResult<List<ToDo>> Get()
        {
            return _toDoList.GetAll().OrderBy(x => x.Title).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<ToDo> Get(int id)
        {
            var obj = _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet]
        [Route("GetToDoStatusType")]
        public ActionResult<List<ToDoStatusTypeModel>> GetToDoStatusType()
        {
            return getToDoStatus();
        }
        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<ToDo> pDOData, PDOQuery query)//, Query query
        {
           
            var result = pDOData.Run(query);
            return result;
        }
        [HttpPost]
        [Route("paginate_filter")]
        public ActionResult<ToDoResult> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ToDoSearchRequest paginationRequest)
        {
         int   start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            parameters.Add("@assignedTo", paginationRequest.assignedTo);
            string _taskStatus = string.Empty;
            if (paginationRequest.taskStatus != null && paginationRequest.taskStatus.Count > 0)
            {
                _taskStatus = string.Join(",", paginationRequest.taskStatus);
            }
            parameters.Add("@taskStatus", _taskStatus);
            if (string.IsNullOrEmpty(paginationRequest.dueDate))
            {
                parameters.Add("@dueDate", "");
            }
            else
            {
                parameters.Add("@dueDate", paginationRequest.dueDate);
            }
            
            return dBProcedureRepository.GetToDoPaginationList(parameters);
        }
            [HttpPost]
        public ActionResult<ToDo> Post(ToDo obj)
        {
            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedDate = DateTime.Now;
            obj.ReminderMe = false;
            obj.IsReminderSent = false;
            obj.AddToMyDay = false;
            //  obj.TaskStatus = "New";
            if (obj.TaskStatus == "In Process")
            {
                if (obj.StartDate == null)
                {
                    obj.StartDate = DateTime.Now;
                }
                else
                {
                    obj.StartDate = obj.StartDate;
                }

            }
            else if (obj.TaskStatus == "Completed")
            {
                if (obj.CompleteDate == null)
                {
                    obj.CompleteDate = DateTime.Now;
                }
                else
                {
                    obj.CompleteDate = obj.CompleteDate;
                }
            }
            var newObj = _toDoList.Add(obj);
            return newObj;
        }
        [HttpPost]
        [Route("UpdateToDoStatus")]
        public ActionResult<ToDo> UpdateToDoStatus(int id, String TaskStatus)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                
                _exitData.TaskStatus = TaskStatus;
                if (TaskStatus == "In Process")
                {
                    _exitData.StartDate = DateTime.Now;
                }
                else if (TaskStatus == "Completed")
                {
                    _exitData.CompleteDate = DateTime.Now;
                }
                var newObj = _toDoList.Add(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        [Route("AddToMyDay")]
        public ActionResult<ToDo> AddToMyDay(int id)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                if (_exitData.AddToMyDay==true)
                {
                    _exitData.AddToMyDay = false;
                }
                else
                {
                    _exitData.AddToMyDay = true;
                }
                var newObj = _toDoList.Add(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        [Route("ReminderMe")]
        public ActionResult<ToDo> ReminderMe(int id,bool ReminderMe, DateTime ReminderDateTime)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                _exitData.ReminderMe = ReminderMe;
                _exitData.IsReminderSent = false;
                _exitData.ReminderDateTime = ReminderDateTime;
                var newObj = _toDoList.Add(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPut("{id}")]
        public ActionResult<ToDo> Put(int id, ToDo obj)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.Title = obj.Title;
                _exitData.Description = obj.Description;
                _exitData.TaskStatus = obj.TaskStatus;
                _exitData.ToDoListId = obj.ToDoListId;
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                _exitData.DueDate = obj.DueDate;
                _exitData.AssignedTo = obj.AssignedTo;
                if (obj.AssignedTo!=0 && obj.AssignedTo!= _exitData.AssignedTo)
                {
                    _exitData.AssignedDate = DateTime.Now;
                }
                if (obj.TaskStatus == "In Process")
                {
                    if (obj.StartDate == null)
                    {
                        _exitData.StartDate = DateTime.Now;
                    }
                    else
                    {
                        _exitData.StartDate = obj.StartDate;
                    }
                    _exitData.CompleteDate = null;
                }
                else if (obj.TaskStatus == "Completed")
                {
                    if (obj.CompleteDate == null)
                    {
                        _exitData.CompleteDate = DateTime.Now;
                    }
                    else
                    {
                        _exitData.CompleteDate = obj.CompleteDate;
                    }
                }
                var newObj = _toDoList.Update(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _toDoList.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _toDoList.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
        private List<ToDoStatusTypeModel> getToDoStatus()
        {
            List<ToDoStatusTypeModel> _list = new List<ToDoStatusTypeModel>();
             _list.Add(new ToDoStatusTypeModel { Id = 1, Name = "New" });
            _list.Add(new ToDoStatusTypeModel { Id = 2, Name = "In Process" });
            _list.Add(new ToDoStatusTypeModel { Id = 3, Name = "Canceled" });
            _list.Add(new ToDoStatusTypeModel { Id = 4, Name = "Closed" });
            _list.Add(new ToDoStatusTypeModel { Id = 5, Name = "Hold" });
            _list.Add(new ToDoStatusTypeModel { Id = 6, Name = "Partially Completed" });
            _list.Add(new ToDoStatusTypeModel { Id = 7, Name = "Completed" });
           
           return _list;
        }

    }
}

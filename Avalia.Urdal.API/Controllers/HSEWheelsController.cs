using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class HSEWheelsController : ControllerBase
    {
        private readonly IDBRepository<HSEWheel> _commonManipulations;
        private readonly IDBRepository<HSECircle> _circleManipulations;
        private readonly IDBRepository<ToDo> _taskManipulations;
        private readonly IDBRepository<ToDoStatusType> _taskStatusManipulations;
        public HSEWheelsController(IDBRepository<HSEWheel> commonManipulations,
            IDBRepository<HSECircle> circleManipulations,
            IDBRepository<ToDo> taskManipulations,
            IDBRepository<ToDoStatusType> taskStatusManipulations)
        {
            _commonManipulations = commonManipulations;
            _circleManipulations = circleManipulations;
            _taskManipulations = taskManipulations;
            _taskStatusManipulations = taskStatusManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<HSEWheel>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HSEWheel>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_wheels_with_circles")]
        public async Task<ActionResult<List<HSEWheelModel>>> GetWheelsWithCircles()
        {
            List<HSEWheelModel> hSEWheels = new List<HSEWheelModel>();
            var listOfWheels = await _commonManipulations.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            var listOfCircles = await _circleManipulations.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            var listOfTasks = await _taskManipulations.GetAll();
            var completedTaskStatus = await _taskStatusManipulations.GetSingle(x => x.IsClosed != null && (bool)x.IsClosed);
            if (listOfWheels != null)
            {
                foreach (var hSEWheel in listOfWheels)
                {
                    HSEWheelModel wheelModel = new HSEWheelModel();
                    wheelModel.Wheel = new HSEWheel();
                    wheelModel.Wheel.Name = hSEWheel.Name;
                    wheelModel.Wheel.Id = hSEWheel.Id;
                    wheelModel.Circles = new List<HSECircleModel>();
                    List<HSECircleModel> hSECircles = new List<HSECircleModel>();
                    var circles = listOfCircles.Where(x => x.HSEWheelId == hSEWheel.Id);
                    circles = circles.ToList().OrderBy(x => x.SortOrder_No);
                    var clonedCircles = JsonConvert.SerializeObject(circles);
                    List<HSECircleModel> allHSEWheelCircles = JsonConvert.DeserializeObject<List<HSECircleModel>>(clonedCircles);

                    foreach (var circle in allHSEWheelCircles)
                    {
                        DateTime? beforeDueDate = circle.DueDate != null ? circle.DueDate.Value.AddMonths(-1) : null;
                        var allTasks = listOfTasks.Where(x => x.HSECircleId == circle.Id).ToList();
                        if (allTasks == null) allTasks = new List<ToDo>();
                        var completedTasks = new List<ToDo>();
                        if (completedTaskStatus != null)
                        {
                            completedTasks = allTasks.Where(x => x.TaskStatusId != null && x.TaskStatusId == completedTaskStatus.Id).ToList();
                        }

                        if (completedTasks.Count > 0 && completedTasks.Count == allTasks.Count)
                        {
                            circle.Color = "#33ab2f";
                        }
                        else if (completedTaskStatus != null && allTasks.Any(x => x.DueDate != null && x.DueDate < DateTime.Now && (x.TaskStatusId != null && x.TaskStatusId != completedTaskStatus.Id)))
                        {
                            circle.Color = "#f84848";
                        }
                        else if (completedTaskStatus != null && beforeDueDate != null && allTasks.Any(x => DateTime.Now >= beforeDueDate && x.TaskStatusId != completedTaskStatus.Id))
                        {
                            circle.Color = "#c6ca2d";
                        }
                        hSECircles.Add(circle);
                    }

                    wheelModel.Circles = hSECircles;

                    hSEWheels.Add(wheelModel);
                }
                return hSEWheels;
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
            [FromServices] IPDOData<HSEWheel> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<HSEWheel>> Post(HSEWheel obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HSEWheel>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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

    }
}
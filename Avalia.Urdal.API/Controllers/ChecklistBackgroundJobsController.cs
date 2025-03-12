using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using Microsoft.IdentityModel.Tokens;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChecklistBackgroundJobsController : ControllerBase
    {
        private readonly IDBRepository<ChecklistBackgroundJob> _commonManipulations;
        public ChecklistBackgroundJobsController(IDBRepository<ChecklistBackgroundJob> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpPost]
        [Route("schedule_job")]
        public ActionResult ScheduleJob(
            [FromServices] IAuthServices authServices,
            [FromServices] IChecklistBackgroundJobHangfireServices checklistBackgroundJobHangfireServices,
            [FromBody] ChecklistBackgroundJobScheduleModel model)
        {
            var userId = authServices.GetUserId();
            var dbName = authServices.GetDbName();
            checklistBackgroundJobHangfireServices.EnqueueBackgroundJob(model, userId, dbName);

            return Ok();
        }

        [HttpPost]
        [Route("cancel_scheduled_job")]
        public async Task<ActionResult> CancelScheduledJob(
            [FromServices] IAuthServices authServices,
            [FromServices] IChecklistBackgroundJobHangfireServices checklistBackgroundJobHangfireServices,
            [FromBody] ChecklistBackgroundJobScheduleCanelModel model)//, Query query
        {
            var userId = authServices.GetUserId();
            var dbName = authServices.GetDbName();
            if (model.Action != null && model.Action.Any())
            {
                foreach (var  action in model.Action)
                {

                    await checklistBackgroundJobHangfireServices.DeleteExistingBackgroundJobs(dbName, model.ChecklistId, model.FieldUniqueId, action);
                }
            }

            return Ok();
        }
    }
}
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class CalendarController : ControllerBase
    {
        private readonly IOutlookHangfireServices _outlookHangfireServices;
        private readonly IAuthServices _authServices;
        public CalendarController(IOutlookHangfireServices outlookHangfireServices,
                                IAuthServices authServices)
        {
            _authServices = authServices;
            _outlookHangfireServices = outlookHangfireServices;
        }
        
        [HttpPost]
        [Route("sync_outlook_events")]
        public ActionResult<bool> GetOrdersCostVsEarningChart(
            [FromServices] IAdminDBRepository<SharePointCredential> sharepointCredentialRepository,
            [FromBody] OutlookSyncBetweenDateModel model)
        {

            var username = _authServices.GetUserName();
            var domain = _authServices.GetDomain();

            var sharepoiintCredential = sharepointCredentialRepository.GetSingle(x => x.Username.ToLower().Trim() == username.ToLower().Trim());
            if (sharepoiintCredential == null)
            {
                throw new Exception("Sharepoint credential doesn't exist for the activve user");
            }
            
            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => _outlookHangfireServices.SyncEventsBetweenTwoDates(username, domain, model.StartDate, model.EndDate)),
                new Hangfire.States.EnqueuedState("critical")
            );
            
            return true;
        }
    }
}

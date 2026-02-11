using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class UniMicroController : ControllerBase
    {
        private readonly ILoggerManager _loggerManager;

        public UniMicroController(
            ILoggerManager loggerManager)
        {
            _loggerManager = loggerManager;
        }

        [HttpPost]
        [Route("customer")]
        public ActionResult<bool> CustomerEvent(
            [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
            string domain,
            UniMicroEventResponse model)
        {
            _loggerManager.LogInfo($"UniMicro customer event received for domain: {domain}");
            _loggerManager.LogInfo("Response: " + JsonConvert.SerializeObject(model));
            
            if (model != null && model.Entity != null)
            {
                _loggerManager.LogInfo($"Scheduling customer sync job for domain: {domain}, EntityID: {model.EntityID}");
                Hangfire.BackgroundJob.Schedule(
                    () => uniMicroHangfireServices.SyncCustomerFromUniMicroWithHangfire(domain, model),
                    TimeSpan.FromSeconds(10));
            }
            
            return true;
        }

        [HttpPost]
        [Route("product")]
        public ActionResult<bool> ProductEvent(
            [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
            string domain,
            UniMicroEventResponse model)
        {
            _loggerManager.LogInfo($"UniMicro product event received for domain: {domain}");
            _loggerManager.LogInfo("Response: " + JsonConvert.SerializeObject(model));
            
            if (model != null && model.Entity != null)
            {
                _loggerManager.LogInfo($"Scheduling product sync job for domain: {domain}, EntityID: {model.EntityID}");
                Hangfire.BackgroundJob.Schedule(
                    () => uniMicroHangfireServices.SyncProductFromUniMicroWithHangfire(domain, model),
                    TimeSpan.FromSeconds(10));
            }
            
            return true;
        }

        [HttpPost]
        [Route("supplier")]
        public ActionResult<bool> SupplierEvent(
            [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
            string domain,
            UniMicroEventResponse model)
        {
            _loggerManager.LogInfo($"UniMicro supplier event received for domain: {domain}");
            _loggerManager.LogInfo("Response: " + JsonConvert.SerializeObject(model));
            
            if (model != null && model.Entity != null)
            {
                _loggerManager.LogInfo($"Scheduling supplier sync job for domain: {domain}, EntityID: {model.EntityID}");
                Hangfire.BackgroundJob.Schedule(
                    () => uniMicroHangfireServices.SyncSupplierFromUniMicroWithHangfire(domain, model),
                    TimeSpan.FromSeconds(10));
            }
            
            return true;
        }

        [HttpPost]
        [Route("order")]
        public ActionResult<bool> OrderEvent(
            [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
            string domain,
            UniMicroEventResponse model)
        {
            _loggerManager.LogInfo($"UniMicro order event received for domain: {domain}");
            _loggerManager.LogInfo("Response: " + JsonConvert.SerializeObject(model));
            
            if (model != null && model.Entity != null)
            {
                _loggerManager.LogInfo($"Scheduling order sync job for domain: {domain}, EntityID: {model.EntityID}");
                Hangfire.BackgroundJob.Schedule(
                    () => uniMicroHangfireServices.SyncOrderFromUniMicroWithHangfire(domain, model),
                    TimeSpan.FromSeconds(10));
            }
            
            return true;
        }

        [HttpPost]
        [Route("project")]
        public ActionResult<bool> ProjectEvent(
            [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
            string domain,
            UniMicroEventResponse model)
        {
            _loggerManager.LogInfo($"UniMicro project event received for domain: {domain}");
            _loggerManager.LogInfo("Response: " + JsonConvert.SerializeObject(model));
            
            if (model != null && model.Entity != null)
            {
                _loggerManager.LogInfo($"Scheduling project sync job for domain: {domain}, EntityID: {model.EntityID}");
                Hangfire.BackgroundJob.Schedule(
                    () => uniMicroHangfireServices.SyncProjectFromUniMicroWithHangfire(domain, model),
                    TimeSpan.FromSeconds(10));
            }
            
            return true;
        }
    }
}
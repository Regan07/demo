using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationTemplateController : ControllerBase
    {
        private readonly IDBRepository<NotificationTemplate> _notificationTemplate;
        public NotificationTemplateController(IDBRepository<NotificationTemplate> notificationTemplate)
        {
            _notificationTemplate = notificationTemplate;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<NotificationTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_notification_template/{id}")]
        public async Task<ActionResult<NotificationTemplateViewModel>> GetNotificationTemplateWithPlaceholders(int id)
        {
            var obj = await _notificationTemplate.GetById(id);
            if (obj != null)
            {
                NotificationTemplateViewModel result = new NotificationTemplateViewModel()
                {
                    NotificationTemplate = obj,
                    Placeholders = GetNotificationTemplatePlaceholders(obj.TypeCode)
                };

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultBase>> Put(int id, NotificationTemplate request)
        {
            var obj = await _notificationTemplate.GetById(id);
            if (obj != null)
            {

                //string _erroMessage = string.Empty;
                //var placehodlers = GetNotificationTemplatePlaceholders(request.TypeCode);

                // mandatory check
                //foreach (var keyword in placehodlers)
                //    {
                //        if (!request.EmailTemplate.Contains(keyword))
                //        {
                //            _erroMessage = _erroMessage + keyword + " keyword is missing!" + System.Environment.NewLine;
                //        }
                //    }

                //if (!string.IsNullOrEmpty(_erroMessage))
                //{
                //    return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = _erroMessage };
                //}


                obj.EmailTemplate = request.EmailTemplate;
                obj.Subject = request.Subject;
                obj.SMSTemplate = request.SMSTemplate;
                obj.Title = request.Title;
                obj.IsActive = request.IsActive;
                obj.NotifyBefore = request.NotifyBefore;
                obj.NotifyBeforeBy = request.NotifyBeforeBy;
                var newObj = await _notificationTemplate.Update(obj);

                return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK, errorMessage = string.Empty }; ;
            }
            else
            {
                return NotFound();
            }
        }

        private List<string> GetNotificationTemplatePlaceholders(string TypeCode)
        {
            List<string> placeholders = new List<string>();

            switch (TypeCode)
            {
                case "Bank_Guarantee":
                    {
                        placeholders = new List<string>() { "{ProjectCode}" };
                    }
                    break;
                case "Due_Task_Reminder":
                    {
                        placeholders = new List<string>() { "{EmployeeName}", "{DueDate}", "{Task_List}", "{standard_footer}" };
                    }
                    break;
                case "Expertise_Expires_Reminder":
                    {
                        placeholders = new List<string>() { "{EmployeeName}", "{Expertise_List}", "{standard_footer}" };
                    }
                    break;
                case "Employee_Monthly_Expense_Report_Share":
                    {
                        placeholders = new List<string>() { "{EmployeeName}", "{Date}" };
                    }
                    break;
                case "Order_User_Assigned":
                    {
                        placeholders = new List<string>() { "{OrderNumber}", "{OrderName}", "{OrderLink}", "{EmployeeName}" };
                    }
                    break;
            }


            return placeholders;
        }
    }
}

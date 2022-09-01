using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models.NotificationTemplate;
using Avalia.Urdal.API.Services.NotificationServices;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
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
        private readonly INotificationTemplateService _notificationTemplateService;
        private readonly IDBRepository<NotificationTemplate> _notificationTemplate; 
        public NotificationTemplateController(IDBRepository<NotificationTemplate> notificationTemplate,INotificationTemplateService notificationTemplateService)
        {
            _notificationTemplateService = notificationTemplateService;
            _notificationTemplate = notificationTemplate;
        }
        [HttpGet]
        [Route("GetNotificationType")]
        public ActionResult<NotificationTypes> GetNotificationTypes(string TypeCode)
        {
            return _notificationTemplateService.GetNotificationTypes(TypeCode);
        }
        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<NotificationTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }
        [HttpPost]
        public ActionResult<NotificationTemplate> Post(NotificationTemplate obj)
        {
            //var newObj = await _notificationTemplate.Add(obj);
            return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultBase>> Put(int id, NotificationTemplate request)
        {
            string _erroMessage = string.Empty;
                foreach (var item in _notificationTemplateService.GetNotificationTypes(request.TypeCode).notificationTypeKeyWords.Where(c=>c.IsMandatory))
                {
                    if (!request.EmailTemplate.Contains(item.Keyword))
                    {
                        _erroMessage = _erroMessage+ item.Keyword+ " keyword is missing!" + System.Environment.NewLine;
                    }
                }
            
            if (!string.IsNullOrEmpty(_erroMessage))
            {
                return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = _erroMessage };
            }
            var obj = await _notificationTemplate.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.EmailTemplate = request.EmailTemplate;
                obj.SMSTemplate = request.SMSTemplate;
                obj.Title = request.Title;
                obj.IsActive = true;
                var newObj = await _notificationTemplate.Update(obj);
                 return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK, errorMessage = _erroMessage }; ;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationTemplate>> Get(int id)
        {
            var obj = await _notificationTemplate.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}

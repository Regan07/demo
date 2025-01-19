using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderHistoriesController : Controller
    {
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepo;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;

        public OrderHistoriesController(
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IDBRepository<MailSentHistory> mailSentHistoryRepo,
            IAuthServices authServices,
            IDBRepository<Translation> translationRepository)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
            _mailSentHistoryRepo = mailSentHistoryRepo;
            _authServices = authServices;
            _translationRepository = translationRepository;
        }


        [HttpGet("{order_id}")]
        public async Task<IEnumerable<OrderHistory>> Get(int order_id)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            var result = (await _orderHistoriesRepository.GetMultiple(x => x.OrderId == order_id)).ToList();
            if (result != null && result.Any())
            {
                foreach (var item in result)
                {
                    if (item.Comments == "SentConfirmation" && !string.IsNullOrEmpty(item.MailId))
                    {
                        MailSentHistory msh = await _mailSentHistoryRepo.GetSingle(x => x.MailId == item.MailId);
                        if (msh != null && !string.IsNullOrEmpty(msh.To))
                        {
                            List<string> emails = JsonConvert.DeserializeObject<List<string>>(msh.To);
                            string message = TranslationHelper.GetTextByTranslationKey("message.common.emailSentTo", lang, translations);
                            message = message.Replace("{email}", string.Join(", ", emails));
                            item.Comments = message;
                        }
                    }
                }
            }

            var orderDbAuditLog = await _dbAuditLogRepo.GetMultiple(x => x.TableName == "Order" && x.RecordId == order_id);
            if (orderDbAuditLog != null && orderDbAuditLog.Any()) 
            {
                foreach (var auditLog in orderDbAuditLog)
                {
                    OrderHistory orderHistory = new OrderHistory();
                    orderHistory.Id = auditLog.Id;
                    orderHistory.OrderId = auditLog.RecordId;
                    orderHistory.UpdatedOn = auditLog.DateOn;
                    orderHistory.UpdatedBy = auditLog.UserId;
                    orderHistory.Comments = $"<b>{auditLog.PropertyName}</b>   updated from   <b>{(!string.IsNullOrEmpty(auditLog.OldValueName) ? auditLog.OldValueName : "--")}</b>   to   <b>{(!string.IsNullOrEmpty(auditLog.NewValueName) ? auditLog.NewValueName : "--")}</b>";
                    result.Add(orderHistory);
                }
            }
            return result.OrderByDescending(x => x.UpdatedOn);
        }
    }
}

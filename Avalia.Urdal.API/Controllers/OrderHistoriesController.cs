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
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IDBRepository<DBAuditLogArchive> _dbAuditLogArchiveRepository;

        public OrderHistoriesController(
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IDBRepository<MailSentHistory> mailSentHistoryRepo,
            IAuthServices authServices,
            IDBRepository<Translation> translationRepository,
            IDBRepository<Customer> customerRepository,
            IAzureBlobServices azureBlobServices,
            IDBRepository<DBAuditLogArchive> dbAuditLogArchiveRepository)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
            _mailSentHistoryRepo = mailSentHistoryRepo;
            _authServices = authServices;
            _translationRepository = translationRepository;
            _customerRepository = customerRepository;
            _azureBlobServices = azureBlobServices;
            _dbAuditLogArchiveRepository = dbAuditLogArchiveRepository;
        }


        [HttpGet("{order_id}")]
        public async Task<IEnumerable<OrderHistoryViewModel>> Get(int order_id)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();
            var histories = new List<OrderHistoryViewModel>();

            // order history
            var result = (await _orderHistoriesRepository.GetMultiple(x => x.OrderId == order_id)).ToList();
            if (result != null && result.Any())
            {
                foreach (var item in result)
                {
                    string updatedByCustomerName = string.Empty;
                    if (item.UpdatedByCustomerId != null)
                    {
                        var customerObj = await _customerRepository.GetById((int)item.UpdatedByCustomerId);
                        if (customerObj != null)
                        {
                            updatedByCustomerName = customerObj.Name;
                        }
                    }

                    var history = JsonConvert.DeserializeObject<OrderHistoryViewModel>(JsonConvert.SerializeObject(item));
                    history.UpdatedByCustomerName = updatedByCustomerName;
                    if (history.Comments == "SentConfirmation" && !string.IsNullOrEmpty(history.MailId))
                    {
                        MailSentHistory msh = await _mailSentHistoryRepo.GetSingle(x => x.MailId == history.MailId);
                        if (msh != null && !string.IsNullOrEmpty(msh.To))
                        {
                            List<string> emails = JsonConvert.DeserializeObject<List<string>>(msh.To);
                            string message = TranslationHelper.GetTextByTranslationKey("message.common.emailSentTo", lang, translations);
                            message = message.Replace("{email}", string.Join(", ", emails));
                            history.Comments = message;
                        }
                    }

                    histories.Add(history);
                }
            }
            
            // order db logs
            var orderDbAuditLog = await _dbAuditLogRepo.GetMultiple(x => x.TableName == nameof(Order) && x.RecordId == order_id);

            //read the archived dbauditlogs as well
            var archivedLogs = await _dbAuditLogArchiveRepository.GetSingle(x => x.TableName == nameof(Order) && x.RecordId == order_id);
            if(archivedLogs != null)
            {
                var archivedAuditLogs = await _azureBlobServices.GetDBAuditLogArchiveAsync(nameof(Order), order_id);
                if (archivedAuditLogs != null && archivedAuditLogs.Any())
                {
                    //make sure the orderDbAuditLog is not null and concat the archived logs
                    if (orderDbAuditLog == null || !orderDbAuditLog.Any())
                    {
                        orderDbAuditLog = new List<DBAuditLog>();
                    }
                    orderDbAuditLog = orderDbAuditLog.Concat(archivedAuditLogs).ToList();
                }
            }

            if (orderDbAuditLog != null && orderDbAuditLog.Any()) 
            {
                foreach (var auditLog in orderDbAuditLog)
                {
                    OrderHistoryViewModel orderHistory = new OrderHistoryViewModel();
                    orderHistory.Id = auditLog.Id;
                    orderHistory.OrderId = auditLog.RecordId;
                    orderHistory.UpdatedOn = auditLog.DateOn;
                    orderHistory.UpdatedBy = auditLog.UserId;
                    orderHistory.IsPropertyUpdate = true;
                    orderHistory.PropertyName = auditLog.PropertyName;
                    orderHistory.PropertyOldValue = !string.IsNullOrEmpty(auditLog.OldValueName) ? auditLog.OldValueName : "--";
                    orderHistory.PropertyNewValue = !string.IsNullOrEmpty(auditLog.NewValueName) ? auditLog.NewValueName : "--";
                    orderHistory.Comments = $"<b>{auditLog.PropertyName}</b>   updated from   <b>{orderHistory.PropertyOldValue}</b>   to   <b>{orderHistory.PropertyNewValue}</b>";
                    histories.Add(orderHistory);
                }
            }
            return histories.OrderByDescending(x => x.UpdatedOn);
        }
    }
}

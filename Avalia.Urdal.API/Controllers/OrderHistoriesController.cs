using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Packaging;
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
    public class OrderHistoriesController : Controller
    {
        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepo;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<FieldCustomization> _fieldCustomizationRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        private readonly IDBRepository<DBAuditLogArchive> _dbAuditLogArchiveRepository;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IAuthServices _authServices;

        public OrderHistoriesController(
            IDBRepository<User> userRepo,
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<MailSentHistory> mailSentHistoryRepo,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<FieldCustomization> fieldCustomizationRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IDBRepository<DBAuditLogArchive> dbAuditLogArchiveRepository,
            IAuthServices authServices,
            IAzureBlobServices azureBlobServices)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
            _userRepo = userRepo;
            _mailSentHistoryRepo = mailSentHistoryRepo;
            _orderStatusListRepository = orderStatusListRepository;
            _fieldCustomizationRepository = fieldCustomizationRepository;
            _authServices = authServices;
            _translationRepository = translationRepository;
            _customerRepository = customerRepository;
            _azureBlobServices = azureBlobServices;
            _dbAuditLogArchiveRepository = dbAuditLogArchiveRepository;
        }


        [HttpGet("{orderid}")]
        public async Task<IEnumerable<OrderHistoryWrapper>> Get(int orderid)
        {
            var histories = new List<OrderHistoryWrapper>();
            if (orderid > 0)
            {
                var alUsers = await _userRepo.GetAll();
                var lang = _authServices.GetSystemLang();
                var translations = await _translationRepository.GetAll();

                var recordHistories = await _orderHistoriesRepository.GetMultiple(x => x.OrderId == orderid);
                if (recordHistories != null && recordHistories.Any())
                {
                    var customerIds = recordHistories.Select(x => x.UpdatedByCustomerId ?? 0).Where(x => x > 0);
                    var customers = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => customerIds.Contains(x.Id));

                    var orderStatusLists = await _orderStatusListRepository.GetAll();

                    foreach (var recordHistory in recordHistories)
                    {
                        OrderHistoryWrapper history = new OrderHistoryWrapper();

                        history.Id = recordHistory.Id;
                        history.UpdatedOn = recordHistory.UpdatedOn;
                        history.UpdatedBy = recordHistory.UpdatedBy;
                        history.Status = recordHistory.Status;
                        history.IsDBAudit = false;

                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == recordHistory.UpdatedBy);
                        history.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;

                        history.Comments = recordHistory.Comments;
                        history.MailId = recordHistory.MailId;

                        // Logics for udpated by customerName
                        string updatedByCustomerName = string.Empty;
                        if (recordHistory.UpdatedByCustomerId != null && recordHistory.UpdatedByCustomerId > 0)
                        {
                            var customerObj = customers.FirstOrDefault(x => x.Id == (int)recordHistory.UpdatedByCustomerId);
                            updatedByCustomerName = customerObj?.Name ?? string.Empty;
                        }
                        history.UpdatedByCustomerName = updatedByCustomerName;

                        //
                        string statusName = string.Empty;
                        if (history.Status != null)
                        {
                            var statusObj = orderStatusLists.FirstOrDefault(x => x.Status == history.Status);
                            statusName = statusObj?.Name ?? string.Empty;
                        }
                        history.StatusName = statusName;

                        if (history.Comments == "SentConfirmation" && !string.IsNullOrEmpty(recordHistory.MailId))
                        {
                            MailSentHistory msh = await _mailSentHistoryRepo.GetSingle(x => x.MailId == recordHistory.MailId);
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
                var dbAuditLogs = await _dbAuditLogRepo.GetMultiple(x => x.TableName == nameof(Order) && x.RecordId == orderid);

                //read the archived dbauditlogs as well
                var archivedLogs = await _dbAuditLogArchiveRepository.GetSingle(x => x.TableName == nameof(Order) && x.RecordId == orderid);
                if (archivedLogs != null)
                {
                    var archivedAuditLogs = await _azureBlobServices.GetDBAuditLogArchiveAsync(nameof(Order), orderid);
                    if (archivedAuditLogs != null && archivedAuditLogs.Any())
                    {
                        //make sure the dbAuditLogs is not null and concat the archived logs
                        if (dbAuditLogs == null || !dbAuditLogs.Any())
                        {
                            dbAuditLogs = new List<DBAuditLog>();
                        }
                        dbAuditLogs = dbAuditLogs.Concat(archivedAuditLogs).ToList();
                    }
                }

                if (dbAuditLogs != null && dbAuditLogs.Any())
                {

                    var orderFields = await _fieldCustomizationRepository.GetMultiple(x => x.Module == "order" && x.Type == "field");
                    var fieldNames = orderFields.Select(x => x.FieldName).ToList();
                    fieldNames.AddRange(new List<string>() { "Participant_Status", "Responsible_Status" });
                    fieldNames = fieldNames.Select(x => x.ToLower()).ToList();

                    dbAuditLogs = dbAuditLogs.Where(x => fieldNames.Contains(x.PropertyName.ToLower())).ToList();

                    // Group audit logs by user and date (within same minute/second)
                    var groupedAuditLogs = dbAuditLogs
                        .GroupBy(x => new {
                            x.UserId,
                            GroupedDate = new DateTime(x.DateOn.Year, x.DateOn.Month, x.DateOn.Day, x.DateOn.Hour, x.DateOn.Minute, x.DateOn.Second)
                        })
                        .OrderByDescending(g => g.Key.GroupedDate);

                    var emptyValues = new List<string>() { "0", "", "[]" };

                    foreach (var auditGroup in groupedAuditLogs)
                    {
                        var auditLogsInGroup = auditGroup.Where(auditLog =>
                            !(emptyValues.Contains(auditLog.OldValue ?? string.Empty) &&
                            emptyValues.Contains(auditLog.NewValue ?? string.Empty))).ToList();

                        if (auditLogsInGroup.Any())
                        {
                            // If same property is updated multiple times, take only the latest record for each property
                            var latestLogsPerProperty = auditLogsInGroup
                                .GroupBy(x => x.PropertyName.ToLower())
                                .Select(group => group.OrderByDescending(x => x.Id).First())
                                .ToList();

                            // Create a single history entry for the group
                            OrderHistoryWrapper history = new OrderHistoryWrapper();
                            var firstAuditLog = latestLogsPerProperty.First();

                            history.Id = firstAuditLog.Id;
                            history.UpdatedOn = firstAuditLog.DateOn;
                            history.UpdatedBy = firstAuditLog.UserId;
                            history.IsDBAudit = true;

                            User updatedBy = alUsers.FirstOrDefault(x => x.Id == firstAuditLog.UserId);
                            history.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;

                            // Add the list of related DB audit logs (latest per property)
                            history.DBAuditLogs = latestLogsPerProperty;

                            histories.Add(history);
                        }
                    }
                }
            }
            
            return histories.OrderByDescending(x => x.UpdatedOn);
        }
    }
}

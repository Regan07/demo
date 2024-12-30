using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderHistoriesController : ControllerBase
    {
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        public OrderHistoriesController(IDBRepository<OrderHistory> orderHistoriesRepository, IDBRepository<DBAuditLog> dbAuditLogRepo)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
        }


        [HttpGet("{order_id}")]
        public async Task<IEnumerable<OrderHistory>> Get(int order_id)
        {
            var result = (await _orderHistoriesRepository.GetMultiple(x => x.OrderId == order_id)).ToList();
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

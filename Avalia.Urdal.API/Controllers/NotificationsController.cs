using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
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
    public class NotificationsController : ControllerBase
    {
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IAuthServices _authServices;
        public NotificationsController(IDBRepository<NotificationsQueueEmail> notificationsQueueEmail,
            IDBRepository<User> userRepository,
            IDBRepository<Notification> notificationRepository,
            IAuthServices authServices)
        {
            _notificationsQueueEmail = notificationsQueueEmail;
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _authServices = authServices;
        }
        [HttpGet]
        public async Task<IEnumerable<NotificationsQueueEmail>> Get()
        {
            return await _notificationsQueueEmail.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> Get(int id)
        {
            var record = await _notificationRepository.GetById(id);
            if(record != null)
            {
                return record;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_unread_notifications_count")]
        public async Task<ActionResult<NotificationViewModel>> GetUnreadNotificationCount(
            [FromServices] IDBRepository<RentalInvoiceIssue> rentalInvoiceIssueRepository
        )
        {
            NotificationViewModel result = new NotificationViewModel();
            var userId = _authServices.GetUserId();
            var recordsCount = await _notificationRepository.GetTotalCount(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            result.NotificationCount = recordsCount;

            result.RentalInvoiceIssuesCount = await rentalInvoiceIssueRepository.GetTotalCount(x => x.ForUserId == userId && !(bool)x.IsReadByUser);
            return result;
        }

        [HttpGet]
        [Route("get_rental_invoice_issue_orders")]
        public async Task<ActionResult<IEnumerable<object>>> GetRentalInvoiceIssueOrders(
            [FromServices] IDBRepository<RentalInvoiceIssue> rentalInvoiceIssueRepository,
            [FromServices] IDBRepository<Order> orderRepository
        )
        {
            var userId = _authServices.GetUserId();
            
            // Get rental invoice issues for current user
            var rentalIssues = await rentalInvoiceIssueRepository.GetMultiple(x => x.ForUserId == userId);
            
            if (rentalIssues == null || !rentalIssues.Any())
            {
                return Ok(new List<object>());
            }
            
            // Get unique order IDs from rental issues
            var orderIds = rentalIssues.Select(x => x.OrderId)
                                    .Distinct()
                                    .ToList();
            
            if (!orderIds.Any())
            {
                return Ok(new List<object>());
            }
            
            // Fetch orders with projection
            var orders = await orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => orderIds.Contains(x.Id));
            
            var result = orders.Select(order => new 
            {
                orderid = order.Id,
                ordernumber = order.Number
            }).ToList();
            
            return Ok(result);
        }

        [HttpPost]
        [Route("set_all_rental_issues_as_read")]
        public async Task<ActionResult<bool>> SetAllRentalIssuesAsRead(
            [FromServices] IDBRepository<RentalInvoiceIssue> rentalInvoiceIssueRepository
        )
        {
            var userId = _authServices.GetUserId();
                
            // Get all unread rental invoice issues for current user
            var unreadRentalIssues = await rentalInvoiceIssueRepository.GetMultiple(
                x => x.ForUserId == userId && !(bool)x.IsReadByUser
            );
            
            if (unreadRentalIssues == null || !unreadRentalIssues.Any())
            {
                return Ok(true); // No unread issues to update
            }
            
            // Mark all as read
            foreach (var issue in unreadRentalIssues)
            {
                issue.IsReadByUser = true;
                await rentalInvoiceIssueRepository.Update(issue);
            }
            
            return Ok(true);
        }

        [HttpGet]
        [Route("clear_all_notifications")]
        public async Task<ActionResult<bool>> DeleteMultiple()
        {
            var _data = await _notificationsQueueEmail.GetAll();
            foreach (var item in _data)
            {
                return await _notificationsQueueEmail.Delete(item);
            }
            return true;
        }

        [HttpGet]
        [Route("get_for_current_user")]
        public async Task<IEnumerable<DTO_NotificationSimplifiedModel>> GetForCurrentUser()
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultipleWithProjection<DTO_NotificationSimplifiedModel>(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            return records.OrderByDescending(x => x.DateAt);
        }

        [HttpGet]
        [Route("get_all_for_current_user")]
        public async Task<IEnumerable<DTO_NotificationSimplifiedModel>> GetAllForCurrentUser()
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultipleWithProjection<DTO_NotificationSimplifiedModel>(x => x.ForUserId != null && x.ForUserId == userId);
            return records.OrderByDescending(x => x.DateAt);
        }

        [HttpPost]
        [Route("set_all_as_read")]
        public async Task<bool> SetAllAsRead([FromBody] ChangelogModel model)
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultiple(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            foreach (var item in records)
            {
                if (item.ModuleId == (int)ModuleIdConstants.CHANGELOG && model != null && model.UserId > 0)
                {
                    User user = await _userRepository.GetById(model.UserId);
                    user.ChangelogMD5 = model.MD5;
                    await _userRepository.Update(user);
                }

                item.IsRead = true;
                await _notificationRepository.Update(item);
            }
            return true;
        }

        [HttpPost]
        [Route("set_as_read/{id}")]
        public async Task<bool> SetAsRead([FromBody] ChangelogModel model, int id)
        {
            var record = await _notificationRepository.GetById(id);
            if (record != null)
            {
                if (record.ModuleId == (int)ModuleIdConstants.CHANGELOG && model != null && model.UserId > 0)
                {
                    User user = await _userRepository.GetById(model.UserId);
                    user.ChangelogMD5 = model.MD5;
                    await _userRepository.Update(user);
                }

                record.IsRead = true;
                await _notificationRepository.Update(record);
            }
            return true;
        }
    }
}

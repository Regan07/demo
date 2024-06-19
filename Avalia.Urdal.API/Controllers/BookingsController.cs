using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IDBRepository<Booking> _dBRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IBookingServices _bookingServices;
        private readonly IBookingHangfireServices _bookingHangfireService;
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IModuleFolderServices _moduleFolderServices;

        public BookingsController(
            IDBRepository<Booking> dBRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IBookingServices bookingServices,
            IBookingHangfireServices bookingHangfireService,
            IAdminDBRepository<Tenant> adminRepository,
            ISmtpMailboxServices smtpMailboxServices,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAuthServices authServices,
            ILoggerManager loggerManager,
            IConnectionStringProvider connectionStringProvider,
            IModuleFolderServices moduleFolderServices
        )
        {
            _dBRepository = dBRepository;
            _customerBookingRepository = customerBookingRepository;
            _bookingHangfireService = bookingHangfireService;
            _bookingServices = bookingServices;
            _adminRepository = adminRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _adminRepository = adminRepository;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _authServices = authServices;
            _loggerManager = loggerManager;
            _connectionStringProvider = connectionStringProvider;
            _moduleFolderServices = moduleFolderServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Booking>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Booking> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> Post(Booking obj)
        {
            Guid guid = Guid.NewGuid();
            var uniqueId = guid.ToString();
            obj.UniqueId = uniqueId;

            var newObj = await _dBRepository.Add(obj);

            if (newObj.NotificationTime != null)
            {
                newObj = await AddBookingHangfireJob(newObj);
            }

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Booking>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            var oldObj = CommonHelper.Clone(obj);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                newObj = await UpdateBookingHangfireJob(oldObj, newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (!string.IsNullOrEmpty(obj.HangfireJobId))
                {
                    _bookingHangfireService.DeleteHangfireJobId(obj.HangfireJobId);
                }
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                ids.ids.ForEach(async (id) =>
                {
                    var obj = await _dBRepository.GetById(id);
                    if (obj != null && !string.IsNullOrEmpty(obj.HangfireJobId))
                    {
                        _bookingHangfireService.DeleteHangfireJobId(obj.HangfireJobId);
                    }
                });

                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<Booking> AddBookingHangfireJob(Booking newObj)
        {
            var domain = _authServices.GetDomain();

            if (!string.IsNullOrEmpty(domain))
            {
                List<string> jobIds = new List<string>();
                var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);

                if (tenantObj != null)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    IBookingHangfireServices bookingBackgroundServices = new BookingHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, _loggerManager);
                    var noticationViews = await _bookingServices.GetNotificationOfBookingContentAndSend(newObj, Constants.BOOKING_SEND_NOTIFICATION);
                    foreach (var noticationView in noticationViews)
                    {
                        if (noticationView != null)
                        {
                            string jobId = bookingBackgroundServices.EnqueueBackgroundJob(noticationView, _authServices.GetDbName());
                            jobIds.Add(jobId);
                        }
                    }

                    newObj.HangfireJobId = string.Join(",", jobIds);
                    newObj = await _dBRepository.Update(newObj);
                }
            }

            return newObj;
        }

        private async Task<Booking> UpdateBookingHangfireJob(Booking oldObj, Booking newObj)
        {
            bool isNotificationTimeUpdated = CheckDiscrepancy(oldObj, newObj);
            var dbName = _authServices.GetDbName();
            var domain = _authServices.GetDomain();

            var updateDataModel = CommonHelper.Clone(newObj);
            List<string> jobIds = new List<string>();

            if (isNotificationTimeUpdated)
            {
                if (domain != null)
                {
                    var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
                    if (tenantObj != null)
                    {
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        IBookingHangfireServices bookingBackgroundServices = new BookingHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, _loggerManager);
                        var noticationViews = await _bookingServices.GetNotificationOfBookingContentAndSend(newObj, Constants.BOOKING_SEND_NOTIFICATION);
                        foreach (var noticationView in noticationViews)
                        {
                            if (noticationView != null)
                            {
                                string jobId = bookingBackgroundServices.EnqueueBackgroundJob(noticationView, dbName);
                                jobIds.Add(jobId);
                            }
                        }
                    }
                }
            }

            updateDataModel.HangfireJobId = string.Join(",", jobIds);
            updateDataModel = await _dBRepository.Update(updateDataModel);
            return updateDataModel;
        }

        public static bool CheckDiscrepancy(Booking model1, Booking model2)
        {
            return model1.NotificationTime != model2.NotificationTime;
        }
    }
}

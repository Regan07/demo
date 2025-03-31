using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class ChangelogController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IAuthServices _authServices;

        public ChangelogController(IConfiguration configuration,
            IDBRepository<Notification> notificationRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Translation> translationRepository,
            IAuthServices authServices)
        {
            _configuration = configuration;
            _authServices = authServices;
            _userRepository = userRepository;
            _notificationRepository = notificationRepository;
            _translationRepository = translationRepository;
        }
        
        [HttpPost]
        [Route("check_md5")]
        public async Task<bool> CheckMD5([FromBody] ChangelogModel model)
        {
            var result = false;
            var userid = _authServices.GetUserId();
            if (userid > 0)
            {
                User currentuser = await _userRepository.GetById(userid);
                if (currentuser != null)
                {
                    string userMD5 = currentuser.ChangelogMD5 ?? string.Empty;
                    string fileMD5 = model.MD5 ?? string.Empty;

                    if (fileMD5 != userMD5 && fileMD5 != string.Empty) {
                        string locale = model.Locale ?? "NO";
                        Translation translation = await _translationRepository.GetSingle(x => x.SectionKey == "changelog" && x.Key == "changelogupdated");
                        string message = locale == "NO" ? translation.No_Value : translation.En_Value;

                        Notification existNotification = await _notificationRepository.GetSingle(x => x.ForUserId == userid && x.ModuleId == (int)ModuleIdConstants.CHANGELOG && x.IsRead == false);

                        if (existNotification == null && currentuser.ReceiveSystemNotification == true)
                        {
                            Notification notification = new Notification();
                            notification.ModuleId = (int)ModuleIdConstants.CHANGELOG;
                            notification.RecordId = null;
                            notification.ForUserId = currentuser.Id;
                            notification.Title = $"{_configuration["SystemName"]} {message}";
                            notification.DateAt = DateTime.Now;
                            notification.IsRead = false;
                            await _notificationRepository.Add(notification);
                        }
                        result = true;
                    }
                }
            }

            return result;
        }

        [HttpPost]
        [Route("read")]
        public async Task<bool> UpdateUserChangelogMD5([FromBody] ChangelogModel model)
        {
            var userid = _authServices.GetUserId();
            if (userid > 0)
            {
                User user = await _userRepository.GetById(userid);
                if (user != null)
                {
                    user.ChangelogMD5 = model.MD5;
                    await _userRepository.Update(user);

                    // Update also : NotificationController.SetAsRead() &&NotificationController.SetAllAsRead()
                    Notification notification = await _notificationRepository.GetSingle(x => x.ForUserId == userid && x.ModuleId == (int)ModuleIdConstants.CHANGELOG && x.IsRead == false);
                    if (notification != null)
                    {
                        notification.IsRead = true;
                        await _notificationRepository.Update(notification);
                    }
                }
            }

            return true;
        }
    }
}

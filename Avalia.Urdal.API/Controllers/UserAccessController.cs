using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class UserAccessController : ControllerBase
    {
        private readonly IDBRepository<UserAccess> _userAccessDb;
        private readonly IUserAccessService _userAccessService;
        private readonly IAuthServices _authServices;
        private int _userId = 0;
        public UserAccessController(IDBRepository<UserAccess> userAccessDb, IAuthServices authServices, IUserAccessService userAccessService)
        {
            _authServices = authServices;
            _userId = _authServices.GetUserId();
            _userAccessDb = userAccessDb;
            _userAccessService = userAccessService;
        }
        
        [HttpGet]
        [Route("get_user_menus")]
        public async Task<ActionResult<UserMenusResponse>> GetUserMenusForWeb()
        {
            return await _userAccessService.GetUserMenusForWeb(_userId);
        }

        [HttpGet]
        [Route("check_required_settings_configured")]
        public async Task<ActionResult<Dictionary<string, string>>> CheckRequiredSettingsConfigured(
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IDBRepository<SharePointSetting> sharepointsettingRepo,
            [FromServices] IDBRepository<EnabledIntegration> enabledIntegrationsRepository,
            [FromServices] IDBRepository<UniMicroConfiguration> uniMicroConfigRepo)
        {
            var result = new Dictionary<string, string>();
            var isAdmin = _authServices.IsAdmin();

            if (isAdmin)
            {
                // check uni integration enabled
                var integrationsObj = await enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
                var enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
                if (enabledIntegrations != null && enabledIntegrations.Any())
                {
                    if (enabledIntegrations.Contains(Integrations.UNIMICRO))
                    {
                        var uniMicroConfigurationObj = await uniMicroConfigRepo.GetSingle(x => x.Id != 0);

                        if (uniMicroConfigurationObj != null && !string.IsNullOrEmpty(uniMicroConfigurationObj.RefreshToken))
                        {
                            // result.Add(Integrations.UNIMICRO, "Unimicro setting tokens expired"); // for testing added
                        }
                        else
                        {
                            result.Add(Integrations.UNIMICRO, "Unimicro setting tokens expired");
                        }
                    }
                }

                // check sharepoint setting
                var dmsType = await documentManagementServices.getDMSType();
                var isSPUserFromAnotherDomain = _authServices.IsSharePointUserFromAnotherDomain();
                if (dmsType == Constants.DMS_TYPE_SHAREPOINT && !isSPUserFromAnotherDomain)
                {
                    var sharePointSettingObj = await sharepointsettingRepo.GetSingle(x => x.Id != 0);
                    if (sharePointSettingObj == null || !string.IsNullOrEmpty(sharePointSettingObj.ErrorMessage))
                    {
                        result.Add("sharepoint", "SharePoint setting tokens expired");
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_user_menus_for_mobile_web_app/{language}")]
        public async Task<ActionResult<UserMobileAppMenusResponse>> GetUserMenusForMobileWeb(string language)
        {
            return await _userAccessService.GetUserMenusFor_MobileWeb(language);
        }

        [HttpPost]
        public async Task<ActionResult<ResultBase>> Post(UserAccessRequest request)
        {

            try
            {
                var _extingAllAccess = await _userAccessDb.GetMultiple(x => x.RoleId == request.role_Id);
                foreach (var item in request.userAccess)
                {
                    UserAccess userAccess = new UserAccess();
                    userAccess.CanAccessPage = item.CanAccessPage;
                    userAccess.ID = item.Id;
                    userAccess.Privilege = item.Privilege;
                    userAccess.WebPageId = item.WebPageId;
                    userAccess.RoleId = request.role_Id;
                    var _webPage = _extingAllAccess.Where(x => x.RoleId == request.role_Id && x.WebPageId == item.WebPageId).FirstOrDefault();
                    if (_webPage == null)
                    {
                        if (item.Id == 0)//insert
                        {
                            userAccess.CreatedBy = _userId;
                            userAccess.CreatedOn = DateTime.Now;
                            await _userAccessDb.Add(userAccess);
                        }
                        else
                        {
                            userAccess.UpdatedBy = _userId;
                            userAccess.UpdatedOn = DateTime.Now;
                            await _userAccessDb.Update(userAccess);
                        }
                    }
                    else
                    {
                        userAccess.ID = _webPage.ID;
                        userAccess.UpdatedBy = _userId;
                        userAccess.UpdatedOn = DateTime.Now;
                        await _userAccessDb.Update(userAccess);
                    }
                }
                return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK };
            }
            catch (Exception ex)
            {

                return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = ex.Message };
            }
        }
    }
}

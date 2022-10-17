using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.UserAccess;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.UserAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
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
        private int userId = 0;
        public UserAccessController(IDBRepository<UserAccess> userAccessDb, IAuthServices authServices, IUserAccessService userAccessService)
        {
            _authServices = authServices;
            userId = _authServices.GetUserId();
            _userAccessDb = userAccessDb;
            _userAccessService = userAccessService;
        }
        [HttpGet]
        [Route("get_user_access_list/{user_role_id}/{language}")]
        public ActionResult<UserAccessResponse> GetUserAccessListAsync(int user_role_id,string language="en")
        {
            return _userAccessService.GetListAsync(language,user_role_id);
        }
        [HttpGet]
        [Route("get_user_menus/{language}")]
        public ActionResult<UserMenusResponse> GetUserMenusForWeb(string language)
        {
            return _userAccessService.GetUserMenusForWeb(language);
        }
        [HttpGet]
        [Route("get_user_menus_for_mobile_web_app/{language}")]
        public ActionResult<UserMobileAppMenusResponse> GetUserMenusForMobileWeb(string language)
        {
            return _userAccessService.GetUserMenusFor_MobileWeb(language);
        }
        [HttpPost]
        public async Task<ActionResult<ResultBase>> Post(UserAccessRequest request)
        {

            try
            {
                var _extingAllAccess = await _userAccessDb.GetMultiple(x => x.RoleId==request.role_Id);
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
                            userAccess.CreatedBy = userId;
                            userAccess.CreatedOn = DateTime.Now;
                            await _userAccessDb.Add(userAccess);
                        }
                        else
                        {
                            userAccess.UpdatedBy = userId;
                            userAccess.UpdatedOn = DateTime.Now;
                            await _userAccessDb.Update(userAccess);
                        }
                    }
                    else
                    {
                        userAccess.ID = _webPage.ID;
                        userAccess.UpdatedBy = userId;
                        userAccess.UpdatedOn = DateTime.Now;
                        await _userAccessDb.Update(userAccess);
                    }
                }
                return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK};
            }
            catch (Exception ex)
            {

                return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = ex.Message };
            }
          //  var newObj = _userAccessDb.Add(obj);
           
        //    return newObj;
        }

     

    }
}

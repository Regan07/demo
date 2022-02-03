using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.UserAccess;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.UserAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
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
        [Route("get_user_access_list/{user_role_id}")]
        public ActionResult<List<UserAccessList>> GetUserAccessListAsync(int user_role_id)
        {
            return _userAccessService.GetListAsync(user_role_id);
        }
        [HttpGet]
        [Route("get_user_menus/{language}")]
        public ActionResult<List<UserMenus>> GetUserMenus(string language,bool menu_for_mobile_web_app)
        {
            return _userAccessService.GetUserMenus(language, menu_for_mobile_web_app);
        }
        [HttpPost]
        public ActionResult<ResultBase> Post(UserAccessRequest request)
        {

            try
            {
                foreach (var item in request.userAccess)
                {
                    UserAccess userAccess = new UserAccess();
                    userAccess.CanAccessPage = item.CanAccessPage;
                    userAccess.ID = item.Id;
                    userAccess.Privilege = item.Privilege;
                    userAccess.RoleId = request.role_Id;
                    if (item.Id == 0)//insert
                    {
                        userAccess.CreatedBy = userId;
                        userAccess.CreatedOn = DateTime.Now;
                    }
                    else
                    {
                        userAccess.UpdatedBy = userId;
                        userAccess.UpdatedOn = DateTime.Now;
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

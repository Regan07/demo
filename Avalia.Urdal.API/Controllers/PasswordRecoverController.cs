using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordRecoverController : ControllerBase
    {
        private readonly IAdminDBRepository<SystemUser> _dBRepository;
        public PasswordRecoverController(IAdminDBRepository<SystemUser> dBRepository)
        {
            _dBRepository = dBRepository;
        }


        [HttpGet]
        [Route("get_by_token/{token}")]
        public ActionResult<SystemUser> GetByToken(string token)
        {
            var userObj = _dBRepository.GetSingle(x => x.Password == token);
            if(userObj == null)
            {
                return NotFound();
            }

            return userObj;
        }
    }
}

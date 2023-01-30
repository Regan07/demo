using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IDBRepository<Permission> _dBRepository; 
        public PermissionsController(IDBRepository<Permission> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        [Route("get_current_users_permission")]
        public async Task<ActionResult<List<string>>> GetCurrentUsersPermission(
            [FromServices]IDBRepository<User> usersRepository,
            [FromServices]IAuthServices authServices
            )
        {
            var user = await usersRepository.GetById(authServices.GetUserId());
            if(user == null)
            {
                return NotFound();
            }
            List<string> permissions = new List<string>();
            var permissionRecords = await _dBRepository.GetMultiple(x => x.RoleId == user.Role_Id);
            if (permissionRecords != null && permissionRecords.Count() > 0)
            {
                permissions = permissionRecords.Select(x => x.Action).ToList();
            }
            return permissions;
        }

        [HttpGet]
        public async Task<IEnumerable<PermissionViewModel>> Get()
        {
            List<PermissionViewModel> viewModels = new List<PermissionViewModel>();
            var records = await _dBRepository.GetAll();
            if (records != null && records.Count() > 0)
            {
                var groupedByRoleId = records.GroupBy(x => x.RoleId);
                foreach(var group in groupedByRoleId)
                {
                    viewModels.Add(new PermissionViewModel() { RoleId = group.Key, Permissions = group.Select(x => x.Action).ToList() });
                }
            }
            return viewModels;
        }

        [HttpPost]
        public async Task<ActionResult<Permission>> Post(Permission permission)
        {
            var record = await _dBRepository.GetSingle(x =>x.RoleId == permission.RoleId && x.Action == permission.Action);
            if(record == null)
            {
                return await _dBRepository.Add(new Permission { Action = permission.Action, RoleId = permission.RoleId });
            }
            else
            {
                record.Action = permission.Action;
                record.RoleId = permission.RoleId;
                return await _dBRepository.Update(record);
            }
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> Delete(int roleid, string action)
        {
            var record = await _dBRepository.GetSingle(x => x.RoleId == roleid && x.Action == action);
            if (record != null)
            {
                return await _dBRepository.Delete(record);
            }
            return true;
        }
    }
}

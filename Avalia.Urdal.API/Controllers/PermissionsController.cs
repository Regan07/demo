using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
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
        public ActionResult<List<PermissionViewModel>> Get()
        {
            List<PermissionViewModel> viewModels = new List<PermissionViewModel>();
            var records = _dBRepository.GetAll();
            if(records != null && records.Count > 0)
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
        public ActionResult<Permission> Post(Permission permission)
        {
            var record = _dBRepository.GetSingle(x =>x.RoleId == permission.RoleId && x.Action == permission.Action);
            if(record == null)
            {
                return _dBRepository.Add(new Permission { Action = permission.Action, RoleId = permission.RoleId });
            }
            else
            {
                record.Action = permission.Action;
                record.RoleId = permission.RoleId;
                return _dBRepository.Update(record);
            }
        }

        [HttpDelete]
        public ActionResult<bool> Delete(Permission permission)
        {
            var record = _dBRepository.GetSingle(x => x.RoleId == permission.RoleId && x.Action == permission.Action);
            if (record != null)
            {
                return _dBRepository.Delete(record);
            }
            return true;
        }
    }
}

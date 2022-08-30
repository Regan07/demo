using System;
using System.Collections.Generic;
using System.Linq;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class SalesAccountsController : ControllerBase
    {
        private readonly IDBRepository<SalesAccount> _commonManipulations;
        public SalesAccountsController(IDBRepository<SalesAccount> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<SalesAccount>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<SalesAccount> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<SalesAccount> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<SalesAccount> Post(SalesAccount obj)
        {
            List<SalesAccount> allAccounts = new List<SalesAccount>();
            allAccounts = _commonManipulations.GetAll();
            if (allAccounts.FindAll(x => x.AccountNumber == obj.AccountNumber).Count <= 0)
            {
                return _commonManipulations.Add(obj);
            } else
            {
                throw new Exception("Account number already exists!");
            }
        }

        [HttpPut("{id}")]
        public ActionResult<SalesAccount> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var accountNumber = parameters.ContainsKey("accountnumber") ? Convert.ToInt32(parameters["accountnumber"].ToString()) : 0;
                var allAccounts = _commonManipulations.GetMultiple(x => x.Id != obj.Id);
                var getAccounts = allAccounts.FindAll(x => x.AccountNumber == accountNumber);
                if (getAccounts.Count > 0)
                {
                    throw new Exception("Account number already exists!");
                }
                else
                {
                    return _commonManipulations.Update(obj, parameters);
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
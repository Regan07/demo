using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IDBRepository<Contact> _dBRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public ContactsController(IDBRepository<Contact> dBRepository,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public ActionResult<List<Contact>> Get()
        {
            return _dBRepository.GetAll().OrderBy(x =>x.FirstName).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Contact> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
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
        [Route("get_by_customers")]
        public ActionResult<List<Contact>> GetByCustomers(
            [FromBody] List<int> customer_ids)
        {
            return _dBRepository.GetMultiple(x => customer_ids.Contains(x.Customer_Id)).OrderBy(x => x.FirstName).ToList();
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Contact> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<Contact> Post(Contact obj)
        {
            /*var newContactObj = _powerOfficeServices.CreateCustomer(obj);
            obj.External_Id = newContactObj.Id.ToString();*/
            // sync to tripletex
            obj = _syncForIntegrations.On_ContactCreate(obj);

            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Contact> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);

                //sync to tripletex
                newObj = _syncForIntegrations.On_ContactUpdate(newObj);
                
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                _dBRepository.Delete(obj);

                _syncForIntegrations.On_ContactDelete(obj);

                return true;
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
                var contacts = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (contacts != null && contacts.Count > 0)
                {
                    foreach (var contact in contacts)
                    {
                        _dBRepository.Delete(contact);
                        _syncForIntegrations.On_ContactDelete(contact);
                    }
                   
                    return true;
                }   
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
    }
}

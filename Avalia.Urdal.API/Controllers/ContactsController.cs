using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IDBRepository<Contact> _dBRepository;
        private readonly IPowerOfficeServices _powerOfficeServices;
        private readonly ILoggerManager _loggerManager;
        public ContactsController(IDBRepository<Contact> dBRepository,
            IPowerOfficeServices powerOfficeServices,
            ILoggerManager loggerManager)
        {
            _powerOfficeServices = powerOfficeServices;
            _dBRepository = dBRepository;
            _loggerManager = loggerManager;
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
        public ActionResult<dynamic> Query([FromServices] IPDOData<Contact> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        public ActionResult<Contact> Post(Contact obj)
        {
            var newContactObj = _powerOfficeServices.CreateCustomer(obj);
            obj.External_Id = newContactObj.Id.ToString();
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
                GoApi.Party.Customer customerObj = _powerOfficeServices.UpdateCustomer(newObj);
                if (customerObj != null && string.IsNullOrEmpty(newObj.External_Id))
                {
                    newObj.External_Id = customerObj.Id.ToString();
                    newObj = _dBRepository.Update(newObj, new Dictionary<string, object>());
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("sync_to_po")]
        public ActionResult<bool> SyncToPowerOffice()
        {
            Task.Run(() => syncAllUnSyncedToPO());
            return true;
        }

        private void syncAllUnSyncedToPO()
        {
            var contacts = _dBRepository.GetMultiple(x => string.IsNullOrEmpty(x.External_Id));
            foreach (var obj in contacts)
            {
                try
                {
                    var newContactObj = _powerOfficeServices.CreateCustomer(obj);
                    obj.External_Id = newContactObj.Id.ToString();
                    var newObj = _dBRepository.Update(obj, new Dictionary<string, object>());
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"syncAllUnSyncedToPO() - {obj.FirstName ?? "" + obj.LastName ?? "" } : " + ex.ToString());
                }
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                _powerOfficeServices.DeleteCustomer(obj);
                return _dBRepository.Delete(obj);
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
                    _powerOfficeServices.DeleteCustomers(contacts);
                    _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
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

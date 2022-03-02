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
        private readonly ITripletexServices _tripletexServices;
        public ContactsController(IDBRepository<Contact> dBRepository,
            ITripletexServices tripletexServices)
        {
            _dBRepository = dBRepository;
            _tripletexServices = tripletexServices;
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
            /*var newContactObj = _powerOfficeServices.CreateCustomer(obj);
            obj.External_Id = newContactObj.Id.ToString();*/
            // sync to tripletex
            var newContactObj =  _tripletexServices.SyncContact(obj);
            obj.Tripletex_Id = newContactObj.id.ToString();
            obj.Tripletex_Url = newContactObj.url;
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
                var contactObj = _tripletexServices.SyncContact(newObj);
                if (contactObj != null && string.IsNullOrEmpty(newObj.Tripletex_Id))
                {
                    newObj.Tripletex_Id = contactObj.id.ToString();
                    newObj.Tripletex_Url = contactObj.url;
                    newObj = _dBRepository.Update(newObj, new Dictionary<string, object>());
                }
                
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

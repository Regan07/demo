using System.Collections.Generic;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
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
    public class CustomerAddressesController : ControllerBase
    {

        private readonly IDBRepository<CustomerAddress> _dBRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;

        public CustomerAddressesController(IDBRepository<CustomerAddress> dBRepository,
            IDBRepository<Customer> customersRepository,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _customersRepository = customersRepository;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public ActionResult<List<CustomerAddress>> Get()
        {
            return _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_first_or_default/{customer_id}")]
        public ActionResult<CustomerAddress> GetFirstOrDefault(int customer_id)
        {
            //read the postal address
            var address = _dBRepository.GetSingle(x => x.Customer_Id == customer_id && x.IsDefault != null && (bool)x.IsDefault);
            if(address == null)
            {
                address = _dBRepository.GetSingle(x => x.Type == 1 && x.Customer_Id == customer_id);
            }
            if(address == null)
            {
                address = _dBRepository.GetSingle(x => x.Customer_Id == customer_id);
            }
            return address;
        }

        [HttpGet("{id}")]
        public ActionResult<CustomerAddress> Get(int id)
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
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CustomerAddress> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<CustomerAddress> Post(CustomerAddress obj)
        {
            var newObj = _dBRepository.Add(obj);

            UpdateDefaultListItem(newObj);

            newObj = syncAddressForIntegrations(newObj);

            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<CustomerAddress> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                bool? isDefaultOnExist = obj.IsDefault;
                var newObj = _dBRepository.Update(obj, parameters);

                if (isDefaultOnExist != true && newObj.IsDefault == true)
                {
                    var customerObj = _customersRepository.GetSingle(x => x.Id == newObj.Customer_Id);
                    if (customerObj != null)
                    {
                        customerObj.Address = newObj.Address1;
                        customerObj.PostCode = newObj.PostCode;
                        customerObj.City = newObj.City;

                        _customersRepository.Update(customerObj);
                    }
                }

                UpdateDefaultListItem(newObj);

                newObj = syncAddressForIntegrations(newObj);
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
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private CustomerAddress syncAddressForIntegrations(CustomerAddress customerAddress)
        {
            var customerObj = _customersRepository.GetById(customerAddress.Customer_Id);
            if (customerObj != null)
            {
                customerAddress = _syncForIntegrations.On_CustomerAddressUpdate(customerObj, customerAddress);
            }
            return customerAddress;
        }

        private void UpdateDefaultListItem(CustomerAddress obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}
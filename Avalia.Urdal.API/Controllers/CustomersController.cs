using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IDBRepository<Customer> _dBRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<Equipment> equipmentsRepository)
        {
            _dBRepository = dBRepository;
            _ordersRepository = ordersRepository;
            _buildingsRepository = buildingsRepository;
            _equipmentsRepository = equipmentsRepository;
        }

        [HttpGet]
        public ActionResult<List<Customer>> Get()
        {
            return _dBRepository.GetAll().OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Customer> Get(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                //sync to sharepoint
                obj = sharePointFolderServices.SyncCustomerFolder(obj);

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<Customer> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpGet]
        [Route("get_next_customer_number")]
        public ActionResult<int> GetNextNumber()
        {
            return getNumber();
        }

        [HttpPost]
        public ActionResult<Customer> Post(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            Customer obj)
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj.Custom_Number = getNumber();
            }
                
            obj = sharePointFolderServices.SyncCustomerFolder(obj);
            
            var newObj = _dBRepository.Add(obj);

            
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Customer> Put(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);

                if (newObj.Custom_Number == null || newObj.Custom_Number== 0)
                {
                    newObj.Custom_Number = getNumber();
                    _dBRepository.Update(newObj);
                }

                //sync to sharepoint
                newObj = sharePointFolderServices.SyncCustomerFolder(newObj);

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
                if (!canDeleteCustomer(obj))
                {
                    throw new Exception("Customer is in use!");
                }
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
                var objs = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    if(!canDeleteCustomer(obj))
                    {
                        throw new Exception("Customer is in use!");
                    }
                    _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private bool canDeleteCustomer(Customer customer)
        {
            var orders = _ordersRepository.GetMultiple(x => x.CustomerId == customer.Id);
            if(orders != null && orders.Count > 0)
            {
                return false;
            }

            var buildings = _buildingsRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if(buildings != null && buildings.Count > 0)
            {
                return false;
            }

            var equipments = _equipmentsRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if(equipments != null && equipments.Count > 0)
            {
                return false;
            }

            return true;
        }

        private int getNumber()
        {
            int numStarts = 200000;
            int maxNumber = 0;
            var allRecords = _dBRepository.GetAll();
            if (allRecords != null && allRecords.Count > 0)
            {
                var lastRecord = allRecords.OrderByDescending(x => x.Custom_Number).FirstOrDefault();
                maxNumber = lastRecord.Custom_Number ?? 0;
            }
            if(maxNumber < numStarts)
            {
                maxNumber = numStarts;
            }
            if(maxNumber >= numStarts)
            {
                maxNumber = maxNumber + 1;
            }

            return maxNumber;
        }

    }
}
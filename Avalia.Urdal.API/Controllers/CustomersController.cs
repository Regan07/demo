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
using Avalia.Urdal.API.Services.Customers;
using Avalia.Urdal.API.Helpers;
using System.IO;
using System.Net.Http.Headers;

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
        private readonly ILoggerManager _loggerManager;
        private readonly IPowerOfficeServices _powerOfficeServices;
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<Order> ordersRepository,
            IPowerOfficeServices powerOfficeServices,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            ILoggerManager loggerManager)
        {
            _loggerManager = loggerManager;
            _powerOfficeServices = powerOfficeServices;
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
            DAL.Models.Customer obj)
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj.Custom_Number = getNumber();
            }
                
            obj = sharePointFolderServices.SyncCustomerFolder(obj);
            if (_powerOfficeServices.IsPowerOffice_Active())
            {
                // sync to power office
                var newContactId = _powerOfficeServices.CreateCustomer(obj);
                obj.External_Id = newContactId.ToString();
            }
          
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
                string customerId = string.Empty;
                if (_powerOfficeServices.IsPowerOffice_Active())
                {
                  customerId = _powerOfficeServices.UpdateCustomer(newObj);
                    if (customerId != null && string.IsNullOrEmpty(customerId) && string.IsNullOrEmpty(newObj.External_Id))
                    {
                        newObj.External_Id = customerId.ToString();
                        newObj = _dBRepository.Update(newObj, new Dictionary<string, object>());
                    }
                }
                newObj = sharePointFolderServices.SyncCustomerFolder(newObj);
              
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
                    var newContactId = _powerOfficeServices.CreateCustomer(obj);
                    obj.External_Id = newContactId.ToString();
                    _dBRepository.Update(obj, new Dictionary<string, object>());
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"syncAllUnSyncedToPO() - {obj.Name ?? "" } : " + ex.ToString());
                }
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

                if (_powerOfficeServices.IsPowerOffice_Active())
                {
                    _powerOfficeServices.DeleteCustomer(obj);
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
                var customers = _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in customers)
                {
                    if(!canDeleteCustomer(obj))
                    {
                        throw new Exception("Customer is in use!");
                    }
                    _dBRepository.Delete(obj);
                }
                if (_powerOfficeServices.IsPowerOffice_Active())
                {
                    _powerOfficeServices.DeleteCustomers(customers);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] ICustomerService customerServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        customerServices.ImportCustomers(fullPath);
                    }
                }
            }
            return true;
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
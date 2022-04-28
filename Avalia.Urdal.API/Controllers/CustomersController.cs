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
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            ISyncForIntegrations syncForIntegrations,
            ILoggerManager loggerManager)
        {
            _loggerManager = loggerManager;
            _dBRepository = dBRepository;
            _ordersRepository = ordersRepository;
            _buildingsRepository = buildingsRepository;
            _equipmentsRepository = equipmentsRepository;
            _syncForIntegrations = syncForIntegrations;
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Customer> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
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
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            [FromServices] IDBRepository<Building> facilityAddressRepository,
            DAL.Models.Customer obj)
        {
            //sync to sharepoint
            if (obj.Custom_Number == null || obj.Custom_Number == 0)
            {
                obj.Custom_Number = getNumber();
            }

            obj = sharePointFolderServices.SyncCustomerFolder(obj);
            // sync to integrations
            obj = _syncForIntegrations.On_CustomerCreate(obj);
            var newObj = _dBRepository.Add(obj);

            
            if(!string.IsNullOrEmpty(newObj.Address))
            {
                //need to add main address
                CustomerAddress customerAddress = new CustomerAddress();
                customerAddress.Address1 = newObj.Address;
                customerAddress.PostCode = newObj.PostCode;
                customerAddress.City = newObj.City;
                customerAddress.IsMain = true;
                customerAddress.Customer_Id = newObj.Id;
                customerAddress = customerAddressRepository.Add(customerAddress);

                //need to add main address as facility address
                Building building = new Building();
                building.Address = newObj.Address;
                building.City = newObj.City;
                building.Zip = newObj.PostCode;
                building = facilityAddressRepository.Add(building);

                CustomerBuilding customerBuilding = new CustomerBuilding();
                customerBuilding.Customer_Id = newObj.Id;
                customerBuilding.Building_Id = building.Id;
                _buildingsRepository.Add(customerBuilding);
            }
            return newObj;
        }

        [HttpPost]
        [Route("bulksave_for_1881lookup")]
        public ActionResult<List<CustomerWithAddress>> BulkSaveFor1881(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            [FromServices]  ISyncForIntegrations syncForIntegrations,
            [FromBody] List<CustomerWithAddress> contactWithAddresses)
        {
            List<CustomerWithAddress> result = new List<CustomerWithAddress>();
            if (contactWithAddresses != null && contactWithAddresses.Count > 0)
            {
                foreach (var item in contactWithAddresses)
                {
                    CustomerWithAddress contactWithAddress = new CustomerWithAddress();
                    //sync to sharepoint
                    if (item.Customer.Custom_Number == null || item.Customer.Custom_Number == 0)
                    {
                        item.Customer.Custom_Number = getNumber();
                    }

                    item.Customer = sharePointFolderServices.SyncCustomerFolder(item.Customer);
                    // sync to integrations
                    item.Customer = _syncForIntegrations.On_CustomerCreate(item.Customer);
                    var customerObj = _dBRepository.Add(item.Customer);
                    contactWithAddress.CustomerAddresses = new List<CustomerAddress>();
                    if (item.CustomerAddresses != null && item.CustomerAddresses.Count > 0)
                    {
                        foreach (var address in item.CustomerAddresses)
                        {
                            address.Customer_Id = customerObj.Id;
                            var newAddress = customerAddressRepository.Add(address);
                            // sync customer address to integrations
                            syncForIntegrations.On_CustomerAddressUpdate(item.Customer, newAddress);
                            contactWithAddress.CustomerAddresses.Add(newAddress);
                        }
                    }

                    result.Add(contactWithAddress);
                }
            }
            return result;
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

                if (newObj.Custom_Number == null || newObj.Custom_Number == 0)
                {
                    newObj.Custom_Number = getNumber();
                }
                
                //sync to sharepoint
                newObj = sharePointFolderServices.SyncCustomerFolder(newObj);

                //sync to integrations
                newObj = _syncForIntegrations.On_CustomerUpdate(newObj);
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
                    var newObj = _syncForIntegrations.On_CustomerCreate(obj);
                    _dBRepository.Update(newObj, new Dictionary<string, object>());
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

                _syncForIntegrations.On_CustomerDelete(obj);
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
                    if (!canDeleteCustomer(obj))
                    {
                        throw new Exception("Customer is in use!");
                    }
                    _dBRepository.Delete(obj);
                }
                _syncForIntegrations.On_CustomerDelete(customers);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public ActionResult<string> Export([FromServices] ICustomerService customerServices, MultipleIntIds ids)
        {
            string filePath = customerServices.ExportCustomers(ids.ids);
            return Path.GetFileName(filePath);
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
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }
        private bool canDeleteCustomer(Customer customer)
        {
            var orders = _ordersRepository.GetMultiple(x => x.CustomerId == customer.Id);
            if (orders != null && orders.Count > 0)
            {
                return false;
            }

            var buildings = _buildingsRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (buildings != null && buildings.Count > 0)
            {
                return false;
            }

            var equipments = _equipmentsRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (equipments != null && equipments.Count > 0)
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
            if (maxNumber < numStarts)
            {
                maxNumber = numStarts;
            }
            if (maxNumber >= numStarts)
            {
                maxNumber = maxNumber + 1;
            }

            return maxNumber;
        }

    }
}
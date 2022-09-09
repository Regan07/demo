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
using Avalia.Urdal.DAL;
using Avalia.Urdal.DTO;
using Dapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IDBRepository<Customer> _dBRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            ISyncForIntegrations syncForIntegrations,
            ILoggerManager loggerManager)
        {
            _customerAddressRepository = customerAddressRepository;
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


        [HttpGet]
        [Route("get_customer_default_address/{id}")]
        public ActionResult<string> GetCustomerDefaultAddress(int id)
        {
            var addressString = string.Empty;
            var customerObj = _dBRepository.GetSingle(x => x.Id == id);
            if (customerObj != null)
            {
                if (string.IsNullOrEmpty(customerObj.Address))
                {
                    var customerAddresses = _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                    if (customerAddresses != null && customerAddresses.Count() > 0)
                    {
                        var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultAddress == null)
                        {
                            defaultAddress = customerAddresses.FirstOrDefault();
                        }
                        if (defaultAddress != null)
                        {
                            var addressProps = new List<string>() { defaultAddress.Address1, defaultAddress.Address2, defaultAddress.City, defaultAddress.PostCode };
                            addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                            addressString = String.Join(", ", addressProps.ToArray());
                        }
                    }
                }
                else
                {
                    var addressProps = new List<string>() { customerObj.Address, customerObj.City, customerObj.PostCode };
                    addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                    addressString = String.Join(", ", addressProps.ToArray());
                }
            }

            return addressString;
        }

        [HttpGet]
        [Route("get_customers_with_default_address")]
        public ActionResult<List<Customer>> GetCustomersWithDefaultAddress()
        {
            var allCustomers = _dBRepository.GetMultiple(x => x.IsActive == true && (x.IsPrivateCustomer == true || x.IsCustomer == true));
            var allCustomerAddresses = _customerAddressRepository.GetAll();
            foreach(var customer in allCustomers)
            {
                if (string.IsNullOrEmpty(customer.Address))
                {
                    var customerAddresses = allCustomerAddresses.FindAll(x => x.Customer_Id == customer.Id);
                    if (customerAddresses != null && customerAddresses.Count() > 0)
                    {
                        var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultAddress == null)
                        {
                            defaultAddress = customerAddresses.FirstOrDefault();
                        }
                        if (defaultAddress != null)
                        {
                            customer.Address = defaultAddress.Address1;
                            customer.City = defaultAddress.City;
                            customer.PostCode = defaultAddress.PostCode;
                        }
                    }
                }
            }
            return allCustomers;
        }


        [HttpGet("{id}")]
        public ActionResult<Customer> Get(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    // sync to sharepoint
                    obj = sharePointFolderServices.SyncCustomerFolder(obj);
                }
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
            [FromServices] ICustomerService customerServices,
            Customer obj)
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

            customerServices.CreateMainAddressAndFacilityAddress(newObj);

            return newObj;
        }

        [HttpPost]
        [Route("bulksave_for_1881lookup")]
        public ActionResult<List<CustomerWithAddress>> BulkSaveFor1881(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            [FromServices] ISyncForIntegrations syncForIntegrations,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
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

                    item.Customer.IsPrivateCustomer = item.Customer.IsCustomer == true ? false : item.Customer.IsPrivateCustomer;

                    var customerObj = _dBRepository.Add(item.Customer);
                    contactWithAddress.Customer = customerObj;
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

                // sync customer address to customer's default address
                var custoemrAddressObj = _customerAddressRepository.GetSingle(x => x.Customer_Id == newObj.Id && x.IsDefault == true);
                if (custoemrAddressObj != null)
                {
                    custoemrAddressObj.Address1 = newObj.Address;
                    custoemrAddressObj.PostCode = newObj.PostCode;
                    custoemrAddressObj.City = newObj.City;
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
        [Route("paginate_filter")]
        public ActionResult<PaginationResponse<CustomerPaginationModel>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         CustomerPaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;
            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            PaginationResponse<CustomerPaginationModel> customerPaginationResult = new PaginationResponse<CustomerPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;
            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@contacttype", paginationRequest.ContactType);
            parameters.Add("@status", paginationRequest.Status);

            customerPaginationResult.items = dBProcedureRepository.PaginateCustomers(parameters);
            customerPaginationResult.total = customerPaginationResult.items != null && customerPaginationResult.items.Count > 0 ? (int)customerPaginationResult.items.FirstOrDefault().Total : 0;
            return customerPaginationResult;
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
            /* Can be replaced with this SP query 
             * With Records AS(SELECT
	            (Select COUNT(Id) FROM [Urdal].[dbo].[Order] WHERE CustomerId = 56) As TotalOrderCustomers,
	            (Select COUNT(Id) FROM [Urdal].[dbo].[CustomerBuilding] WHERE Customer_Id = 56) As TotalBuildingCustomers,
	            (Select COUNT(Id) FROM [Urdal].[dbo].[Equipment] WHERE Customer_Id = 56) As TotalEquipmentCustomers
            )
            Select
	            (TotalBuildingCustomers + TotalEquipmentCustomers + TotalOrderCustomers) As Total
            From Records

            -*/
            var orders = _ordersRepository.GetSingle(x => x.CustomerId == customer.Id);
            if (orders != null)
            {
                return false;
            }

            var buildings = _buildingsRepository.GetSingle(x => x.Customer_Id == customer.Id);
            if (buildings != null)
            {
                return false;
            }

            var equipments = _equipmentsRepository.GetSingle(x => x.Customer_Id == customer.Id);
            if (equipments != null)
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
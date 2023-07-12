using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Customers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using GenFu;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static Avalia.Urdal.API.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
        private readonly ICustomerService _customerServiceRepository;

        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            ISyncForIntegrations syncForIntegrations,
            ILoggerManager loggerManager,
            ICustomerService customerServiceRepository)
        {
            _customerAddressRepository = customerAddressRepository;
            _loggerManager = loggerManager;
            _dBRepository = dBRepository;
            _ordersRepository = ordersRepository;
            _buildingsRepository = buildingsRepository;
            _equipmentsRepository = equipmentsRepository;
            _syncForIntegrations = syncForIntegrations;
            _customerServiceRepository = customerServiceRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Customer>> Get(
          //  [FromServices] IEFDBRepository<Customer> customerEFRepo
            )
        {
            ////int customerNumber = 320010;


            //Stopwatch watchForDapper = new Stopwatch();
            //watchForDapper.Start();
            var resultFromDapper = await _dBRepository.GetSingle(x => x.Id == -1);
            ////List<Customer> recordsForDapper = new List<Customer>();
            ////for (int i = 10000; i < 20000; i++)
            ////{
            ////    var clonedObj = CommonHelper.Clone(resultFromEF);
            ////    clonedObj.Id = 0;
            ////    string name = resultFromEF.Name;
            ////    clonedObj.Name = $"{name} {i}";
            ////    customerNumber++;
            ////    clonedObj.Custom_Number = customerNumber;
            ////    clonedObj.Description = "Adding more content here..sd.fsf.sdf.asdf.sadf.sdfsd.fs <br/> C:\\Program Files\\dotnet\\shared\\Microsoft.NETCore.App\\6.0.18\\System.Linq.Queryable.dll' asdkflfjlskd fskladf asjdlkfsdj lfsdjfksdf <br/> sksdklfsdjfkla sdjflksdjf <br/>";
            ////    recordsForDapper.Add(clonedObj);
            ////}
            ////await _dBRepository.AddMultiple(recordsForDapper);
            //watchForDapper.Stop();

            //Stopwatch watchForEF = new Stopwatch();
            //watchForEF.Start();
            //var resultFromEF = await _dBRepository.GetMultipleWithProjection(x =>x.Id < 20000, selector: x => new Customer { Name = x.Name, Address = x.Address, Id = x.Id});// GetSingle(x => x.Id == 143033);

            ////List<Customer> recordsForEF = new List<Customer>();
            ////for (int i = 0; i < 10000; i++)
            ////{
            ////    var clonedObj = CommonHelper.Clone(resultFromEF);
            ////    clonedObj.Id = 0;
            ////    string name = resultFromEF.Name;
            ////    clonedObj.Name = $"{name} {i}";
            ////    customerNumber++;
            ////    clonedObj.Custom_Number = customerNumber;
            ////    clonedObj.Description = "Adding more content here..sd.fsf.sdf.asdf.sadf.sdfsd.fs <br/>  C:\\Program Files\\dotnet\\shared\\Microsoft.NETCore.App\\6.0.18\\System.Linq.Queryable.dll' asdkflfjlskd fskladf asjdlkfsdj lfsdjfksdf <br/> sksdklfsdjfkla sdjflksdjf <br/>";
            ////    recordsForEF.Add(clonedObj);
            ////}
            ////await customerEFRepo.AddMultiple(recordsForEF);
            //watchForEF.Stop();



            //long dapperTook = watchForDapper.ElapsedMilliseconds;

            //long ehTook = watchForEF.ElapsedMilliseconds;

            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Name).ToList();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> Get(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    // sync to sharepoint
                    obj = await sharePointFolderServices.SyncCustomerFolder(obj);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Customer> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet]
        [Route("bulk_insert_dummy_data/{count}")]
        public async Task<ActionResult<bool>> BulkInsertDummyData(int count = 50)
        {
            var dummyCustomers = A.ListOf<Customer>(count);
            var allCustomers = await _dBRepository.GetMultiple(x => x.Custom_Number != null && x.Custom_Number > 0);
            var lastCustomNumber = allCustomers.Max(x => x.Custom_Number);
            lastCustomNumber += 1;
            foreach (var customer in dummyCustomers)
            {
                customer.Id = 0;
                customer.Custom_Number = lastCustomNumber++;
                customer.Tripletex_Id = string.Empty;
                customer.Tripletex_Url = string.Empty;
                customer.External_Id = string.Empty;
                customer.Opencart_Id = 0;
                customer.Shopbox_Id = 0;
                customer.PcKasse_Id = 0;
                customer.Duett_Id = 0;
                customer.TwentyFour7Id = 0;
                customer.Fiken_Id = string.Empty;
            }
            await _dBRepository.AddMultiple(dummyCustomers);
            return true;
        }

        [HttpGet]
        [Route("get_next_customer_number")]
        public async Task<ActionResult<int>> GetNextNumber()
        {
            return await _customerServiceRepository.GetNextCustomerNumber();
        }

        [HttpGet]
        [Route("get_shopbox_customers")]
        public async Task<ActionResult<List<ShopboxCustomerViewModel>>> GetShopboxCustomers([FromServices] IShopboxServices shopboxServices)
        {
            return await shopboxServices.GetCustomers();
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> Post(
            [FromServices] ICustomerService customerServices,
            Customer obj)
        {
            return await customerServices.CreateAsync(obj);
        }

        [HttpPost]
        [Route("bulksave_for_1881lookup")]
        public async Task<IEnumerable<CustomerWithAddress>> BulkSaveFor1881(
            [FromServices] IModuleFolderServices sharePointFolderServices,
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
                        item.Customer.Custom_Number = await _customerServiceRepository.GetNextCustomerNumber();
                    }

                    item.Customer = await _dBRepository.Add(item.Customer);

                    item.Customer = await sharePointFolderServices.SyncCustomerFolder(item.Customer);
                    // sync to integrations
                    item.Customer = await _syncForIntegrations.On_CustomerCreate(item.Customer);

                    item.Customer.IsPrivateCustomer = item.Customer.IsCustomer == true ? false : item.Customer.IsPrivateCustomer;

                    var customerObj = await _dBRepository.Update(item.Customer);
                    
                    contactWithAddress.Customer = customerObj;
                    contactWithAddress.CustomerAddresses = new List<CustomerAddress>();
                    if (item.CustomerAddresses != null && item.CustomerAddresses.Count > 0)
                    {
                        foreach (var address in item.CustomerAddresses)
                        {
                            address.Customer_Id = customerObj.Id;
                            var newAddress = await customerAddressRepository.Add(address);
                            // sync customer address to integrations
                            await syncForIntegrations.On_CustomerAddressUpdate(item.Customer, newAddress);
                            contactWithAddress.CustomerAddresses.Add(newAddress);
                        }
                    }

                    result.Add(contactWithAddress);
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Customer>> Put(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                if (newObj.Custom_Number == null || newObj.Custom_Number == 0)
                {
                    newObj.Custom_Number = await _customerServiceRepository.GetNextCustomerNumber();
                }

                // sync customer address to customer's default address
                var custoemrAddressObj = await _customerAddressRepository.GetSingle(x => x.Customer_Id == newObj.Id && x.IsDefault == true);
                if (custoemrAddressObj != null)
                {
                    custoemrAddressObj.Address1 = newObj.Address;
                    custoemrAddressObj.PostCode = newObj.PostCode;
                    custoemrAddressObj.City = newObj.City;
                    custoemrAddressObj.Country = newObj.Country;
                }

                //sync to integrations
                newObj = await _syncForIntegrations.On_CustomerUpdate(newObj);

                //sync to sharepoint
                newObj = await sharePointFolderServices.SyncCustomerFolder(newObj);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<CustomerPaginationModel>>> PaginateAndFilter(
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
            parameters.Add("@responsibleId", paginationRequest.ResponsibleId);

            customerPaginationResult.items = await dBProcedureRepository.PaginateCustomers(parameters);
            customerPaginationResult.total = customerPaginationResult.items != null && customerPaginationResult.items.Count() > 0 ? (int)customerPaginationResult.items.FirstOrDefault().Total : 0;
            return customerPaginationResult;
        }

        [HttpPost]
        [Route("sync_to_po")]
        public ActionResult<bool> SyncToPowerOffice()
        {
            Task.Run(() => syncAllUnSyncedToPO());
            return true;
        }

        private async Task syncAllUnSyncedToPO()
        {
            var contacts = await _dBRepository.GetMultiple(x => string.IsNullOrEmpty(x.External_Id));
            foreach (var obj in contacts)
            {
                try
                {
                    var newObj = await _syncForIntegrations.On_CustomerCreate(obj);
                    await _dBRepository.Update(newObj, new Dictionary<string, object>());
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"syncAllUnSyncedToPO() - {obj.Name ?? "" } : " + ex.ToString());
                }
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (!await canDeleteCustomer(obj))
                {
                    throw new Exception("Customer is in use!");
                }

                await _syncForIntegrations.On_CustomerDelete(obj);
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var customers = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in customers)
                {
                    if (!await canDeleteCustomer(obj))
                    {
                        throw new Exception("Customer is in use!");
                    }
                    await _dBRepository.Delete(obj);
                }
                await _syncForIntegrations.On_CustomerDelete(customers.ToList());
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] ICustomerService customerServices, MultipleIntIds ids)
        {
            string filePath = await customerServices.ExportCustomers(ids.ids);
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

                        await customerServices.ImportCustomers(fullPath);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }
        private async Task<bool> canDeleteCustomer(Customer customer)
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
            var orders = await _ordersRepository.GetSingle(x => x.CustomerId == customer.Id);
            if (orders != null)
            {
                return false;
            }

            var buildings = await _buildingsRepository.GetSingle(x => x.Customer_Id == customer.Id && x.Building_Id != 0);
            if (buildings != null)
            {
                return false;
            }

            var equipments = await _equipmentsRepository.GetSingle(x => x.Customer_Id == customer.Id);
            if (equipments != null)
            {
                return false;
            }

            return true;
        }

    }
}
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using GenFu;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
        private readonly IDBRepository<CustomerHistory> _customerHistoryRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBRepository<CustomerBuilding> _buildingsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly ICustomerService _customerServiceRepository;
        private readonly IAuthServices _authServices;

        public CustomersController(IDBRepository<Customer> dBRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<CustomerBuilding> buildingsRepository,
            IDBRepository<CustomerHistory> customerHistoryRepository,
            IDBRepository<Equipment> equipmentsRepository,
            ISyncForIntegrations syncForIntegrations,
            ILoggerManager loggerManager,
            ICustomerService customerServiceRepository,
            IAuthServices authServices)
        {
            _customerAddressRepository = customerAddressRepository;
            _loggerManager = loggerManager;
            _dBRepository = dBRepository;
            _ordersRepository = ordersRepository;
            _buildingsRepository = buildingsRepository;
            _equipmentsRepository = equipmentsRepository;
            _syncForIntegrations = syncForIntegrations;
            _customerServiceRepository = customerServiceRepository;
            _customerHistoryRepository = customerHistoryRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Customer>> Get(
            )
        {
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
            var allCustomers = await _dBRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>(x => x.Custom_Number != null && x.Custom_Number > 0);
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

        [HttpPost]
        [Route("add_history")]
        public async Task<ActionResult<bool>> AddHistory(AddHistoryForCustomer obj)
        {
            if (obj != null)
            {
                await addHistoryWithCommnets(obj);
                return true;
            }
            return false;
        }

        [HttpGet("get_history/{id}")]
        public async Task<ActionResult<List<CustomerHistoryWrapper>>> GetHistoryForLead(int id,
            [FromServices] IDBRepository<User> _usersRepo)
        {
            if (id > 0)
            {
                var alUsers = await _usersRepo.GetAll();
                List<CustomerHistoryWrapper> leadHistories = new List<CustomerHistoryWrapper>();
                var lists = await _customerHistoryRepository.GetMultiple(x => x.CustomerId == id);
                if (lists != null)
                {
                    foreach (var obj in lists)
                    {
                        CustomerHistoryWrapper leadHistory = new CustomerHistoryWrapper();
                        var stringObj = JsonConvert.SerializeObject(obj);
                        leadHistory = JsonConvert.DeserializeObject<CustomerHistoryWrapper>(stringObj);

                        User createdBy = alUsers.FirstOrDefault(x => x.Id == obj.CreatedBy);
                        leadHistory.CreatedByName = createdBy != null ? createdBy.Name : string.Empty;
                        leadHistories.Add(leadHistory);
                    }
                    return leadHistories;
                }
            }
            return new List<CustomerHistoryWrapper>();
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

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

           // PaginationResponse<CustomerPaginationModel> customerPaginationResult = new PaginationResponse<CustomerPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;
            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@contacttype", paginationRequest.ContactType);
            parameters.Add("@customerpriority", paginationRequest.CustomerPriority);
            parameters.Add("@status", paginationRequest.Status);
            
            parameters.Add("@nextVisitFrom", paginationRequest.NextVisitFrom);
            parameters.Add("@nextVisitTill", paginationRequest.NextVisitTill);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Count > 0)
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);


            return await dBProcedureRepository.PaginateCustomers(parameters);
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

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(BulkUpdateOnProperty bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0 && !string.IsNullOrEmpty(bulkUpdate.PropertyKey))
            {
                var updateableRecords = await _dBRepository.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                if (updateableRecords != null && updateableRecords.Count() > 0)
                {
                    var userId = _authServices.GetUserId();
                    foreach (var model in updateableRecords)
                    {
                        var oldObj = CommonHelper.Clone(model);
                        if (bulkUpdate.PropertyKey == "ResponsibleId".ToLower()) model.ResponsibleId = bulkUpdate.PropertyIntValue;

                        var newObj = await _dBRepository.Update(model);
                    }
                }
                return true;
            }
            return false;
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

        private async Task addHistoryWithCommnets(AddHistoryForCustomer obj)
        {
            CustomerHistory cstomerHistory = new CustomerHistory();
            cstomerHistory.CustomerId = obj.CustomerId;
            cstomerHistory.Comments = obj.Comments;
            cstomerHistory.Content = obj.Content;
            cstomerHistory.Type = obj.Type;
            cstomerHistory.MailSentId = obj.MailSentId;
            cstomerHistory.CreatedOn = DateTime.Now;
            cstomerHistory.CreatedBy = _authServices.GetUserId();
            await _customerHistoryRepository.Add(cstomerHistory);
        }
    }
}
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using OfficeOpenXml.FormulaParsing.Utilities;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DAL;
using Dapper;
using Microsoft.SharePoint.Client.RecordsRepository;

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
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IGLNService _glnService;

        public CustomerAddressesController(IDBRepository<CustomerAddress> dBRepository,
            IDBRepository<Customer> customersRepository,
            ISyncForIntegrations syncForIntegrations,
            IDBProcedureRepository dbProcedureRepository,
            IGLNService glnService)
        {
            _dBRepository = dBRepository;
            _customersRepository = customersRepository;
            _syncForIntegrations = syncForIntegrations;
            _dbProcedureRepository = dbProcedureRepository;
            _glnService = glnService;
        }

        [PublicEndpoint]
        [HttpGet]
        public async Task<IEnumerable<CustomerAddress>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [PublicEndpoint]
        [HttpGet]
        [Route("get_first_or_default/{customer_id}")]
        public async Task<ActionResult<CustomerAddress>> GetFirstOrDefault(int customer_id)
        {
            //read the postal address
            var address = await _dBRepository.GetSingle(x => x.Customer_Id == customer_id && x.IsDefault != null && (bool)x.IsDefault);
            if (address == null)
            {
                address = await _dBRepository.GetSingle(x => x.Type == 1 && x.Customer_Id == customer_id);
            }
            if (address == null)
            {
                address = await _dBRepository.GetSingle(x => x.Customer_Id == customer_id);
            }
            return address;
        }

        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerAddress>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
        [Route("filter_by_zip")]
        public async Task<IEnumerable<CustomerAddress>> GetAddressByZipRange(CustomerAddressZip obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [CustomerAddress].*
                            from [CustomerAddress]
                            where (@from IS NOT NULL and @from != '' and Try_Cast([CustomerAddress].PostCode As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([CustomerAddress].PostCode As int) <= @to)"
            ;
            parameters.Add("@from", obj.From.ToString());
            parameters.Add("@to", obj.To.ToString());

            List<CustomerAddress> addresses = (List<CustomerAddress>) await _dbProcedureRepository.ExecuteCustomScript<CustomerAddress>(query, parameters);
            return addresses;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CustomerAddress> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("create_customeraddress_from_building/{id}/{customerId}")]
        public async Task<ActionResult<CustomerAddress>> CreateCustomerAddressFromBuilding(
            [FromServices] IDBRepository<Building> buildingRepo,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepo,
            int id, int customerId)
        {
            var obj = await buildingRepo.GetById(id);

            if (obj != null)
            {
                // Check if there is a related customeraddress
                if (obj.CustomerAddressId != null && obj.CustomerAddressId > 0)
                {
                    return await _dBRepository.GetById((int)obj.CustomerAddressId);
                }

                // Check for existing CustomerAddress with same Address1, City and PostCode (case-insensitive).
                var existingAddresses = await _dBRepository.GetMultiple(x => x.Customer_Id == customerId);
                if (existingAddresses != null && existingAddresses.Any())
                {
                    var match = existingAddresses.FirstOrDefault(a =>
                        string.Equals(a.Address1?.Trim(), obj.Address?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(a.City?.Trim(), obj.City?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(a.PostCode?.Trim(), obj.Zip?.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        return match;
                    }
                }

                // Create new customer address
                var data = new CustomerAddress();
                data.Customer_Id = customerId;
                data.Type = Constants.CUSTOMER_POSTAL_ADDRESS;  
                data.Address1 = obj.Address;
                data.City = obj.City;
                data.PostCode = obj.Zip;
                var customerAddressObj = await _dBRepository.Add(data);

                return customerAddressObj;
            }

            return null;
        }

        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<CustomerAddress>> Post(
            [FromServices] IDBRepository<Building> buildingRepo,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepo,
            CustomerAddress obj, bool createBuilding)
        {
            var newObj = await _dBRepository.Add(obj);

            if (newObj.IsDefault == true)
            {
                var customerObj = await _customersRepository.GetById(newObj.Customer_Id);

                if (customerObj != null)
                {
                    customerObj.Address = newObj.Address1;
                    customerObj.PostCode = newObj.PostCode;
                    customerObj.City = newObj.City;

                    await _customersRepository.Update(customerObj);
                }
            }

            if (createBuilding)
            {
                Building building = new Building();
                building.Address = newObj.Address1;
                building.City = newObj.City;
                building.Zip = newObj.PostCode;
                building = await buildingRepo.Add(building);

                CustomerBuilding customerBuilding = new CustomerBuilding();
                customerBuilding.Customer_Id = newObj.Customer_Id;
                customerBuilding.Building_Id = building.Id;

                customerBuilding = await customerBuildingRepo.Add(customerBuilding);
            }

            await UpdateDefaultListItem(newObj);

            newObj = await syncAddressForIntegrations(newObj);

            return newObj;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerAddress>> Put(int id,
            [FromServices] IDBRepository<Building> buildingRepo,
            [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                bool? isDefaultOnExist = obj.IsDefault;
                var newObj = await _dBRepository.Update(obj, parameters);

                if (newObj.IsDefault == true)
                {
                    var customerObj = await _customersRepository.GetById(newObj.Customer_Id);

                    if (customerObj != null)
                    {
                        customerObj.Address = newObj.Address1;
                        customerObj.PostCode = newObj.PostCode;
                        customerObj.City = newObj.City;

                        await _customersRepository.Update(customerObj);
                    }
                }

                var buildingsCreatedFromCustomerAddress = await buildingRepo.GetMultiple(x => x.CustomerAddressId == newObj.Id);
                if (buildingsCreatedFromCustomerAddress != null && buildingsCreatedFromCustomerAddress.Any())
                {
                    foreach (var  building in buildingsCreatedFromCustomerAddress)
                    {
                        building.Address = newObj.Address1;
                        building.Zip = newObj.PostCode;
                        building.City = newObj.City;

                        await buildingRepo.Update(building);
                    }
                }

                await UpdateDefaultListItem(newObj);

                newObj = await syncAddressForIntegrations(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
                await _syncForIntegrations.On_CustomerAddressDelete(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var addresses = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (addresses != null && addresses.Count() > 0)
                {
                    foreach (var address in addresses)
                    {
                        await _dBRepository.Delete(address);
                        await _syncForIntegrations.On_CustomerAddressDelete(address);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpPost]
        [Route("validate_gln/{gln}")]
        public async Task<ActionResult<bool>> ValidateGLN(string gln)
        {
            try
            {
                var isValid = await _glnService.ValidateGLN(gln);
                return Ok(new { gln = gln, isValid = isValid });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private async Task<CustomerAddress> syncAddressForIntegrations(CustomerAddress customerAddress)
        {
            var customerObj = await _customersRepository.GetById(customerAddress.Customer_Id);
            if (customerObj != null)
            {
                customerAddress = await _syncForIntegrations.On_CustomerAddressUpdate(customerObj, customerAddress);
            }
            return customerAddress;
        }

        private async Task UpdateDefaultListItem(CustomerAddress obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault && x.Customer_Id == obj.Customer_Id);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerBuildingsController : ControllerBase
    {
        private readonly IDBRepository<CustomerBuilding> _dBRepository;
        private readonly IDBRepository<BuildingHistory> _buildingHistoryRepository;
        public CustomerBuildingsController(IDBRepository<CustomerBuilding> dBRepository,
            IDBRepository<BuildingHistory> buildingHistoryRepository)
        {
            _dBRepository = dBRepository;
            _buildingHistoryRepository = buildingHistoryRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<CustomerBuilding>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBuilding>> Get(int id)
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

        [HttpGet]
        [Route("get_by_building/{id}")]
        public async Task<IEnumerable<CustomerBuildingViewModel>> GetByBuilding(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] IDBRepository<Contact> contactRepo,
            int id)
        {
            List<CustomerBuildingViewModel> result = new List<CustomerBuildingViewModel>();
            var objs = await _dBRepository.GetMultiple(x => x.Building_Id == id);
            if (objs != null && objs.Any())
            {
                var customerIds = objs.Select(x => x.Customer_Id).ToList();
                var customers = await customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithNameAndCustomNumber>(x => customerIds.Contains(x.Id));
                
                var contacts = await contactRepo.GetAll();
                foreach (var obj in objs)
                {
                    CustomerBuildingViewModel model = new CustomerBuildingViewModel();
                    model.Id = obj.Id;
                    model.Building_Id = obj.Building_Id;
                    model.IsMainContact = obj.IsMainContact;
                    model.Customer_Id = obj.Customer_Id;
                    model.Contacts = obj.Contacts;
                    model.Contacts_List = new List<Contact>();
                    var customerObj = customers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                    if (customerObj != null)
                    {
                        model.Customer_Name = customerObj.Name;
                        model.Customer_CustomNumber = customerObj.Custom_Number;
                    }
                    if (!string.IsNullOrEmpty(model.Contacts))
                    {
                        var ids = JsonConvert.DeserializeObject<List<int>>(model.Contacts);
                        if (ids != null && ids.Count > 0)
                        {
                            var contactsList = contacts.Where(x => ids.Contains(x.Id)).OrderBy(x => x.FirstName).ToList();
                            model.Contacts_List = contactsList;
                        }
                    }
                    result.Add(model);
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_by_customer/{id}")]
        public async Task<IEnumerable<CustomerBuildingViewModel>> GetByCustomer([FromServices] IDBRepository<Customer> customerRepo, int id)
        {
            List<CustomerBuildingViewModel> result = new List<CustomerBuildingViewModel>();
            var customerObj = await customerRepo.GetSingle(x => x.Id == id);
            if (customerObj != null)
            {
                var objs = await _dBRepository.GetMultiple(x => x.Customer_Id == id);
                foreach (var obj in objs)
                {
                    CustomerBuildingViewModel model = new CustomerBuildingViewModel
                    {
                        Id = obj.Id,
                        Building_Id = obj.Building_Id,
                        Contacts = obj.Contacts,
                        Contacts_List = new List<Contact>()
                    };
                    if (customerObj != null)
                    {
                        model.Customer_Name = customerObj.Name;
                        model.Customer_CustomNumber = customerObj.Custom_Number;
                    }
                    result.Add(model);
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_for_relating/{customer_id}")]
        public async Task<IEnumerable<CustomerRelateBuildingModel>> GetBuildingsForRelation(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<Building> buildingsRepository,
            [FromServices] IMapper mapper,
            int customer_id, string search)
        {
            if (!string.IsNullOrEmpty(search))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@search", search);
                parameters.Add("@customer_id", customer_id);
                return await dBProcedureRepository.GetCustomerRelateBuildings(parameters);
            }
            else
            {
                List<CustomerRelateBuildingModel> viewModels = new List<CustomerRelateBuildingModel>();
                //need to return already the related ones
                var objs = await _dBRepository.GetMultiple(x => x.Customer_Id == customer_id);
                if (objs != null && objs.Count() > 0)
                {
                    var buildingIds = objs.Select(x => x.Building_Id).ToList();
                    var buildings = await buildingsRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                    foreach (var item in buildings)
                    {
                        var model = mapper.Map<CustomerRelateBuildingModel>(item);
                        model.IsAlreadyRelated = true;
                        model.CustomerId = customer_id;
                        viewModels.Add(model);
                    }
                }
                return viewModels;
            }
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CustomerBuilding> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerBuilding>> Post(CustomerBuilding obj)
        {
            var newObj = await _dBRepository.Add(obj);
            await addBuildingHistory(newObj.Building_Id, new List<CustomerBuilding> { newObj });
            await setMainCustomerAuto(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerBuilding>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                await addBuildingHistory(newObj.Building_Id, new List<CustomerBuilding> { newObj });
                await setMainCustomerAuto(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<IEnumerable<CustomerBuilding>> BulkUpdate(int id, [FromBody] List<CustomerBuilding> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].Building_Id = id;
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        var obj = await _dBRepository.GetSingle(x => x.Customer_Id == list[i].Customer_Id && x.Building_Id == list[i].Building_Id);
                        if (obj == null)
                        {
                            await _dBRepository.Add(list[i]);
                        }
                    }
                }
            }
            var objs = await _dBRepository.GetMultiple(x => x.Building_Id == id);

            var _hasMainCustomer = objs.Where(x => x.IsMainContact == true);
            if (_hasMainCustomer.Count() == 0)
            {
                var _record = objs.FirstOrDefault();
                _record.IsMainContact = true;
                await _dBRepository.Update(_record);
            }
            await addBuildingHistory(id, objs);
            return objs;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple_by_building")]
        public async Task<ActionResult<bool>> DeleteMultipleByBuilding(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Building_Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("set_as_main_customer/{building_Id}/{id}")]
        public async Task<ActionResult<ResultBase>> SetAsMainCustomer(int building_Id, int id)//Building id
        {
            try
            {
                var existingRecords = await _dBRepository.GetMultiple(x => x.Building_Id == building_Id);
                

                foreach (var item in existingRecords)
                {
                    if (item.Id == id)
                    {
                        item.IsMainContact = true;
                    } else
                    {
                        item.IsMainContact = false;
                    }
                    
                    await _dBRepository.Update(item);
                }
                return new ResultBase { status = true, errorCode = 0, errorMessage = "saved" };
            }
            catch (Exception ex)
            {
                return new ResultBase { status = false, errorCode = 1, errorMessage = ex.Message };
            }
        }


        [HttpPost]
        [Route("set_as_main_building/{customer_id}/{building_id}")]
        public async Task<ActionResult<ResultBase>> SetAsMainBuilding(int customer_id, int building_id)//Building id
        {
            try
            {
                var existingRecords = await _dBRepository.GetMultiple(x => x.Customer_Id == customer_id);

                var updatedRecord = existingRecords.FirstOrDefault(x => x.Building_Id == building_id);

                foreach (var item in existingRecords)
                {
                    if (item.Building_Id == building_id)
                    {
                        item.IsMainBuilding = updatedRecord != null ? (updatedRecord.IsMainBuilding == true ? false : true) : true;
                    }
                    else
                    {
                        item.IsMainBuilding = false;
                    }

                    await _dBRepository.Update(item);
                }
                return new ResultBase { status = true, errorCode = 0, errorMessage = "saved" };
            }
            catch (Exception ex)
            {
                return new ResultBase { status = false, errorCode = 1, errorMessage = ex.Message };
            }
        }

        private async Task addBuildingHistory(int buildingId, IEnumerable<CustomerBuilding> buildings)
        {
            var existingObjsEnumList = await _buildingHistoryRepository.GetMultiple(x => x.Building_Id == buildingId);
            var existingObjs = existingObjsEnumList.ToList();
            foreach (var item in buildings)
            {
                if (!existingObjs.Any(x => x.Building_Id == item.Building_Id && x.Customer_Id == item.Customer_Id))
                {
                    BuildingHistory history = new BuildingHistory();
                    history.Building_Id = item.Building_Id;
                    history.Customer_Id = item.Customer_Id;
                    history.Date_Changed_On = DateTime.Now;
                    var newObj = await _buildingHistoryRepository.Add(history);
                    existingObjs.Add(newObj);
                }
            }
        }
        private async Task setMainCustomerAuto(CustomerBuilding customerBuilding)
        {
            var _hasMainCustomer = await _dBRepository.GetMultiple(x => x.IsMainContact == true);
            if (_hasMainCustomer != null)
            {
                if (_hasMainCustomer.Count() == 0)
                {
                    customerBuilding.IsMainContact = true;
                    await _dBRepository.Update(customerBuilding);
                }
            }
        }
    }
}
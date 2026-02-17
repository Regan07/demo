using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using GenFu;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController : ControllerBase
    {
        private readonly IDBRepository<Building> _dBRepository;
        private readonly IDBRepository<BuildingHistory> _buildingHistoriesRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingsRepository;
        private readonly IDBRepository<CustomerBuilding> _customerBuildingsRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IAuthServices _authServices;

        public BuildingsController(IDBRepository<Building> dBRepository,
            IDBRepository<BuildingHistory> buildingHistoriesRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderBuilding> orderBuildingsRepository,
            IDBRepository<CustomerBuilding> customerBuildingsRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _buildingHistoriesRepository = buildingHistoriesRepository;
            _equipmentRepository = equipmentRepository;
            _orderBuildingsRepository = orderBuildingsRepository;
            _customerAddressRepository = customerAddressRepository;
            _customerBuildingsRepository = customerBuildingsRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Building>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Short_Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Building>> Get(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj = await sharePointFolderServices.SyncBuildingFolder(obj);
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_by_customer/{customer_id}")]
        public async Task<CustomerBuildingsListRepsonseModel> GetByCustomer(
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepo,
            int customer_id)
        {
            var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == customer_id);

            var buildingIds = customerBuildings.Select(x => x.Building_Id);
            var buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
            buildings = buildings.OrderBy(x => x.Short_Name);

            var results = new CustomerBuildingsListRepsonseModel();

            results.Buildings = buildings.ToList();
            results.DefaultCustomerBuilding = customerBuildings.FirstOrDefault(x => x.IsMainBuilding == true);

            return results;
        }

        [HttpGet]
        [Route("get_matched_building_by_customer_address/{customer_address_id}")]
        public async Task<Building> GetMatchedBuildingByCustomerAddress(int customer_address_id)
        {
            if (customer_address_id > 0)
            {
                var customerAddress = await _customerAddressRepository.GetById(customer_address_id);
                if (customerAddress != null)
                {
                    var address = customerAddress.Address1 ?? string.Empty;
                    var zip = customerAddress.PostCode ?? string.Empty;
                    var city = customerAddress.City ?? string.Empty;


                    var buildingObj = await findBuildingByAddress(address, city, zip);

                    return buildingObj;
                }
            }

            return null;
        }

        [HttpGet]
        [Route("get_unrelated_by_customer/{customer_id}")]
        public async Task<IEnumerable<Building>> GetUnrelatedByCustomer(int customer_id)
        {
            var customerBuildings = await _customerBuildingsRepository.GetMultiple(x => x.Customer_Id == customer_id);
            var buildingIds = customerBuildings.Select(x => x.Building_Id);
            var result = await _dBRepository.GetMultiple(x => !buildingIds.Contains(x.Id));
            result = result.OrderBy(x => x.Short_Name).ToList();

            return result;
        }

        [HttpGet]
        [Route("get_unrelated_by_offer/{offer_id}")]
        public async Task<IEnumerable<Building>> GetUnrelated(
            [FromServices] IDBRepository<OfferBuilding> offerBuildingsRepo,
            [FromServices] IDBRepository<Offer> offersRepo,
            int offer_id, bool show_all = false)
        {
            IEnumerable<Building> buildings = new List<Building>();
            var offerObj = await offersRepo.GetById(offer_id);
            if (offerObj != null)
            {
                var relatedObjs = await offerBuildingsRepo.GetMultiple(x => x.Offer_Id == offer_id);
                if (relatedObjs != null && relatedObjs.Any())
                {
                    var relatedIds = relatedObjs.Select(x => x.Building_Id);
                    buildings = await _dBRepository.GetMultiple(x => !relatedIds.Contains(x.Id));
                }
                if (!show_all && offerObj.Customer_Id != 0)
                {
                    var customerBuildings = await _customerBuildingsRepository.GetMultiple(x => x.Customer_Id == offerObj.Customer_Id);
                    var buildingIds = customerBuildings.Select(x => x.Building_Id).ToList();
                    buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                }

            }
            return buildings;
        }

        [HttpGet]
        [Route("get_unrelated/{order_id}")]
        public async Task<IEnumerable<Building>> GetUnrelated(
            [FromServices] IDBRepository<OrderBuilding> orderBuildingsRepo,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepo,
            [FromServices] IDBRepository<Order> ordersRepo,
            int order_id, bool show_all = false)
        {
            IEnumerable<Building> buildings = new List<Building>();
            var orderObj = await ordersRepo.GetById(order_id);
            if (orderObj != null)
            {
                var relatedObjs = await orderBuildingsRepo.GetMultiple(x => x.Order_Id == order_id);
                if (relatedObjs != null && relatedObjs.Any())
                {
                    var relatedIds = relatedObjs.Select(x => x.Building_Id);
                    buildings = await _dBRepository.GetMultiple(x => !relatedIds.Contains(x.Id));
                }
                if (!show_all && orderObj.CustomerId != 0)
                {
                    var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                    var buildingIds = customerBuildings.Select(x => x.Building_Id).ToList();
                    buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                }

            }
            return buildings;
        }

        [HttpGet]
        [Route("get_unrelated_by_order_and_equipments/{order_id}")]
        public async Task<IEnumerable<Building>> GetUnrelatedByOrderAndEquipments(
            [FromServices] IDBRepository<Equipment> equipmentsRepo,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepo,
            [FromServices] IDBRepository<Order> ordersRepo,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentsRepository,
            int order_id)
        {
            IEnumerable<Building> buildings = new List<Building>();
            var orderObj = await ordersRepo.GetById(order_id);
            if (orderObj != null && orderObj.CustomerId != 0)
            {
                var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                var buildingIds = customerBuildings.Select(x => x.Building_Id).ToList();
                var orderEquipments = await orderEquipmentsRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = await equipmentsRepo.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithOnlyBuildingId>(x => orderEquipmentIds.Contains(x.Id));
                if (equipments != null && equipments.Any())
                {
                    var relatedIds = equipments.Select(x => x.Building_Id);
                    buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id) && !relatedIds.Contains(x.Id));
                }
                else
                {
                    buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                }
            }
            return buildings;
        }

        [HttpGet]
        [Route("get_histories/{id}")]
        public async Task<IEnumerable<BuildingHistory>> GetBuildingHistories(
            int id
            )
        {
            return await _buildingHistoriesRepository.GetMultiple(x => x.Building_Id == id);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Building> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("query_history")]
        public async Task<ActionResult<dynamic>> QueryHistory(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<BuildingHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<BuildingPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            BuildingPaginationRequest paginationRequest)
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

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);
            parameters.Add("@fromdate", paginationRequest.From_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.From_Date) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@tilldate", paginationRequest.To_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.To_Date) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"//CommonHelper.GetSQLDateTime(DateTime.Now)

            PaginationResponse<BuildingPaginationModel> productsPaginationResult = new PaginationResponse<BuildingPaginationModel>();

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1;//for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            parameters.Add("@serviceintervalfrom", paginationRequest.ServiceIntervalFrom != null && paginationRequest.ServiceIntervalFrom > 0 ? paginationRequest.ServiceIntervalFrom : 0);
            parameters.Add("@serviceintervalto", paginationRequest.ServiceIntervalTo != null && paginationRequest.ServiceIntervalTo > 0 ? paginationRequest.ServiceIntervalTo : 0);

            productsPaginationResult.items = await dBProcedureRepository.PaginateBuildings(parameters);
            productsPaginationResult.total = productsPaginationResult.items != null && productsPaginationResult.items.Any() ? (int)productsPaginationResult.items.FirstOrDefault().Total : 0;
            return productsPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Building>> Post(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            Building obj)
        {
            var newObj = await _dBRepository.Add(obj);
            newObj = await sharePointFolderServices.SyncBuildingFolder(newObj);
            return newObj;
        }

        private async Task<Building> findBuildingByAddress(string address, string city, string zip)
        {
            var buildingObj = await _dBRepository.GetSingle(x => x.Address != null && x.Address.ToLower() == address
                                                                   && x.Zip != null && x.Zip.ToLower() == zip
                                                                   && x.City != null && x.City.ToLower() == city);

            return buildingObj;
        }

        [HttpPost]
        [Route("check_for_duplication")]
        public async Task<ActionResult<bool>> CheckDuplication(Building obj)
        {
            string address = obj?.Address != null ? obj.Address.ToLower() : string.Empty;
            string zip = obj.Zip != null ? obj.Zip.ToLower() : string.Empty;
            string city = obj.City != null ? obj.City.ToLower() : string.Empty;

            var buildingObj = await findBuildingByAddress(address, city, zip);
            if (buildingObj != null && buildingObj.Id != obj.Id)
            {
                // duplicated facility exists
                return true;
            }

            return false;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Building>> Put(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id, [FromBody] Building model)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(model);
                newObj = await sharePointFolderServices.SyncBuildingFolder(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] IBuildingServices importExportServices,
           MultipleIntIds ids
           //  OrderExportFilter model
           )
        {
            IEnumerable<Building> buildings = new List<Building>();
            if (ids != null && ids.ids != null && ids.ids.Any())
            {
                buildings = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                buildings = await _dBRepository.GetAll();
            }
            var filePath = importExportServices.GenerateBuildingsAsXlsx(buildings);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IBuildingServices importExportServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Any())
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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

                        await importExportServices.ImportBuildingFromExcel(fullPath);
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await canDeleteBuilding(obj);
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
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await canDeleteBuilding(obj);
                    await _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("bulk_insert_dummy_data/{count}")]
        public async Task<ActionResult<bool>> BulkInsertDummyData(int count = 50)
        {
            var dummyBuildings = A.ListOf<Building>(count);
            foreach (var building in dummyBuildings)
            {
                building.Id = 0;
            }
            await _dBRepository.AddMultiple(dummyBuildings);
            return true;
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<Building>> UpdateSpecific(int id, Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        #region Private_Method


        private async Task<bool> canDeleteBuilding(Building building)
        {
            var equipments = await _equipmentRepository.GetSingle(x => x.Building_Id != null && x.Building_Id == building.Id);
            if (equipments != null)
            {
                throw new Exception("Building is in use!");
            }

            var orders = await _orderBuildingsRepository.GetSingle(x => x.Building_Id == building.Id);
            if (orders != null)
            {
                throw new Exception("Building is in use!");
            }

            var customers = await _customerBuildingsRepository.GetSingle(x => x.Building_Id == building.Id);
            if (customers != null)
            {
                throw new Exception("Building is in use!");
            }

            return true;
        }


        #endregion
    }
}

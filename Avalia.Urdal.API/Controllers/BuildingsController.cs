using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using static Avalia.Urdal.API.Models.PaginationWrapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;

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

        public BuildingsController(IDBRepository<Building> dBRepository,
            IDBRepository<BuildingHistory> buildingHistoriesRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderBuilding> orderBuildingsRepository)
        {
            _dBRepository = dBRepository;
            _buildingHistoriesRepository = buildingHistoriesRepository;
            _equipmentRepository = equipmentRepository;
            _orderBuildingsRepository = orderBuildingsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Building>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Short_Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Building>> Get(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
        public async Task<IEnumerable<Building>> GetByCustomer(
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepo,
            int customer_id)
        {
            var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == customer_id);
            var buildingIds = customerBuildings.Select(x => x.Building_Id);
            var result = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
            return result.OrderBy(x => x.Short_Name).ToList();
        }

        [HttpGet]
        [Route("get_unrelated_by_customer/{customer_id}")]
        public async Task<IEnumerable<Building>> GetUnrelatedByCustomer(
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepo,
            int customer_id)
        {
            var customerBuildings =await customerBuildingRepo.GetMultiple(x => x.Customer_Id == customer_id);
            var buildingIds = customerBuildings.Select(x => x.Building_Id);
            var result =await _dBRepository.GetMultiple(x => !buildingIds.Contains(x.Id));
            return result.OrderBy(x => x.Short_Name).ToList();
        }

        [HttpGet]
        [Route("get_unrelated/{order_id}")]
        public async Task<IEnumerable<Building>> GetUnrelated(
            [FromServices]IDBRepository<OrderBuilding> orderBuildingsRepo,
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepo,
            [FromServices]IDBRepository<Order> ordersRepo,
            int order_id)
        {
            IEnumerable<Building> buildings = new List<Building>();
            var orderObj = await ordersRepo.GetSingle(x => x.Id == order_id);
            if (orderObj != null && orderObj.CustomerId != 0)
            {
                var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                var buildingIds = customerBuildings.Select(x => x.Building_Id).ToList();

                var relatedObjs = await orderBuildingsRepo.GetMultiple(x => x.Order_Id == order_id);
                if (relatedObjs != null && relatedObjs.Count() > 0)
                {
                    var relatedIds = relatedObjs.Select(x => x.Building_Id);
                    
                    buildings = await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id) && !relatedIds.Contains(x.Id));
                } else
                {
                    buildings =await _dBRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                }
            }
            return buildings;
        }

        [HttpGet]
        [Route("get_unrelated_by_order_and_equipments/{order_id}")]
        public async Task<IEnumerable<Building>> GetUnrelatedByOrderAndEquipments(
            [FromServices]IDBRepository<Equipment> equipmentsRepo,
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepo,
            [FromServices]IDBRepository<Order> ordersRepo,
            [FromServices]IDBRepository<OrderEquipment> orderEquipmentsRepository,
            int order_id)
        {
            IEnumerable<Building> buildings = new List<Building>();
            var orderObj = await ordersRepo.GetSingle(x => x.Id == order_id);
            if (orderObj != null && orderObj.CustomerId != 0)
            {
                var customerBuildings = await customerBuildingRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                var buildingIds = customerBuildings.Select(x => x.Building_Id).ToList();
                var orderEquipments = await orderEquipmentsRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = await equipmentsRepo.GetMultiple(x => orderEquipmentIds.Contains(x.Id));
                if (equipments != null && equipments.Count() > 0)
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("query_history")]
        public async Task<ActionResult<dynamic>> QueryHistory(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<BuildingHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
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

            var items = await dBProcedureRepository.PaginateBuildings(parameters);
            productsPaginationResult.items = items.ToList();
            productsPaginationResult.total = productsPaginationResult.items != null && productsPaginationResult.items.Count > 0 ? (int)productsPaginationResult.items.FirstOrDefault().Total : 0;
            return productsPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Building>> Post(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            Building obj)
        {
            var newObj = await _dBRepository.Add(obj);
            newObj = await sharePointFolderServices.SyncBuildingFolder(newObj);
            return newObj;
        }

        [HttpPost]
        [Route("check_for_duplication")]
        public ActionResult<bool> CheckDuplication(Building obj)
        {
            string address = obj.Address != null ? obj.Address.ToLower() : string.Empty;
            string zip = obj.Zip != null ? obj.Zip.ToLower() : string.Empty;
            string city = obj.City != null ? obj.City.ToLower() : string.Empty;
            var buildingObj = _dBRepository.GetSingle(x => x.Id != obj.Id && x.Address != null &&
                                    x.Zip != null && x.City != null && x.Address.ToLower() == address
                                    && x.Zip.ToLower() == zip && x.City.ToLower() == city);
            if(buildingObj != null)
            {
                return true;
            }
            return false;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Building>> Put(
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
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
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                buildings = await _dBRepository.GetMultiple(x  => ids.ids.Contains(x.Id));
            } else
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

                        importExportServices.ImportBuildingFromExcel(fullPath);
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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

        #region Private_Method


        private async Task<bool> canDeleteBuilding(Building building)
        {
            var equipments = await _equipmentRepository.GetMultiple(x => x.Building_Id != null && x.Building_Id == building.Id);
            if(equipments != null && equipments.Count() > 0)
            {
                throw new Exception("Building is in use!");
            }

            var orders = await _orderBuildingsRepository.GetMultiple(x => x.Building_Id == building.Id);
            if(orders != null && orders.Count() > 0)
            {
                throw new Exception("Building is in use!");
            }
            return true;
        }


        /*private void addBuildingHistory(Building building)
        {
            BuildingHistory history = new BuildingHistory();
            history.Building_Id = building.Id;
            history.Customer_Id = building.Customer_Id;
            history.Date_Changed_On = DateTime.Now;
            _buildingHistoriesRepository.Add(history);

            //change the customer in all equipments
            var equipments = _equipmentRepository.GetMultiple(x => x.Building_Id != null && x.Building_Id == building.Id);
            foreach (var item in equipments)
            {
                item.Customer_Id = building.Customer_Id;
                _equipmentRepository.Update(item);
            }
        }*/
        #endregion
    }
}

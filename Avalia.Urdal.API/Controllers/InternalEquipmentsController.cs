using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using static Avalia.Urdal.API.Models.PaginationWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InternalEquipmentsController : ControllerBase
    {
        private readonly IDBRepository<InternalEquipment> _dBRepository;
        private readonly IAuthServices _authServices;
        public InternalEquipmentsController(IDBRepository<InternalEquipment> dBRepository,
            IAuthServices authServices)
        {
            _authServices = authServices;
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<List<InternalEquipment>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Number).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InternalEquipment>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InternalEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<InternalEquipmentPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            InternalEquipmentPaginationRequest paginationRequest)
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

            PaginationResponse<InternalEquipmentPaginationModel> productsPaginationResult = new PaginationResponse<InternalEquipmentPaginationModel>();
            
            DynamicParameters parameters = new DynamicParameters();
            
            parameters.Add("@search", searchTerm);
            parameters.Add("@plannedfilter", paginationRequest.PlannedFilter ?? 0);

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

            parameters.Add("@typeId", paginationRequest.Type_Id ?? 0);

            bool filterServiceAgreement = (paginationRequest.ServiceAgreement != null && paginationRequest.ServiceAgreement == true);
            parameters.Add("@serviceagreement", filterServiceAgreement); // for now it added only for paginate equipments alone

            parameters.Add("@followupFrom", paginationRequest.Followup_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_From) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@followupTo", paginationRequest.Followup_To != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_To) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@nextVisitFrom", paginationRequest.From_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.From_Date) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@nextVisitTo", paginationRequest.To_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.To_Date) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            productsPaginationResult.items = await dBProcedureRepository.PaginateInternalEquipments(parameters);
            productsPaginationResult.total = productsPaginationResult.items != null && productsPaginationResult.items.Count() > 0 ? (int)productsPaginationResult.items.FirstOrDefault().Total : 0;
            
            return productsPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<InternalEquipment>> Post(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            InternalEquipment obj)
        {
            var equipmentExistWithSameNum = await _dBRepository.GetSingle(x => x.Number == obj.Number);
            if (equipmentExistWithSameNum != null)
            {
                throw new Exception("Same number exists in another internal equipment !");
            }


            obj.UpdatedBy = _authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);

            //sync to sharepoint
            newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
            return await _dBRepository.Update(newObj);
        }


        [HttpPost]
        [Route("copy_equipments")]
        public async Task<ActionResult<bool>> CopyEquipments(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromBody] List<int> equipmentIds)
        {
            if (equipmentIds != null && equipmentIds.Count > 0)
            {
                var allEquipmentsResult = await _dBRepository.GetAll();
                var allEquipments = allEquipmentsResult.ToList();
                var allEquipmentsWithoutReference = CommonHelper.Clone(allEquipments);
                var equipments = allEquipments.Where(x => equipmentIds.Contains(x.Id));
                // var allEquipmentProducts = equipmentProductRepository.GetAll();
                var userId = _authServices.GetUserId();

                foreach (var equipment in equipments)
                {
                    var newObj = CommonHelper.Clone(equipment);
                    newObj.Id = 0;
                    newObj.SharePoint_Id = null;
                    newObj.SharePoint_Link = null;
                    newObj.UpdatedBy = userId;
                    int equipmentCloneNumber = 1;

                    if (!string.IsNullOrEmpty(newObj.Machine))
                    {
                        newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                        while (allEquipmentsWithoutReference.Any(x => x.Machine == newObj.Machine))
                        {
                            equipmentCloneNumber++;
                            newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                        }
                    }
                    else if (!string.IsNullOrEmpty(newObj.Number))
                    {
                        newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                        while (allEquipmentsWithoutReference.Any(x => x.Number == newObj.Number))
                        {
                            equipmentCloneNumber++;
                            newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                        }
                    }
                    else if (!string.IsNullOrEmpty(newObj.Serial_Number))
                    {
                        newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                        while(allEquipmentsWithoutReference.Any(x => x.Serial_Number == newObj.Serial_Number)) {
                            equipmentCloneNumber++;
                            newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                        }
                    }

                    //sync to sharepoint
                    newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
                    newObj = await _dBRepository.Add(newObj);

                    allEquipmentsWithoutReference.Add(newObj);

                    //copy the equipment products 
                    /*var equipmentProducts = allEquipmentProducts.FindAll(x => x.Equipment_Id == equipment.Id);
                    if (equipmentProducts.Count > 0)
                    {
                        foreach (var item in equipmentProducts)
                        {
                            item.Id = 0;
                            item.Equipment_Id = newObj.Id;
                        }
                        equipmentProductRepository.AddMultiple(equipmentProducts);
                    }*/
                }
            }
            return true;
        }

        [HttpPost]
        [Route("clean_up_sharepoint_folders")]
        public async Task<ActionResult<bool>> CleanUpSharePointFolders(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IAuthServices authServices,
            [FromServices] ILoggerManager logger)
        {

            var allEquipments = await _dBRepository.GetAll();
            var userId = authServices.GetUserId();

            foreach (var item in allEquipments)
            {
                try
                {

                    item.SharePoint_Id = null;
                    item.SharePoint_Link = null;
                    var newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(item);
                    await _dBRepository.Update(newObj);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex.ToString());
                }
            }
            return true;
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<InternalEquipment>> Put(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepository,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                newObj.UpdatedBy = _authServices.GetUserId();
                
                // sync to sharepoint
                newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
                return await _dBRepository.Update(newObj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("updatefollowup/{id}")]
        public async Task<ActionResult<bool>> UpdateFollowUp(int id, Equipment equipment)
        {
            bool isSet = false;
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && equipment.FollowUp != null)
            {
                obj.FollowUp = equipment.FollowUp;
                await _dBRepository.Update(obj);
                isSet = true;
            }
            return isSet;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
        public async Task<ActionResult<bool>> DeleteMultiple(
            //[FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                //var allOrderEquipments = await orderEquipmentRepo.GetAll();
                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL;
using Dapper;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenApiController : ControllerBase
    {
        public OpenApiController()
        {
        }

        [HttpPost]
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var result = new OpenApiEquipmentResponseModel();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            if (!string.IsNullOrEmpty(model.Barcode))
            {
                IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, tenant.DBName);
                var equipment = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower() == model.Barcode.ToLower()));
                if (equipment == null) equipment = await equipmentRepository.GetSingle(x => (x.Serial_Number != null && x.Serial_Number.ToLower() == model.Barcode.ToLower()));

                if (equipment != null)
                {
                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(configuration, tenant.DBName);
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@id", equipment.Id);
                    var record = await dBProcedureRepository.GeEquipmentDetailView(parameters);
                    var equipmentObj = record.FirstOrDefault();
                    if (equipmentObj != null)
                    {
                        result = JsonConvert.DeserializeObject<OpenApiEquipmentResponseModel>(JsonConvert.SerializeObject(equipmentObj));

                        // next visit and last visit calculation logic, later try to move in service
                        var validOrdersForLastVisit = new List<Order>();
                        var validOrdersForNextVisit = new List<Order>();
                        DateTime? Last_Visit = null;
                        DateTime? Next_Visit = null;
                        IDBRepository<OrderEquipment> orderEquipmentRepository = new DBRepository<OrderEquipment>(configuration, tenant.DBName);
                        var allOrderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipmentObj.Id);
                        if (allOrderEquipments != null && allOrderEquipments.Count() > 0)
                        {
                            var allOrderEquipmentOrderIds = allOrderEquipments.Select(x => x.Order_Id).ToList();
                            IDBRepository<OrderType> orderTypeRepository = new DBRepository<OrderType>(configuration, tenant.DBName);
                            IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, tenant.DBName);
                            var allOrderTypes = await orderTypeRepository.GetAll();
                            var allOrders = await orderRepository.GetMultiple(x => allOrderEquipmentOrderIds.Contains(x.Id) && x.StartDate != null);
                            foreach (var order in allOrders)
                            {
                                var currentOrderType = allOrderTypes.Where(x => x.Id == order.Type_Id && x.IsServiceType == true);
                                if (currentOrderType != null)
                                {
                                    if (order.Status == 3 || order.Status == 4 || order.Status == 5)
                                    {
                                        validOrdersForLastVisit.Add(order);
                                    }

                                    if (order.Status != 3 && order.Status != 4 && order.Status != 5)
                                    {
                                        validOrdersForNextVisit.Add(order);
                                    }
                                }
                            }
                        }

                        if (validOrdersForLastVisit.Count > 0)
                        {
                            validOrdersForLastVisit = validOrdersForLastVisit.OrderByDescending(x => x.StartDate).ToList();
                            Last_Visit = validOrdersForLastVisit.First().StartDate;
                        }

                        if (validOrdersForNextVisit.Count > 0)
                        {
                            validOrdersForNextVisit = validOrdersForNextVisit.OrderBy(x => x.StartDate).ToList();
                            Next_Visit = validOrdersForNextVisit.First().StartDate;
                        }

                        result.Last_Visit = Last_Visit == null ? result.LastService : Last_Visit;
                        if (Next_Visit == null)
                        {
                            result.Next_Visit = Last_Visit == null ? Next_Visit : Last_Visit.Value.AddMonths(result.ServiceInterval ?? 0);
                        }
                        else
                        {
                            result.Next_Visit = Next_Visit;
                        }

                        // checklist is approved flag logics
                        IDBRepository<EquipmentChecklist> equipmentChecklistRepository = new DBRepository<EquipmentChecklist>(configuration, tenant.DBName);
                        var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == result.Id && x.Is_Approved == true);
                        if (equipmentChecklists != null && equipmentChecklists.Count() > 0)
                        {
                            var equipmentChecklistsTemplateIds = equipmentChecklists.Select(x => x.Checklist_Template_Id ?? 0).ToList().Distinct();
                            IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(configuration, tenant.DBName);
                            var checklistObj = checklistRepository.GetSingle(x => equipmentChecklistsTemplateIds.Contains(x.Id) && x.IsMachineServiceChecklist == true);
                            if (checklistObj != null)
                            {
                                result.Is_Approved = true;
                            }
                        }

                    }
                }
            }

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, tenant.DBName);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
            if (systemConfig != null)
            {
                result.Domain_Logo = systemConfig.Logo;
                result.Equipment_As_Machine = systemConfig.Equipment_As_Machine;
            }

            return result;
        }
    }
}
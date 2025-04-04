using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static MsgReader.Outlook.Storage;

namespace Avalia.Urdal.API.Services
{
    public class ServiceContractServices : IServiceContractServices
    {
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBRepository<ServiceContractEarningAndDiscount> _serviceContractEarningAndDiscountManipulations;
        private readonly IDBRepository<ServiceContractEarningAndDiscountHistory> _serviceContractEarningAndDiscountHistoryManipulations;
        private readonly IDBRepository<ServiceContractHourPricing> _serviceContractHourPricingManipulations;
        private readonly IDBRepository<ServiceContractHourPricingHistory> _serviceContractHourPricingHistoryManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreementHistory> _serviceContractFixedPriceAgreementHistoryManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        public ServiceContractServices(
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderBuilding> orderBuildingRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository,
            IDBRepository<ServiceContractEarningAndDiscount> serviceContractEarningAndDiscountManipulations,
            IDBRepository<ServiceContractEarningAndDiscountHistory> serviceContractEarningAndDiscountHistoryManipulations,
            IDBRepository<ServiceContractHourPricing> serviceContractHourPricingManipulations,
            IDBRepository<ServiceContractHourPricingHistory> serviceContractHourPricingHistoryManipulations,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementManipulations,
            IDBRepository<ServiceContractFixedPriceAgreementHistory> serviceContractFixedPriceAgreementHistoryManipulations,
            IAuthServices authServices,
            IDBProcedureRepository dBProcedureRepository)
        {
            _serviceContractRepository = serviceContractRepository;
            _equipmentRepository = equipmentRepository;
            _orderRepository = orderRepository;
            _orderBuildingRepository = orderBuildingRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _serviceContractEarningAndDiscountManipulations = serviceContractEarningAndDiscountManipulations;
            _serviceContractEarningAndDiscountHistoryManipulations = serviceContractEarningAndDiscountHistoryManipulations;
            _serviceContractHourPricingManipulations = serviceContractHourPricingManipulations;
            _serviceContractHourPricingHistoryManipulations = serviceContractHourPricingHistoryManipulations;
            _serviceContractFixedPriceAgreementManipulations = serviceContractFixedPriceAgreementManipulations;
            _serviceContractFixedPriceAgreementHistoryManipulations = serviceContractFixedPriceAgreementHistoryManipulations;
            _authServices = authServices;
            _dBProcedureRepository = dBProcedureRepository;
        }

        public async Task<List<Equipment>> GetExistingEquipments(int? customerId, int? buildingId)
        {
            List<Equipment> equipments = new List<Equipment>();
            if (customerId != null && customerId > 0 && buildingId != null && buildingId > 0)
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Customer_Id == customerId && x.Building_Id == buildingId && x.ServiceContractId == null);
            }
            else if (customerId > 0 && (buildingId == null || buildingId == 0))
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Customer_Id == customerId && x.ServiceContractId == null);
            }
            else if ((customerId == null || customerId == 0) && buildingId > 0)
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Building_Id == buildingId && x.ServiceContractId == null);
            }
            return equipments;
        }

        public async Task<bool> relateExistingEquipmentToServiceContract(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null)
            {
                int customerId = obj.CustomerId ?? 0;
                int buildingId = obj.FacilityId ?? 0;
                List<Equipment> equipments = await GetExistingEquipments(customerId, buildingId);
                foreach(Equipment equipment in equipments)
                {
                    equipment.ServiceContractId = obj.Id;
                    await _equipmentRepository.Update(equipment);
                }
            }
            return true;
        }
        
        public async Task<bool> relateSelectedEquipmentToServiceContract(ServiceContractRelateEquipmentRequest request)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(request.ServiceContractId);
            if (obj != null)
            {
                int customerId = obj.CustomerId ?? 0;
                int buildingId = obj.FacilityId ?? 0;
                Equipment equipment = await _equipmentRepository.GetById(request.EquipmentId);
                equipment.ServiceContractId = obj.Id;
                await _equipmentRepository.Update(equipment);
            }
            return true;
        }

        public async Task<bool> deleteRelatedEquipment(ServiceContractDeleteEquipmentRequest request)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(request.ServiceContractId);
            if (obj != null)
            {
                Equipment equipment = await _equipmentRepository.GetById(request.EquipmentId);
                equipment.ServiceContractId = null;
                await _equipmentRepository.Update(equipment);
            }
            return true;
        }

        public async Task<bool> recalculatePriceIndexAndPercentage (ServiceContractRecalculateRequest request)
        {
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);

            int intFromSmallInt = Convert.ToInt16(1);
            List<ServiceContract> serviceContracts = (List<ServiceContract>) await _serviceContractRepository.GetMultiple(x => x.Status == Constants.SERVICECONTRACT_STATUS_ACTIVE);
            if (request.AdjustmentBy == 1)
            {
                serviceContracts = (List<ServiceContract>) serviceContracts.Where(x => x.StartIndex > 0).ToList();
            }

            foreach (ServiceContract serviceContract in serviceContracts)
            {
                if (request.AdjustmentBy == 1) serviceContract.CurrentIndex = request.CurrentIndex;
                if (request.AdjustmentBy == 2) serviceContract.ContractPercentage = request.Percentage;
                var newObj = await _serviceContractRepository.Update(serviceContract);

                List<ServiceContractFixedPriceAgreement> listAgreements = (List<ServiceContractFixedPriceAgreement>) await _serviceContractFixedPriceAgreementManipulations.GetMultiple(x => x.ServiceContractId == newObj.Id);
                List<ServiceContractHourPricing> listHoursAndProducts = (List<ServiceContractHourPricing>) await _serviceContractHourPricingManipulations.GetMultiple(x => x.ServiceContractId == newObj.Id);

                decimal startIndex = (decimal) (serviceContract.StartIndex == null ? 0 : serviceContract.StartIndex);
                decimal currentIndex = (decimal) (serviceContract.CurrentIndex == null ? 0 : serviceContract.CurrentIndex);
                int contractPercentage = serviceContract.ContractPercentage ?? 0;

                foreach (ServiceContractFixedPriceAgreement obj in listAgreements)
                {
                    var beforeObj = CommonHelper.Clone(obj);
                    decimal currentPrice = (decimal) (obj.CurrentPrice == null ? 0 : obj.CurrentPrice);
                    decimal originalPrice = (decimal) (obj.OriginalPrice == null ? 0 : obj.OriginalPrice);

                    decimal newPrice = 0;
                    if (request.AdjustmentBy == 1) newPrice = (currentIndex / startIndex) * originalPrice;
                    if (request.AdjustmentBy == 2) newPrice = (currentPrice * (100 + contractPercentage)) / 100;

                    obj.CurrentPrice = RoundToNearestMultiple(newPrice, (double)request.RoundBy);
                    await _serviceContractFixedPriceAgreementManipulations.Update(obj);
                    await addHistoryForFixedPriceAgreement(obj, beforeObj, "update");
                }

                foreach (ServiceContractHourPricing obj in listHoursAndProducts)
                {
                    var beforeObj = CommonHelper.Clone(obj);
                    decimal currentPrice = (decimal) (obj.SalePrice == null ? 0 : obj.SalePrice);
                    decimal originalPrice = (decimal) (obj.OriginalPrice == null ? 0 : obj.OriginalPrice);

                    decimal newPrice = 0;
                    if (request.AdjustmentBy == 1) newPrice = (currentIndex / startIndex) * originalPrice;
                    if (request.AdjustmentBy == 2) newPrice = (currentPrice * (100 + contractPercentage)) / 100;

                    obj.SalePrice = RoundToNearestMultiple(newPrice, (double)request.RoundBy);
                    await _serviceContractHourPricingManipulations.Update(obj);
                    await addHistoryForHourPricing(obj, beforeObj, "update");
                }
            }

            return true;
        }

        public async Task<bool> addHistoryForFixedPriceAgreement(ServiceContractFixedPriceAgreement obj, ServiceContractFixedPriceAgreement beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractFixedPriceAgreementHistory history = new ServiceContractFixedPriceAgreementHistory();

            if (action == "update" && beforeObj != null && obj.OrderType == beforeObj.OrderType && obj.CurrentPrice == beforeObj.CurrentPrice && obj.OriginalPrice == beforeObj.OriginalPrice && obj.Addon == beforeObj.Addon)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractFixedPriceAgreementId = obj.Id;
            history.ProductId = obj.ProductId;
            history.BeforeOrderType = beforeObj?.OrderType;
            history.OrderType = obj.OrderType;
            history.BeforeCurrentPrice = beforeObj?.CurrentPrice;
            history.CurrentPrice = obj.CurrentPrice;
            history.BeforeOriginalPrice = beforeObj?.OriginalPrice;
            history.OriginalPrice = obj.OriginalPrice;
            history.BeforeAddon = beforeObj?.Addon;
            history.Addon = obj.Addon;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            history.IndexStartDate = serviceContractObj?.IndexStartDate;
            history.StartIndex = serviceContractObj?.StartIndex;
            history.CurrentIndex = serviceContractObj?.CurrentIndex;
            history.ContractPercentage = serviceContractObj?.ContractPercentage;
            history.AdjustmentBy = serviceContractSettingObj?.AdjustmentBy;
            await _serviceContractFixedPriceAgreementHistoryManipulations.Add(history);

            return true;
        }

        public async Task<bool> addHistoryForHourPricing(ServiceContractHourPricing obj, ServiceContractHourPricing beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractHourPricingHistory history = new ServiceContractHourPricingHistory();

            if (action == "update" && beforeObj != null && obj.SalePrice == beforeObj.SalePrice && obj.OriginalPrice == beforeObj.OriginalPrice)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractHourPricingHistoryId = obj.Id;
            history.Type = obj.Type;
            history.ProductId = obj.ProductId;
            history.WorkTypeId = obj.WorkTypeId;
            history.BeforeSalePrice = beforeObj?.SalePrice;
            history.SalePrice = obj.SalePrice;
            history.BeforeOriginalPrice = beforeObj?.OriginalPrice;
            history.OriginalPrice = obj.OriginalPrice;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            history.IndexStartDate = serviceContractObj?.IndexStartDate;
            history.StartIndex = serviceContractObj?.StartIndex;
            history.CurrentIndex = serviceContractObj?.CurrentIndex;
            history.ContractPercentage = serviceContractObj?.ContractPercentage;
            history.AdjustmentBy = serviceContractSettingObj?.AdjustmentBy;
            await _serviceContractHourPricingHistoryManipulations.Add(history);

            return true;
        }

        public async Task<bool> addHistoryForEarningOrDiscount(ServiceContractEarningAndDiscount obj, ServiceContractEarningAndDiscount beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractEarningAndDiscountHistory history = new ServiceContractEarningAndDiscountHistory();

            if (action == "update" && beforeObj != null && obj.GroupIds == beforeObj.GroupIds && obj.PercentageValue == beforeObj.PercentageValue)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractEarningAndDiscountHistoryId = obj.Id;
            history.ModuleType = obj.ModuleType;
            history.EarningOrDiscountType = obj.EarningOrDiscountType;
            history.BeforeGroupIds = beforeObj?.GroupIds;
            history.GroupIds = obj.GroupIds;
            history.BeforePercentageValue = beforeObj?.PercentageValue;
            history.PercentageValue = obj.PercentageValue;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            await _serviceContractEarningAndDiscountHistoryManipulations.Add(history);

            return true;
        }

        public static decimal RoundToNearestMultiple(decimal value, double multiple)
        {
            if (multiple == 0) return 0;
            return Math.Round(value / (decimal)multiple) * (decimal)multiple;
        }

        public async Task<ServiceContract> cloneServiceContract(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null)
            {
                ServiceContract cloneObj = CommonHelper.Clone(obj);
                cloneObj.Name = "Copy of " + cloneObj.Name;
                cloneObj.Number = await GetNextServiceContractNumber();
                cloneObj.CustomerId = null;
                cloneObj.FacilityId = null;
                cloneObj.StartDate = DateTime.Now;
                cloneObj.EndDate = cloneObj.EndDate != null ? DateTime.Now : null;

                ServiceContract newObj = await _serviceContractRepository.Add(cloneObj);

                List<ServiceContractEarningAndDiscount> eads = (List<ServiceContractEarningAndDiscount>) await _serviceContractEarningAndDiscountManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach(ServiceContractEarningAndDiscount ead in eads)
                {
                    ServiceContractEarningAndDiscount cloneEad = CommonHelper.Clone(ead);
                    cloneEad.ServiceContractId = newObj.Id;
                    await _serviceContractEarningAndDiscountManipulations.Add(cloneEad);
                }

                List<ServiceContractFixedPriceAgreement> fpas = (List<ServiceContractFixedPriceAgreement>) await _serviceContractFixedPriceAgreementManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach (ServiceContractFixedPriceAgreement fpa in fpas)
                {
                    ServiceContractFixedPriceAgreement cloneFpa = CommonHelper.Clone(fpa);
                    cloneFpa.ServiceContractId = newObj.Id;
                    await _serviceContractFixedPriceAgreementManipulations.Add(cloneFpa);
                    await addHistoryForFixedPriceAgreement(cloneFpa, null, "create");
                }

                List<ServiceContractHourPricing> hps = (List<ServiceContractHourPricing>) await _serviceContractHourPricingManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach (ServiceContractHourPricing hp in hps)
                {
                    ServiceContractHourPricing cloneHp = CommonHelper.Clone(hp);
                    cloneHp.ServiceContractId = newObj.Id;
                    await _serviceContractHourPricingManipulations.Add(cloneHp);
                    await addHistoryForHourPricing(cloneHp, null, "create");
                }

                return newObj;
            }

            return null;
        }

        private async Task<int> GetNextServiceContractNumber()
        {
            ServiceContractSetting settingObj = await _serviceContractSettingRepository.GetById(1);
            string query = @"SELECT ISNULL(MAX(Number), 0) AS Count FROM ServiceContract";

            DynamicParameters parameters = new DynamicParameters();
            List<ServiceContractMaxCount> records = (List<ServiceContractMaxCount>)await _dBProcedureRepository.ExecuteCustomScript<ServiceContractMaxCount>(query, parameters);
            ServiceContractMaxCount record = records.Count > 0 ? records.First() : null;

            return (int)(record != null && record.Count > 0 ? record.Count + 1 : (settingObj != null ? settingObj.StartingNumber : 1));
        }

        public async Task<bool> UpdateFacilityRelatedModule(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null && obj.FacilityId > 0)
            {
                List<Equipment> equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.ServiceContractId == obj.Id);
                if (equipments.Any())
                {
                    var equipmentParameters = new Dictionary<string, object>();
                    equipmentParameters.Add("building_id", obj.FacilityId);
                    await _equipmentRepository.UpdateMultiple(equipments.ToList(), equipmentParameters);
                }

                List<Order> orders = (List<Order>)await _orderRepository.GetMultiple(x => x.ServiceContractId == obj.Id);
                if (orders.Any())
                {
                    foreach (Order order in orders)
                    {
                        OrderBuilding orderBuilding = await _orderBuildingRepository.GetSingle(x => x.Order_Id == order.Id && x.Building_Id == (int)obj.FacilityId);
                        if (orderBuilding == null)
                        {
                            orderBuilding = new OrderBuilding();
                            orderBuilding.Order_Id = order.Id;
                            orderBuilding.Building_Id = (int)obj.FacilityId;
                            await _orderBuildingRepository.Add(orderBuilding);
                        }
                    }
                }
            }

            return true;
        }
    }
}

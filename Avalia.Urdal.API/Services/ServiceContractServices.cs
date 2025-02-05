using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ServiceContractServices : IServiceContractServices
    {
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        public ServiceContractServices(IDBRepository<ServiceContract> serviceContractRepository, IDBRepository<Equipment> equipmentRepository)
        {
            _serviceContractRepository = serviceContractRepository;
            _equipmentRepository = equipmentRepository;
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
    }
}

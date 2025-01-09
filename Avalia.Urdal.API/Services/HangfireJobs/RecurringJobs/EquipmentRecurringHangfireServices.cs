using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using NuGet.Packaging.Signing;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class EquipmentRecurringHangfireServices : IEquipmentRecurringHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public EquipmentRecurringHangfireServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]

        public async Task UpdateEquipmentOwnStatusWhenPastDueDate()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        DBRepository<EquipmentOwnStatusList> equipmentOwnStatusListRepo = new DBRepository<EquipmentOwnStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var dueDateStatus = await equipmentOwnStatusListRepo.GetSingle(x => x.AutoSetWhenDueDateIsPassed == true);
                        if (dueDateStatus != null)
                        {
                            DBRepository<InspectionControlType> inspectionControlTypesRepo = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var defaultControlType = await inspectionControlTypesRepo.GetSingle(x => x.IsDefault == true);
                            if (defaultControlType != null)
                            {
                                DBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepo = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                
                                var equipmentInspectionDetails = await equipmentInspectionDetailRepo.GetMultiple(x => x.ControlTypeId == defaultControlType.Id 
                                                                                                                && x.CalculatedNextVisitDate != null
                                                                                                                && x.CalculatedNextVisitDate.Value.Date < DateTime.Now.Date);

                                var pastDateEquipmentIds = new List<int>();

                                if (equipmentInspectionDetails != null && equipmentInspectionDetails.Any())
                                {
                                    var groupedByEquipmentId = equipmentInspectionDetails.GroupBy(x => x.EquipmentId);


                                    foreach (var group in groupedByEquipmentId)
                                    {
                                        var equipments = groupedByEquipmentId.ToList();
                                        if (equipments != null && equipments.Any())
                                        {
                                            var equipmentId = group.Key;
                                            pastDateEquipmentIds.Add(equipmentId);
                                        }
                                    }
                                }

                                if (pastDateEquipmentIds != null && pastDateEquipmentIds.Any())
                                {
                                    DBRepository<Equipment> equipmentRepo = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                    var equipments = await equipmentRepo.GetMultiple(x => pastDateEquipmentIds.Contains(x.Id));
                                    if (equipments != null && equipments.Any())
                                    {
                                        foreach (var equipment in equipments)
                                        {
                                            equipment.Status_Id = dueDateStatus.Id;
                                            await equipmentRepo.Update(equipment);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"EquipmentRecurringHangfireServices: UpdateEquipmentOwnStatusWhenPastDueDate() -> Error: {ex.Message}, {ex.ToString()}");
            }
            
        }
    }
}

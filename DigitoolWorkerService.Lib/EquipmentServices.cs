using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib
{
    public class EquipmentServices
    {
        private readonly IConfiguration _configuration;
        public EquipmentServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void UpdateEquipmentOwnStatusHavingPastDueDate(Tenant tenant)
        {
            DBRepository<EquipmentOwnStatusList> equipmentOwnStatusListRepo = new DBRepository<EquipmentOwnStatusList>(_configuration, tenant);
            var dueDateStatus = equipmentOwnStatusListRepo.GetSingle(x => x.AutoSetWhenDueDateIsPassed == true);
            if (dueDateStatus != null)
            {
                DBRepository<Equipment> equipmentsRepo = new DBRepository<Equipment>(_configuration, tenant);
                var equipmentsHavingPastDueDates = equipmentsRepo.GetMultiple(x => x.CalculatedNextVisitDate != null
                                                                                    && x.CalculatedNextVisitDate.Value.Date < DateTime.Now.Date);

                if (equipmentsHavingPastDueDates != null && equipmentsHavingPastDueDates.Any())
                {
                    foreach (var equipment in equipmentsHavingPastDueDates)
                    {
                        equipment.Status_Id = dueDateStatus.Id;
                        equipmentsRepo.Update(equipment);
                    }
                }
            }
        }
    }
}

using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class DBBackgroundActionsManager : IDBBackgroundActionsManager
    {
        
        private readonly IEquipmentDBActionsServices _equipmentActionsServices;
        
        public DBBackgroundActionsManager(IEquipmentDBActionsServices equipmentDBActionsServices) 
        {
            _equipmentActionsServices = equipmentDBActionsServices;

        }

        public async Task ProcessAction<T>(string dbName, T obj)
        {
            switch(typeof(T).Name)
            {
                case nameof(Order)://Order table
                    int orderId = GetIntPropertyValue(obj, nameof(Order.Id));
                    if(orderId != 0)
                    {
                        Hangfire.BackgroundJob.Enqueue(() => _equipmentActionsServices.UpdateEquipmentNextServiceDate_OnOrderUpdate(dbName, orderId));//update next visit
                        Hangfire.BackgroundJob.Enqueue(() => _equipmentActionsServices.UpdateEquipmentLastVisitDate_OnOrderUpdate(dbName, orderId));//update last visit
                    }
                    break;
                case nameof(OrderEquipment):

                    break;
                default: 
                    break;
            }
        }

        private int GetIntPropertyValue<T>(T obj, string propertyName)
        {
            var propertyInfo = typeof(T).GetProperty(propertyName);
            if (propertyInfo != null)
            {
                var value = propertyInfo.GetValue(obj);
                if (value != null && value is int intValue)
                {
                    // Handle the int value
                    return intValue;
                }
            }
            return 0;
        }
    }
}

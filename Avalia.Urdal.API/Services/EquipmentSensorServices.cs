using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class EquipmentSensorServices : IEquipmentSensorServices
    {
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<SensorData> _sensorsDataRepository;
        private readonly IDBRepository<Event> _deviationRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelsRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypesRepository;
        private readonly IDBRepository<EquipmentCategory> _equipmentCategoriesRepository;
        private readonly IDBRepository<EventType> _eventTypesRepository;
        private readonly IDeviationServices _deviationServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public EquipmentSensorServices(IConfiguration configuration, 
                                        IDBBackgroundActionsManager backgroundActionsManager, 
                                        string dbName)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _equipmentsRepository = new DBRepository<Equipment>(configuration, _backgroundActionsManager, dbName);
            _sensorsDataRepository = new DBRepository<SensorData>(configuration, _backgroundActionsManager, dbName);
            _deviationRepository = new DBRepository<Event>(configuration, _backgroundActionsManager, dbName);
            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, _backgroundActionsManager, dbName);
            _equipmentModelsRepository = new DBRepository<EquipmentModel>(configuration, _backgroundActionsManager, dbName);
            _equipmentTypesRepository = new DBRepository<EquipmentType>(configuration, _backgroundActionsManager, dbName);
            _equipmentCategoriesRepository = new DBRepository<EquipmentCategory>(configuration, _backgroundActionsManager, dbName);
            _eventTypesRepository = new DBRepository<EventType>(configuration, _backgroundActionsManager, dbName);
            _deviationServices = new DeviationServices(configuration, _backgroundActionsManager, dbName);
        }

        public async Task<bool> RegisterSensorData(SensorCallbackPostModel postModel)
        {
            if (postModel.sensor != null && string.IsNullOrEmpty(postModel.sensor.id) || postModel.data == null)
            {
                return true;
            }
            var equipmentObj = await _equipmentsRepository.GetSingle(x => x.SensorId != null && x.SensorId == postModel.sensor.id);
            if (equipmentObj == null)
            {
                equipmentObj = new Equipment();
                equipmentObj.Machine = postModel.sensor.name;
                equipmentObj.SensorId = postModel.sensor.id;
                equipmentObj.CreateDeviationForTemperature = true;
                equipmentObj.CreateDeviationForBattery = true;
                equipmentObj.Number = postModel.sensor.name;

                var defaultFabricateObj = await _equipmentFabricateRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultFabricateObj != null)
                {
                    equipmentObj.Fabricate_Id = defaultFabricateObj.Id;
                }

                var defaultCategoryObj = await _equipmentCategoriesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultCategoryObj != null)
                {
                    equipmentObj.CategoryId = defaultCategoryObj.Id;
                }

                var defaultTypeObj = await _equipmentTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultTypeObj != null)
                {
                    equipmentObj.Type_Id = defaultTypeObj.Id;
                }

                var defaultModelObj = await _equipmentModelsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultModelObj != null)
                {
                    equipmentObj.Model_Id = defaultModelObj.Id;
                }

                equipmentObj = await _equipmentsRepository.Add(equipmentObj);
            }

            SensorData sensorData = new SensorData();
            sensorData.EquipmentId = equipmentObj.Id;
            sensorData.DateOn = postModel.timestamp;
            sensorData.Data = JsonConvert.SerializeObject(postModel.data);
            await _sensorsDataRepository.Add(sensorData);


            //create deviation
            var sensorReadingData = JsonConvert.DeserializeObject<SensorReadingData>(sensorData.Data);
            if (sensorReadingData != null && sensorReadingData.temperature != null && equipmentObj.CreateDeviationForTemperature != null && (bool)equipmentObj.CreateDeviationForTemperature)
            {
                if ((equipmentObj.MaxTemperature != null && equipmentObj.MaxTemperature <= sensorReadingData.temperature.value)
                    || (equipmentObj.MinTemperature != null && equipmentObj.MinTemperature >= sensorReadingData.temperature.value))
                {
                    var deviationTypeObj = await _eventTypesRepository.GetSingle(x => x.IsDeviation == true);
                    if (deviationTypeObj == null)
                    {
                        deviationTypeObj = await _eventTypesRepository.GetSingle(x => x.Id > 0);
                    }

                    Event deviation = new Event();
                    deviation.EquipmentId = equipmentObj.Id;
                    deviation.Type = deviationTypeObj != null ? deviationTypeObj.Id : 0;
                    deviation.Title = equipmentObj.Machine;
                    deviation.Date = sensorData.DateOn;
                    deviation.ModifiedAt = DateTime.Now;
                    deviation.Description = $"Temperature reached {sensorReadingData.temperature}";
                    //set auto-incre number
                    deviation.AutoNumber = await _deviationServices.GetNextEventNumber((int)deviation.Type);
                    await _deviationRepository.Add(deviation);
                }
            }

            return true;
        }

        //public async Task<bool> RegisterSensorData(SensorCallbackPostModel postModel)
        //{
        //    if (string.IsNullOrEmpty(postModel.sensor_id) || postModel.data == null)
        //    {
        //        return true;
        //    }
        //    var equipmentObj = await _equipmentsRepository.GetSingle(x => x.SensorId != null && x.SensorId == postModel.sensor_id);
        //    if (equipmentObj == null)
        //    {
        //        equipmentObj = new Equipment();
        //        equipmentObj.Machine = postModel.sensor_name;
        //        equipmentObj.SensorId = postModel.sensor_id;
        //        equipmentObj.CreateDeviationForTemperature = true;
        //        equipmentObj.CreateDeviationForBattery = true;
        //        equipmentObj.Number = postModel.sensor_name;

        //        var defaultFabricateObj = await _equipmentFabricateRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
        //        if (defaultFabricateObj != null)
        //        {
        //            equipmentObj.Fabricate_Id = defaultFabricateObj.Id;
        //        }

        //        var defaultCategoryObj = await _equipmentCategoriesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
        //        if (defaultCategoryObj != null)
        //        {
        //            equipmentObj.CategoryId = defaultCategoryObj.Id;
        //        }

        //        var defaultTypeObj = await _equipmentTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
        //        if (defaultTypeObj != null)
        //        {
        //            equipmentObj.Type_Id = defaultTypeObj.Id;
        //        }

        //        var defaultModelObj = await _equipmentModelsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
        //        if (defaultModelObj != null)
        //        {
        //            equipmentObj.Model_Id = defaultModelObj.Id;
        //        }

        //        equipmentObj = await _equipmentsRepository.Add(equipmentObj);
        //    }

        //    SensorData sensorData = new SensorData();
        //    sensorData.EquipmentId = equipmentObj.Id;
        //    sensorData.DateOn = postModel.timestamp;
        //    sensorData.Data = JsonConvert.SerializeObject(postModel.data);
        //    await _sensorsDataRepository.Add(sensorData);


        //    //create deviation
        //    var sensorReadingData = JsonConvert.DeserializeObject<SensorReadingData>(sensorData.Data);
        //    if (sensorReadingData != null && equipmentObj.CreateDeviationForTemperature != null && (bool)equipmentObj.CreateDeviationForTemperature)
        //    {
        //        if ((equipmentObj.MaxTemperature != null && equipmentObj.MaxTemperature <= sensorReadingData.temperature)
        //            || (equipmentObj.MinTemperature != null && equipmentObj.MinTemperature >= sensorReadingData.temperature))
        //        {
        //            var deviationTypeObj = await _eventTypesRepository.GetSingle(x => x.IsDeviation == true);
        //            if (deviationTypeObj == null)
        //            {
        //                deviationTypeObj = await _eventTypesRepository.GetSingle(x => x.Id > 0);
        //            }

        //            Event deviation = new Event();
        //            deviation.EquipmentId = equipmentObj.Id;
        //            deviation.Type = deviationTypeObj != null ? deviationTypeObj.Id : 0;
        //            deviation.Title = equipmentObj.Machine;
        //            deviation.Date = sensorData.DateOn;
        //            deviation.ModifiedAt = DateTime.Now;
        //            deviation.Description = $"Temperature reached {sensorReadingData.temperature}";
        //            //set auto-incre number
        //            deviation.AutoNumber = await _deviationServices.GetNextEventNumber((int)deviation.Type);
        //            await _deviationRepository.Add(deviation);
        //        }
        //    }

        //    return true;
        //}
    }
}

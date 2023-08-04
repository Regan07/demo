using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SensorDashboardServices : ISensorDashboardServices
    {
        private readonly IDBRepository<SensorData> _sensorDataRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;

        public SensorDashboardServices(IDBRepository<SensorData> sensorDataRepository,
            IDBRepository<Equipment> equipmentsRepository)
        {
            _sensorDataRepository = sensorDataRepository;
            _equipmentsRepository = equipmentsRepository;
        }

        public async Task<SensorTemperatureAndBatterChartResultPerDay> GetSensorTemparatureAndBatteryChartPerDay(SensorDashboardFilter filter)
        {
            SensorTemperatureAndBatterChartResultPerDay result = new SensorTemperatureAndBatterChartResultPerDay();
            LineChart temperatureChart = new LineChart();
            temperatureChart.Labels = new List<string>();
            temperatureChart.LineChartItems = new List<LineChartItem>();

            LineChart batteryChart = new LineChart();
            batteryChart.Labels = new List<string>();
            batteryChart.LineChartItems = new List<LineChartItem>();

            var records = await _sensorDataRepository.GetMultiple(x => x.EquipmentId != 0 && x.DateOn != null && x.DateOn.Value.Date == filter.Date.Date && !string.IsNullOrEmpty(x.Data));
            if (records != null && records.Count() > 0)
            {
                var allEquipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithMachine>(x => !string.IsNullOrEmpty(x.SensorId));

                records = records.OrderBy(x => x.DateOn);
                var groupedByDateTimeList = records.GroupBy(x => x.DateOn);
                foreach (var groupedByDateTime in groupedByDateTimeList)
                {
                    string timeString = groupedByDateTime.Key.Value.ToString("HH:mm");
                    temperatureChart.Labels.Add(timeString);
                    batteryChart.Labels.Add(timeString);
                }

                var groupedByEquipmentList = records.GroupBy(x => x.EquipmentId);
                foreach (var groupedByEquipment in groupedByEquipmentList)
                {
                    var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == groupedByEquipment.Key);
                    if (equipmentObj != null)
                    {
                        LineChartItem lineChartItemForTemperature = new LineChartItem();
                        LineChartItem lineChartItemForBattery = new LineChartItem();
                        lineChartItemForTemperature.Name = equipmentObj.Machine;
                        lineChartItemForBattery.Name = equipmentObj.Machine;
                        lineChartItemForTemperature.Data = new List<decimal>();
                        lineChartItemForBattery.Data = new List<decimal>();

                        decimal lastTemparatureValue = 0;
                        decimal lastBatteryValue = 0;
                        foreach (var item in temperatureChart.Labels)
                        {
                            var sensorDataObj = groupedByEquipment.FirstOrDefault(x => x.DateOn.Value.ToString("HH:mm") == item);
                            if (sensorDataObj != null)
                            {
                                var sensorReadingData = JsonConvert.DeserializeObject<SensorReadingData>(sensorDataObj.Data);
                                lineChartItemForTemperature.Data.Add(sensorReadingData.temperature);
                                lineChartItemForBattery.Data.Add(sensorReadingData.battery);
                                lastTemparatureValue = sensorReadingData.temperature;
                                lastBatteryValue = sensorReadingData.battery;
                            }
                            else
                            {
                                lineChartItemForTemperature.Data.Add((decimal)lastTemparatureValue);
                                lineChartItemForBattery.Data.Add((decimal)lastBatteryValue);
                            }
                        }
                        temperatureChart.LineChartItems.Add(lineChartItemForTemperature);
                        batteryChart.LineChartItems.Add(lineChartItemForBattery);
                    }
                }
            }
            result.TemperatureChart = temperatureChart;
            result.BatteryChart = batteryChart;
            return result;
        }

        public async Task<LineChart> GetSensorTemparatureAndBatteryChartPerDayAndPerEquipment(SensorDashboardFilter filter)
        {
            LineChart result = new LineChart();
            result.Labels = new List<string>();
            result.LineChartItems = new List<LineChartItem>();
            var equipmentObj = await _equipmentsRepository.GetById(filter.EquipmentId);
            if (equipmentObj == null)
            {
                return result;
            }

            var records = await _sensorDataRepository.GetMultiple(x => x.EquipmentId != 0 && x.EquipmentId == filter.EquipmentId && x.DateOn != null && x.DateOn.Value.Date == filter.Date.Date && !string.IsNullOrEmpty(x.Data));
            if (records != null && records.Count() > 0)
            {
                records = records.OrderBy(x => x.DateOn);
                var groupedByDateTimeList = records.GroupBy(x => x.DateOn);
                foreach (var groupedByDateTime in groupedByDateTimeList)
                {
                    string timeString = groupedByDateTime.Key.Value.ToString("HH:mm");
                    result.Labels.Add(timeString);
                }
                LineChartItem lineChartItemForTemperature = new LineChartItem();
                LineChartItem lineChartItemForBattery = new LineChartItem();
                lineChartItemForTemperature.Name = "temperature";
                lineChartItemForBattery.Name = "battery";
                lineChartItemForTemperature.Data = new List<decimal>();
                lineChartItemForBattery.Data = new List<decimal>();

                decimal lastTemparatureValue = 0;
                decimal lastBatteryValue = 0;
                foreach (var item in result.Labels)
                {
                    var sensorDataObj = records.FirstOrDefault(x => x.DateOn.Value.ToString("HH:mm") == item);
                    if (sensorDataObj != null)
                    {
                        var sensorReadingData = JsonConvert.DeserializeObject<SensorReadingData>(sensorDataObj.Data);
                        lineChartItemForTemperature.Data.Add(sensorReadingData.temperature);
                        lineChartItemForBattery.Data.Add(sensorReadingData.battery);
                        lastTemparatureValue = sensorReadingData.temperature;
                        lastBatteryValue = sensorReadingData.battery;
                    }
                    else
                    {
                        lineChartItemForTemperature.Data.Add((decimal)lastTemparatureValue);
                        lineChartItemForBattery.Data.Add((decimal)lastBatteryValue);
                    }
                }

                result.LineChartItems.Add(lineChartItemForTemperature);
                result.LineChartItems.Add(lineChartItemForBattery);
            }
            return result;
        }

        public async Task<SensorTemperatureAndBatterChartResultPerDay> GetHighestTemperatureAndBatterOfTheDay(SensorDashboardFilter filter)
        {
            SensorTemperatureAndBatterChartResultPerDay result = new SensorTemperatureAndBatterChartResultPerDay();
            LineChart temperatureChart = new LineChart();
            temperatureChart.Labels = new List<string>();
            temperatureChart.LineChartItems = new List<LineChartItem>();

            LineChart batteryChart = new LineChart();
            batteryChart.Labels = new List<string>();
            batteryChart.LineChartItems = new List<LineChartItem>();

            var records = await _sensorDataRepository.GetMultiple(x => x.EquipmentId != 0 && x.DateOn != null && x.DateOn.Value.Date >= filter.Date.Date
                                                                        && x.DateOn.Value.Date <= filter.EndDate.Date && !string.IsNullOrEmpty(x.Data));
            if (records != null && records.Count() > 0)
            {
                var allEquipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithMachine>(x => !string.IsNullOrEmpty(x.SensorId));

                records = records.OrderBy(x => x.DateOn);
                var groupedByDateTimeList = records.GroupBy(x => x.DateOn.Value.Date);
                foreach (var groupedByDateTime in groupedByDateTimeList)
                {
                    string timeString = groupedByDateTime.Key.ToString("dd.MM.yyyy");
                    temperatureChart.Labels.Add(timeString);
                    batteryChart.Labels.Add(timeString);
                }

                var groupedByEquipmentList = records.GroupBy(x => x.EquipmentId);
                foreach (var groupedByEquipment in groupedByEquipmentList)
                {
                    var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == groupedByEquipment.Key);
                    if (equipmentObj != null)
                    {
                        LineChartItem lineChartItemForTemperature = new LineChartItem();
                        LineChartItem lineChartItemForBattery = new LineChartItem();
                        lineChartItemForTemperature.Name = equipmentObj.Machine;
                        lineChartItemForBattery.Name = equipmentObj.Machine;
                        lineChartItemForTemperature.Data = new List<decimal>();
                        lineChartItemForBattery.Data = new List<decimal>();

                        decimal lastTemparatureValue = 0;
                        decimal lastBatteryValue = 0;
                        foreach (var item in temperatureChart.Labels)
                        {
                            var sensorDataObjs = groupedByEquipment.Where(x => x.DateOn.Value.ToString("dd.MM.yyyy") == item);
                            List<SensorReadingData> readingDatas = new List<SensorReadingData>();
                            foreach (var sensorDataObj in sensorDataObjs)
                            {
                                try
                                {
                                    readingDatas.Add(JsonConvert.DeserializeObject<SensorReadingData>(sensorDataObj.Data));
                                }
                                catch (Exception) { }
                            }

                            if (readingDatas != null && readingDatas.Count > 0)
                            {
                                var maxTemperature = readingDatas.Max(x => x.temperature);
                                lineChartItemForTemperature.Data.Add(maxTemperature);
                                var maxBattery = readingDatas.Max(x => x.battery);
                                lineChartItemForBattery.Data.Add(maxBattery);
                                lastTemparatureValue = maxTemperature;
                                lastBatteryValue = maxBattery;
                            }
                            else
                            {
                                lineChartItemForTemperature.Data.Add((decimal)lastTemparatureValue);
                                lineChartItemForBattery.Data.Add((decimal)lastBatteryValue);
                            }
                        }
                        temperatureChart.LineChartItems.Add(lineChartItemForTemperature);
                        batteryChart.LineChartItems.Add(lineChartItemForBattery);
                    }
                }
            }
            result.TemperatureChart = temperatureChart;
            result.BatteryChart = batteryChart;
            return result;
        }

        public async Task<SensorTemperatureAndBatterChartResultPerDay> GetLowestTemperatureAndBatterOfTheDay(SensorDashboardFilter filter)
        {
            SensorTemperatureAndBatterChartResultPerDay result = new SensorTemperatureAndBatterChartResultPerDay();
            LineChart temperatureChart = new LineChart();
            temperatureChart.Labels = new List<string>();
            temperatureChart.LineChartItems = new List<LineChartItem>();

            LineChart batteryChart = new LineChart();
            batteryChart.Labels = new List<string>();
            batteryChart.LineChartItems = new List<LineChartItem>();

            var records = await _sensorDataRepository.GetMultiple(x => x.EquipmentId != 0 && x.DateOn != null && x.DateOn.Value.Date >= filter.Date.Date
                                                                        && x.DateOn.Value.Date <= filter.EndDate.Date && !string.IsNullOrEmpty(x.Data));
            if (records != null && records.Count() > 0)
            {
                var allEquipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithMachine>(x => !string.IsNullOrEmpty(x.SensorId));

                records = records.OrderBy(x => x.DateOn);
                var groupedByDateTimeList = records.GroupBy(x => x.DateOn.Value.Date);
                foreach (var groupedByDateTime in groupedByDateTimeList)
                {
                    string timeString = groupedByDateTime.Key.ToString("dd.MM.yyyy");
                    temperatureChart.Labels.Add(timeString);
                    batteryChart.Labels.Add(timeString);
                }

                var groupedByEquipmentList = records.GroupBy(x => x.EquipmentId);
                foreach (var groupedByEquipment in groupedByEquipmentList)
                {
                    var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == groupedByEquipment.Key);
                    if (equipmentObj != null)
                    {
                        LineChartItem lineChartItemForTemperature = new LineChartItem();
                        LineChartItem lineChartItemForBattery = new LineChartItem();
                        lineChartItemForTemperature.Name = equipmentObj.Machine;
                        lineChartItemForBattery.Name = equipmentObj.Machine;
                        lineChartItemForTemperature.Data = new List<decimal>();
                        lineChartItemForBattery.Data = new List<decimal>();

                        decimal lastTemparatureValue = 0;
                        decimal lastBatteryValue = 0;
                        foreach (var item in temperatureChart.Labels)
                        {
                            var sensorDataObjs = groupedByEquipment.Where(x => x.DateOn.Value.ToString("dd.MM.yyyy") == item);
                            List<SensorReadingData> readingDatas = new List<SensorReadingData>();
                            foreach (var sensorDataObj in sensorDataObjs)
                            {
                                try
                                {
                                    readingDatas.Add(JsonConvert.DeserializeObject<SensorReadingData>(sensorDataObj.Data));
                                }
                                catch (Exception) { }
                            }

                            if (readingDatas != null && readingDatas.Count > 0)
                            {
                                var maxTemperature = readingDatas.Min(x => x.temperature);
                                lineChartItemForTemperature.Data.Add(maxTemperature);
                                var maxBattery = readingDatas.Min(x => x.battery);
                                lineChartItemForBattery.Data.Add(maxBattery);
                                lastTemparatureValue = maxTemperature;
                                lastBatteryValue = maxBattery;
                            }
                            else
                            {
                                lineChartItemForTemperature.Data.Add((decimal)lastTemparatureValue);
                                lineChartItemForBattery.Data.Add((decimal)lastBatteryValue);
                            }
                        }
                        temperatureChart.LineChartItems.Add(lineChartItemForTemperature);
                        batteryChart.LineChartItems.Add(lineChartItemForBattery);
                    }
                }
            }
            result.TemperatureChart = temperatureChart;
            result.BatteryChart = batteryChart;
            return result;
        }


    }
}

using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BuildingServices : IBuildingServices
    {
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDBRepository<Building> _buildingManipulations;

        public BuildingServices(IDBRepository<Building> buildingManipulations,
            IModuleFolderServices sharePointFolderServices,
            IConfiguration configuration)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _buildingManipulations = buildingManipulations;
        }

        public async Task ImportBuildingFromExcel(string filePath)
        {
            var buildings = await Task.Run(() => ExtractBuildingFromExcel(filePath));
            await importBuildings(buildings);
        }

        private List<Building> ExtractBuildingFromExcel(string filePath)
        {
            List<Building> models = new List<Building>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    Building model = new Building();
                    var idValue = cells[$"A{row}"].Text;
                    model.Short_Name = cells[$"B{row}"].Text;
                    model.Address = cells[$"C{row}"].Text;
                    if (!string.IsNullOrEmpty(model.Short_Name) || !string.IsNullOrEmpty(model.Address))
                    {
                        int id = 0;
                        if (int.TryParse(idValue, out id))
                        {
                            model.Id = id;
                        }

                        model.Zip = cells[$"D{row}"].Text;
                        model.City = cells[$"E{row}"].Text;
                        {
                            var plannedVisit = cells[$"F{row}"].Value;
                            if (plannedVisit != null && plannedVisit.GetType() == typeof(DateTime))
                            {
                                model.Planned_Visit = (DateTime)plannedVisit;
                            }
                            else
                            {
                                string strVal = cells[$"F{row}"].Text;
                                // _logger.LogInfo("Date value ori: " + value);
                                if (!string.IsNullOrEmpty(strVal))
                                {
                                    model.Planned_Visit = !string.IsNullOrEmpty(strVal) ? CommonHelper.ParseStringToDate(strVal) : null;
                                }
                            }
                        }
                        {
                            var lastVisit = cells[$"G{row}"].Value;
                            if (lastVisit != null && lastVisit.GetType() == typeof(DateTime))
                            {
                                model.Last_visit = (DateTime)lastVisit;
                            }
                            else
                            {
                                string strVal = cells[$"G{row}"].Text;
                                // _logger.LogInfo("Date value ori: " + value);
                                if (!string.IsNullOrEmpty(strVal))
                                {
                                    model.Last_visit = !string.IsNullOrEmpty(strVal) ? CommonHelper.ParseStringToDate(strVal) : null;
                                }
                            }
                        }
                        {
                            var value = cells[$"H{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.ServiceInterval = parsedValue;
                        }

                        {
                            model.Comment = cells[$"I{row}"].Text;
                        }
                        
                        {
                            bool parsedValue = false;
                            if (cells[$"J{row}"].Value is bool)
                            {
                                parsedValue = (bool)cells[$"J{row}"].Value;
                            } else
                            {
                                var value = cells[$"J{row}"].Text;
                                if (bool.TryParse(value, out parsedValue))
                                {
                                }
                            }
                            model.IsHourlyBased = parsedValue;
                        }
                        {
                            var value = cells[$"K{row}"].Text;
                            float parsedValue = 0;
                            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.HourSalePrice = parsedValue;
                            }
                            else if (float.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.HourSalePrice = parsedValue;
                            }
                        }
                        {
                            var value = cells[$"L{row}"].Text;
                            float parsedValue = 0;
                            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.HourCostPrice = parsedValue;
                            }
                            else if (float.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.HourCostPrice = parsedValue;
                            }
                        }
                        {
                            var value = cells[$"M{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.RoundTrip_Km = parsedValue;
                            }
                            else if (int.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.RoundTrip_Km = parsedValue;
                            }
                        }
                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    
                }
            }
            return models;

        }

        private async Task importBuildings(List<Building> buildings)
        {
            var existingObjs = await _buildingManipulations.GetAll();
            List<Building> resultSet = new List<Building>();
            foreach (var item in buildings)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)  existingObj = new Building();
                    existingObj.Short_Name = item.Short_Name;
                    existingObj.Address = item.Address;
                    existingObj.Zip = item.Zip;
                    existingObj.City = item.City;
                    existingObj.Planned_Visit = item.Planned_Visit;
                    existingObj.Last_visit = item.Last_visit;
                    existingObj.Comment = item.Comment;
                    existingObj.IsHourlyBased = item.IsHourlyBased;
                    existingObj.HourCostPrice = item.HourCostPrice;
                    existingObj.HourSalePrice = item.HourSalePrice;
                    existingObj.RoundTrip_Km = item.RoundTrip_Km;
                    if (existingObj.Id == 0)
                    {
                        existingObj = await _buildingManipulations.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _buildingManipulations.Update(existingObj);
                    }
                    resultSet.Add(existingObj);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            //sync to sharepoint
            await Task.Run(()=> _sharePointFolderServices.BulkSyncBuildingFolders(resultSet));
        }

        public string GenerateBuildingsAsXlsx(IEnumerable<Building> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Anleggsadresse_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Short Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Address";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Zip";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "City";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Planned Visit";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Last visit";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Service Interval";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Comment";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Is hourly pricing type";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Hour Sales Price";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = "Hour Cost Price";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = "Roundtrip KM";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.Short_Name;
                    worksheet.Cells[$"C{row}"].Value = item.Address;
                    worksheet.Cells[$"D{row}"].Value = item.Zip;
                    worksheet.Cells[$"E{row}"].Value = item.City;
                    worksheet.Cells[$"F{row}"].Value = item.Planned_Visit == null ? string.Empty : item.Planned_Visit.Value.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"G{row}"].Value = item.Last_visit == null ? string.Empty : item.Last_visit.Value.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"H{row}"].Value = item.ServiceInterval;
                    worksheet.Cells[$"I{row}"].Value = item.Comment;
                    worksheet.Cells[$"J{row}"].Value = item.IsHourlyBased;
                    worksheet.Cells[$"K{row}"].Value = item.HourSalePrice != null && item.HourSalePrice > 0 ? item.HourSalePrice : "";
                    worksheet.Cells[$"L{row}"].Value = item.HourCostPrice != null && item.HourCostPrice > 0 ? item.HourCostPrice : "";
                    worksheet.Cells[$"M{row}"].Value = item.RoundTrip_Km != null && item.RoundTrip_Km > 0 ? item.RoundTrip_Km : "";
                }

                for (int i = 1; i <= 13; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

    }
}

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
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IDBRepository<Building> _buildingManipulations;
        private readonly IConfiguration _configuration;

        public BuildingServices(IDBRepository<Building> buildingManipulations,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            IConfiguration configuration)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointGraphServices = sharePointGraphServices;
            _buildingManipulations = buildingManipulations;
            _configuration = configuration;
        }

        public void ImportBuildingFromExcel(string filePath)
        {
            var buildings = ExtractBuildingFromExcel(filePath);
            importBuildings(buildings);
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
                    var shortName = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(shortName))
                    {
                        int id = 0;
                        if (int.TryParse(idValue, out id))
                        {
                            model.Id = id;
                        }

                        //Name
                        model.Short_Name = shortName;
                        //OrganizationNumber
                        model.Address = cells[$"C{row}"].Text;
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
                        model.Comment = cells[$"I{row}"].Text;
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

        private void importBuildings(List<Building> buildings)
        {
            var existingObjs = _buildingManipulations.GetAll();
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
                    if (existingObj.Id == 0)
                    {
                        existingObj = _buildingManipulations.Add(existingObj);
                    }
                    else
                    {
                        existingObj = _buildingManipulations.Update(existingObj);
                    }
                    resultSet.Add(existingObj);

                    
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            //sync to sharepoint
            Task.Run(()=> _sharePointFolderServices.BulkSyncBuildingFolders(resultSet));
        }

        public string GenerateBuildingsAsXlsx(List<Building> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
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
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

    }
}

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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class EventServices : IEventServices
    {
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBRepository<Event> _deviationManipulations;
        private readonly IDBRepository<EventCategory> _categoriesManipulations;
        private readonly IDBRepository<EventStatusList> _statusManipulations;
        private readonly IDBRepository<EventLocation> _locationManipulations;
        private readonly IDBRepository<EventType> _eventTypesRepo;
        private readonly IConfiguration _configuration;

        public EventServices(IDBRepository<Event> deviationManipulations,
            IDBRepository<EventCategory> categoriesManipulations,
            IDBRepository<EventLocation> locationManipulations,
            IDBRepository<EventStatusList> statusManipulations,
            IDBRepository<EventType> eventTypesRepo,
            IDocumentManagementServices documentManagementServices,
            IConfiguration configuration)
        {
            _documentManagementServices = documentManagementServices;
            _deviationManipulations = deviationManipulations;
            _categoriesManipulations = categoriesManipulations;
            _statusManipulations = statusManipulations;
            _eventTypesRepo = eventTypesRepo;
            _locationManipulations = locationManipulations;
            _configuration = configuration;
        }
        public async Task<List<EventChartResultPerCategory>> GetDeviationChartResultPerCategories(EventChartFilter filter)
        {
            List<EventChartResultPerCategory> deviationChartResultPerCategories = new List<EventChartResultPerCategory>();
            var allEvents = await GetEvents(filter);
            var allCategories = await _categoriesManipulations.GetAll();
            var allStatus = await _statusManipulations.GetAll();

            var groupedByCategories = allEvents.GroupBy(x => x.CategoryId);
            foreach (var groupedByCategory in groupedByCategories)
            {
                var categoryObj = allCategories.FirstOrDefault(x => x.Id == groupedByCategory.Key);
                if (categoryObj != null)
                {
                    EventChartResultPerCategory singleRecord = new EventChartResultPerCategory();
                    singleRecord.CategoryId = categoryObj.Id;
                    singleRecord.En_CategoryName = categoryObj.Name;
                    var groupedByStatus = groupedByCategory.GroupBy(x => x.Status);
                    singleRecord.Events = new List<EventsCountPerStatus>();
                    foreach (var item in groupedByStatus)
                    {
                        EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                        deviationsCountPerStatus.Status_Id = item.Key ?? 0;
                        deviationsCountPerStatus.Count = item.Count();
                        singleRecord.Events.Add(deviationsCountPerStatus);
                    }
                    //Add missing statuses
                    foreach (var item in allStatus)
                    {
                        if (!singleRecord.Events.Any(x => x.Status_Id == item.Id))
                        {
                            EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                            deviationsCountPerStatus.Status_Id = item.Id;
                            deviationsCountPerStatus.Count = 0;
                            singleRecord.Events.Add(deviationsCountPerStatus);
                        }
                    }
                    singleRecord.Events = singleRecord.Events.OrderBy(x => x.Status_Id).ToList();
                    deviationChartResultPerCategories.Add(singleRecord);
                }
            }
            return deviationChartResultPerCategories;
        }

        public async Task<List<EventChartResultPerLocation>> GetDeviationChartResultPerLocations(EventChartFilter filter)
        {
            List<EventChartResultPerLocation> deviationChartResultPerLocations = new List<EventChartResultPerLocation>();
            var allEvents = await GetEvents(filter);
            var allLocations = await _locationManipulations.GetAll();
            var allStatus = await _statusManipulations.GetAll();

            var groupedByLocations = allEvents.GroupBy(x => x.LocationId);
            foreach (var groupedByLocation in groupedByLocations)
            {
                var locationObj = allLocations.FirstOrDefault(x => x.Id == groupedByLocation.Key);
                if (locationObj != null)
                {
                    EventChartResultPerLocation singleRecord = new EventChartResultPerLocation();
                    singleRecord.LocationId = locationObj.Id;
                    singleRecord.LocationName = locationObj.Name;
                    var groupedByStatus = groupedByLocation.GroupBy(x => x.Status);
                    singleRecord.Events = new List<EventsCountPerStatus>();
                    foreach (var item in groupedByStatus)
                    {
                        EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                        deviationsCountPerStatus.Status_Id = item.Key ?? 0;
                        deviationsCountPerStatus.Count = item.Count();
                        singleRecord.Events.Add(deviationsCountPerStatus);
                    }
                    //Add missing statuses
                    foreach (var item in allStatus)
                    {
                        if (!singleRecord.Events.Any(x => x.Status_Id == item.Id))
                        {
                            EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                            deviationsCountPerStatus.Status_Id = item.Id;
                            deviationsCountPerStatus.Count = 0;
                            singleRecord.Events.Add(deviationsCountPerStatus);
                        }
                    }
                    singleRecord.Events = singleRecord.Events.OrderBy(x => x.Status_Id).ToList();
                    deviationChartResultPerLocations.Add(singleRecord);
                }
            }
            return deviationChartResultPerLocations;
        }

        public async Task<string> GenerateXlsx(IEnumerable<Event> records)
        {
            var allStatuses = await _statusManipulations.GetAll();
            var allCategories = await _categoriesManipulations.GetAll();
            var allLocations = await _locationManipulations.GetAll();
            var allTypes = await _eventTypesRepo.GetAll();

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
                worksheet.Cells[$"A{row}"].Value = "Title";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Type";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Number";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Location";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Category";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Est. Cost";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Deadline";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Severity";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Status";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Reason";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Description";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Title;
                    worksheet.Cells[$"B{row}"].Value = item.Type != null && item.Type > 0 ? allTypes.FirstOrDefault(x => x.Id == item.Type)?.Name : string.Empty;
                    worksheet.Cells[$"C{row}"].Value = item.AutoNumber;
                    worksheet.Cells[$"D{row}"].Value = item.LocationId != null && item.LocationId > 0 ? allLocations.FirstOrDefault(x => x.Id == item.LocationId)?.Name : string.Empty;
                    worksheet.Cells[$"E{row}"].Value = item.CategoryId != null && item.CategoryId > 0 ? allCategories.FirstOrDefault(x => x.Id == item.CategoryId)?.Name : string.Empty;
                    worksheet.Cells[$"F{row}"].Value = item.EstCost != null ? CommonHelper.FormatNumberToNorwegianFormat((double)Math.Round((decimal)item.EstCost, 2, MidpointRounding.AwayFromZero)) : string.Empty;
                    worksheet.Cells[$"G{row}"].Value = item.Deadline != null ? item.Deadline.Value.ToString("dd.MM.yyyy") : String.Empty;
                    worksheet.Cells[$"H{row}"].Value = item.Severity != null ? item.Severity == 1 ? "Low" : item.Severity == 2 ? "Medium" : "High" : "";
                    worksheet.Cells[$"I{row}"].Value = item.Status != null && item.Status > 0 ? allStatuses.FirstOrDefault(x => x.Id == item.Status)?.Name : string.Empty;
                    worksheet.Cells[$"J{row}"].Value = item.Reason;
                    worksheet.Cells[$"K{row}"].Value = item.Description;
                }

                for (int i = 1; i < 12; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> CreateReport(Event eventObj, string firstFilePath)//deviation id
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"deviation_{eventObj.Id}/";

            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            if (!string.IsNullOrEmpty(eventObj.SharePoint_Id))
            {
                var folderItems = await _documentManagementServices.GetOnlyChildrenDocumentPaths(eventObj.SharePoint_Id, eventObj.AzureSharePath);
                foreach (var item in folderItems)
                {
                    var filePath = await _documentManagementServices.DownloadFile(item.SharePointId, item.AzurePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                        if (File.Exists(destFilePath))
                        {
                            File.Delete(destFilePath);
                        }
                        File.Copy(filePath, destFilePath);
                    }
                }
            }

            string firstFileName = Path.GetFileName(firstFilePath);
            string firstFileDestFilePath = filesLocation + firstFileName;
            //copy first file
            if (File.Exists(firstFilePath) && !File.Exists(firstFileDestFilePath))
            {
                File.Copy(firstFilePath, firstFileDestFilePath);
            }

            using (Process process = new Process())
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.FileName = _configuration["PdfMergerLibLocation"];
                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                string outputFile = tempPath + $"deviation_report_{DateTime.Now.ToString("dd.MM.yyyy")}.pdf";
                process.StartInfo.Arguments = $"{HttpUtility.UrlEncode(filesLocation)} {HttpUtility.UrlEncode(outputFile)} {HttpUtility.UrlEncode(firstFileName)}";
                process.Start();
                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                output = output.Replace(System.Environment.NewLine, string.Empty);
                if (output.Equals("200"))
                {
                    //delete temp dir
                    if (Directory.Exists(filesLocation))
                    {
                        Directory.Delete(filesLocation, true);
                    }

                    return outputFile;
                }
                else
                {
                    throw new Exception("Something went wrong during pdf conversion!");
                }
            }
        }

        private async Task<IEnumerable<Event>> GetEvents(EventChartFilter filter)
        {
            var allEvents = await _deviationManipulations.GetAll();

            if (filter.Year != null && filter.Year != 0)
            {
                allEvents = allEvents.Where(x => x.Date != null && x.Date.Value.Year == filter.Year).ToList();
            }

            if (filter.Month != null && filter.Month != 0)
            {
                allEvents = allEvents.Where(x => x.Date != null && x.Date.Value.Month == filter.Month).ToList();
            }

            if (filter.Date != null && filter.Date != 0)
            {
                allEvents = allEvents.Where(x => x.Date != null && x.Date.Value.Day == filter.Date).ToList();
            }

            return allEvents.ToList();
        }

    }
}

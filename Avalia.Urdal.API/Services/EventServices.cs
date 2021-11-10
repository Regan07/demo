using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class EventServices : IEventServices
    {
        private readonly IDBRepository<Event> _deviationManipulations;
        private readonly IDBRepository<EventCategory> _categoriesManipulations;
        // private readonly IDBRepository<EventStatus> _statusManipulations;
        private readonly IDBRepository<EventLocation> _locationManipulations;
        // private readonly IDBRepository<EventAttachments> _attachmentsManipulations;
        private readonly IConfiguration _configuration;

        public EventServices(IDBRepository<Event> deviationManipulations,
            IDBRepository<EventCategory> categoriesManipulations,
            IDBRepository<EventLocation> locationManipulations,
            IConfiguration configuration)
        {
            _deviationManipulations = deviationManipulations;
            _categoriesManipulations = categoriesManipulations;
            // _statusManipulations = statusManipulations;
            _locationManipulations = locationManipulations;
            // _attachmentsManipulations = attachmentsManipulations;
            _configuration = configuration;
        }
        public List<EventChartResultPerCategory> GetDeviationChartResultPerCategories(EventChartFilter filter)
        {
            List<EventChartResultPerCategory> deviationChartResultPerCategories = new List<EventChartResultPerCategory>();
            var allEvents = GetEvents(filter);
            var allCategories = _categoriesManipulations.GetAll();
            var allStatus = new List<int>() { 1, 2, 3 }; // _statusManipulations.GetAll();

            var groupedByCategories = allEvents.GroupBy(x => x.CategoryId);
            foreach (var groupedByCategory in groupedByCategories)
            {
                var categoryObj = allCategories.FirstOrDefault(x => x.Id == groupedByCategory.Key);
                if(categoryObj != null)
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
                        if(!singleRecord.Events.Any(x =>x.Status_Id == item))
                        {
                            EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                            deviationsCountPerStatus.Status_Id = item;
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

        public List<EventChartResultPerLocation> GetDeviationChartResultPerLocations(EventChartFilter filter)
        {
            List<EventChartResultPerLocation> deviationChartResultPerLocations = new List<EventChartResultPerLocation>();
            var allEvents = GetEvents(filter);
            var allLocations = _locationManipulations.GetAll();
            var allStatus = new List<int>() { 1, 2, 3 }; //  _statusManipulations.GetAll();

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
                        if (!singleRecord.Events.Any(x => x.Status_Id == item))
                        {
                            EventsCountPerStatus deviationsCountPerStatus = new EventsCountPerStatus();
                            deviationsCountPerStatus.Status_Id = item;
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

        public string CreateReport(int id, string firstFilePath)//deviation id
        {
            return null;
            /*var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"deviation_{id}/";

            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }

            var attachments = _attachmentsManipulations.GetMultiple(x => x.Event_Id == id);
            foreach (var obj in attachments)
            {
                string storagePath = _configuration["FilesStorageLocation"];
                string filePath = Path.Combine(storagePath, obj.FileGuid);
                string destFilePath = filesLocation + obj.FileGuid;
                if (System.IO.File.Exists(filePath) && !File.Exists(destFilePath))
                {
                    File.Copy(filePath, destFilePath);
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
                process.StartInfo.Arguments = $"{filesLocation} {outputFile} {firstFileName}";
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
            }*/
        }

        private List<Event> GetEvents(EventChartFilter filter)
        {
            var allEvents = _deviationManipulations.GetAll();

            if(filter.Year != null && filter.Year != 0)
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

            return allEvents;
        }

    }
}

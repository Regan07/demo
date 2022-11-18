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
    public class ProjectServices : IProjectServices
    {
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDBRepository<Project> _projectManipulations;
        private readonly IDBRepository<Customer> _customerRepo;
        private readonly IDBRepository<Contact> _contactRepo;
        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepo;
        private readonly IDBRepository<Translation> _translationRepo;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepo;

        public ProjectServices(IDBRepository<Project> projectManipulations,
            IDBRepository<Customer> customerRepo,
            IDBRepository<Contact> contactRepo,
            IDBRepository<User> userRepo,
            IDBRepository<OrderCategory> orderCategoryRepo,
            IDBRepository<OrderStatusList> orderStatusRepo,
            IDBRepository<Translation> translationRepo,
            IModuleFolderServices sharePointFolderServices)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _projectManipulations = projectManipulations;
            _customerRepo = customerRepo;
            _contactRepo = contactRepo;
            _translationRepo = translationRepo;
            _userRepo = userRepo;
            _orderCategoryRepo = orderCategoryRepo;
            _orderStatusRepo = orderStatusRepo;

        }

        public async Task ImportProjectFromExcel(string filePath)
        {
            var projects = await ExtractProjectsFromExcel(filePath);
            await importProjects(projects);
        }

        private async Task<List<Project>> ExtractProjectsFromExcel(string filePath)
        {
            List<Project> models = new List<Project>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                var allCustomers = await _customerRepo.GetAll();
                var allContacts = await _contactRepo.GetAll();
                var allUsers = await _userRepo.GetAll();
                var allOderCategories = await _orderCategoryRepo.GetAll();
                var allOrderStatuses = await _orderStatusRepo.GetAll();
                var statusTranslations = await _translationRepo.GetMultiple(x => x.SectionKey == "common" && Constants.DEFAULT_STATUS_TRANSLATION_KEYS.Contains(x.Key));

                while (read)
                {
                    row++;
                    Project model = new Project();
                    var projectNumber = cells[$"A{row}"].Text;
                    if (!string.IsNullOrEmpty(projectNumber))
                    {
                        int number = 0;
                        if (int.TryParse(projectNumber, out number))
                        {
                            model.Number = number;
                        }

                        //Name
                        model.Name = cells[$"B{row}"].Text;
                        
                        // Customer
                        var customerName = cells[$"C{row}"].Text;
                        model.Customer_Id = allCustomers.Count() > 0 ? allCustomers.FirstOrDefault(x => x.Name == customerName)?.Id : 0;

                        // Contact
                        var contactName = cells[$"D{row}"].Text;
                        model.Contact_Id = allContacts.Count() > 0 ? allContacts.FirstOrDefault(x => $"{x.FirstName} {x.LastName}" == contactName)?.Id : 0;

                        // Project Lead
                        var leadName = cells[$"E{row}"].Text;
                        model.ProjectLead_Id = allUsers.Count() > 0 ? allUsers.FirstOrDefault(x => x.Name == leadName)?.Id : 0;

                        //Project Category / Contract
                        var categoryName = cells[$"F{row}"].Text;
                        model.Category_Id = allOderCategories.Count() > 0 ? allOderCategories.FirstOrDefault(x => x.Name == categoryName)?.Id : 0;

                        // Start Date
                        {
                            var startDate = cells[$"G{row}"].Value;
                            if (startDate != null && startDate.GetType() == typeof(DateTime))
                            {
                                model.StartDate = (DateTime)startDate;
                            }
                            else
                            {
                                string strVal = cells[$"G{row}"].Text;
                                // _logger.LogInfo("Date value ori: " + value);
                                if (!string.IsNullOrEmpty(strVal))
                                {
                                    model.StartDate = !string.IsNullOrEmpty(strVal) ? CommonHelper.ParseStringToDate(strVal) : null;
                                }
                            }
                        }

                        {
                            var endDate = cells[$"H{row}"].Value;
                            if (endDate != null && endDate.GetType() == typeof(DateTime))
                            {
                                model.EndDate = (DateTime)endDate;
                            }
                            else
                            {
                                string strVal = cells[$"H{row}"].Text;
                                // _logger.LogInfo("Date value ori: " + value);
                                if (!string.IsNullOrEmpty(strVal))
                                {
                                    model.EndDate = !string.IsNullOrEmpty(strVal) ? CommonHelper.ParseStringToDate(strVal) : null;
                                }
                            }
                        }

                        //Project Status
                        {

                            var statusText = cells[$"I{row}"].Text;
                            model.Status = 0;
                            if (!string.IsNullOrEmpty(statusText))
                            {
                                var translationObj = statusTranslations.FirstOrDefault(x => x.No_Value.ToLower() == statusText.ToLower());
                                if (translationObj != null)
                                {
                                    switch (translationObj.Key)
                                    {
                                        case "tobeassigned":  // toBeAssigned
                                            model.Status = 1;
                                            break;
                                        case "ongoing": // onGoing
                                            model.Status = 2;
                                            break;
                                        case "completed": // completed
                                            model.Status = 3;
                                            break;
                                        case "controlled": // controlled
                                            model.Status = 4;
                                            break;
                                        case "invoiced": // invoiced
                                            model.Status = 5;
                                            break;
                                        case "onService": // onService
                                            model.Status = 6;
                                            break;
                                        case "paused": // paused
                                            model.Status = 7;
                                            break;
                                    }
                                }

                                if (model.Status == 0)
                                {
                                    var statusObj = allOrderStatuses.FirstOrDefault(x => x.Name.ToLower() == statusText.ToLower());
                                    if (statusObj != null)
                                    {
                                        model.Status = statusObj.Status;
                                    }
                                }
                            }
                            
                        }

                        // Description
                        model.Description = cells[$"J{row}"].Text;

                        // Project Lead
                        var responsibleName = cells[$"K{row}"].Text;
                        model.Responsible_Id = allUsers.Count()> 0 ? allUsers.FirstOrDefault(x => x.Name == responsibleName)?.Id : 0;

                        //Responsible Status
                        model.Responsible_Status = cells[$"L{row}"].Text;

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

        private async Task importProjects(List<Project> projects)
        {
            var existingObjs = await _projectManipulations.GetAll();
            List<Project> resultSet = new List<Project>();
            foreach (var item in projects)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Number == item.Number);
                    if (existingObj == null)  existingObj = new Project();
                    existingObj.Number = item.Number;
                    existingObj.Name = item.Name;
                    existingObj.Contact_Id = item.Contact_Id;
                    existingObj.Customer_Id = item.Customer_Id;
                    existingObj.ProjectLead_Id = item.ProjectLead_Id;
                    existingObj.Category_Id = item.Category_Id;
                    existingObj.StartDate = item.StartDate;
                    existingObj.EndDate = item.EndDate;
                    existingObj.Status = item.Status;
                    existingObj.Description = item.Description;
                    existingObj.Responsible_Id = item.Responsible_Id;
                    existingObj.Responsible_Status = item.Responsible_Status;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _projectManipulations.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _projectManipulations.Update(existingObj);
                    }
                    resultSet.Add(existingObj);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            //sync to sharepoint
            // await Task.Run(() => { _sharePointFolderServices.BulkSyncProjectFolders(resultSet); });
            // sync to sharepoint
            //Task.Run(() => {
            //    resultSet.ForEach(x => {
            //        try
            //        {
            //            // sync for integration
            //            _syncForIntegrations.On_ProjectUpdate(x);
            //        } catch
            //        {
            //            //
            //        }
            //    });
            //});
        }

        public async Task<string> ExportProjectsAsXlsx(List<Project> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Prosjekter_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Number";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Project Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Customer";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Contact";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Project Leader";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Contract";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Start Date";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "End Date";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Status";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Assignment";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Responsible";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                var allCustomers = await _customerRepo.GetAll();
                var allContacts = await _contactRepo.GetAll();
                var allUsers = await _userRepo.GetAll();
                var allOderCategories = await _orderCategoryRepo.GetAll();
                var allOrderStaus = await _orderStatusRepo.GetAll();
                var statusTranslations = await _translationRepo.GetMultiple(x => x.SectionKey == "common" && Constants.DEFAULT_STATUS_TRANSLATION_KEYS.Contains(x.Key));

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Number;
                    worksheet.Cells[$"B{row}"].Value = item.Name;
                    worksheet.Cells[$"C{row}"].Value = item.Customer_Id != null && item.Customer_Id > 0 ? allCustomers.FirstOrDefault(x => x.Id == item.Customer_Id)?.Name : string.Empty;
                    var contact = item.Contact_Id != null && item.Contact_Id > 0 ? allContacts.FirstOrDefault(x => x.Id == item.Contact_Id) : null;
                    string contactFullName = string.Empty;
                    if (contact != null)
                    {
                        contactFullName = contact.FirstName + " " + contact.LastName;
                    }
                    worksheet.Cells[$"D{row}"].Value = contactFullName;
                    worksheet.Cells[$"E{row}"].Value = item.ProjectLead_Id != null && item.ProjectLead_Id > 0 ? allUsers.FirstOrDefault(x => x.Id == item.ProjectLead_Id)?.Name : string.Empty;
                    worksheet.Cells[$"F{row}"].Value = item.Category_Id != null && item.Category_Id > 0 ? allOderCategories.FirstOrDefault(x => x.Id == item.Category_Id)?.Name : string.Empty;
                    worksheet.Cells[$"G{row}"].Value = item.StartDate == null ? string.Empty : item.StartDate.Value.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"H{row}"].Value = item.EndDate == null ? string.Empty : item.EndDate.Value.ToString("dd.MM.yyyy");

                    var status = string.Empty;
                    if (item.Status != null && item.Status > 0)
                    {
                        if (item.Status > 7)
                        {
                            var statusObj = allOrderStaus.FirstOrDefault(x => x.Status == item.Status);
                            if (statusObj != null)
                            {
                                status = statusObj.Name;
                            }
                        } else
                        {
                            switch (item.Status)
                            {
                                case 1: // toBeAssigned
                                    status = "toBeAssigned";
                                    break;
                                case 2: // onGoing
                                    status = "onGoing";
                                    break;
                                case 3: // completed
                                    status = "completed";
                                    break;
                                case 4: // controlled
                                    status = "controlled";
                                    break;
                                case 5: // invoiced
                                    status = "invoiced";
                                    break;
                                case 6: // onService
                                    status = "onService";
                                    break;
                                case 7: // paused
                                    status = "paused";
                                    break;
                            }
                            var translationObj = statusTranslations.FirstOrDefault(x => x.Key == status);
                            if (translationObj != null)
                            {
                                status = translationObj.No_Value;
                            }
                        }
                    }
                    worksheet.Cells[$"I{row}"].Value = status;
                    worksheet.Cells[$"J{row}"].Value = item.Description;
                    worksheet.Cells[$"K{row}"].Value = item.Responsible_Id != null && item.Responsible_Id > 0 ? allUsers.FirstOrDefault(x => x.Id == item.Responsible_Id)?.Name : string.Empty;
                }

                for (int i = 1; i <= 12; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

    }
}

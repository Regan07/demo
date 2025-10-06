using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class LeadService : ILeadService
    {
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<Customer> _customerManipulations;
        private readonly IDBRepository<LeadContact> _leadContactRepository;
        private readonly IDBRepository<LeadAddress> _leadAddressRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<LeadStatus> _leadStatusRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<LeadHistory> _leadHistoryRepo;


        public LeadService(IDBRepository<Lead> leadRepository,
            IDBRepository<LeadContact> leadContactRepository,
            IDBRepository<Customer> customerManipulations,
            IDBRepository<User> userRepository,
            IDBRepository<LeadStatus> leadStatusRepository,
            IDBRepository<LeadAddress> leadAddressRepository,
            IAuthServices authServices,
            IDBRepository<LeadHistory> leadHistoryRepo)
        {
            _leadRepository = leadRepository;
            _leadContactRepository = leadContactRepository;
            _leadAddressRepository = leadAddressRepository;
            _userRepository = userRepository;
            _leadStatusRepository = leadStatusRepository;
            _customerManipulations = customerManipulations;
            _authServices = authServices;
            _leadHistoryRepo = leadHistoryRepo;
        }

        public async Task<bool> IsCustomerNameExists(int id, string name)
        {
            if (string.IsNullOrEmpty(name)) return false;

            var doesCustomerHaveSamename = await _customerManipulations.GetSingle(x => x.Id != id && x.Name == name);
            var doesLeadHaveSamename = await _leadRepository.GetSingle(x => x.Id != id && x.Name == name);
            return (doesCustomerHaveSamename != null || doesLeadHaveSamename != null);
        }

        public async Task<string> ExportLeads(List<LeadPaginationModel> leads)
        {
            var allLeadContacts = await _leadContactRepository.GetAllWithProjection<DTO_LeadContactSimplifiedModelWithMainContact>();
            var allLeadStatus = await _leadStatusRepository.GetAll();
            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Lead_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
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
                worksheet.Cells[$"B{row}"].Value = "Orgnr";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Kommentar";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Firmanavn";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Telefon";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "E-post";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Kontaktperson firstname";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Kontaktperson lastname";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Kontaktperson email";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Kontaktperson phone";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Responsible";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = "Status";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = "Antall ansatte";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"N{row}"].Value = "Selskaps form";
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"O{row}"].Value = "Address";
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"P{row}"].Value = "Post";
                worksheet.Cells[$"P{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Q{row}"].Value = "City";
                worksheet.Cells[$"Q{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"R{row}"].Value = "Bransjekode";
                worksheet.Cells[$"R{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"S{row}"].Value = "bransjeteks";
                worksheet.Cells[$"S{row}"].Style.Font.Bold = true;

                foreach (var item in leads)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.OrganizationNumber;
                    worksheet.Cells[$"C{row}"].Value = item.Description;
                    worksheet.Cells[$"D{row}"].Value = item.Name;
                    worksheet.Cells[$"E{row}"].Value = item.Phone;
                    worksheet.Cells[$"F{row}"].Value = item.Email;

                    var contactObj = allLeadContacts.FirstOrDefault(x => x.LeadId == item.Id && x.IsMain);
                    worksheet.Cells[$"G{row}"].Value = contactObj != null ? contactObj.FirstName : string.Empty;
                    worksheet.Cells[$"H{row}"].Value = contactObj != null ? contactObj.LastName : string.Empty;
                    worksheet.Cells[$"I{row}"].Value = contactObj != null ? contactObj.Email : string.Empty;
                    worksheet.Cells[$"J{row}"].Value = contactObj != null ? contactObj.MobilePhone : string.Empty;
                    
                    string responsibleName = string.Empty;
                    if (item.Responsible != null && item.Responsible > 0)
                    {
                        responsibleName = allUsers.FirstOrDefault(x => x.Id == item.Responsible)?.Name;
                    }
                    worksheet.Cells[$"K{row}"].Value = responsibleName ?? string.Empty;

                    string statusName = string.Empty;
                    if (item.Status != null && item.Status > 0)
                    {
                        statusName = allLeadStatus.FirstOrDefault(x => x.Id == item.Status)?.Name;
                    }
                    worksheet.Cells[$"L{row}"].Value = statusName ?? string.Empty;

                    worksheet.Cells[$"M{row}"].Value = item.NoOfEmployees;
                    worksheet.Cells[$"N{row}"].Value = item.CompanyFrom;
                    worksheet.Cells[$"O{row}"].Value = item.Address;
                    worksheet.Cells[$"P{row}"].Value = item.PostCode;
                    worksheet.Cells[$"Q{row}"].Value = item.City;
                    worksheet.Cells[$"R{row}"].Value = item.IndustryCode;
                    worksheet.Cells[$"S{row}"].Value = item.IndustryText;
                }

                for (int i = 1; i <= 19; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<Dictionary<string, List<string>>> ImportLeads(string filePath, bool importOnlyNew)
        {
            Dictionary<string, List<string>> keyValues = new Dictionary<string, List<string>>();
            List<string> duplicatedNames = new List<string>();

            var leads = await ExtractDataFromXlsx(filePath);

            var duplicatedItem = leads
                    .GroupBy(x => x.Name)
                    .Where(x => x.Count() > 1)
                    .Select(x => x.First());

            if (duplicatedItem != null && duplicatedItem.Any())
            {
                // items with duplciate names!
                duplicatedNames.AddRange(duplicatedItem.Select(x => x.Name));
                keyValues.Add(Constants.LEAD_IMPORT_DUPLICATES_IN_EXCEL, duplicatedNames);
            } else
            {
                var existingLeads = await _leadRepository.GetAll();
                var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var allLeadContacts = await _leadContactRepository.GetAll();
                duplicatedNames = await importLeads(leads, existingLeads, allCustomers, allLeadContacts, importOnlyNew);
                keyValues.Add(Constants.LEAD_IMPORT_DUPLICATES_FROM_SYSTEM, duplicatedNames);
            }
            return keyValues;
        }

        private async Task<List<LeadImport>> ExtractDataFromXlsx(string filePath)
        {
            List<LeadImport> models = new List<LeadImport>();
            var allLeadContacts = await _leadContactRepository.GetAllWithProjection<DTO_LeadContactSimplifiedModel>();
            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var allLeadStatus = await _leadStatusRepository.GetAll();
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
                    string name = cells[$"D{row}"].Text; // LeadName
                    if (!string.IsNullOrEmpty(name))
                    {
                        LeadImport model = new LeadImport();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);
                        model.OrganizationNumber = cells[$"B{row}"].Text;
                        model.Description = cells[$"C{row}"].Text;
                        model.Name = cells[$"D{row}"].Text;
                        model.Phone = cells[$"E{row}"].Text;
                        model.Email = cells[$"F{row}"].Text;

                        // Contact
                        model.ContactFirstName = cells[$"G{row}"].Text;
                        model.ContactLastName = cells[$"H{row}"].Text;
                        model.ContactEmail = cells[$"I{row}"].Text;
                        model.ContactPhone = cells[$"J{row}"].Text;

                        // Responsible
                        var responsible = cells[$"K{row}"].Text;
                        if (!string.IsNullOrEmpty(responsible))
                        {
                            model.Responsible = allUsers.FirstOrDefault(x => x.Name == responsible)?.Id;
                        }

                        // Status
                        var status = cells[$"L{row}"].Text;
                        if (!string.IsNullOrEmpty(status))
                        {
                            model.Status = allLeadStatus.FirstOrDefault(x => x.Name == status)?.Id;
                        }

                        model.NoOfEmployees = CommonHelper.ParseStringToInt(cells[$"M{row}"].Text);
                        model.CompanyFrom = cells[$"N{row}"].Text;
                        model.Address = cells[$"O{row}"].Text;
                        model.PostCode = cells[$"P{row}"].Text;
                        model.City = cells[$"Q{row}"].Text;
                        model.IndustryCode = cells[$"R{row}"].Text;
                        model.IndustryText = cells[$"S{row}"].Text;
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

        private async Task<List<string>> importLeads(List<LeadImport> leads, 
            IEnumerable<Lead> existingLeads,
            IEnumerable<DTO_CustomerSimplifiedModel> allCustomers, 
            IEnumerable<LeadContact> allLeadContacts,
            bool importOnlyNew)
        {
            var skippedDuplicates = new List<string>();
            foreach (var item in leads)
            {
                try
                {
                    string leadName = item.Name.Trim();
                    var isCustomerExists = allCustomers.FirstOrDefault(x => x.Name == leadName);
                    if (isCustomerExists != null)
                    {
                        skippedDuplicates.Add(leadName);
                        continue;
                    }

                    // Check for existing by the ID and as well as by the Name!
                    var isLeadExists = existingLeads.FirstOrDefault(x => x.Name == leadName);
                    if (isLeadExists != null)
                    {
                        skippedDuplicates.Add(leadName);
                        continue;
                    }

                    // Check for existing by the ID and as well as by the Name!
                    var existingObj = existingLeads.FirstOrDefault(x => x.Id == item.Id);

                    // if (importOnlyNew && existingObj != null) continue; // Skip this existing lead when importing only new!

                    existingObj ??= new Lead();

                    existingObj.Name = leadName;
                    existingObj.OrganizationNumber = item.OrganizationNumber;
                    existingObj.Description = item.Description;
                    if (string.IsNullOrEmpty(existingObj.Phone_Dialcode))
                    {
                        existingObj.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                    }
                    existingObj.Phone = item.Phone;
                    existingObj.Email = item.Email;
                    existingObj.Responsible = item.Responsible;
                    existingObj.Status = item.Status;
                    existingObj.NoOfEmployees = item.NoOfEmployees;
                    existingObj.CompanyFrom = item.CompanyFrom;
                    existingObj.Address = item.Address;
                    existingObj.PostCode = item.PostCode;
                    existingObj.City = item.City;
                    existingObj.IndustryCode = item.IndustryCode;
                    existingObj.IndustryText = item.IndustryText;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _leadRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _leadRepository.Update(existingObj);
                    }

                    if (!string.IsNullOrEmpty(item.ContactFirstName))
                    {
                         var leadContact= await _leadContactRepository.GetSingle(x => x.FirstName == item.ContactFirstName && x.LastName == item.ContactLastName && x.Email == item.ContactEmail && x.LeadId == existingObj.Id);

                         leadContact ??= new LeadContact();
                         leadContact.FirstName = item.ContactFirstName;
                         leadContact.LastName = item.ContactLastName;
                         leadContact.Email = item.ContactEmail;
                         leadContact.MobilePhone = item.ContactPhone;
                         leadContact.LeadId = existingObj.Id;
                         leadContact.IsMain = true;

                         if (leadContact.Id == 0)
                         {
                            leadContact = await _leadContactRepository.Add(leadContact);
                         } else
                         {
                            leadContact = await _leadContactRepository.Update(leadContact);
                         }

                        var leadContacts = allLeadContacts.Where(x => x.LeadId == existingObj.Id && x.IsMain);
                        foreach (var contact in leadContacts)
                        {
                            if (contact.Id != leadContact.Id)
                            {
                                var param = new Dictionary<string, object>
                                {
                                    { nameof(contact.IsMain).ToLower(), false }
                                };
                                await _leadContactRepository.Update(contact, param);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return skippedDuplicates;
        }

        public async Task<string> ExportDuplicateRecordNamesAsExcel(string fileName, List<string> names)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"{fileName}_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                var columnIndex = 0;

                row++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Name";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;


                foreach (var record in names)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record;
                }


                for (int i = 1; i <= 2; i++)
                {
                    worksheet.Column(i).Width = 30;
                }

                package.Save(); //Save the workbook.
            }

            return filePath;
        }

        public async Task<bool> AddHistoryAsync(Lead newObj, Lead obj, string action = "")
        {
            if (isStatusChanged(newObj, obj))
            {
                // Status is changed add History!
                LeadHistory leadHistory = new LeadHistory();
                leadHistory.LeadId = newObj.Id;
                leadHistory.OldStatus = obj.Status;
                leadHistory.NewStatus = newObj.Status;
                leadHistory.CreatedOn = DateTime.Now;
                leadHistory.Comments = string.IsNullOrEmpty(action) ? "Updated!" : action;
                leadHistory.Type = Constants.LEAD_STATUS_CHANGED;
                leadHistory.CreatedBy = _authServices.GetUserId();
                await _leadHistoryRepo.Add(leadHistory);
            }
            return true;
        }

        public async Task CreateMainAddress(Lead leadObj)
        {
            if (!string.IsNullOrEmpty(leadObj.Address))
            {
                //need to add main address
                LeadAddress leadAddress = new LeadAddress();
                leadAddress.Address1 = leadObj.Address;
                leadAddress.PostCode = leadObj.PostCode;
                leadAddress.City = leadObj.City;
                leadAddress.IsMain = true;
                leadAddress.IsDefault = true;
                leadAddress.Lead_Id = leadObj.Id;
                leadAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                await _leadAddressRepository.Add(leadAddress);
            }
        }
        private bool isStatusChanged<T>(T model1, T model2)
        {
            Type type = typeof(T);
            PropertyInfo[] properties = Avalia.Urdal.DAL.Infrastructure.TypeMetadataCache.GetProperties(type);

            foreach (PropertyInfo property in properties)
            {
                Lead toBeUpdated = (Lead)(object)model2;
                if (property.Name == "Status")
                {
                    Lead savedModel = (Lead)(object)model1;
                    return savedModel.Status != toBeUpdated.Status;
                }
            }
            return false;
        }
    }
}

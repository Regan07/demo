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
        private readonly IDBRepository<LeadSecondaryStatus> _leadSecondaryStatusRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<LeadHistory> _leadHistoryRepo;
        private readonly IDBRepository<Translation> _translationRepo;


        public LeadService(IDBRepository<Lead> leadRepository,
            IDBRepository<LeadContact> leadContactRepository,
            IDBRepository<Customer> customerManipulations,
            IDBRepository<User> userRepository,
            IDBRepository<LeadStatus> leadStatusRepository,
            IDBRepository<LeadAddress> leadAddressRepository,
            IDBRepository<LeadSecondaryStatus> leadSecondaryStatusRepository,
            IAuthServices authServices,
            IDBRepository<LeadHistory> leadHistoryRepo,
            IDBRepository<Translation> translationRepo)
        {
            _leadRepository = leadRepository;
            _leadContactRepository = leadContactRepository;
            _leadAddressRepository = leadAddressRepository;
            _userRepository = userRepository;
            _leadSecondaryStatusRepository = leadSecondaryStatusRepository;
            _leadStatusRepository = leadStatusRepository;
            _customerManipulations = customerManipulations;
            _authServices = authServices;
            _leadHistoryRepo = leadHistoryRepo;
            _translationRepo = translationRepo;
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
            var allLeadSecStatus = await _leadStatusRepository.GetAll();
            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var translations = await _translationRepo.GetAll();
            var allSecondayStatus = await _leadSecondaryStatusRepository.GetAll();

            var lang = _authServices.GetSystemLang();

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Lead_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                int columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.description", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Firmanavn";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Kontaktperson firstname";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Kontaktperson lastname";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Kontaktperson email";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Kontaktperson phone";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.primaryResponsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Status";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.noOfEmp", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.companyFrom", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.address", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.zip", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.city", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.industryCode", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.industryText", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.secondaryResponsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.secondaryStatus", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                foreach (var item in leads)
                {
                    row++;
                    columnIndex = 0;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Id; // A
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrganizationNumber; // B
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Description; // C
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Name; // D
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Phone; // E
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Email; // F
                    columnIndex++;

                    var contactObj = allLeadContacts.FirstOrDefault(x => x.LeadId == item.Id && x.IsMain);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = contactObj != null ? contactObj.FirstName : string.Empty; // G
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = contactObj != null ? contactObj.LastName : string.Empty; // H
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = contactObj != null ? contactObj.Email : string.Empty; // I
                    columnIndex++;


                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = contactObj != null ? contactObj.MobilePhone : string.Empty; // J
                    columnIndex++;

                    string responsibleName = string.Empty;
                    if (item.Responsible != null && item.Responsible > 0)
                    {
                        responsibleName = allUsers.FirstOrDefault(x => x.Id == item.Responsible)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = responsibleName ?? string.Empty; // K
                    columnIndex++;

                    string statusName = string.Empty;
                    if (item.Status != null && item.Status > 0)
                    {
                        statusName = allLeadStatus.FirstOrDefault(x => x.Id == item.Status)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = statusName ?? string.Empty; // L
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.NoOfEmployees; // M
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CompanyFrom; // N
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Address ?? string.Empty; // O
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.PostCode ?? string.Empty; // P
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.City ?? string.Empty; // Q
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.IndustryCode ?? string.Empty; // R
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.IndustryText ?? string.Empty; // S
                    columnIndex++;


                    string secondaryResponsibleName = string.Empty;
                    if (item.SecondaryResponsibleId != null && item.SecondaryResponsibleId > 0)
                    {
                        secondaryResponsibleName = allUsers.FirstOrDefault(x => x.Id == item.SecondaryResponsibleId)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = secondaryResponsibleName ?? string.Empty;
                    columnIndex++;

                    string secondaryStatusName = string.Empty;
                    if (item.SecondaryStatus != null && item.SecondaryStatus > 0)
                    {
                        secondaryStatusName = allSecondayStatus.FirstOrDefault(x => x.Id == item.SecondaryStatus)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = secondaryStatusName ?? string.Empty;
                    columnIndex++;
                }

                for (int i = 1; i <= columnIndex; i++)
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
            var allLeadSecondaryStatus = await _leadSecondaryStatusRepository.GetAll();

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
                        
                        // Responsible
                        var secondaryResponsibleName = cells[$"T{row}"].Text;
                        if (!string.IsNullOrEmpty(secondaryResponsibleName))
                        {
                            model.SecondaryResponsibleId = allUsers.FirstOrDefault(x => x.Name == secondaryResponsibleName)?.Id;
                        }

                        // Status
                        var secondaryStatusName = cells[$"U{row}"].Text;
                        if (!string.IsNullOrEmpty(secondaryStatusName))
                        {
                            model.SecondaryStatus = allLeadSecondaryStatus.FirstOrDefault(x => x.Name == secondaryStatusName)?.Id;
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

                    existingObj.SecondaryResponsibleId = item.SecondaryResponsibleId;
                    existingObj.SecondaryStatus = item.SecondaryStatus;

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
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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

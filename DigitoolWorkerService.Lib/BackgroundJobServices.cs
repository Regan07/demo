using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Avalia.Urdal.API.Services;
using System.Threading;
using System.Threading.Tasks;
using Shark.PdfConvert;
using DigitoolService.Lib.Services;
using System.Security.Cryptography.Xml;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class BackgroundJobServices : IBackgroundJobServices
    {
        private readonly IConfiguration _configuration;
        public BackgroundJobServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ExecuteBackgroundJobs(Tenant tenant)
        {                         
            try
            {
                DBRepository<BackgroundJob> backgroundJobRepository = new DBRepository<BackgroundJob>(_configuration, tenant);
                var activeJobs = backgroundJobRepository.GetMultiple(x => x.Status == Constants.BG_JOB_STATUS_NEW || x.Status == Constants.BG_JOB_STATUS_INPROGRESS);

                if (activeJobs != null && activeJobs.Count > 0)
                {
                    DBRepository<SharePointSetting> sharePointSettingRepo = new DBRepository<SharePointSetting>(_configuration, tenant);
                    DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);

                    var allUsers = userRepo.GetAll();
                    var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);

                    Log.Info($"tenant: {tenant.Domain}, ExecuteBackgroundJobs() - {activeJobs.Count} active jobs found!");
                    foreach (var job in activeJobs)
                    {
                        if (job.Status == Constants.BG_JOB_STATUS_NEW)
                        {
                            job.StartedAt = DateTime.Now;
                            job.Status = Constants.BG_JOB_STATUS_INPROGRESS;
                            backgroundJobRepository.Update(job);
                        }

                        string userName = string.Empty;

                        if (job.CreatedBy != null && job.CreatedBy > 0)
                        {
                            var user = allUsers.FirstOrDefault(x => x.Id == (job.CreatedBy ?? 0));
                            if (user != null)
                            {
                                userName = user.UserName;
                            }
                        }


                        Log.Info($"job {job.Id}: {job.Action} started");
                        switch (job.Action)
                        {
                            case Constants.BG_JOB_ACTION_BULK_DOC_META_UPDATE:
                                {
                                    var model = JsonConvert.DeserializeObject<BackgroundJobBulkDocMetaUpdateModel>(job.Model);

                                    if (model.Items != null && model.Items.Any() && !string.IsNullOrEmpty(model.Properties))
                                    {
                                        if (setting.EnablePropertyUpdateOnDoc != null && (bool)setting.EnablePropertyUpdateOnDoc)
                                        {

                                            SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);
                                            var sharePointFields = sharePointGraphServices.GetSelectedFields().Result;

                                            // prepare sharepoint properties
                                            var parameters = new List<SharePointPropertySaveModel>();
                                            var documentMetaUpdateModel = new SharePointUpdateMetaDataModel() { properties = model.Properties };
                                            if (!string.IsNullOrEmpty(documentMetaUpdateModel.properties))
                                            {
                                                parameters = JsonConvert.DeserializeObject<List<SharePointPropertySaveModel>>(documentMetaUpdateModel.properties);
                                            }
                                            Dictionary<string, object> properties = prepareSharePointProperties(setting, parameters);


                                            foreach (var item in model.Items)
                                            {
                                                if (item.Status != Constants.BG_JOB_STATUS_COMPLETED)
                                                {
                                                    Log.Info($"going to update meta data for {item.Status}");
                                                    var itemUpdated = UpdateDocMeta(tenant, userName, item, properties, sharePointFields, setting).Result;
                                                    item.Status = itemUpdated.Status;
                                                    item.FileName = itemUpdated.FileName;

                                                    // update each documents progress
                                                    job.Model = JsonConvert.SerializeObject(model);
                                                    backgroundJobRepository.Update(job);

                                                    Thread.Sleep(5000);//sleep for 5 secs
                                                }
                                            }
                                        }
                                    }

                                    if (model.Items != null && model.Items.Any())
                                    {
                                        if (model.Items.All(x => x.Status != Constants.BG_JOB_STATUS_COMPLETED))
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_FAILED;
                                        } 
                                        else if (model.Items.Any(x => x.Status != Constants.BG_JOB_STATUS_COMPLETED))
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_PARTIALLY_COMPLETED;
                                        }
                                        else
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_COMPLETED;
                                        }
                                    }

                                    job.CompletedAt = DateTime.Now;
                                    backgroundJobRepository.Update(job);

                                }
                                break;
                            case Constants.BG_JOB_ACTION_BULK_DOC_HEADER_FOOTER_UPDATE:
                                {
                                    var model = JsonConvert.DeserializeObject<BackgroundJobBulkDocHFUpdateModel>(job.Model);
                                    if (model.Items != null && model.Items.Any() && !string.IsNullOrEmpty(model.TemplateId))
                                    {
                                        SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);
                                        var templateFileName = sharePointGraphServices.GetFilePath(model.TemplateId).Result;

                                        if (!string.IsNullOrEmpty(templateFileName))
                                        {
                                            string[] docs = new string[] { ".doc", ".docx" };
                                            if (docs.Contains(Path.GetExtension(templateFileName)))
                                            {
                                                string templateFilePath = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());
                                                templateFilePath = sharePointGraphServices.DownloadFile(model.TemplateId, templateFilePath).Result;


                                                var parameters = new List<SharePointPropertySaveModel>();
                                                Dictionary<string, object> properties = prepareSharePointProperties(setting, parameters);

                                                foreach (var item in model.Items)
                                                {
                                                    if (item.Status != Constants.BG_JOB_STATUS_COMPLETED)
                                                    {
                                                        var itemUpdated = UpdateDocHeaderFooterFromTemplate(tenant, userName, item, templateFilePath, properties).Result;
                                                        item.Status = itemUpdated.Status;
                                                        item.FileName = itemUpdated.FileName;

                                                        // update each documents progress
                                                        job.Model = JsonConvert.SerializeObject(model);
                                                        backgroundJobRepository.Update(job);

                                                        Thread.Sleep(5000);//sleep for 5 secs
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    if (model.Items != null && model.Items.Any())
                                    {
                                        if (model.Items.All(x => x.Status != Constants.BG_JOB_STATUS_COMPLETED))
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_FAILED;
                                        }
                                        else if (model.Items.Any(x => x.Status != Constants.BG_JOB_STATUS_COMPLETED))
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_PARTIALLY_COMPLETED;
                                        }
                                        else
                                        {
                                            job.Status = Constants.BG_JOB_STATUS_COMPLETED;
                                        }
                                    }

                                    job.CompletedAt = DateTime.Now;
                                    backgroundJobRepository.Update(job);
                                }
                                break;
                            case Constants.BG_JOB_ACTION_EXPENSE_REPORT_SHARE:
                                {
                                    try
                                    {
                                        var resp = createExpenseReportPdfAndSend(tenant, job).Result;
                                        job.Status = Constants.BG_JOB_STATUS_COMPLETED;
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("BG_JOB_ACTION_EXPENSE_REPORT_SHARE  --> " + ex.ToString());
                                        job.Status = Constants.BG_JOB_STATUS_FAILED;
                                        job.ErrorMessage = ex.ToString();
                                    }

                                    job.CompletedAt = DateTime.Now;
                                    backgroundJobRepository.Update(job);
                                }
                                break;
                            case Constants.BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS:
                                {
                                    var model = JsonConvert.DeserializeObject<BackgroundJobSharepointFolderDocsSyncModel>(job.Model);
                                    SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);
                                    if (model.Source != null && model.Source.Folder != null)
                                    {
                                        var sourceFolderItems = sharePointGraphServices.ReadAllItemsFromRootFolder(model.Source.Folder.Id).Result;
                                       // Log.Info("sourcefolderitems : " + JsonConvert.SerializeObject(sourceFolderItems));
                                        var sourceFolderDocs = sourceFolderItems
                                                            .Where(x => x.Is_Document) // filter documents only
                                                            .GroupBy(item => item.Name)    // Group items by name
                                                            .Select(group => group.First()) // Select the first item from each group
                                                            .ToList();
                                        if (sourceFolderDocs != null && sourceFolderDocs.Any())
                                        {
                                            var targetFolderItems = sharePointGraphServices.ReadAllItemsFromRootFolder(model.Target.Folder.Id).Result;
                                           // Log.Info("targetFolderItems : "+ JsonConvert.SerializeObject(targetFolderItems));
                                            var targetFolderDocs = targetFolderItems.Where(x => x.Is_Document).ToList();
                                            if (targetFolderDocs != null && targetFolderDocs.Any())
                                            {
                                                foreach (var sourceItem in sourceFolderDocs)
                                                {
                                                    var sameNamedFilesOnTarget = targetFolderDocs.Where(x => x.Name == sourceItem.Name);
                                                    if (sameNamedFilesOnTarget != null && sameNamedFilesOnTarget.Any())
                                                    {
                                                        foreach (var targetItem in sameNamedFilesOnTarget)
                                                        {
                                                            try
                                                            {
                                                                sharePointGraphServices.CopyFile(sourceItem.Id, targetItem.ParentFolderId, true).Wait();
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                Log.Error("BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS() + " + ex.ToString());
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Log.Warn("BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS() - No Doc is found in the TARGET folder!");
                                            }
                                        }
                                        else
                                        {
                                            Log.Warn("BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS() - No Doc is found in the source folder!");
                                        }
                                    }
                                    else
                                    {
                                        Log.Warn("BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS() - No source folder is found!");
                                    }
                                    job.Status = Constants.BG_JOB_STATUS_COMPLETED;
                                    job.CompletedAt = DateTime.Now;
                                    backgroundJobRepository.Update(job);
                                }
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Info("ExecuteBackgroundJobs() - " + ex.ToString());
            }
        }

        private async Task<bool> createExpenseReportPdfAndSend(Tenant tenant, BackgroundJob job)
        {
            DBRepository<User> userRepo = new DBRepository<User>(_configuration, tenant);
            var user = userRepo.GetById(job.CreatedBy ?? 0);

            if (user != null)
            {
                var model = JsonConvert.DeserializeObject<ExpensesReportShareModel>(job.Model);

                SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                var smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration(tenant);

                string tempDir = CommonHelper.GetTempFolderPath();
                var records = getExpensesForReport(tenant, model.Ids);
                records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();

                string reportTempDir = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());

                string fileName = $"{model.HtmlContentModel.VisibleFileName}.pdf";
                string filePath = Path.Combine(reportTempDir, fileName);

                string htmlContent = CommonHelper.Base64Decode(model.HtmlContentModel.Content);

                var attachmentSection = await constructReceiptSection(tenant, user.UserName, records, reportTempDir);

                htmlContent = htmlContent.Replace("{{attachments_section}}", attachmentSection.HtmlContent);

                if (!Directory.Exists(reportTempDir))
                {
                    Directory.CreateDirectory(reportTempDir);
                }

                PdfConvert.Convert(new PdfConversionSettings
                {
                    Title = $"Rapport Utlegg",
                    Content = htmlContent,
                    OutputPath = filePath,
                    PdfToolPath = _configuration["WkHtmlExePath"],
                    PageHeaderHtml = string.Empty,
                    PageFooterHtml = string.Empty
                });

                PdfMergerServices mergerServices = new PdfMergerServices(_configuration);
                reportTempDir = reportTempDir + "\\";
                var outputFile = mergerServices.MergeDocuments(reportTempDir, fileName);


                string body = getFileShareMailTemplate($"Hi {user.Name}, <br/> Please find attached the expense report generated on {job.CreatedAt.Value.ToString("dd.MM.yyyy HH:mm")}");
                string subject = "Rapport Utlegg";

                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(outputFile);
                attachment.PhysicalPath = outputFile;

                string toaddress = user.Email;
                if (string.IsNullOrEmpty(toaddress) || string.IsNullOrWhiteSpace(toaddress))
                {
                    toaddress = user.UserName;
                }
                
                MailSender.SendMailAsync(smtpConfiguration, smtpConfiguration.From, new List<string>() { toaddress }, null, null, subject, body, new List<AttachmentModel>() { attachment });
            }
            return true;
        }

        private List<ExpensesReportResult> getExpensesForReport(Tenant tenant, List<int> ids)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            DBRepository<Expense> expenseRepo = new DBRepository<Expense>(_configuration, tenant);
            DBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, tenant);

            List<Expense> getAllExpenses = new List<Expense>();
            List<ExpenseItem> allExpenseItems = new List<ExpenseItem>();

            if (ids != null && ids.Any())
            {
                getAllExpenses = expenseRepo.GetMultiple(x => ids.Contains(x.Id));

                var expenseIds = getAllExpenses.Select(x => x.Id).ToList();
                allExpenseItems = expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

                if (getAllExpenses != null && getAllExpenses.Any())
                {
                    foreach (var expense in getAllExpenses)
                    {
                        ExpensesReportResult reportItem = new ExpensesReportResult();
                        reportItem.Id = expense.Id;
                        reportItem.Sharepoint_Id = expense.Sharepoint_Id;
                        reportItem.Title = expense.Title;
                        reportItem.Project_Id = expense.Project_Id ?? 0;
                        reportItem.Order_Id = expense.Order_Id;
                        reportItem.CreatedBy = expense.CreatedBy ?? 0;
                        reportItem.PaidWith = expense.PaidWith;
                        reportItem.ReceiptLink = expense.Sharepoint_Link;
                        reportItem.Date = expense.Date;
                        reportItem.TotalPrice = 0;

                        var expenseItems = allExpenseItems.Where(x => x.Expense_Id == expense.Id);
                        // atleast one expense must be there
                        if (expenseItems != null && expenseItems.Count() > 0)
                        {
                            reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                            results.Add(reportItem);
                        }

                    }
                }

            }

            return results;
            
            //else
            //{

            //    // this will work only which are the reports are created before 16-11-2023
            //    getAllExpenses = expenseRepo.GetAll();

            //    if (request != null)
            //    {
            //        if (request.StartDate != null)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.Date != null && x.Date >= request.StartDate);
            //        }
            //        if (request.EndDate != null)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.Date != null && x.Date <= request.EndDate);
            //        }

            //        if (request.Employees != null && request.Employees.Count() > 0)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.CreatedBy != null && request.Employees.Contains((int)x.CreatedBy));
            //        }

            //        if (request.Projects != null && request.Projects.Count() > 0)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.Project_Id != null && x.Project_Id > 0 && request.Projects.Contains((int)x.Project_Id));
            //        }

            //        if (request.Order_Id != null && request.Order_Id != 0)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.Order_Id != 0 && x.Order_Id == request.Order_Id);
            //        }

            //        if (request.ExpensePaymentTypeId != null && request.ExpensePaymentTypeId != 0)
            //        {
            //            getAllExpenses = getAllExpenses.FindAll(x => x.ExpensePaymentTypeId != 0 && x.ExpensePaymentTypeId == request.ExpensePaymentTypeId);
            //        }

            //        var expenseIds = getAllExpenses.Select(x => x.Id).ToList();
            //        allExpenseItems = expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

            //        if (request.SaleAccountId != null && request.SaleAccountId > 0)
            //        {
            //            allExpenseItems = allExpenseItems.FindAll(x => x.SalesAccountId == request.SaleAccountId);
            //        }

            //    }
            //}



        }

        private async Task<ExpensesAttachementSection> constructReceiptSection(Tenant tenant, string userName, List<ExpensesReportResult> expenses, string reportTempDir)
        {
            string attachmentSection = string.Empty;
            var pdfFilePaths = new List<string>();
            var result = new ExpensesAttachementSection() { 
                HtmlContent = string.Empty,
                PdfAttachments = new List<string>()
            };


            if (expenses != null && expenses.Count > 0)
            {
                SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);
                int receiptIndex = 1;
                for (int i = 0; i < expenses.Count; i++)
                {
                    try
                    {
                        var attachmentPath = await sharePointGraphServices.DownloadFile(expenses[i].Sharepoint_Id, reportTempDir);
                        if (File.Exists(attachmentPath))
                        {
                            if (Path.GetExtension(attachmentPath) == ".pdf")
                            {
                                result.PdfAttachments.Add(attachmentPath);
                            } else
                            {
                                attachmentSection = attachmentSection + getHtmlForReceipt(expenses[i], attachmentPath, receiptIndex);

                                try
                                {
                                    File.Delete(attachmentPath);
                                } catch (Exception ex)
                                {

                                }
                            }
                            receiptIndex++;
                        }
                    } catch (Exception ex)
                    {
                        Log.Info("constructReceiptSection () - DownloadFile()" + ex.ToString());
                    }
                }
                attachmentSection = $"<div class='container' style='page-break-before: always;'>{attachmentSection}</div>";
            }

            result.HtmlContent = attachmentSection;
            return result;
        }

        private string getHtmlForReceipt(ExpensesReportResult expense, string attachmentPath, int receiptIndex)
        {
            string pageBreakStyle = receiptIndex % 2 == 0 ? "page-break-after: always;" : "";
            ImageFilesHelper.CompressImageByHeight(attachmentPath, 1000, 50L);

            string base64 = $"data:image/jpg;base64,{ImageFilesHelper.ImageToBase64(attachmentPath)}";
            string htmlContent = $"<div class='row mb1 custom-border' style='margin-right: 7px; margin-left: 7px;{pageBreakStyle}'>"
                    + @"<div class='col-xs-8 img-row-custom-height' style='page-break-inside: avoid;'>"
                         + @"<div style = 'background-image: url(""" + base64 + @""")' class='my-1 img-responsive img-custom-styles'></div></div>"
                         + $"<div class='col-xs-4 mt-20'>"
                          + $"  <p> Title: <strong>{expense.Title}</ strong > </p> "
                          + $"  <p> Date: <strong>{expense.Date.Value.ToString("dd.MM.yyyy")}</ strong > </p>"
                      + @"</div> </div>";

            return htmlContent;
        }

        public async Task<BackgroundJobDocItem> UpdateDocMeta(Tenant tenant, string userName, BackgroundJobDocItem item,
                                                                Dictionary<string, object> properties, List<SharePointField> sharePointFields, SharePointSetting setting)
        {
            try
            {
                SpireDocServices spireDocServices = new SpireDocServices();
                SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);

                var fileName = await sharePointGraphServices.GetFilePath(item.SharepointId);
                item.FileName = Path.GetFileName(fileName);
                string[] docs = new string[] { ".doc", ".docx" };

                if (docs.Contains(Path.GetExtension(fileName)))
                {
                    Log.Info("doc contains called");

                    //need to update the document with properties
                    item.Status = Constants.BG_JOB_STATUS_FAILED;
                    string tempPath = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());
                    string filePath = string.Empty;
                    try
                    {
                        filePath = await sharePointGraphServices.DownloadFile(item.SharepointId, tempPath);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("UpdateDocMeta() - DownloadFile()" + ex.ToString());
                    }
                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        spireDocServices.UpdateDocumentWithValues(filePath, properties, sharePointFields);
                        try
                        {
                            await sharePointGraphServices.UploadFileVersion(item.SharepointId, filePath, properties);
                            item.Status = Constants.BG_JOB_STATUS_COMPLETED;
                        }
                        catch (Exception ex)
                        {
                            Log.Error("UpdateDocMeta() - UploadFileVersion()" + ex.ToString());
                        }
                    }
                }
                else
                {
                    //need to update the document with properties
                    item.Status = Constants.BG_JOB_STATUS_FAILED;
                }

            }
            catch(Exception ex)
            {
                Log.Error("UpdateDocMeta() - " + ex.ToString());
            }

            return item;
        }

        private async Task<BackgroundJobDocItem> UpdateDocHeaderFooterFromTemplate(Tenant tenant, string userName, BackgroundJobDocItem item,
                                                                                        string TemplatePath, Dictionary<string, object> properties)
        {
            try
            {
                SpireDocServices spireDocServices = new SpireDocServices();
                SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(_configuration, tenant);

                var fileName = await sharePointGraphServices.GetFilePath(item.SharepointId);
                item.FileName = Path.GetFileName(fileName);
                string[] docs = new string[] { ".doc", ".docx" };

                if (docs.Contains(Path.GetExtension(fileName)))
                {
                    item.Status = Constants.BG_JOB_STATUS_FAILED;
                    string tempPath = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());
                    string filePath = string.Empty;

                    try
                    {
                        filePath = await sharePointGraphServices.DownloadFile(item.SharepointId, tempPath);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("UpdateDocHeaderFooterFromTemplate() - DownloadFile()" + ex.ToString());
                    }
                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        spireDocServices.ReplaceHeaderFooterFromAnotherDoc(TemplatePath, filePath);
                        try
                        {
                            await sharePointGraphServices.UploadFileVersion(item.SharepointId, filePath, properties);
                            item.Status = Constants.BG_JOB_STATUS_COMPLETED;
                        }
                        catch (Exception ex)
                        {
                            Log.Error("UpdateDocHeaderFooterFromTemplate() - UploadFileVersion()" + ex.ToString());
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                Log.Error("UpdateDocHeaderFooterFromTemplate() - " + ex.ToString());
            }

            return item;
        }

        private Dictionary<string, object> prepareSharePointProperties(SharePointSetting setting, List<SharePointPropertySaveModel> formProperties)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>();

            if (setting != null && !string.IsNullOrEmpty(setting.Properties))
            {
                List<string> sp_properties = JsonConvert.DeserializeObject<List<string>>(setting.Properties);

                if (sp_properties != null && sp_properties.Count > 0)
                {
                    foreach (var sp_prop in sp_properties)
                    {
                        var propObj = formProperties.FirstOrDefault(x => x.Name == sp_prop);
                        if (propObj != null)
                        {
                            properties.Add(propObj.Name, propObj.Value);
                        }
                    }
                }
            }
            return properties;
        }


        private string getFileShareMailTemplate (string content)
        {
            string companyInfo = @"<table width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""border:1px solid #e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding:33px; padding-top:10px; background-color:#f8f8f8"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                      style=""font-size:12px; line-height:16px"">
                                      <tbody>
                                        <tr>
                                          <td style=""padding-top:16px; font-size:10px; color:#6e6d6d"">
                                            <div style=""font-size:10px; color:#6e6d6d"">©Avalia 2023
                                                <br aria-hidden=""true"">
                                                <!-- Read our 
                                                <a href=""https://processdrive.com/privacy-policy"" target=""_blank"" rel=""noopener noreferrer""
                                                data-auth=""NotApplicable"" style=""text-decoration:underline; color:#6e6d6d""
                                                data-linkindex=""0"">privacy policy</a> -->
                                            </div>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>";

            string body = @"<div>
                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" align=""center"">
                      <tbody>
                        <tr>
                          <td style=""max-width:600px; border:solid; border-width:1px; border-color:#e6e6e6; border-radius:2px"">
                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" align=""center""
                              style=""background-color:#ffffff; object-fit:contain; max-width:600px; border-color:#e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding-left:22px; padding-top:24px; padding-right:32px"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" style=""min-width:150px"">
                                      <tbody>
                                        <tr>
                                          <td width=""14"" style=""width:14px""></td>
                                          <td width=""20"" style=""width:20px""></td>
                                          <td>
                                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                              style=""width:100%; max-width:500px; font-size:14px; font-style:normal; font-stretch:normal; letter-spacing:normal; font-stretch:normal; font-weight:normal"">
                                              <tbody>
                                                <tr>
                                                  <td width=""100%""
                                                    style=""width:100%; color:#5c5b5b; font-size:14px; font-weight:normal"">
                                                    <div
                                                      style=""text-decoration:none; max-width:100%; background-color:#f7f7f7; padding-top:12px; padding-left:19px; padding-right:33px; padding-bottom:16px; word-break:break-word; border-radius:4px"">
                                      
                                      
                                                      <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0""
                                                        style=""width:100%; margin:0 auto; max-width:640px; border:1px solid #c8c8c8; border-radius:8px; overflow:hidden; background-color:#ffffff"">
                                                        <tbody>
                                                          <tr>
                                                            <td colspan=""3"" align=""middle""
                                                              style=""padding-top:36px; padding-right:36px; padding-left:36px""><img
                                                                data-imagetype=""External""
                                                                src=""https://www.downloadclipart.net/large/share-png-file.png""
                                                                width=""40"" height=""auto""
                                                                style=""display:block; min-height:auto; min-width:auto""> </td>
                                                          </tr>
                                                          <tr>
                                                            <td colspan=""3"" align=""center""
                                                              style=""padding-top:20px; padding-right:36px; padding-left:36px; padding-bottom:36px"">
                                                              <h4
                                                                style=""color:#323130; line-height:32px; margin:0; max-width:400px; padding:0; text-align:center"">
                                                                " + content+ @"
                                                              </h4>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>
                                                    </div>
                                                  </td>
                                                </tr>
                                              </tbody>
                                            </table>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                                <tr>
                                  <td height=""22"" style=""height:22px""></td>
                                </tr>
                                <tr>
                                  <td height=""50"" style=""height:50px""></td>
                                </tr>
                              </tbody>
                            </table>
                             " + companyInfo+@"
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </div>";

            return body;
        }

    }
}

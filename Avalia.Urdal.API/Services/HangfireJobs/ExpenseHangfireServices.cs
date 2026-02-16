using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Hangfire;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DTO;
using Newtonsoft.Json;
using Shark.PdfConvert;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Avalia.Urdal.DTO.Enum;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ExpenseHangfireServices : IExpenseHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        private readonly IPdfMergerServices _pdfMergerServices;
        private readonly IMapper _mapper;

        public ExpenseHangfireServices(IConfiguration configuration,
                                       IDBBackgroundActionsManager backgroundActionsManager,
                                       IConnectionStringProvider connectionStringProvider,
                                       ISmtpConfiguration smtpConfiguration,
                                       ILoggerManager loggerManager,
                                       IGraphAPIConfiguration graphAPIConfiguration,
                                       IMapper mapper,
                                       IPdfMergerServices pdfMergerServices,
                                       ISecondarySharePointGraphServices secondarySharePointGraphServices)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
            _graphAPIConfiguration = graphAPIConfiguration;
            _mapper = mapper;
            _pdfMergerServices = pdfMergerServices;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
        }


        
        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task CreateExpenseReportPdfAndSend(string dbName, int userId, string lang, BackgroundJobExpensesReportShareModel model, MsgFileInfo message)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var user = await userRepo.GetById(userId);

                try
                {
                    if (user != null)
                    {

                        //add notification
                        await notificationSaverServices.AddNotification("Expense report preparation initialized", user.Id, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                        string tempDir = CommonHelper.GetTempFolderPath(tenant.Domain);
                        var records = await getExpensesForReport(tenant, model.Ids);
                        records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();

                        string reportTempDir = Path.Combine(CommonHelper.GetTempFolderPath(tenant.Domain), Guid.NewGuid().ToString());

                        if (!Directory.Exists(reportTempDir))
                        {
                            Directory.CreateDirectory(reportTempDir);
                        }

                        string fileName = $"{model.HtmlContentModel.VisibleFileName}.pdf";
                        string filePath = Path.Combine(reportTempDir, fileName);

                        string htmlContent = CommonHelper.Base64Decode(model.HtmlContentModel.Content);

                        var attachmentSection = await constructReceiptSection(tenant, user.UserName, records, reportTempDir);

                        htmlContent = htmlContent.Replace("{{attachments_section}}", attachmentSection.HtmlContent);

                        PdfConvert.Convert(new PdfConversionSettings
                        {
                            Title = $"Rapport Utlegg",
                            Content = htmlContent,
                            OutputPath = filePath,
                            PdfToolPath = _configuration["WkHtmlExePath"],
                            PageHeaderHtml = string.Empty,
                            PageFooterHtml = string.Empty
                        });

                        reportTempDir = reportTempDir + "\\";
                        var finalPdfFilePath = _pdfMergerServices.MergeDocuments(reportTempDir, fileName, tenant.Domain);


                        //string body = getFileShareMailTemplate($"Hi {user.Name}, <br/> Please find attached the expense report generated on {DateTime.Now.ToString("dd.MM.yyyy HH:mm")}");
                        //string subject = "Rapport Utlegg";
                        string body = getFileShareMailTemplate(message.Body);
                        string subject = message.Subject;

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                        //check if attachment size is too big to send on mail, if yes, store it on a temp path and add the attachment in the mail body
                        int maxAttachmentSizeMB = 5; // Default 5MB
                        long maxAttachmentSizeBytes = maxAttachmentSizeMB * 1024 * 1024;

                        // Check attachment size
                        FileInfo attachmentFileInfo = new FileInfo(finalPdfFilePath);
                        List<AttachmentModel> attachments = new List<AttachmentModel>();

                        string bodyContent = message.Body;
                        
                        if (attachmentFileInfo.Length > maxAttachmentSizeBytes)
                        {
                            try
                            {
                                IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                var translations = await translationRepo.GetAll();

                                IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _smtpConfiguration, _loggerManager, _backgroundActionsManager, _connectionStringProvider, tenant.Domain, tenant);

                                // string lang = "no";

                                // Example with Azure Blob Storage or similar cloud service
                                string cloudUrl = azureBlobServices.UploadFile(finalPdfFilePath, 14).Result;

                                string clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHereToDownloadReport", lang, translations); // "click here to download report";
                                string linkExpireInfo = TranslationHelper.GetTextByTranslationKey("message.common.linkWillExpiredIn14Days", lang, translations); // "This link will expire in 14 days.";

                                bodyContent = bodyContent + $@"<br/><a href='{cloudUrl}' target='_blank'>{clickHereText}</a>
                                                               <br/><br/><small>{linkExpireInfo}</small>";

                                _loggerManager.LogInfo($"Large attachment uploaded to cloud: {cloudUrl}");
                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"Failed to upload large attachment to cloud: {ex.Message}");
                            }
                        }
                        else
                        {
                            // File size is acceptable, attach normally
                            AttachmentModel attachment = new AttachmentModel();
                            attachment.OriginalFileName = Path.GetFileName(finalPdfFilePath);
                            attachment.PhysicalPath = finalPdfFilePath;
                            attachments.Add(attachment);
                        }
                        IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                        IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
                        MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

                        body = getFileShareMailTemplate(bodyContent);

                        var mailId = await mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, new List<string>() { user.UserName }, null, null, subject, body, attachments, true);

                        //copy the file into temp storage
                        string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                        var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                        if (!Directory.Exists(tempFolderPath))
                        {
                            Directory.CreateDirectory(tempFolderPath);
                        }

                        string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                        //copy the file to temppath
                        File.Copy(finalPdfFilePath, tempFilePath, true);

                        string fileUrl = $"file/download_from_tempstore?domain={tenant.Domain}&fileName=" + Path.GetFileName(filePath);

                        //add notification
                        await notificationSaverServices.AddNotification("Expense report prepared and mail sent", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
                    }
                }
                catch (Exception ex)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Expense report generation failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendMonthlyExpenseReportPerEmployeeForAllTenants()
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var allTenants = await adminDBRepository.GetAll();
            foreach (var tenant in allTenants)
            {
                try
                {
                    DBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var allUsers = await userRepo.GetMultiple(x => x.SendMonthlyExpenseReport == true);

                    if (allUsers != null && allUsers.Any())
                    {
                        _loggerManager.LogInfo($"SendMonthlyExpenseReportPerEmployee() - Start processing for tenant: {tenant.Domain}");

                        var expenseRepo = new DBRepository<Expense>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                        IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
                        var expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _smtpConfiguration, _loggerManager, _backgroundActionsManager, _connectionStringProvider, tenant.Domain, tenant);
                        MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        var translations = await translationRepo.GetAll();
                        var monthlyExpenseReportShareMailTemplate = await notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Employee_Monthly_Expense_Report_Share.ToString());
                        string lang = "no";

                        foreach (var user in allUsers)
                        {
                            try
                            {
                                // bool canSendReport = false;
                                var todaysDate = DateTime.Now.Date;

                                bool reportAlreadySentForThisMonth = true;
                                if (user.LastMonthlyExpenseReportSentAt == null)
                                {
                                    reportAlreadySentForThisMonth = false;
                                }
                                else
                                {

                                    var thisMonth = todaysDate.Month;
                                    var thisYear = todaysDate.Year;

                                    var lastReportSentMonth = new DateTime(user.LastMonthlyExpenseReportSentAt.Value.Year, user.LastMonthlyExpenseReportSentAt.Value.Month, 1);
                                    var currentMonth = new DateTime(thisYear, thisMonth, 1);

                                    if (lastReportSentMonth.Date < currentMonth.Date)
                                    {
                                        reportAlreadySentForThisMonth = false;
                                    }
                                }

                                if (reportAlreadySentForThisMonth == false)
                                {
                                    if (!string.IsNullOrEmpty(user.RecipientsMonthlyExpenseReport))
                                    {
                                        var recepients = new List<string>();
                                        try
                                        {
                                            recepients = JsonConvert.DeserializeObject<List<string>>(user.RecipientsMonthlyExpenseReport);
                                        }
                                        catch
                                        {
                                            recepients = new List<string>();
                                        }

                                        if (recepients != null && recepients.Any())
                                        {
                                            // Get all expenses for this user for the current month
                                            var userExpensesList = await expenseRepo.GetMultiple(x => x.CreatedBy == user.Id && (x.Booked == null || x.Booked == false));

                                            if (userExpensesList != null && userExpensesList.Any())
                                            {
                                                var groupedByMonthList = userExpensesList.GroupBy(x => new { x.Date.Value.Year, x.Date.Value.Month })
                                                    .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Expenses = g.ToList() })
                                                    .ToList();
                                                foreach (var getAllUserExpenses in groupedByMonthList)
                                                {
                                                    if (getAllUserExpenses.Expenses != null && getAllUserExpenses.Expenses.Any())
                                                    {

                                                        string tempDir = CommonHelper.GetTempFolderPath(tenant.Domain);
                                                        var records = getAllUserExpenses.Expenses;
                                                        records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();

                                                        string reportTempDir = Path.Combine(CommonHelper.GetTempFolderPath(tenant.Domain), Guid.NewGuid().ToString());

                                                        if (!Directory.Exists(reportTempDir))
                                                        {
                                                            Directory.CreateDirectory(reportTempDir);
                                                        }

                                                        string fileName = $"Expense_report_{user.Name}_{DateTime.Now.ToString("dd.MM.yyyy")}.pdf";
                                                        string filePath = Path.Combine(reportTempDir, fileName);

                                                        var expenses = await constructExpensesForReportPdf(tenant, records);
                                                        string htmlContent = await getHtmlContentForExpensesList(tenant, user, expenses, reportTempDir);

                                                        PdfConvert.Convert(new PdfConversionSettings
                                                        {
                                                            Title = $"Rapport Utlegg",
                                                            Content = htmlContent,
                                                            OutputPath = filePath,
                                                            PdfToolPath = _configuration["WkHtmlExePath"],
                                                            PageHeaderHtml = string.Empty,
                                                            PageFooterHtml = string.Empty
                                                        });

                                                        reportTempDir = reportTempDir + "\\";
                                                        var finalPdfFilePath = _pdfMergerServices.MergeDocuments(reportTempDir, fileName, tenant.Domain);


                                                        string bodyContent = monthlyExpenseReportShareMailTemplate.EmailTemplate ?? string.Empty;
                                                        string subject = monthlyExpenseReportShareMailTemplate.Subject ?? string.Empty;

                                                        bodyContent = bodyContent.Replace("{EmployeeName}", user.Name ?? string.Empty)
                                                                    .Replace("{Date}", todaysDate.ToString("dd.MM.yyyy"));

                                                        subject = subject.Replace("{EmployeeName}", user.Name ?? string.Empty)
                                                                    .Replace("{Date}", todaysDate.ToString("dd.MM.yyyy"));

                                                        //check if attachment size is too big to send on mail, if yes, store it on a temp path and add the attachment in the mail body
                                                        int maxAttachmentSizeMB = 5; // Default 5MB
                                                        long maxAttachmentSizeBytes = maxAttachmentSizeMB * 1024 * 1024;

                                                        // Check attachment size
                                                        FileInfo attachmentFileInfo = new FileInfo(finalPdfFilePath);
                                                        List<AttachmentModel> attachments = new List<AttachmentModel>();

                                                        if (attachmentFileInfo.Length > maxAttachmentSizeBytes)
                                                        {
                                                            try
                                                            {
                                                                // Example with Azure Blob Storage or similar cloud service
                                                                string cloudUrl = azureBlobServices.UploadFile(finalPdfFilePath, 14).Result;

                                                                string clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHereToDownloadReport", lang, translations); // "click here to download report";
                                                                string linkExpireInfo = TranslationHelper.GetTextByTranslationKey("message.common.linkWillExpiredIn14Days", lang, translations); // "This link will expire in 14 days.";

                                                                bodyContent = bodyContent + $@"<br/><a href='{cloudUrl}' target='_blank'>{clickHereText}</a>
                                                                       <br/><br/><small>{linkExpireInfo}</small>";

                                                                _loggerManager.LogInfo($"Large attachment uploaded to cloud: {cloudUrl}");
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                throw new Exception($"Failed to upload large attachment to cloud: {ex.Message}");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            // File size is acceptable, attach normally
                                                            AttachmentModel attachment = new AttachmentModel()
                                                            {
                                                               OriginalFileName = Path.GetFileName(finalPdfFilePath),
                                                               PhysicalPath = finalPdfFilePath

                                                            };
                                                            attachments.Add(attachment);
                                                            _loggerManager.LogInfo("Sending the expense report as an attachment in the email.");
                                                        }


                                                        string body = getFileShareMailTemplate(bodyContent);

                                                        await mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, recepients, null, null, subject, body, attachments);

                                                        // update user last sent date
                                                        user.LastMonthlyExpenseReportSentAt = todaysDate;
                                                        await userRepo.Update(user);

                                                        // mark all expenses as booked
                                                        foreach (var expense in getAllUserExpenses.Expenses)
                                                        {
                                                            expense.Booked = true;
                                                            await expenseRepo.Update(expense);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                //log the error with current user's details
                                _loggerManager.LogError($"SendMonthlyExpenseReportPerEmployee() - Error while processing user {user.Name} ({user.Id}), Error: {ex.ToString()}");
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    _loggerManager.LogError("SendMonthlyExpenseReportPerEmployee() - " + ex.ToString());
                }
            }
        }

        private string getFileShareMailTemplate(string content)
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
                                            <div style=""font-size:10px; color:#6e6d6d"">©Avalia " + DateTime.Now.ToString("yyyy") + @"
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
                                                                " + content + @"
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
                              </tbody>
                            </table>
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </div>";

            return body;
        }
        
        private async Task<string> getHtmlContentForExpensesList(Tenant tenant, User user, List<ExpensesReportResult> results, string reportTempDir)
        {
            var fullHtml = @"
                <!DOCTYPE html>
                <html>
                  <head>
                    <meta name='viewport' content='width=device-width' />
                    <meta charset='utf-8'/>
                    <link href='https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css' rel='stylesheet' />
                    <style>
                      .report_header{background: #354759 !important;color: white;}
                      .table{font-family: initial;}
                      .padding-remove { padding: 0 }
                      .no--border { border: none !important }
                      tbody tr    { page-break-inside:avoid;}
                      tbody tr td { text-align: justify;word-break: break-word;}
                      .filter-per-activity tbody tr:nth-child(1), .filter-per-customer tbody tr:nth-child(1){
                        background: #5bc0de;
                        color: white;
                      }
                      .hideColumn {
                        display:none;
                      }
                      .fontsize-12 {
                        font-size: 12px;
                      }
                      .mb {
                        margin-bottom: 30px;
                      }
                      .mb1{
                        margin-bottom: 10px;
                      }
                      .imgp {
                        width: 350px;
                        height: 466px;
                        object-fit: cover;
                      }
                      .header-font {
                        line-height: 1;
                      }.text-primary {
                        color: #007eff !important;
                        cursor: pointer;
                      }
                      .font14 {
                        font-size: 10px
                      }
                      .mt-20{
                        margin-top: 20px;
                      }
                      .my-1 {
                        margin-top: 10px;
                        margin-bottom: 10px;
                      }
                      .custom-border {
                        border: 1px solid #ccc;
                        border-radius: 5px;
                        padding: 5px;
                      }
                      .img-custom-styles {
                        width: 100%;
                        height: 95% !important;
                        object-fit: scale-down;
                        background-size: contain;
                        background-repeat: no-repeat;
                        background-position: center;
                      }
                      .img-row-custom-height {
                        height: 550px;
                      }
                      .hide-element { display: none !important; }
                      .pa-1 {
                        padding: 3px !important;
                      }
                      .table-bordered > tbody > tr > td {
                        padding: 2px;
                      }
                    </style>
                  </head>
                  <body>
                    <div class='container-fluid'>
                        {{user_expenses}}
                    </div>
                        {{attachments_section}}
                  </body>
                </html>";

            var attachmentSection = await constructReceiptSection(tenant, user.UserName, results, reportTempDir);

            var userExpensesHtml = await getHtmlForExployeeExpense(tenant, results, user);

            fullHtml = fullHtml.Replace("{{user_expenses}}", userExpensesHtml);

            fullHtml = fullHtml.Replace("{{attachments_section}}", attachmentSection.HtmlContent);

            return fullHtml;
        }

        private async Task<string> getHtmlForExployeeExpense(Tenant tenant, List<ExpensesReportResult> results, User user)
        {
            string lang = "no";
            DBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var allTranslations = await translationRepo.GetAll();

            DBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfigObj = await systemConfigRepo.GetSingle(x => x.Id != 0);
            bool isHideProjBookedLinkInExprtsRpt = systemConfigObj != null && systemConfigObj.HideProjBookedLinkInExprtsRpt == true;

            string htmlContent = string.Empty;
            string webUrl = _configuration["WebUrl"];

            var clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHere", lang, allTranslations);
            var yesTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations);
            var noTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);

            if (results != null && results.Any())
            {
                htmlContent = @$"
                    <div class='container-fluid'>
                      <table class='table table-bordered' style='width: 100%; margin-bottom: 10px;'>
                        <thead>
                          <tr>
                            <th class='text-left'>{TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, allTranslations)}:</th>
                            <th class='text-left' colspan='8'>{user.Name}</th>
                          </tr>
                          <tr>
                            <th class='fontsize-12' width='250px'>
                                {TranslationHelper.GetTextByTranslationKey("message.contact.title", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='300px'>
                                {TranslationHelper.GetTextByTranslationKey("message.common.project", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12' width='300px'>{TranslationHelper.GetTextByTranslationKey("message.common.order", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='220px'>{TranslationHelper.GetTextByTranslationKey("message.common.date", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='250px'>{TranslationHelper.GetTextByTranslationKey("message.product.salesAccount", lang, allTranslations)}</th>
                            <th class='text-right fontsize-12' width='100px'>{TranslationHelper.GetTextByTranslationKey("message.common.total", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='250px'>{TranslationHelper.GetTextByTranslationKey("message.expenses.paidWith", lang, allTranslations)}</th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='5%'>
                                {TranslationHelper.GetTextByTranslationKey("message.expenses.booked", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='5%'>
                            </th>
                          </tr>
                        </thead>
                        <tbody>";
                string rowsSection = string.Empty;
                foreach (ExpensesReportResult result in results)
                {
                    var saleAccountInfo = string.Join(" - ", new List<string>() { result.SaleAccount_Number.ToString(), result.SaleAccount_Name }.Where(x => !string.IsNullOrEmpty(x)));

                    var url = $"{webUrl}expenses/actions/{result.Id}";

                    htmlContent += @$"<tr>
                            <td class='fontsize-12'>{result.Title ?? string.Empty}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'>
                                {result.Project_Name ?? string.Empty}</td>
                            <td class='fontsize-12'>{result.Order_Name ?? string.Empty}</td>
                            <td class='fontsize-12'>{(result.Date != null ? result.Date.Value.ToString("dd.MM.yyyy") : string.Empty)}</td>
                            <td class='fontsize-12'>{saleAccountInfo}</td>
                            <td class='text-right fontsize-12'>{CommonHelper.FormatNumberToNorwegianFormat((double)(result.TotalPrice ?? 0))}</td>
                            <td class='fontsize-12'>{result.ExpensePaymentType_Name}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'>{(result.Booked == true ? "yes" : "no")}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'><a href='{url}' target='_blank'>{clickHereText}</a></td>
                          </tr>";
                }

                var totalPrice = results.Sum(x => (x.TotalPrice ?? 0));

                htmlContent += @$"<tr>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12'><b>{TranslationHelper.GetTextByTranslationKey("message.common.total", lang, allTranslations)}</b></td>
                            <td class='text-right fontsize-12'>{CommonHelper.FormatNumberToNorwegianFormat((double)totalPrice)}</td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                          </tr>";

                // htmlContent = htmlContent.Replace("{{rows_section}}", rowsSection);

                htmlContent += @"</tbody>
                      </table>
                    </div>
                    ";
            }

            return htmlContent;
        }

        private async Task<List<ExpensesReportResult>> constructExpensesForReportPdf(Tenant tenant, List<Expense> expenses)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            DBRepository<Project> _projectRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<Order> _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<ExpensePaymentType> _expensePaymentTypeManipulations = new DBRepository<ExpensePaymentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<SalesAccount> _saleAccountRepo = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (expenses != null && expenses.Any())
            {
                var allUsers = await _usersRepository.GetAll();
                var allExpensePaymentTypes = await _expensePaymentTypeManipulations.GetAll();
                var allSaleAccounts = await _saleAccountRepo.GetAll();

                var expenseIds = expenses.Select(x => x.Id).ToList();
                var allExpenseItems = await expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

                var orderIds = expenses.Select(x => x.Order_Id).Where(x => x > 0).Distinct().ToList();
                var allOrders = await _orderRepository.GetMultiple(x => orderIds.Contains(x.Id));

                var projectIds = expenses.Select(x => x.Project_Id).Where(x => x != null && x > 0).Distinct().ToList();
                var allProjects = await _projectRepository.GetMultiple(x => projectIds.Contains(x.Id));

                foreach (var expense in expenses)
                {
                    ExpensesReportResult reportItem = new ExpensesReportResult();
                    reportItem.Id = expense.Id;
                    reportItem.Sharepoint_Id = expense.Sharepoint_Id;
                    reportItem.Title = expense.Title;
                    reportItem.Project_Id = expense.Project_Id ?? 0;
                    if (expense.Project_Id != null)
                    {
                        var projectObj = allProjects.FirstOrDefault(x => x.Id == expense.Project_Id);
                        if (projectObj != null)
                        {
                            reportItem.Project_Name = string.Join(" - ", new List<string>() { projectObj.Number.ToString(), projectObj.Name }.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }
                    reportItem.Order_Id = expense.Order_Id;
                    if (expense.Order_Id > 0)
                    {
                        var orderObj = allOrders.FirstOrDefault(x => x.Id == expense.Order_Id);
                        if (orderObj != null)
                        {
                            reportItem.Order_Name = string.Join(" - ", new List<string>() { orderObj.Number != null ? orderObj.Number.ToString() : string.Empty, orderObj.Name }.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }
                    reportItem.CreatedBy = expense.CreatedBy ?? 0;
                    var userObj = allUsers.FirstOrDefault(x => x.Id == expense.CreatedBy);
                    if (userObj != null)
                    {
                        reportItem.CreatedBy_Name = userObj.Name;
                    }
                    reportItem.PaidWith = expense.PaidWith;
                    reportItem.Booked = expense.Booked;
                    if (expense.ExpensePaymentTypeId != null && expense.ExpensePaymentTypeId > 0)
                    {
                        reportItem.ExpensePaymentTypeId = expense.ExpensePaymentTypeId ?? 0;

                        var expenseTypeObj = allExpensePaymentTypes.First(x => x.Id == expense.ExpensePaymentTypeId);
                        if (expenseTypeObj != null)
                        {
                            reportItem.ExpensePaymentType_Name = expenseTypeObj.Name;
                        }
                    }
                    reportItem.ReceiptLink = expense.Sharepoint_Link;
                    reportItem.Date = expense.Date;
                    reportItem.TotalPrice = 0;

                    var expenseItems = allExpenseItems.Where(x => x.Expense_Id == expense.Id);

                    // atleast one expense must be there
                    if (expenseItems != null && expenseItems.Any())
                    {
                        reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                        var expenseItemWithSaleAccount = expenseItems.FirstOrDefault(x => x.SalesAccountId != null && x.SalesAccountId > 0);
                        if (expenseItemWithSaleAccount != null)
                        {
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == expenseItemWithSaleAccount.SalesAccountId);
                            if (saleAccountObj != null)
                            {
                                reportItem.SaleAccount_Id = saleAccountObj.Id;
                                reportItem.SaleAccount_Name = saleAccountObj.Name;
                                reportItem.SaleAccount_Number = saleAccountObj.AccountNumber;
                            }
                        }

                        results.Add(reportItem);
                    }
                }
            }

            return results;
        }

        private async Task<BackgroundJobExpensesAttachementSection> constructReceiptSection(Tenant tenant, string userName, List<ExpensesReportResult> expenses, string reportTempDir)
        {
            string attachmentSection = string.Empty;
            var pdfFilePaths = new List<string>();
            var result = new BackgroundJobExpensesAttachementSection()
            {
                HtmlContent = string.Empty,
                PdfAttachments = new List<string>()
            };

            var dmsType = CommonHelper.GetDMSType(tenant);

            ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                if (sharePointSetting == null)
                {
                    throw new Exception("No sharepoint setting found!");
                }

                var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

                if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
                {
                    throw new Exception("No super admin sharepoint token found! Please contact the administrator");
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {

            }

            if (expenses != null && expenses.Any())
            {
                // SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(tenant);
                int receiptIndex = 1;
                for (int i = 0; i < expenses.Count; i++)
                {
                    try
                    {
                        var attachmentPath = await downloadFile(dmsType, tenant, expenses[i].Sharepoint_Id, expenses[i].AzureSharePath, sharePointSetting, _sharePointSettingRepository, azureStorageServices, reportTempDir);

                        if (File.Exists(attachmentPath))
                        {
                            if (Path.GetExtension(attachmentPath) == ".pdf")
                            {
                                result.PdfAttachments.Add(attachmentPath);
                            }
                            else
                            {
                                attachmentSection = attachmentSection + getHtmlForReceipt(expenses[i], attachmentPath, receiptIndex, tenant.Domain);

                                try
                                {
                                    File.Delete(attachmentPath);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            receiptIndex++;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log.Info("constructReceiptSection () - DownloadFile()" + ex.ToString());
                    }
                }
                attachmentSection = $"<div class='container' style='page-break-before: always;'>{attachmentSection}</div>";
            }

            result.HtmlContent = attachmentSection;
            return result;
        }

        private string getHtmlForReceipt(ExpensesReportResult expense, string attachmentPath, int receiptIndex, string tenantDomain)
        {
            string pageBreakStyle = receiptIndex % 2 == 0 ? "page-break-after: always;" : "";
            CompressImageByHeight(attachmentPath, tenantDomain, 1000, 50L);

            string base64 = $"data:image/jpg;base64,{ImageToBase64(attachmentPath)}";
            string htmlContent = $"<div class='row mb1 custom-border' style='margin-right: 7px; margin-left: 7px;{pageBreakStyle}'>"
                    + @"<div class='col-xs-8 img-row-custom-height' style='page-break-inside: avoid;'>"
                         + @"<div style = 'background-image: url(""" + base64 + @""")' class='my-1 img-responsive img-custom-styles'></div></div>"
                         + $"<div class='col-xs-4 mt-20'>"
                          + $"  <p> Title: <strong>{expense.Title}</ strong > </p> "
                          + $"  <p> Date: <strong>{expense.Date.Value.ToString("dd.MM.yyyy")}</ strong > </p>"
                      + @"</div> </div>";

            return htmlContent;
        }

        private async Task<string> downloadFile (int dmsType, Tenant tenant, string sharepointId, string azureFilePath,
            SharePointSetting sharePointSetting, 
            IDBRepository<SharePointSetting> _sharePointSettingRepository,
            ISecondaryAzureStorageServices azureStorageServices, 
            string downloadDir = null)
        {
            var filePath = string.Empty;

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                if (!string.IsNullOrEmpty(sharepointId))
                {
                    var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                    filePath = await _secondarySharePointGraphServices.DownloadFile(sharepointId, sharepointAccessToken, tenant.Domain, sharePointSetting, downloadDir);
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                if (!string.IsNullOrEmpty(azureFilePath))
                {
                    filePath = await azureStorageServices.DownloadFileWithOptionalDownloadPath(tenant.Domain, azureFilePath, downloadDir);
                }
            }

            return filePath;
        }

        public static void CompressImageByHeight(string sourceFilePath, string tenantDomain, int maxHeight = 0, long compressionQuality = 75L)
        {
            string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
            File.Copy(sourceFilePath, srcImgFromTemp, true);
            byte[] bytes = System.IO.File.ReadAllBytes(sourceFilePath);
            var encoder = GetEncoderInfoFromExtension(Path.GetExtension(sourceFilePath));

            if (encoder != null)
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    var scaleImage = Image.FromStream(ms);

                    int newWidth = (int)scaleImage.Width;
                    int newHeight = (int)scaleImage.Height;

                    /*if (newHeight > 1000)
                    {
                        maxHeight = 1000;
                    }*/

                    if (maxHeight > 0)
                    {

                        double aspectRatio = (double)scaleImage.Width / scaleImage.Height;
                        newWidth = (int)(maxHeight * aspectRatio);
                        newHeight = maxHeight;
                    }

                    using (Bitmap resizedImage = new Bitmap(newWidth, newHeight))
                    {
                        using (Graphics graphics = Graphics.FromImage(resizedImage))
                        {
                            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(scaleImage, 0, 0, newWidth, newHeight);


                            // Create an EncoderParameters object to specify the quality
                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                            EncoderParameter myEncoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                            myEncoderParameters.Param[0] = myEncoderParameter;

                            // Save the compressed image to the output path
                            resizedImage.Save(sourceFilePath, encoder, myEncoderParameters);
                        }
                    }
                }
            }
        }

        public static string ImageToBase64(string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath); // Read the image file as a byte array
            string base64String = Convert.ToBase64String(imageBytes); // Convert the byte array to a Base64-encoded string

            return base64String;
        }

        private static ImageCodecInfo GetEncoderInfoFromExtension(string fileExtension)
        {
            // Map file extensions to ImageFormat types
            ImageFormat format;

            switch (fileExtension)
            {
                case ".jpg":
                case ".jpeg":
                    format = ImageFormat.Jpeg;
                    break;
                case ".png":
                    format = ImageFormat.Png;
                    break;
                // Add support for more image formats as needed
                default:
                    return null; // Unsupported format
            }

            // Get the ImageCodecInfo for the specified format
            return ImageCodecInfo.GetImageEncoders().FirstOrDefault(codec => codec.FormatID == format.Guid);
        }

        private async Task<List<ExpensesReportResult>> getExpensesForReport(Tenant tenant, List<int> ids)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            IDBRepository<Expense> expenseRepo = new DBRepository<Expense>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (ids != null && ids.Any())
            {
                var getAllExpenses = await expenseRepo.GetMultiple(x => ids.Contains(x.Id));

                var expenseIds = getAllExpenses.Select(x => x.Id).ToList();
                var allExpenseItems = await expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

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
                        if (expenseItems != null && expenseItems.Any())
                        {
                            reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                            results.Add(reportItem);
                        }

                    }
                }

            }

            return results;
        }

    }
}

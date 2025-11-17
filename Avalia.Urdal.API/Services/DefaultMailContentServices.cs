using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DefaultMailContentServices : IDefaultMailContentServices
    {
        private readonly IDBRepository<DefaultMailContent> _defaultMailContentManipulations;
        private readonly IDBRepository<DefaultMailContentTranslation> _defaultMailContenteTranslationRepository;
        private readonly IDBRepository<DefaultSmsContent> _defaultSmsContentManipulations;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        public DefaultMailContentServices(
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IDBRepository<DefaultMailContentTranslation> translationRepository,
            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
            IAdminDBRepository<Tenant> tenantsRepository,
            IModuleFolderServices moduleFolderServices,
            IAuthServices authServices,
            IConfiguration configuration
            )
        {
            _defaultSmsContentManipulations = defaultSmsContentManipulations;
            _defaultMailContentManipulations = defaultMailContentManipulations;
            _defaultMailContenteTranslationRepository = translationRepository;
            _moduleFolderServices = moduleFolderServices;
            _authServices = authServices;
            _configuration = configuration;
            _tenantsRepository = tenantsRepository;
        }
        //public async Task<string> GetBodyContent(MailContentGetModel obj, bool removeFooter = false)
        //{
        //    var body = string.Empty;
        //    var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
        //    var standardFooter = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
        //    var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
        //    if (defaultMailContent != null)
        //    {
        //        string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
        //        body = defaultMailContent.Content ?? string.Empty;
        //        if (obj.Action == "order_service_report_with_checklists")
        //        {
        //            var serviceReportWithChecklistDownloadPlaceholeder = "{ServiceReportWithChecklistDownloadLink}";
        //            var serviceReportWithChecklistDownloadHtmlContent = "<a href='{mailPath}'>Klikk for å laste ned fil</a>";
        //            //
        //            if (body.Contains(serviceReportWithChecklistDownloadPlaceholeder))
        //            {
        //                body = body.Replace(serviceReportWithChecklistDownloadPlaceholeder, serviceReportWithChecklistDownloadHtmlContent);
        //            }
        //            else
        //            {
        //                body += serviceReportWithChecklistDownloadHtmlContent;
        //            }
        //        }
        //        if (body.Contains(footerPlaceholder))
        //        {
        //            body = body.Replace(footerPlaceholder, removeFooter ? string.Empty : standardFooterContent);
        //        }
        //        body = await ReplacePlaceHoldersValues(body, obj.Module, obj.RecordId, obj.UserId);
        //    }
        //    return body;
        //}
        //public async Task<string> GetMailSubjectContent(MailContentGetModel obj)
        //{
        //    var subject = string.Empty;
        //    var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
        //    if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
        //    {
        //        subject = await ReplacePlaceHoldersValues(defaultMailContent.Subject, obj.Module, obj.RecordId);
        //    }
        //    return subject;
        //}

        public async Task<string> GetSmsBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = await _defaultSmsContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null)
            {
                body = await ReplacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId);
            }
            return body;
        }

        public async Task<string> ReplacePlaceHoldersValues (string body, int module, int recordId, int userId = 0)
        {
            if (string.IsNullOrEmpty(body)) body = " ";
            var moduleFields = _moduleFolderServices.GetModuleFieldsByModule(module);
            if (moduleFields != null && moduleFields.Any())
            {
                var footerFields = _moduleFolderServices.GetModuleFieldsByModule((int)ModuleIdConstants.FOOTER);
                if (footerFields != null && footerFields.Any())
                {
                    moduleFields.AddRange(footerFields);
                }

                /*Replace placeholders by values for modules*/
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                switch (module)
                {
                    case (int)ModuleIdConstants.WAREHOUSE_ORDER:
                        moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(14, recordId, new Dictionary<string, string>()); // 14 Warehouse supplier order
                        break;
                    default:
                        moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(module, recordId, new Dictionary<string, string>(), 0, 0, userId);
                        break;
                }

                var runTimePlaceHolders = new List<string>() { "{ApprovalButtons}", "{SystemLogo}" };

                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";

                    if (runTimePlaceHolders.Contains(placeholder))
                    {
                       // don't replace
                    } 
                    else
                    {
                        if (body.Contains(placeholder))
                        {
                            var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                            var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                            valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                            body = body.Replace(placeholder, valueToSet);
                        }
                    }
                }
            }

            return body;
        }

        public async Task<DefaultMailContentViewModel> GetMailContentWithTranslation(string action, string lang, int module = 0, int recordId = 0, int userId = 0, bool removeFooter = false)
        {
            // Get template metadata
            var template = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(action));
            if (template == null)
            {
                return null;
            }

            // Get system language, default to "no"
            if (string.IsNullOrEmpty(lang))
            {
                lang = "no";
            }

            // Get translation by language
            var translation = await _defaultMailContenteTranslationRepository.GetSingle(t => t.Action == action && t.Language == lang);
            
            // Create view model with template metadata
            var result = new DefaultMailContentViewModel
            {
                Id = template.Id,
                Action = template.Action,
                ModuleId = template.ModuleId,
                Title = template.Title,
                AllowSubjectToEdit = template.AllowSubjectToEdit,
                DefaultRecepients = template.DefaultRecepients,
                ModifiedOn = template.ModifiedOn,
                ModifiedBy = template.ModifiedBy,
                Subject = translation?.Subject ?? template.Subject,
                Content = translation?.Content ?? template.Content
            };

            // Process footer replacement for content
            var processedContent = result.Content ?? string.Empty;
            var processedSubject = result.Subject ?? string.Empty;
            var standardFooter = await _defaultMailContentManipulations.GetSingle(x => x.Action == Constants.STANDARD_FOOTER);
            var standardFooterContent = string.Empty;
            if (standardFooter != null)
            {
                var footerTranslation = await _defaultMailContenteTranslationRepository.GetSingle(t => t.Action == Constants.STANDARD_FOOTER && t.Language == lang);
                if (footerTranslation != null)
                {
                    standardFooterContent = footerTranslation.Content;
                }
            }
            
            string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
            if (processedContent.Contains(footerPlaceholder))
            {
                processedContent = processedContent.Replace(footerPlaceholder, removeFooter ? string.Empty : standardFooterContent);
            }

            // Special handling for specific actions
            if (action == "order_service_report_with_checklists")
            {
                var serviceReportWithChecklistDownloadPlaceholder = "{ServiceReportWithChecklistDownloadLink}";
                var serviceReportWithChecklistDownloadHtmlContent = "<a href='{mailPath}'>Klikk for å laste ned fil</a>";
                
                if (processedContent.Contains(serviceReportWithChecklistDownloadPlaceholder))
                {
                    processedContent = processedContent.Replace(serviceReportWithChecklistDownloadPlaceholder, serviceReportWithChecklistDownloadHtmlContent);
                }
                else
                {
                    processedContent += serviceReportWithChecklistDownloadHtmlContent;
                }
            }

            // Replace placeholders with actual values if module/recordId provided
            result.PlaceHoldersReplacedContent = await ReplacePlaceHoldersValues(processedContent, module, recordId, userId);
            result.PlaceHoldersReplacedSubject = await ReplacePlaceHoldersValues(processedSubject, module, recordId, userId);

            result.PlaceHoldersReplacedSubject = result.PlaceHoldersReplacedSubject.Trim();
            result.PlaceHoldersReplacedContent = result.PlaceHoldersReplacedContent.Trim();

            return result;
        }
    }
}

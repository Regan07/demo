using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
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
        private readonly IDBRepository<DefaultSmsContent> _defaultSmsContentManipulations;
        private readonly IModuleServices _moduleServices;
        public DefaultMailContentServices(IDBRepository<DefaultMailContent> defaultMailContentManipulations,
                                            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
                                            IModuleServices moduleServices)
        {
            _defaultSmsContentManipulations = defaultSmsContentManipulations;
            _defaultMailContentManipulations = defaultMailContentManipulations;
            _moduleServices = moduleServices;
        }


        public DefaultMailContentServices(string dbName, IConfiguration configuration, IDBBackgroundActionsManager backgroundActionsManager, IConnectionStringProvider connectionStringProvider, ILoggerManager loggerManager)
        {
            // Get tenant info based on dbName
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(configuration);
            var tenant = adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim()).Result;

            _moduleServices = new ModuleServices(tenant.DBName, configuration, backgroundActionsManager, connectionStringProvider, loggerManager);

            _defaultSmsContentManipulations = new DBRepository<DefaultSmsContent>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _defaultMailContentManipulations = new DBRepository<DefaultMailContent>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
        }

        public async Task<string> GetBodyContent(MailContentGetModel obj, bool removeFooter = false)
        {
            var body = string.Empty;
            var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            var standardFooter = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
            var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
            if (defaultMailContent != null)
            {
                string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                body = defaultMailContent.Content ?? string.Empty;
                if (obj.Action == "order_service_report_with_checklists")
                {
                    var serviceReportWithChecklistDownloadPlaceholeder = "{ServiceReportWithChecklistDownloadLink}";
                    var serviceReportWithChecklistDownloadHtmlContent = "<a href='{mailPath}'>Klikk for å laste ned fil</a>";
                    //
                    if (body.Contains(serviceReportWithChecklistDownloadPlaceholeder))
                    {
                        body = body.Replace(serviceReportWithChecklistDownloadPlaceholeder, serviceReportWithChecklistDownloadHtmlContent);
                    }
                    else
                    {
                        body += serviceReportWithChecklistDownloadHtmlContent;
                    }
                }
                if (body.Contains(footerPlaceholder))
                {
                    body = body.Replace(footerPlaceholder, removeFooter ? string.Empty : standardFooterContent);
                }
                body = await ReplacePlaceHoldersValues(body, obj.Module, obj.RecordId, obj.UserId);
            }
            return body;
        }
        public async Task<string> GetMailSubjectContent(MailContentGetModel obj)
        {
            var subject = string.Empty;
            var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
            {
                subject = await ReplacePlaceHoldersValues(defaultMailContent.Subject, obj.Module, obj.RecordId);
            }
            return subject;
        }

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
            var moduleFields = _moduleServices.GetModulePlaceholders(module);
            if (moduleFields != null && moduleFields.Any())
            {
                var footerFields = _moduleServices.GetModulePlaceholders((int)ModuleIdConstants.FOOTER);
                if (footerFields != null && footerFields.Any())
                {
                    moduleFields.AddRange(footerFields);
                }


                if (module == (int)ModuleIdConstants.WAREHOUSE_ORDER)
                {
                    module = 14; // 14 Warehouse supplier order, as we want to use the same placeholders for both warehouse order and warehouse supplier order
                }

                /*Replace placeholders by values for modules*/
                var moduleFieldValues = await _moduleServices.GetModuleRecordPlaceholderValues(module, recordId, userId, new Dictionary<string, string>());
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
    }
}

using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DefaultMailContentServices : IDefaultMailContentServices
    {
        private readonly IDBRepository<DefaultMailContent> _defaultMailContentManipulations;
        private readonly IDBRepository<DefaultSmsContent> _defaultSmsContentManipulations;
        private readonly IModuleFolderServices _moduleFolderServices;
        public DefaultMailContentServices(
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
            IModuleFolderServices moduleFolderServices
            )
        {
            _defaultSmsContentManipulations = defaultSmsContentManipulations;
            _defaultMailContentManipulations = defaultMailContentManipulations;
            _moduleFolderServices = moduleFolderServices;
        }
        public async Task<string> GetBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            var standardFooter = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
            var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
            if (defaultMailContent != null)
            {
                body = await replacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId);
                string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                if (body.Contains(footerPlaceholder))
                {
                    body = body.Replace(footerPlaceholder, standardFooterContent);
                }

            }
            return body;
        }
        public async Task<string> GetMailSubjectContent(MailContentGetModel obj)
        {
            var subject = string.Empty;
            var defaultMailContent = await _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
            {
                subject = await replacePlaceHoldersValues(defaultMailContent.Subject, obj.Module, obj.RecordId);
            }
            return subject;
        }

        public async Task<string> GetSmsBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = await _defaultSmsContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null)
            {
                body = await replacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId);
            }
            return body;
        }

        private async Task<string> replacePlaceHoldersValues (string body, int module, int recordId)
        {
            if (string.IsNullOrEmpty(body)) body = " ";
            var moduleFields = _moduleFolderServices.GetModuleFieldsByModule(module);
            if (moduleFields != null && moduleFields.Count > 0)
            {
                /*Replace placeholders by values for modules*/
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                switch (module)
                {
                    case (int)ModuleIdConstants.ORDER:
                    case (int)ModuleIdConstants.EQUIPMENT:
                    case (int)ModuleIdConstants.OFFER:
                    case (int)ModuleIdConstants.TASK:
                    case (int)ModuleIdConstants.Invoice:
                    case (int)ModuleIdConstants.APPOINTMENT:
                    case (int)ModuleIdConstants.EXPENSE:
                    case (int)ModuleIdConstants.CUSTOMER:
                    case (int)ModuleIdConstants.LEAD:
                        moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(module, recordId, new Dictionary<string, string>());
                        break;
                    case (int)ModuleIdConstants.WAREHOUSE_ORDER:
                        moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(14, recordId, new Dictionary<string, string>()); // 14 Warehouse supplier order
                        break;
                }
                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (body.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        body = body.Replace(placeholder, valueToSet);
                    }
                }
            }

            return body;
        }
    }
}

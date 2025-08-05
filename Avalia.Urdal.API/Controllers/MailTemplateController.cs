using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailTemplateController : Controller
    {
        private readonly IDBRepository<MailTemplate> _commonManipulations;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _userManipulations;

        private string _placeHoldersPath = string.Empty;

        public MailTemplateController(IDBRepository<MailTemplate> commonManipulations,
            IWebHostEnvironment hostingEnvironment,
            IAuthServices authServices,
            IDBRepository<User> userManipulations)
        {
            _commonManipulations = commonManipulations;
            _hostingEnvironment = hostingEnvironment;
            _placeHoldersPath = Path.Combine(_hostingEnvironment.WebRootPath, "MailTemplates\\MailTemplatePlaceholders.txt");
            _authServices = authServices;
            _userManipulations = userManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<MailTemplate>>> Get()
        {
            var mailTemplates = await _commonManipulations.GetAll();
            mailTemplates = await ReplacePlaceholderWithValues(mailTemplates.ToList());
            return mailTemplates.OrderBy(x => x.Title).ToList();
        }

        [HttpGet("get_by_module/{moduleId}")]
        public async Task<ActionResult<List<MailTemplate>>> GetByMoudle(int moduleId)
        {
            var mailTemplates = await _commonManipulations.GetMultiple(x => (x.Module == null || x.Module == 0) || (x.Module != null && x.Module == moduleId));
            mailTemplates = await ReplacePlaceholderWithValues(mailTemplates.ToList());
            return mailTemplates.OrderBy(x => x.Body).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailTemplate>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_mailtemplate_by_values_set/{id}")]
        public async Task<ActionResult<MailTemplate>> GetMailtemplateByValuesSet(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                List<MailTemplate> mailTemplates = new List<MailTemplate>() { obj };
                mailTemplates = await ReplacePlaceholderWithValues(mailTemplates);
                obj = mailTemplates[0];
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost] // We should not use query in the mail sending places, this will not replace placeholders with actual values
        [Route("query")]

        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<MailTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<MailTemplate>> Post(MailTemplate obj,
            [FromServices] IAuthServices authServices)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
            }
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MailTemplate>> Put(int id, [FromBody] Dictionary<string, object> parameters,
            [FromServices] IAuthServices authServices)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = authServices.GetUserId();
                var updated = await _commonManipulations.Update(updateDataModel);
                return updated;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_placeholder_fields")]
        public ActionResult<List<SharePointField>> GetPlaceholderFields()
        {
            return GetMailTemplatePlaceholderFields();
        }
        private List<SharePointField> GetMailTemplatePlaceholderFields()
        {
            List<SharePointField> placeholderFields = new List<SharePointField>();
            if (System.IO.File.Exists(_placeHoldersPath))
            {
                var fileContent = System.IO.File.ReadAllText(_placeHoldersPath);
                if (!string.IsNullOrEmpty(fileContent))
                {
                    if (fileContent.Contains("\r"))
                    {
                        fileContent = fileContent.Replace("\r", string.Empty);
                    }
                    if (fileContent.Contains("\n"))
                    {
                        fileContent = fileContent.Replace("\n", string.Empty);
                    }
                    placeholderFields = JsonConvert.DeserializeObject<List<SharePointField>>(fileContent);
                }
            }
            else
            {
                throw new Exception("No such file found: " + _placeHoldersPath);
            }
            return placeholderFields;
        }
        private async Task<List<MailTemplate>> ReplacePlaceholderWithValues(List<MailTemplate> mailTemplates)
        {
            var placeholderFields = GetMailTemplatePlaceholderFields();
            if (placeholderFields != null && placeholderFields.Count > 0)
            {
                var userId = _authServices.GetUserId();
                var currentUserObj = await _userManipulations.GetById(userId);
                foreach (var placeholderField in placeholderFields)
                {
                    string placeholder = "{" + placeholderField.Name + "}";
                    string placeholderValue = string.Empty;
                    if (currentUserObj != null)
                    {
                        switch (placeholderField.Name)
                        {
                            case "name":
                                placeholderValue = currentUserObj.Name;
                                break;
                            case "username":
                                placeholderValue = currentUserObj.UserName;
                                break;
                            case "email":
                                placeholderValue = currentUserObj.Email;
                                break;
                            case "mobile":
                                placeholderValue = currentUserObj.Mobile;
                                break;
                            default:
                                placeholderValue = string.Empty;
                                break;
                        }
                    }

                    foreach(MailTemplate mailTemplate in mailTemplates)
                    {
                        if (!string.IsNullOrEmpty(mailTemplate.Body) && mailTemplate.Body.Contains(placeholder))
                        {
                            mailTemplate.Body = mailTemplate.Body.Replace(placeholder, placeholderValue);
                        }

                        if (!string.IsNullOrEmpty(mailTemplate.Subject) && mailTemplate.Subject.Contains(placeholder))
                        {
                            mailTemplate.Subject = mailTemplate.Subject.Replace(placeholder, placeholderValue);
                        }
                    }
                    
                }
            }
            return mailTemplates;
        }
    }
}

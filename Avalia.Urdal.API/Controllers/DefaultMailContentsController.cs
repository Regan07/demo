using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultMailContentsController : ControllerBase
    {
        private readonly IDBRepository<DefaultMailContent> _commonManipulations;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        public DefaultMailContentsController(IDBRepository<DefaultMailContent> commonManipulations,
            IDefaultMailContentServices defaultMailContentServices
            )
        {
            _commonManipulations = commonManipulations;
            _defaultMailContentServices = defaultMailContentServices;

        }

        [HttpGet]
        public async Task<IEnumerable<DefaultMailContent>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{action}")]
        public async Task<ActionResult<DefaultMailContent>> Get(string action)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Action.Equals(action));
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DefaultMailContent> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DefaultMailContent>> Post(DefaultMailContent obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (existingObj != null)
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
            else
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(List<DefaultMailContent> defaultMailContents)
        {
            var updated = false;
            if (defaultMailContents != null && defaultMailContents.Count > 0)
            {
                foreach (var obj in defaultMailContents)
                {
                    var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                    if (existingObj != null)
                    {
                        obj.Id = existingObj.Id;
                        await _commonManipulations.Update(obj);
                    }
                    else
                    {
                        var newObj = await _commonManipulations.Add(obj);
                    }
                }
                updated = true;
            }
            return updated;
        }

        [HttpPost]
        [Route("get_body_content")]
        public async Task<ActionResult<string>> GetBodyContent(MailContentGetModel obj)
        {
            if (obj != null)
            {
                var bodyContent = await _defaultMailContentServices.GetBodyContent(obj);
                if (!string.IsNullOrEmpty(bodyContent))
                {
                    bool isValidHtmlStructure = CommonHelper.IsContentContainsHtmlStructure(bodyContent);
                    if (!isValidHtmlStructure)
                    {
                        bodyContent = CommonHelper.CreateValidHtmlStructure(bodyContent);
                        if (CommonHelper.IsHtmlValid(bodyContent))
                        {
                            return bodyContent;
                        } else
                        {
                            throw new Exception("Email body is not valid!");
                        }
                    }
                }
                return bodyContent;
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("get_view")]
        public async Task<ActionResult<DefaultMailContentViewModel>> GetDefaultContent(MailContentGetModel model)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Action.Equals(model.Action));
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<DefaultMailContentViewModel>(JsonConvert.SerializeObject(obj));

                result.PlaceHoldersReplacedContent = await _defaultMailContentServices.GetBodyContent(model);

                result.PlaceHoldersReplacedSubject = await _defaultMailContentServices.GetMailSubjectContent(model);

                return result;
            }
            else
            {
                return NotFound();
            }
        }

    }
}

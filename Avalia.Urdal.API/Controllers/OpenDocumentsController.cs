using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenDocumentsController : ControllerBase
    {
        private readonly IDBRepository<OpenDocument> _dBRepository;
        private readonly IDocumentManagementServices _documentManagementServices;
        public OpenDocumentsController(IDBRepository<OpenDocument> dBRepository, IDocumentManagementServices documentManagementServices)
        {
            _dBRepository = dBRepository;
            _documentManagementServices = documentManagementServices;
        }

        [HttpGet]
        public async Task<ActionResult<OpenDocument>> Get()
        {
            return await _dBRepository.GetSingle(x => x.Id != 0);
        }

        [HttpPost]
        public async Task<ActionResult<OpenDocument>> Post(OpenDocument model)
        {
            var record = await updateOpenDocument(model);
            return record;
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<OpenDocument> list)
        {
            if (list != null && list.Any())
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var record = await updateOpenDocument(list[i]);
                }
            }
            return true;
        }

        private async Task<OpenDocument> updateOpenDocument(OpenDocument model)
        {
            if (!string.IsNullOrEmpty(model.AzurePath) || !string.IsNullOrEmpty(model.SharePointId))
            {
                OpenDocument record = null;
                var dmsType = await _documentManagementServices.getDMSType();

                if (!string.IsNullOrEmpty(model.AzurePath) && !model.AzurePath.StartsWith("/"))
                {
                    model.AzurePath = $"/{model.AzurePath}";
                }

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    record = await _dBRepository.GetSingle(x => model.SharePointId == x.SharePointId);
                } 
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {
                    record = await _dBRepository.GetSingle(x => model.AzurePath == x.AzurePath);
                }
                
                if (record != null)
                {
                    model.Id = record.Id;

                    var existingShowInCustomerPortal = record.ShowInCustomerPortal ?? false;
                    var existingShowInPublic = record.ShowInPublic ?? false;

                    var currentShowInCustomerPortal = model.ShowInCustomerPortal ?? false;
                    var currentShowInPublic = model.ShowInPublic ?? false;

                    if (existingShowInCustomerPortal != currentShowInCustomerPortal)
                    {
                        model.ShowInCustomerPortalUpdatedAt = DateTime.Now;
                    }

                    if (existingShowInPublic != currentShowInPublic)
                    {
                        model.ShowInPublicUpdatedAt = DateTime.Now;
                    }

                    record = await _dBRepository.Update(model);
                }
                else
                {
                    if (model.ShowInCustomerPortal == true)
                    {
                        model.ShowInCustomerPortalUpdatedAt = DateTime.Now;
                    }

                    if (model.ShowInPublic == true)
                    {
                        model.ShowInPublicUpdatedAt = DateTime.Now;
                    }

                    record = await _dBRepository.Add(model);
                }

                return record;
            }
            else
            {
                throw new Exception("Sharepoint or AzurePath should be there...");
            }
        }
    }
}

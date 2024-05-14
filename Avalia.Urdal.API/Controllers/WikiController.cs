using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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
using System.Web;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WikiController : ControllerBase
    {

        private readonly IDBRepository<Wiki> _dBRepository;
        public WikiController(IDBRepository<Wiki> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Wiki>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Title).ToList();
        }


        [HttpGet]
        [Route("get_by_order/{order_id}")]
        public async Task<IEnumerable<Wiki>> GetByOrder(int order_id)
        {
            var result = await _dBRepository.GetMultiple(x => x.OrderId == order_id);
            return result.OrderBy(x => x.Title).ToList();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Wiki> pDOData, PDOQuery query)//, Query query
        {

            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<Wiki>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("generate_share_link/{id}")]
        public async Task<ActionResult<Wiki>> GenerateShareLink(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                WikiShareLinkEncodeModel encodeModel = new WikiShareLinkEncodeModel();
                encodeModel.Domain = authServices.GetDomain();
                encodeModel.WikiId = id;
                encodeModel.State = Guid.NewGuid().ToString();

                var jsonString = JsonConvert.SerializeObject(encodeModel);
                var encodedString = EncryptDecryptHelper.Encrypt(jsonString);
                obj.ShareLink = HttpUtility.UrlEncode(encodedString);

                obj = await _dBRepository.Update(obj);

                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public async Task<ActionResult<Wiki>> Post(Wiki obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("create_from_template/{id}")]
        public async Task<ActionResult<Wiki>> CreateFromtemplate(int id, Wiki newWiki)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj == null)
            {
                return NotFound();
            }
            var clonedObj = CommonHelper.Clone<Wiki>(obj);
            clonedObj.OrderId = newWiki.OrderId;
            clonedObj.Title = newWiki.Title;
            clonedObj.ShareLink = null;
            clonedObj.UseAsTemplate = false;
            clonedObj.Status = "draft";
            return await _dBRepository.Add(clonedObj);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Wiki>> Put(int id, Wiki model)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                model.Id = obj.Id;
                var newObj = await _dBRepository.Update(model);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

    }
}

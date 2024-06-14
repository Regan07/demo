using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class GrossMarginsController : ControllerBase
    {
        private readonly IDBRepository<GrossMargin> _commonManipulations;
        public GrossMarginsController(IDBRepository<GrossMargin> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<GrossMargin>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GrossMargin>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
            [FromServices] IPDOData<GrossMargin> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<GrossMargin>> Post(GrossMargin obj,
            [FromServices] IProductServices productsRepository)
        {
            var sameGroupAnsSupplierGross = await _commonManipulations.GetSingle(x => x.Group_Id == obj.Group_Id && x.Supplier_Id == obj.Supplier_Id);
            if (sameGroupAnsSupplierGross != null)
            {
                throw new Exception("This combination of group and supplier already exists!");
            }
            var newObj = await _commonManipulations.Add(obj);
            // Calculate all the product prices
            await productsRepository.RecalculateProductPrices(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<GrossMargin>> Put(int id, GrossMargin obj,
            [FromServices] IProductServices productsRepository)
        {
            var sameGroupAnsSupplierGross = await _commonManipulations.GetSingle(x => x.Id != id && x.Group_Id == obj.Group_Id && x.Supplier_Id == obj.Supplier_Id);
            if (sameGroupAnsSupplierGross != null)
            {
                throw new Exception("This combination of group and supplier already exists!");
            }
            // Recalculate all the product prices
            await productsRepository.RecalculateProductPrices(obj);

            var existingObj = await _commonManipulations.GetById(id);
            if (existingObj != null)
            {
                existingObj = obj;
                existingObj.Id = id;
                var newObj = await _commonManipulations.Update(existingObj);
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
            var obj = await _commonManipulations.GetById(id);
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
    }
}
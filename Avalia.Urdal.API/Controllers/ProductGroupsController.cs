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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductGroupsController : ControllerBase
    {
        private readonly IDBRepository<ProductGroup> _commonManipulations;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public ProductGroupsController(IDBRepository<ProductGroup> commonManipulations,
             ISyncForIntegrations syncForIntegrations)
        {
            _commonManipulations = commonManipulations;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductGroup>> Get()
        {
            var list = await _commonManipulations.GetAll();
            return list.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductGroup>> Get(int id)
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
            [FromServices] IPDOData<ProductGroup> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductGroup>> Post(ProductGroup obj)
        {
            //validate number
            var existingWithSameNumber = await _commonManipulations.GetSingle(x => !string.IsNullOrEmpty(x.Number) && x.Number == obj.Number);
            if (existingWithSameNumber != null)
            {
                throw new Exception("A group with same number already!");
            }

            var newObj = await _commonManipulations.Add(obj);
            // sync to integrations
            newObj = await _syncForIntegrations.On_ProductGroupCreate(newObj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductGroup>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
                // sync to integrations
                newObj = await _syncForIntegrations.On_ProductGroupCategoryUpdate(newObj);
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
                await _syncForIntegrations.On_ProductGroupCategoryDelete(obj);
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
                var deleteAbleCategory = await _commonManipulations.GetMultiple(x => ids.ids.Contains(x.Id));
                await _syncForIntegrations.On_ProductGroupCategoryDelete(deleteAbleCategory.ToList());
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private async Task UpdateDefaultListItem(ProductGroup obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }


            if (obj.IsDefaultForApprovedHours != null && (bool)obj.IsDefaultForApprovedHours)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefaultForApprovedHours != null && (bool)x.IsDefaultForApprovedHours);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefaultForApprovedHours).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }

            if (obj.IsDefaultForSupplierInvoice != null && (bool)obj.IsDefaultForSupplierInvoice)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefaultForSupplierInvoice != null && (bool)x.IsDefaultForSupplierInvoice);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefaultForSupplierInvoice).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
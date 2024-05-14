using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductWorkFlowsController : Controller
    {
        private readonly IDBRepository<ProductWorkFlow> _commonManipulations;
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<ProductionProduct> _productionProductManipulations;

        public ProductWorkFlowsController(IDBRepository<ProductWorkFlow> commonManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<ProductionProduct> productionProductManipulations
            )
        {
            _commonManipulations = commonManipulations;
            _productManipulations = productManipulations;
            _productionProductManipulations = productionProductManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductWorkFlow>>> Get()
        {
            var allWorkflows = await _commonManipulations.GetAll();
            return allWorkflows.OrderBy(x => x.Position).ToList();
        }

        [HttpGet]
        [Route("get_workflow_state/{id}")]
        public async Task<ActionResult<ProductWorkflowModel>> GetWorkflow(int id)
        {
            var allProduct = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithWorkflow>();
            var productionProducts = await _productionProductManipulations.GetAll();
            var workflow = await _commonManipulations.GetSingle(x => x.Id == id);
            if (workflow != null)
            {
                ProductWorkflowModel model = new ProductWorkflowModel();
                model.Id = workflow.Id;
                model.Name = workflow.Name;
                model.IsActive = workflow.IsActive;
                model.IsDefault = workflow.IsDefault;
                model.Is_Generate_WIN = workflow.Is_Generate_WIN;
                model.Position = workflow.Position;
                model.States = workflow.States;
                model.Is_Used_In_Order = false;
                var getProduct = allProduct.ToList().Find(x => x.Workflow_Id == workflow.Id);
                if (getProduct != null)
                {
                    var getProductionProduct = productionProducts.ToList().Find(x => x.Product_Id == getProduct.Id);
                    if (getProductionProduct != null)
                    {
                        model.Is_Used_In_Order = true;
                    }
                }
                return model;
            }
            return null;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductWorkFlow>> Get(int id)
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

        [HttpPost]
        public async Task<ActionResult<ProductWorkFlow>> Post(ProductWorkFlow obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductWorkFlow>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<ProductWorkFlow> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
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

        private async Task UpdateDefaultListItem(ProductWorkFlow obj)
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
        }
    }
}

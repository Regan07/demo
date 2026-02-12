using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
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
    /// <summary>
    /// Controller for managing Product Alternative Numbers
    /// Provides CRUD operations and bulk save/delete functionality
    /// </summary>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAlternativesController : ControllerBase
    {
        private readonly IDBRepository<ProductAlternative> _repository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IAuthServices _authServices;
        private readonly IProductAlternativeServices _productAlternativeServices;

        public ProductAlternativesController(
            IDBRepository<ProductAlternative> repository,
            IDBRepository<Product> productRepository,
            IAuthServices authServices,
            IProductAlternativeServices productAlternativeServices)
        {
            _repository = repository;
            _productRepository = productRepository;
            _authServices = authServices;
            _productAlternativeServices = productAlternativeServices;
        }

        /// <summary>
        /// Get all product alternatives
        /// </summary>
        [HttpGet]
        public async Task<IEnumerable<ProductAlternative>> Get()
        {
            return await _repository.GetAll();
        }

        /// <summary>
        /// Get a specific product alternative by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductAlternative>> Get(int id)
        {
            var obj = await _repository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Get all alternatives for a specific product
        /// </summary>
        [HttpGet("by_product/{productId}")]
        public async Task<ActionResult<IEnumerable<ProductAlternative>>> GetByProduct(int productId)
        {
            try
            {
                // Verify product exists
                var product = await _productRepository.GetById(productId);
                if (product == null)
                {
                    return NotFound(new { message = $"Product with ID {productId} not found" });
                }

                var alternatives = await _repository.GetMultiple(x => x.ProductId == productId);
                return Ok(alternatives);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving alternatives", error = ex.Message });
            }
        }

        /// <summary>
        /// Get all alternatives for a product with product details (number, name, relation type)
        /// Includes both linked products and free-text alternatives
        /// </summary>
        [HttpGet("by_product/{productId}/details")]
        public async Task<ActionResult<IEnumerable<ProductAlternativeDetailDto>>> GetByProductWithDetails(int productId)
        {
            try
            {
                var result = await _productAlternativeServices.GetProductAlternativesWithDetails(productId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving alternatives with details", error = ex.Message });
            }
        }

        /// <summary>
        /// Query product alternatives with PDOData
        /// </summary>
        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ProductAlternative> pDOData, 
            PDOQuery query)
        {
            try
            {
                var result = await Task.Run(() => pDOData.Run(
                    tenantProvider.GetDBName(), 
                    tenantProvider.GetConnectionStringId(), 
                    query));
                return result;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during query", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new product alternative
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProductAlternative>> Post(ProductAlternative obj)
        {
            try
            {
                // Validate parent product exists
                if (obj.ProductId <= 0)
                {
                    return BadRequest(new { message = "ProductId is required" });
                }

                var parentProduct = await _productRepository.GetById(obj.ProductId);
                if (parentProduct == null)
                {
                    return NotFound(new { message = $"Parent product with ID {obj.ProductId} not found" });
                }

                // Validate ProductId if provided
                if (obj.AlternativeProductId.HasValue && obj.AlternativeProductId.Value > 0)
                {
                    var linkedProduct = await _productRepository.GetById(obj.AlternativeProductId.Value);
                    if (linkedProduct == null)
                    {
                        return NotFound(new { message = $"Linked product with ID {obj.AlternativeProductId.Value} not found" });
                    }
                }

                // Set audit fields
                obj.CreatedOn = DateTime.UtcNow;
                obj.CreatedBy = _authServices.GetUserId();

                var newObj = await _repository.Add(obj);
                return CreatedAtAction(nameof(Get), new { id = newObj.Id }, newObj);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the alternative", error = ex.Message });
            }
        }

        /// <summary>
        /// Bulk save product alternatives for a specific product
        /// Creates new or updates existing alternatives
        /// </summary>
        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<ProductAlternative> list)
        {
            if (list != null)
            {
                var userId = _authServices.GetUserId();
                
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        await _repository.Update(list[i]);
                    }
                    else
                    {
                        list[i].CreatedOn = DateTime.Now;
                        list[i].CreatedBy = userId;
                        await _repository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Update an existing product alternative
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductAlternative>> Put(
            int id, 
            [FromBody] Dictionary<string, object> parameters)
        {
            try
            {
                var obj = await _repository.GetById(id);
                if (obj != null)
                {
                    var newObj = await _repository.Update(obj, parameters);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a single product alternative
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            try
            {
                var obj = await _repository.GetById(id);
                if (obj != null)
                {
                    await _repository.Delete(obj);
                    return Ok(true);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete multiple product alternatives by IDs
        /// </summary>
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            try
            {
                if (ids == null || ids.ids == null || ids.ids.Count == 0)
                {
                    return BadRequest(new { message = "IDs list is required" });
                }

                var deleted = await _repository.DeleteMultiple(x => ids.ids.Contains(x.Id));
                return Ok(deleted);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting multiple items", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete all alternatives for a specific product
        /// </summary>
        [HttpDelete]
        [Route("delete_by_product/{productId}")]
        public async Task<ActionResult<bool>> DeleteByProduct(int productId)
        {
            try
            {
                // Verify product exists
                var product = await _productRepository.GetById(productId);
                if (product == null)
                {
                    return NotFound(new { message = $"Product with ID {productId} not found" });
                }

                var deleted = await _repository.DeleteMultiple(x => x.ProductId == productId);
                return Ok(deleted);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting alternatives", error = ex.Message });
            }
        }

        /// <summary>
        /// Check product alternatives and get action recommendations
        /// Checks in priority order: Scrap (blocks) > UseUpStock (conditional) > Alternative (suggestions)
        /// </summary>
        /// <param name="productId">Product ID to check</param>
        /// <returns>Product alternative check response with action type, stock info, and alternatives</returns>
        [HttpGet]
        [Route("check_alternatives/{productId}")]
        public async Task<ActionResult<ProductAlternativeCheckResponse>> CheckProductAlternatives(int productId)
        {
            try
            {
                var result = await _productAlternativeServices.CheckProductAlternatives(productId);
                if (result == null)
                {
                    return null;
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking alternatives", error = ex.Message });
            }
        }

        /// <summary>
        /// Check if a product is replaced (has replaced_by_stock relation type and zero stock)
        /// </summary>
        /// <param name="productId">Product ID to check</param>
        /// <returns>True if replaced, false otherwise</returns>
        [HttpGet]
        [Route("is_replaced/{productId}")]
        public async Task<ActionResult<bool>> IsProductReplaced(int productId)
        {
            try
            {
                var result = await _productAlternativeServices.CheckIfProductIsReplaced(productId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking replacement status", error = ex.Message });
            }
        }

        /// <summary>
        /// Check if a product is scrapped (has replaced_by_scrap relation type)
        /// </summary>
        /// <param name="productId">Product ID to check</param>
        /// <returns>True if scrapped, false otherwise</returns>
        [HttpGet]
        [Route("is_scrapped/{productId}")]
        public async Task<ActionResult<bool>> IsProductScrapped(int productId)
        {
            try
            {
                var result = await _productAlternativeServices.CheckIfProductIsScrapped(productId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking scrapped status", error = ex.Message });
            }
        }
    }
}

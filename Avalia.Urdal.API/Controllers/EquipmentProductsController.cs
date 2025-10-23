using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentProductsController : ControllerBase
    {

        private readonly IDBRepository<EquipmentProduct> _commonManipulations;
        private readonly IDBRepository<Product> _productManipulations;
        public EquipmentProductsController(IDBRepository<EquipmentProduct> commonManipulations,
            IDBRepository<Product> productManipulations)
        {
            _commonManipulations = commonManipulations;
            _productManipulations = productManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentProduct>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentProductWithInsurance>> Get(int id)
        {
            EquipmentProductWithInsurance result = null;
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                result = JsonConvert.DeserializeObject<EquipmentProductWithInsurance>(JsonConvert.SerializeObject(obj));
                var insuranceRow = await _commonManipulations.GetSingle(x => x.ParentId == obj.Id);
                if (insuranceRow != null)
                {
                    result.InsuranceProduct_Id = insuranceRow.ProductId;
                    result.InsuranceProduct_Value = insuranceRow.InsuranceValue;
                    result.InsuranceProduct_CostType = insuranceRow.InsuranceCostType;
                }

                return result;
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
            [FromServices] IPDOData<EquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentProduct>> Post(EquipmentProductWithInsurance obj)
        {
            var newObj = await createEquipmentProduct(obj);

            return newObj;
        }

        private async Task<EquipmentProduct> createEquipmentProduct(EquipmentProductWithInsurance obj)
        {
            var insuranceRow = CommonHelper.Clone<EquipmentProduct>(obj);
            var product = await _productManipulations.GetById(obj.ProductId);
            if (product != null)
            {
                // if ProductNumber is null from obj, fetch from product
                if (string.IsNullOrEmpty(obj.ProductNumber))
                {
                    obj.ProductNumber = product.Number;
                }
                // if ProductName is null from obj, fetch from product
                if (string.IsNullOrEmpty(obj.ProductName))
                {
                    obj.ProductName = product.Name;
                }
            }
            var newObj = await _commonManipulations.Add(obj);

            if (obj.InsuranceProduct_Id != null && obj.InsuranceProduct_Id > 0)
            {
                insuranceRow.Id = 0;
                insuranceRow.IsInsurance = true;
                insuranceRow.IsRentalProduct = true;
                insuranceRow.Qty = 1;
                insuranceRow.ParentId = newObj.Id;
                insuranceRow.Comments = string.Empty;
                insuranceRow.ProductId = obj.InsuranceProduct_Id ?? 0;
                insuranceRow.InsuranceValue = obj.InsuranceProduct_Value;
                insuranceRow.InsuranceCostType = obj.InsuranceProduct_CostType;
                var insuranceProduct = await _productManipulations.GetById(insuranceRow.ProductId);
                if (insuranceProduct != null)
                {
                    insuranceRow.ProductName = insuranceProduct.Name;
                    insuranceRow.ProductNumber = insuranceProduct.Number;
                }

                if (string.IsNullOrEmpty(insuranceRow.InsuranceCostType))
                {
                    insuranceRow.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                }

                insuranceRow = await _commonManipulations.Add(insuranceRow);
            }

            return newObj;
        }

        private async Task<EquipmentProduct> updateEquipmentProduct(EquipmentProductWithInsurance obj)
        {
            var equipmentProduct = await _commonManipulations.GetById(obj.Id);

            if (equipmentProduct != null)
            {
                if (obj.IsInsurance == true)
                {
                    obj.InsuranceCostType = obj.InsuranceProduct_CostType;
                    
                    if (string.IsNullOrEmpty(obj.InsuranceCostType))
                    {
                        obj.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                    }

                    obj.InsuranceValue = obj.InsuranceProduct_Value;
                }
                equipmentProduct = await _commonManipulations.Update(obj);

                // on equipment product update, we didn't show both fields

                //if (!isInsuranceRowEdited)
                //{
                //    var insuranceRow = await _commonManipulations.GetSingle(x => x.ParentId == equipmentProduct.Id);

                //    if (insuranceRow != null)
                //    {
                //        if (obj.InsuranceProduct_Id != null && obj.InsuranceProduct_Id > 0)
                //        {

                //            insuranceRow.IsInsurance = true;
                //            insuranceRow.IsRentalProduct = true;
                //            insuranceRow.ParentId = equipmentProduct.Id;
                //            insuranceRow.ProductId = obj.InsuranceProduct_Id ?? 0;
                //            insuranceRow.InsuranceValue = obj.InsuranceProduct_Value;
                //            insuranceRow.InsuranceCostType = obj.InsuranceProduct_CostType;

                //            if (string.IsNullOrEmpty(insuranceRow.InsuranceCostType))
                //            {
                //                insuranceRow.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                //            }

                //            insuranceRow = await _commonManipulations.Update(insuranceRow);

                //        } else
                //        {
                //            await _commonManipulations.Delete(insuranceRow);
                //        }
                //    } else
                //    {
                //        if (obj.InsuranceProduct_Id != null && obj.InsuranceProduct_Id > 0)
                //        {
                //            insuranceRow = CommonHelper.Clone<EquipmentProduct>(obj);
                //            insuranceRow.Id = 0;
                //            insuranceRow.IsInsurance = true;
                //            insuranceRow.Qty = 1;
                //            insuranceRow.IsRentalProduct = true;
                //            insuranceRow.ParentId = equipmentProduct.Id;
                //            insuranceRow.ProductId = obj.InsuranceProduct_Id ?? 0;
                //            insuranceRow.InsuranceValue = obj.InsuranceProduct_Value;
                //            insuranceRow.InsuranceCostType = obj.InsuranceProduct_CostType;

                //            if (string.IsNullOrEmpty(insuranceRow.InsuranceCostType))
                //            {
                //                insuranceRow.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                //            }

                //            insuranceRow = await _commonManipulations.Add(insuranceRow);
                //        }
                //    }
                //}

            }

            return equipmentProduct;
        }



        [HttpPost("bulk_save/{id}")]
        public async Task<IEnumerable<EquipmentProduct>> Post(int id, [FromBody] List<EquipmentProductWithInsurance> equipmentProducts)
        {
            var result = new List<EquipmentProduct>();

            foreach (var item in equipmentProducts)
            {
                item.Equipment_Id = id;
                if (item.Id > 0)
                {
                    var obj = await updateEquipmentProduct(item);
                    result.Add(obj);
                }
                else
                {
                    var obj = await createEquipmentProduct(item);
                    result.Add(obj);
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentProduct>> Put(int id, [FromBody] EquipmentProductWithInsurance obj)
        {
            var equipmentProduct = await updateEquipmentProduct(obj);

            if (equipmentProduct == null)
            {
                return NotFound();
            }

            return equipmentProduct;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                await _commonManipulations.Delete(obj);

                // delete its child rows as well
                await _commonManipulations.DeleteMultiple(x => x.ParentId == obj.Id);

                return true;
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
                await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));

                // delete its child rows as well
                await _commonManipulations.DeleteMultiple(x => x.ParentId != null && x.ParentId > 0 && ids.ids.Contains(x.ParentId ?? 0));

                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}

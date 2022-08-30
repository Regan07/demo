using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductSuppliersController : ControllerBase
    {
        private readonly IDBRepository<ProductSupplier> _dBRepository;
        private readonly IDBRepository<WarehouseOrder> _orderRepository;
        private readonly IDBRepository<WarehouseOrderItem> _orderItemsRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<GrossMargin> _grossMarginRepository;
        private readonly IProductServices _productServices;

        public ProductSuppliersController(IDBRepository<ProductSupplier> dBRepository,
            IDBRepository<WarehouseOrder> orderRepository,
            IDBRepository<WarehouseOrderItem> orderItemsRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<GrossMargin> grossMarginRepository,
            IProductServices productServices)
        {
            _dBRepository = dBRepository;
            _orderRepository = orderRepository;
            _orderItemsRepository = orderItemsRepository;
            _productRepository = productRepository;
            _grossMarginRepository = grossMarginRepository;
            _productServices = productServices;
        }

        [HttpGet]
        public ActionResult<List<ProductSupplier>> Get()
        {
            return _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<ProductSupplier> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("{product_id}/{supplier_id}")]
        public ActionResult<ProductSupplier> Get(int product_id, int supplier_id)
        {
            var obj = _dBRepository.GetSingle(x => x.ProductId == product_id && x.SupplierId == supplier_id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return new ProductSupplier();
            }
        }
        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ProductSupplier> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpGet]
        [Route("get_suppliers_for_orderbilling/{order_id}")]
        public ActionResult<List<ProductSupplierViewModel>> GetSuppliersForOrderBilling(
            [FromServices]IDBRepository<OrderOverview> orderMaterialsRepository,
            [FromServices]IDBRepository<Customer> customersRepository,
            [FromServices]IMapper mapper,
            int order_id)
        {
            List<ProductSupplierViewModel> result = new List<ProductSupplierViewModel>();
            var materials = orderMaterialsRepository.GetMultiple(x => x.Order_Id == order_id);
            if(materials != null && materials.Count > 0)
            {
                var products = materials.Select(x => x.Product_Id).ToList();
                var suppliers = _dBRepository.GetMultiple(x => x.ProductId != null && products.Contains(x.ProductId ?? 0));
                var allCustomers = customersRepository.GetAll();
                foreach (var supplier in suppliers)
                {
                    ProductSupplierViewModel supplierViewModel = mapper.Map<ProductSupplierViewModel>(supplier);
                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == supplier.SupplierId);
                    if(customerObj != null)
                    {
                        supplierViewModel.SupplierName = customerObj.Name;
                    }
                    result.Add(supplierViewModel);
                }
            }
            return result;
        }

        [HttpPost]
        public ActionResult<ProductSupplier> Post(ProductSupplier obj)
        {
            bool isExists = checkIfSupplierExists(obj);
            if (isExists) throw new Exception("Supplier already exists!!!");
            else
            {
                var newObj = _dBRepository.Add(obj);
                UpdateMainSupplierItem(newObj);
                return newObj;
            }
        }

        [HttpPut("{id}")]
        public ActionResult<ProductSupplier> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);
                UpdateMainSupplierItem(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("check_stock_used/{id}/{productid}")]
        public ActionResult<bool> checkIfStockUsedBySupplier(int id, int productid)
        {
            var getSupplier = _dBRepository.GetSingle(x => x.SupplierId == id);
            if (getSupplier != null)
            {
                var supplierOnStockObj = _orderRepository.GetSingle(x => x.SupplierId == getSupplier.SupplierId);
                if (supplierOnStockObj != null)
                {
                    var getAllItems = _orderItemsRepository.GetMultiple(x => x.OrderId == supplierOnStockObj.Id);
                    var getItem = getAllItems.Find(x => x.ProductId == productid);
                    if (supplierOnStockObj != null && getItem != null) return true;
                    else return false;
                }
                else return false;
            }
            else return false;
        }

        private bool checkIfSupplierExists(ProductSupplier obj)
        {
            var supplierList = _dBRepository.GetMultiple(x => x.ProductId == obj.ProductId && x.SupplierId == obj.SupplierId);
            return supplierList.Count > 0;
        }

        private void UpdateMainSupplierItem(ProductSupplier obj)
        {
            if (obj.IsMain)
            {
                var getProduct = _productRepository.GetSingle(x => x.Id == obj.ProductId && !x.IsPackage);
                if (getProduct != null && getProduct.Group_Id != null) 
                {
                    var oldObject = CommonHelper.Clone<Product>(getProduct);

                    var grossMarginObj = _grossMarginRepository.GetSingle(x => x.Group_Id == getProduct.Group_Id
                                        && x.Supplier_Id == obj.SupplierId);
                    if(grossMarginObj != null)
                    {
                        getProduct.GrosMargin = grossMarginObj.Gross_Margin;
                    }
                    else
                    {
                        getProduct.GrosMargin = null;
                    }
                    getProduct.CostPrice = obj.RealCostNOK;
                    var salesPrice = obj.RealCostNOK;
                   
                    if (getProduct.GrosMargin != null)
                    {
                        getProduct.SalesPrice = (obj.RealCostNOK * (getProduct.GrosMargin / 100)) + (obj.RealCostNOK ?? 0);
                    }
                    else getProduct.SalesPrice = salesPrice;
                    getProduct = _productRepository.Update(getProduct);

                    //need to update the price history
                    _productServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldObject, getProduct);
                }
                var allRecords = _dBRepository.GetMultiple(x => x.IsMain && x.ProductId == obj.ProductId);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}
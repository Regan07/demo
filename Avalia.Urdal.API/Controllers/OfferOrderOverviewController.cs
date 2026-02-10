using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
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
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOrderOverviewController : Controller
    {

        private readonly IOfferOrderOverviewService _offerOverviewServices;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderRepository;
        private readonly IDBRepository<OfferProduct> _offerProductRepository;
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<Product> _productRepository;
        public OfferOrderOverviewController(IOfferOrderOverviewService offerOverviewServices,
            IDBRepository<OfferOrderOverview> offerOrderRepository,
            IDBRepository<Offer> offersRepository,
            IDBRepository<OfferProduct> offerProductRepository,
            IAuthServices authServices,
            IDBRepository<Product> productRepository,
            IDBRepository<Currency> currencyRepository,
            ILoggerManager loggerManager)
        {
            _offerOverviewServices = offerOverviewServices;
            _offerOrderRepository = offerOrderRepository;
            _authServices = authServices;
            _offersRepository = offersRepository;
            _currencyRepository = currencyRepository;
            _offerProductRepository = offerProductRepository;
            _productRepository = productRepository;
            _loggerManager = loggerManager;
        }

        [HttpPost]
        [Route("get_view/{offer_id}")]
        public async Task<IEnumerable<OfferOverviewModel>> GetView(
            [FromServices] IOfferOrderOverviewService dBProcedureRepository,
            int offer_id,
            [FromBody] List<string> zones)
        {
            //DynamicParameters parameters = new DynamicParameters();
            //parameters.Add("@offer_id", offer_id);
            var _list = await dBProcedureRepository.GetOverView(offer_id, zones);

            return _list;//ALL
            //return _orderOverviewServices.GetOverView(offer_id);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
             [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OfferOrderOverview> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_package_contents_as_comments/{materialId}/{count}")]
        public async Task<ActionResult<bool>> UpdatePackageCommentsFromContents(int materialId, int count)
        {
            return await _offerOverviewServices.UpdateCommentFromPackageContents(materialId, count);
        }

        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<OfferOrderOverview>> Post(OfferOrderOverview obj)
        {
            var offerObj = await _offersRepository.GetById(obj.Offer_Id);

            int userId = _authServices.GetUserId();
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Modified_By = userId;
            obj.Modified_On = DateTime.Now;
            obj.Order_Index = Int32.MaxValue;
            var newObj = await _offerOrderRepository.Add(obj);

            if (offerObj != null && offerObj.IsFixedPriceOffer == true)
            {
                var result = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == obj.Offer_Id);

                await _offerOverviewServices.AddAllRowsToFixedPriceRow(result.ToList());
            }

            return newObj;
        }
        
        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<OfferOrderOverview>> Put(int id, OfferOrderOverview item)
        {
            int userId = _authServices.GetUserId();
            var obj = await _offerOrderRepository.GetById(id);
            if (obj != null)
            {
                item.Created_By = obj.Created_By;
                item.Created_On = obj.Created_On;
                item.Modified_On = DateTime.Now;
                item.Modified_By = userId;
                item = _offerOverviewServices.DoAllSummingForOrderOverview(item);
                var newObj = await _offerOrderRepository.Update(item);

                // await _syncForIntegrations.SyncOrderProducts(item.Order_Id, new List<OrderOverview> { item });

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public async Task<ActionResult<List<OfferOrderOverview>>> BulkSave(int order_id,
            [FromBody] List<OfferOrderOverview> items,
            bool fromPWA = false)
        {
            int userId = _authServices.GetUserId();
            List<OfferOrderOverview> result = new List<OfferOrderOverview>();
            var offerObj = await _offersRepository.GetById(order_id);
            var existingItems = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == order_id);
            if (items != null && items.Count > 0)
            {
                int orderIndex = 0;
                foreach (var orderviewItem in items)
                {
                    //validate for already updated
                    var existingMaterialsForValidation = existingItems;
                    foreach (var offerMaterialObj in items)
                    {
                        if (offerMaterialObj.Id != 0)
                        {
                            var existingObj = existingMaterialsForValidation.FirstOrDefault(x => x.Id == offerMaterialObj.Id);
                            if (existingObj != null && existingObj.Modified_On != null && offerMaterialObj.Modified_On != null
                                && CommonHelper.TrimMilliseconds(existingObj.Modified_On.Value) > CommonHelper.TrimMilliseconds(offerMaterialObj.Modified_On.Value))
                            {
                                //_loggerManager.LogError("From UI Date => " + offerMaterialObj.Modified_On.Value);
                                //_loggerManager.LogError("Existing Date => " + existingObj.Modified_On.Value);
                                //throw new Exception("Cannot update! Found latest data in DB.");
                            }
                        }
                    }

                    var item = CommonHelper.Clone(orderviewItem);

                    if (!fromPWA)
                    {
                        orderIndex++;
                        item.Order_Index = orderIndex;
                    }

                    item.Offer_Id = order_id;
                    if (item.Id == 0)
                    {
                        item.Created_By = userId;
                        item.Created_On = DateTime.Now;
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;

                        item = _offerOverviewServices.DoAllSummingForOrderOverview(item);

                        var newObj = await _offerOrderRepository.Add(item);
                    }
                    else
                    {
                        var existingObj = existingItems.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj != null)
                        {
                            item.Created_On = existingObj.Created_On;
                            item.Created_By = existingObj.Created_By;
                            item.Tripletex_Id = existingObj.Tripletex_Id;
                            item.Tripletex_Url = existingObj.Tripletex_Url;
                        }
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        
                        item = _offerOverviewServices.DoAllSummingForOrderOverview(item);

                        var newObj = await _offerOrderRepository.Update(item);

                        if (fromPWA)
                        {
                            if (item.IsPackage == true)
                            {
                                await _offerOverviewServices.UpdateDataOnChildrenAndNestedChildren(offerObj, item);
                            }
                            else
                            {
                                await _offerOverviewServices.UpdateCalculationOnRelatedParentData(offerObj, item);
                            }
                        }

                    }
                }
                var updatedItems = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == order_id);
                result = updatedItems.ToList();
                if (offerObj != null && offerObj.IsFixedPriceOffer == true)
                {
                    await _offerOverviewServices.AddAllRowsToFixedPriceRow(result);
                }
            }
            return result;
        }

        /// <summary>
        /// Updates the position of an offer order overview item via drag and drop.
        /// Handles parent-child relationships, package contents, and order index updates.
        /// </summary>
        [HttpPost]
        [Route("update_orderoverview_position/{offerId}")]
        public async Task<ActionResult<bool>> UpdateOrderOverviewPosition(
            int offerId,
            [FromBody] UpdateOrderOverviewPositionDto payload)
        {
            return await _offerOverviewServices.UpdateOrderOverviewPosition(offerId, payload);
        }

        [HttpPost]
        [Route("set_saleprice_for_fixedprice/{offerId}")]
        public async Task CalculateSalePriceForFixedPriceRow(int offerId)
        {
            var allOrderOverviews = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offerId);

            var fixedPriceRow = allOrderOverviews.FirstOrDefault(x => x.IsFixedPriceRow == true);

            if (fixedPriceRow != null)
            {
                await _offerOverviewServices.CalculateTotalSalePriceForFixedPriceRow(allOrderOverviews.ToList(), fixedPriceRow.Id);
            }
        }

        [HttpPost]
        [Route("create_orderoverview_from_hose/{offerId}")]
        public async Task<ActionResult<bool>> CreateOrderOverviewRecordsForHose(int offerId, HoseModel model,
            [FromServices] IOfferOrderOverviewService _offerOrderOverviewServices)
        {
            List<OfferProduct> orderProducts = new List<OfferProduct>();

            int hosePackageId = 0;
            var hosePackage = await _productRepository.GetSingle(x => x.IsHosePackage == true);
            if (hosePackage != null)
            {
                hosePackageId = hosePackage.Id;
            }

            OfferProduct orderProduct = new OfferProduct();
            orderProduct.OrderId = offerId;
            orderProduct.Cost = 0;
            orderProduct.Price = 0;
            orderProduct.ProductId = hosePackageId;
            orderProduct.Product_Text = model.HosePackageModel.Name;
            orderProduct.Comments = model.HosePackageModel.Comments;
            orderProduct.Qty = 1;
            orderProduct.DateUsed = DateTime.Now;
            orderProduct.IsPackage = true;
            orderProduct.GeneratedCode = model.HosePackageModel.CodeValue;
            orderProduct = await _offerProductRepository.Add(orderProduct);
            orderProducts.Add(orderProduct);

            await _offerOrderOverviewServices.AddOrUpdateFromProduct(orderProducts, model);
            return true;
        }

        [HttpPost]
        [Route("update_costprices_to_saleprices/{offer_id}")]
        public async Task<bool> UpdateCostPriceToSalePrices(int offer_id, [FromBody] List<int> ids)
        {
            return await _offerOverviewServices.DoBulkCostPriceToSalePriceUpdate(offer_id, ids);
        }

        [HttpPost]
        [Route("do_bulk_earning_and_discount_calculation/{offer_id}")]
        public async Task<bool> DoBulkEarningAndDiscountCalculation(int offer_id, [FromBody] List<int> ids)
        {
            return await _offerOverviewServices.DoBulkEarningAndDiscountCalculation(offer_id, ids);
        }

        [HttpPost]
        [Route("do_bulk_earning_and_discount_update/{offer_id}")]
        public async Task<bool> DoBulkEarningUpdate(int offer_id, OrderOverviewEarningAndDiscountBulkUpdate model)
        {
            return await _offerOverviewServices.DoBulkEarningAndDiscountUpdate(offer_id, model.ids, model);
        }

        [HttpPost]
        [Route("do_vat_recalculation/{offer_id}")]
        public async Task<bool> DoVatReCalculation(int offer_id, [FromBody] List<int> ids)
        {
            return await _offerOverviewServices.DoVatReCalculation(offer_id, ids);
        }

        [HttpPost]
        [Route("exclude_rows")]
        public async Task<ActionResult<bool>> ExcludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = await _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = true;
                    await _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("include_rows")]
        public async Task<ActionResult<bool>> IncludeRows([FromBody] List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                var records = await _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                foreach (var item in records)
                {
                    item.Is_Excluded = null;
                    await _offerOrderRepository.Update(item);
                }
            }
            return true;
        }

        [HttpGet]
        [Route("get_parent_materials/{offerId}")]
        public async Task<ActionResult<List<OrderMaterialParentRow>>> GetOrderProductsForListView(int offerId)
        {
            return await _offerOverviewServices.GetOrderMaterialParentRows(offerId);
        }

        [HttpPost]
        [Route("copy_overviews")]
        public async Task<ActionResult<bool>> CopyOverView([FromBody] List<int> orderOverViewIds)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var userId = _authServices.GetUserId();
                var orderOverViews = await _offerOrderRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                var offerId = orderOverViews.FirstOrDefault().Offer_Id;

                var orderOverviewList = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offerId);
                var overviewPackageContents = orderOverviewList.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                var orderIndexObj = getLastOrderIndexOnThisOffer(orderOverviewList.ToList());

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    var newOrderOverViews = new List<OfferOrderOverview>();
                    foreach (var orderOverview in orderOverViews)
                    {
                        var orderOverViewClone = CommonHelper.Clone(orderOverview);
                        orderOverViewClone = clearReferences(orderOverViewClone, userId);

                        // newOrderOverViews.Add(orderOverViewClone);
                        orderIndexObj.order_index++;
                        if (orderOverview.IsPackage)
                        {
                            await copyNestedContentToOffer(overviewPackageContents, orderOverViewClone, orderOverview.Id, userId, orderIndexObj);
                        }
                        else
                        {
                            orderOverViewClone.Order_Index = orderIndexObj.order_index;
                            await _offerOrderRepository.Add(orderOverViewClone);
                        }
                    }

                    //await _offerOrderRepository.AddMultiple(newOrderOverViews);
                }
            }
            return true;
        }

        private OrderIndexReference getLastOrderIndexOnThisOffer(List<OfferOrderOverview> orderOverviews)
        {
            OrderIndexReference orderIndexObj = new OrderIndexReference();
            var lastOrderRow = orderOverviews.OrderByDescending(x => x.Order_Index).FirstOrDefault();
            int orderIndex = 0;
            if (lastOrderRow != null)
            {
                orderIndex = (lastOrderRow.Order_Index ?? 0);
            }
            orderIndexObj.order_index = orderIndex;
            return orderIndexObj;
        }

        private async Task copyNestedContentToOffer(IEnumerable<OfferOrderOverview> overviewPackageContents, OfferOrderOverview orderOverViewClone, int actualId, int userId, OrderIndexReference orderIndexObj)
        {
            orderOverViewClone.Order_Index = orderIndexObj.order_index;
            var addedRow = await _offerOrderRepository.Add(orderOverViewClone);
            // copy it's content as well!
            var children = overviewPackageContents.Where(x => x.PackageId == actualId || x.MainPackageId == actualId);
            if (children != null)
            {
                foreach (var item in children)
                {
                    var childrenClone = CommonHelper.Clone(item);
                    childrenClone = clearReferences(childrenClone, userId);
                    orderIndexObj.order_index++;
                    if (item.IsPackage)
                    {
                        childrenClone.MainPackageId = addedRow.Id;
                        // nested!
                        await copyNestedContentToOffer(overviewPackageContents, childrenClone, item.Id, userId, orderIndexObj);
                    } 
                    else
                    {
                        childrenClone.PackageId = addedRow.Id;
                        childrenClone.Order_Index = orderIndexObj.order_index;
                        await _offerOrderRepository.Add(childrenClone);
                    }
                }
            }
        }

        private OfferOrderOverview clearReferences(OfferOrderOverview orderOverViewClone, int userId)
        {
            orderOverViewClone.Id = 0;
            orderOverViewClone.Entry_Id = 0;
            orderOverViewClone.Invoice_Id = 0;
            orderOverViewClone.Invoice_Item_Id = 0;
            orderOverViewClone.Created_By = userId;
            orderOverViewClone.Created_On = DateTime.Now;
            orderOverViewClone.Modified_By = userId;
            orderOverViewClone.Modified_On = DateTime.Now;
            orderOverViewClone.Tripletex_Id = null;
            orderOverViewClone.Tripletex_Url = null;
            orderOverViewClone.VismaBusiness_Id = null;
            orderOverViewClone.Order_Index = null;
            return orderOverViewClone;
        }

        [HttpPost]
        [Route("get_vat_and_saletype_for_new_orderproduct/{offer_id}/{product_id}")]
        public async Task<ActionResult<VatAndCustomerSaleType>> GetVatValueForNewOrderProduct(
            [FromServices] IDBRepository<Product> productRepository,
            [FromServices] IDBRepository<ProductTax> productTaxRepository,
            [FromServices] IDBRepository<Customer> _customersRepository,
            [FromServices] IDBRepository<CustomerSaleType> _customerSaleTypesRepository,
            int offer_id, int product_id)
        {
            decimal vat = 0;
            var defaultVat = await productTaxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var productObj = await productRepository.GetById(product_id);
            if (productObj != null)
            {
                if (productObj.VATId != null)
                {
                    vat = (decimal)productObj.VATId;
                }
                else
                {
                    vat = 25;
                }
            }
            else
            {
                if (defaultVat != null)
                {
                    vat = defaultVat.Percentage;
                }
                else
                {
                    vat = 25;
                }
            }
            var offerObj = await _offersRepository.GetById(offer_id);
            CustomerSaleType customerSaleTypeObj = null;

            if (offerObj != null && offerObj.Customer_Id != null && offerObj.Customer_Id > 0)
            {
                var customerObj = await _customersRepository.GetById((int)offerObj.Customer_Id);
                if (customerObj != null && customerObj.SaleTypeId != null && customerObj.SaleTypeId > 0)
                {
                    customerSaleTypeObj = await _customerSaleTypesRepository.GetById((int)customerObj.SaleTypeId);
                }
            }
            if (customerSaleTypeObj != null)
            {
                if (customerSaleTypeObj.DefaultVatValue != null)
                {
                    vat = customerSaleTypeObj.DefaultVatValue ?? 0;
                }
            }

            if (customerSaleTypeObj == null)
            {
                customerSaleTypeObj = new CustomerSaleType();
            }
            VatAndCustomerSaleType vatAndCustomerSaleType = new VatAndCustomerSaleType();
            vatAndCustomerSaleType.Vat = vat;
            vatAndCustomerSaleType.CustomerSaleType = customerSaleTypeObj;
            return vatAndCustomerSaleType;
        }

        [HttpPost]
        [Route("copy_overviews_to_another_offer/{offer_id}")]
        public async Task<ActionResult<bool>> CopyOverViewsToAnotherOrder(int offer_id, [FromBody] List<int> orderOverViewIds, bool isMove)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var targetOrderObj = await _offersRepository.GetById(offer_id);
                if (targetOrderObj == null)
                {
                    throw new Exception("Offer not found !");
                }
                var userId = _authServices.GetUserId();
                var orderOverViews = await _offerOrderRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                var ownOfferId = orderOverViews.FirstOrDefault().Offer_Id;

                var orderOverviewList = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == ownOfferId);
                var overviewPackageContents = orderOverviewList.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                // get target offer order index!
                var targetOrderOverviewList = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offer_id);
                var orderIndexObj = getLastOrderIndexOnThisOffer(targetOrderOverviewList.ToList());

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    foreach (var orderOverview in orderOverViews)
                    {
                        orderIndexObj.order_index++;
                        if (isMove)
                        {
                            orderOverview.Offer_Id = targetOrderObj.Id;
                            orderOverview.Modified_By = userId;
                            orderOverview.Modified_On = DateTime.Now;
                            orderOverview.Order_Index = orderIndexObj.order_index;
                            await _offerOrderRepository.Update(orderOverview);

                            if (orderOverview.IsPackage)
                            {
                                await moveNestedItemToo(overviewPackageContents, orderOverview, targetOrderObj.Id, userId, orderIndexObj);
                            }
                        }
                        else
                        {
                            if (orderOverview.IsPackage)
                            {
                                await copyNestedItemToo(overviewPackageContents, orderOverview, 0, targetOrderObj.Id, userId, orderIndexObj);
                            }
                            else
                            {
                                var newOrderlineObj = CommonHelper.Clone(orderOverview);
                                newOrderlineObj.Offer_Id = targetOrderObj.Id;
                                newOrderlineObj.Modified_By = userId;
                                newOrderlineObj.Modified_On = DateTime.Now;
                                newOrderlineObj.CopiedFromOrderOverviewId = orderOverview.Id;
                                newOrderlineObj.Order_Index = orderIndexObj.order_index;

                                newOrderlineObj = clearOfferRowData(newOrderlineObj);

                                await _offerOrderRepository.Add(newOrderlineObj);

                                orderOverview.CopiedToOfferId = targetOrderObj.Id;
                                await _offerOrderRepository.Update(orderOverview);
                            }
                        }
                    }
                }
            }
            return true;
        }

        private async Task moveNestedItemToo(IEnumerable<OfferOrderOverview> overviewPackageContents, OfferOrderOverview orderOverview, int offerId, int userId, OrderIndexReference orderIndexObj)
        {
            var children = overviewPackageContents.Where(x => x.PackageId == orderOverview.Id || x.MainPackageId == orderOverview.Id);
            // move nested as well!
            foreach (var childItem in children)
            {
                orderIndexObj.order_index++;
                childItem.Offer_Id = offerId;
                childItem.Modified_By = userId;
                childItem.Modified_On = DateTime.Now;
                childItem.Order_Index = orderIndexObj.order_index;
                await _offerOrderRepository.Update(childItem);

                if (childItem.IsPackage)
                {
                    await moveNestedItemToo(overviewPackageContents, childItem, offerId, userId, orderIndexObj);
                }
            }
        }

        private async Task copyNestedItemToo(IEnumerable<OfferOrderOverview> overviewPackageContents, OfferOrderOverview ownOfferOverview, int rowParentId, int targetOfferId, int userId, OrderIndexReference orderIndexObj)
        {
            var newOrderlineObj = CommonHelper.Clone(ownOfferOverview);
            newOrderlineObj.Offer_Id = targetOfferId;
            newOrderlineObj.Modified_By = userId;
            newOrderlineObj.Modified_On = DateTime.Now;
            newOrderlineObj.CopiedFromOrderOverviewId = ownOfferOverview.Id;
            newOrderlineObj.Order_Index = orderIndexObj.order_index;

            newOrderlineObj = clearOfferRowData(newOrderlineObj);

            var addedRow = await _offerOrderRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _offerOrderRepository.Update(addedRow);
            }

            ownOfferOverview.CopiedToOfferId = targetOfferId;
            await _offerOrderRepository.Update(ownOfferOverview);

            var children = overviewPackageContents.Where(x => x.PackageId == ownOfferOverview.Id || x.MainPackageId == ownOfferOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                orderIndexObj.order_index++;
                var childItemObj = CommonHelper.Clone(childItem);
                if (childItemObj.IsPackage)
                {
                    await copyNestedItemToo(overviewPackageContents, childItemObj, addedRow.Id, targetOfferId, userId, orderIndexObj);
                }
                else
                {
                    childItemObj.Offer_Id = targetOfferId;
                    childItemObj.Modified_By = userId;
                    childItemObj.Modified_On = DateTime.Now;
                    childItemObj.CopiedFromOrderOverviewId = childItem.Id;
                    childItemObj.Order_Index = orderIndexObj.order_index;
                    childItemObj.PackageId = addedRow.Id;
                    childItemObj = clearOfferRowData(childItemObj);
                    await _offerOrderRepository.Add(childItemObj);

                    childItem.CopiedToOfferId = targetOfferId;
                    await _offerOrderRepository.Update(childItem);
                }
            }
        }

        private OfferOrderOverview clearOfferRowData(OfferOrderOverview newOrderlineObj)
        {
            newOrderlineObj.Invoice_Id = null;
            newOrderlineObj.Invoice_Item_Id = null;
            newOrderlineObj.Tripletex_Id = null;
            newOrderlineObj.Tripletex_Url = null;
            newOrderlineObj.VismaBusiness_Id = null;
            newOrderlineObj.Entry_Id = 0;
            newOrderlineObj.CopiedToOfferId = 0;
            return newOrderlineObj;
        }

        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _offerOrderRepository.GetById(id);
            if (obj != null)
            {
                await _offerOrderRepository.Delete(obj);
                await deleteRelatedTaxRow(obj);
                if (obj.IsPackage == true && !(obj.IsFixedPriceRow == true))
                {
                    await deleteRelatedPackageItems(obj);
                    var packageItems = await _offerOrderRepository.GetMultiple(x => x.PackageId == obj.Id);
                    if (packageItems != null && packageItems.Count() > 0)
                    {
                        foreach (var item in packageItems)
                        {
                            await _offerOrderRepository.Delete(item);
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(InvoiceItemDeleteModel model)
        {
            var ids = model.ids;
            if (ids != null && ids.Any())
            {
                int offerId = 0;
                Offer offerObj = null;

                var objs = await  _offerOrderRepository.GetMultiple(x => ids.Contains(x.Id));
                if (objs != null && objs.Any())
                {
                    offerId = objs.FirstOrDefault()?.Offer_Id ?? 0;
                    offerObj = await _offersRepository.GetById(offerId);
                }

                foreach (var obj in objs)
                {
                    await _offerOrderRepository.Delete(obj);
                    await deleteRelatedTaxRow(obj);
                    if (obj.IsPackage == true && (!(obj.IsFixedPriceRow == true) || model.delete_fixed_row_with_content))
                    {
                        await deleteRelatedPackageItems(obj);
                        var packageItems = await _offerOrderRepository.GetMultiple(x => x.PackageId == obj.Id);
                        if (packageItems != null && packageItems.Count() > 0)
                        {
                            foreach (var item in packageItems)
                            {
                                await _offerOrderRepository.Delete(item);
                            }
                        }
                    }

                    if (offerObj != null && offerObj.IsFixedPriceOffer == true && obj.IsFixedPriceRow == true)
                    {
                        // make this order as not fixed price order!
                        offerObj.IsFixedPriceOffer = false;
                        await _offersRepository.Update(offerObj);
                    }
                }
                return true;
            }
            else
            {
                return Ok();
            }
        }

        [HttpPost]
        [Route("bulk_save_for_fixed_rows")]
        public async Task<ActionResult<List<OfferOrderOverview>>> Bulk_Save_For_Fixed_Rows(List<OfferOrderOverview> orderLines)
        {
            List<OfferOrderOverview> orderOverviewsItems = new List<OfferOrderOverview>();
            int orderId = 0;
            if (orderLines != null && orderLines.Count > 0)
            {
                var orderObj = await _offersRepository.GetById(orderLines[0].Offer_Id);
                if (orderObj != null && orderObj.Id > 0)
                {
                    orderId = orderObj.Id;
                    foreach (OfferOrderOverview orderLine in orderLines)
                    {
                        int userId = _authServices.GetUserId();
                        orderLine.Created_By = userId;
                        orderLine.Created_On = DateTime.Now;
                        orderLine.Modified_By = userId;
                        orderLine.Modified_On = DateTime.Now;
                        orderLine.Order_Index = Int32.MaxValue;
                        var newObj = await _offerOrderRepository.Add(orderLine);
                        orderOverviewsItems.Add(newObj);

                        await _offerOverviewServices.SetOrderIndexForNewRows(newObj);
                    }
                }
            }
            return orderOverviewsItems;
        }

        [HttpPost]
        [Route("updatecurrency_recalculateprices/{id}")]
        public async Task<ActionResult<bool>> UpdateOrderCurrencyAndRecalculatePrices(
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _offersRepository.GetSingle(x => x.Id == id);
            int currencyId = obj.InvoiceCurrencyId ?? 0;
            if (obj != null)
            {
                var order = await _offersRepository.Update(obj, parameters);
                decimal previousRate = 0;
                if (currencyId != 0)
                {
                    var previousRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == currencyId);
                    var previousCurrencyList = previousRates.OrderByDescending(x => x.ValidFrom).ToList();
                    var prevExchangeRateObj = previousCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (prevExchangeRateObj != null)
                    {
                        previousRate = prevExchangeRateObj.ExchangeRate;
                    }
                }

                // Get currency exchange rate & do the calculation!
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    await recalculateProductPrices(id, previousRate, currencyExchangeRate.ExchangeRate);
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task recalculateProductPrices(int offerId, decimal previousRate, decimal activeExchangeRate)
        {
            var allOverview = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offerId);
            if (allOverview != null)
            {
                foreach (var overview in allOverview)
                {
                    var orderOverview = CommonHelper.Clone(overview);
                    orderOverview = _offerOverviewServices.DoAllSummingForOrderOverview(orderOverview, previousRate, activeExchangeRate);
                    orderOverview.Modified_By = _authServices.GetUserId();
                    orderOverview.Modified_On = DateTime.Now;
                    await _offerOrderRepository.Update(orderOverview);
                }
            }
        }

        private async Task deleteRelatedTaxRow(OfferOrderOverview obj)
        {
            var taxObj = await _offerOrderRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                await _offerOrderRepository.Delete(taxObj);
            }
        }

        private async Task<bool> deleteRelatedPackageItems(OfferOrderOverview obj)
        {
            var getNestedPackage = await _offerOrderRepository.GetMultiple(x => x.IsPackage && x.MainPackageId == obj.Id);
            if (getNestedPackage != null)
            {
                foreach (var item in getNestedPackage)
                {
                    var packageItems = await _offerOrderRepository.GetMultiple(x => x.PackageId == item.Id);
                    if (packageItems != null && packageItems.Count() > 0)
                    {
                        foreach (var packageItem in packageItems)
                        {
                            await _offerOrderRepository.Delete(packageItem);
                        }
                    }

                    await _offerOrderRepository.Delete(item);
                    await deleteRelatedPackageItems(item);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("creategroup")]
        public async Task<ActionResult<OfferOrderOverview>> CreateGroup(
            [FromBody] CreateOfferGroupRequest request,
            [FromServices] IDBRepository<ProductUnit> productUnitRepository,
            [FromServices] IDBRepository<ProductTax> productTaxRepository)
        {
            if (request == null || request.Offer_Id == 0)
            {
                return BadRequest("Offer ID is required");
            }

            var offerObj = await _offersRepository.GetById(request.Offer_Id);
            if (offerObj == null)
            {
                return NotFound("Offer not found");
            }

            int userId = _authServices.GetUserId();

            // Get default unit
            var defaultUnit = await productUnitRepository.GetSingle(x => x.IsDefault == true);
            
            // Get default VAT
            var defaultVat = await productTaxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            // Generate a random color (simplified approach - using a hash of timestamp)
            var random = new Random();
            var colors = new[] { "#ff634780", "#ffa50080", "#ffff0080", "#00800080" };
            var color = colors[random.Next(colors.Length)];

            // Calculate minimum order index
            var allItems = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == request.Offer_Id);
            int newOrderIndex = 0;
            if (allItems != null && allItems.Any())
            {
                var indices = allItems.Select(x => x.Order_Index ?? 0).ToList();
                var minIndex = indices.Any() ? indices.Min() : 0;
                newOrderIndex = minIndex - 1;
            }

            // Create the new group with all required properties
            var newGroup = new OfferOrderOverview
            {
                Offer_Id = request.Offer_Id,
                Color = color,
                Is_Parent_Row = true,
                Parent_Row = null,
                Qty = 1,
                To_Invoice = 1,
                Unit_Id = defaultUnit?.Id,
                Discount = 0,
                Sum_Ex_Vat = 0,
                Price = 0,
                Description = "",
                Earning_Percentage = 0,
                Order_Index = newOrderIndex,
                Created_By = userId,
                Created_On = DateTime.Now,
                Modified_By = userId,
                Modified_On = DateTime.Now,
                Entry_Type = 0,
                Entry_Id = 0,
                Invoice_Id = null,
                Is_Excluded = false,
                Number = "",
                Net_Price = null,
                Base_Price = null,
                Cost = null,
                DB = null,
                DG = null,
                IsPackage = false,
                PackageId = null,
                MainPackageId = null
            };

            // Set VAT and fixed price row properties if it's a fixed price offer
            if (offerObj.IsFixedPriceOffer == true && defaultVat != null)
            {
                newGroup.Vat = defaultVat.Percentage;
                newGroup.VatCode = defaultVat.Id;
                newGroup.AddToFixedPriceRow = true;
            }
            else
            {
                newGroup.AddToFixedPriceRow = false;
            }

            // Save the new group
            var savedGroup = await _offerOrderRepository.Add(newGroup);

            // Set order index for the new group
            await _offerOverviewServices.SetOrderIndexForNewRows(savedGroup);

            // Update selected items to belong to this group
            if (request.SelectedItemIds != null && request.SelectedItemIds.Any())
            {
                var selectedItems = await _offerOrderRepository.GetMultiple(x => request.SelectedItemIds.Contains(x.Id));
                foreach (var item in selectedItems)
                {
                    item.Parent_Row = savedGroup.Id;
                    item.Color = color;
                    item.Modified_By = userId;
                    item.Modified_On = DateTime.Now;
                    await _offerOrderRepository.Update(item);
                }
            }

            // Return the complete saved group
            return Ok(new { 
                id = savedGroup.Id,
                success = true,
                message = "Group created successfully"
            });
        }

        [HttpPost]
        [Route("create_information_line/{offerId}")]
        public async Task<ActionResult> CreateInformationLine(int offerId)
        {
            var offerObj = await _offersRepository.GetById(offerId);
            if (offerObj == null)
            {
                return NotFound("Offer not found");
            }

            int userId = _authServices.GetUserId();

            // Calculate maximum order index to place at bottom
            var allItems = await _offerOrderRepository.GetMultiple(x => x.Offer_Id == offerId);
            int newOrderIndex = Int32.MaxValue;
            if (allItems != null && allItems.Any())
            {
                var indices = allItems.Select(x => x.Order_Index ?? 0).ToList();
                newOrderIndex = indices.Any() ? indices.Max() + 1 : 1;
            }

            // Create information line with all required properties
            var informationLine = new OfferOrderOverview
            {
                Offer_Id = offerId,
                IsInformation = true,
                Number = "i",
                Description = "Information", // Will be localized on frontend
                Qty = 1,
                To_Invoice = 1,
                Net_Price = null,
                Base_Price = null,
                Price = null,
                Sum_Ex_Vat = null,
                Vat = null,
                VatCode = null,
                Discount = null,
                Earning_Percentage = null,
                Unit_Id = null,
                Entry_Type = 0,
                Entry_Id = 0,
                Order_Index = newOrderIndex,
                Created_By = userId,
                Created_On = DateTime.Now,
                Modified_By = userId,
                Modified_On = DateTime.Now,
                Invoice_Id = null,
                Is_Excluded = false,
                Is_Parent_Row = false,
                Parent_Row = null,
                IsPackage = false,
                PackageId = null,
                MainPackageId = null
            };

            // Save the information line
            var savedLine = await _offerOrderRepository.Add(informationLine);

            // Set order index
            await _offerOverviewServices.SetOrderIndexForNewRows(savedLine);

            return Ok(new { 
                id = savedLine.Id,
                success = true,
                message = "Information line created successfully"
            });
        }
    }
}

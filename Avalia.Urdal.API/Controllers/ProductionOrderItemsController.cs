using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionOrderItemsController : ControllerBase
    {
        private readonly IDBRepository<ProductionOrderItem> _commonManipulations;

        public ProductionOrderItemsController(IDBRepository<ProductionOrderItem> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionOrderItem>> GetAsync()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_order/{id}")]
        public async Task<ActionResult<List<ProductionOrderItemViewModel>>> GetByOrderAsync(
            [FromServices] IDBRepository<Product> productPackageManipulations,
            [FromServices] IDBRepository<ProductionOrder> productionOrderManipulations,
            [FromServices] IDBRepository<WorkflowState> workflowManipulations,
            int id)//Order Id
        {
            List<ProductionOrderItemViewModel> result = new List<ProductionOrderItemViewModel>();

            var allProducts = await productPackageManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.Order_Id == id);
            var orderObj = productionOrderManipulations.GetSingle(x => x.Id == id);
            var workflowList = await workflowManipulations.GetAll();

            var lastState = workflowList.FirstOrDefault(x => x.IsLastStep);
            if (lastState == null) lastState = new WorkflowState();

            //if the order is in compelete status, then show only the items in packed status
            if (orderObj != null && orderObj.Status.Equals(Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED))
            {
                orderItems = orderItems.Where(x => x.Status.Equals(lastState.Id)).ToList();
            }
            foreach (var item in orderItems)
            {
                ProductionOrderItemViewModel viewModel = new ProductionOrderItemViewModel();
                viewModel.Comments = item.Comments;
                viewModel.Date_On = item.Date_On;
                viewModel.Id = item.Id;
                viewModel.In_Production = item.In_Production;
                viewModel.Order_Id = item.Order_Id;
                viewModel.Produced = item.Produced;
                viewModel.Product_Id = item.Product_Id;
                var productObj = allProducts.FirstOrDefault(x => x.Id == viewModel.Product_Id);
                if (productObj != null)
                {
                    viewModel.Product_Name = productObj.Name;
                    viewModel.Product_Number = productObj.Number;
                }
                if (item.Status != 0)
                {
                    var stateObj = workflowList.FirstOrDefault(x => x.Id == Convert.ToInt32(item.Status));
                    if (stateObj != null)
                    {
                        viewModel.Status_Text = stateObj.Name;
                    }
                }
                viewModel.Status = item.Status;
                viewModel.User_Id = item.User_Id;
                viewModel.Production_State = item.Production_State;
                result.Add(viewModel);
            }
            return result;
        }

        [HttpGet]
        [Route("get_history/{id}")]
        public async Task<ActionResult<List<ProductinOrderItemHistoryWrapper>>> GetHistoryAsync(
            [FromServices] IDBRepository<Product> productPackageManipulations,
            [FromServices] IDBRepository<ProductionOrderItemHistory> productionHistory,
            [FromServices] IDBRepository<ReturnProductionHistory> returnProductionHistory,
            [FromServices] IDBRepository<ProductionProduct> productionProductRep,
            [FromServices] IDBRepository<ProductionOrderItem> productOrderItemsManipulations,
            [FromServices] IDBRepository<User> usersManipulations,
            [FromServices] IMapper mapper,
            int id)//Order item id
        {
            List<ProductinOrderItemHistoryWrapper> productinOrderItemHistoryWrapper = new List<ProductinOrderItemHistoryWrapper>();
            
            var productionOrderItemObj = await productOrderItemsManipulations.GetById(id);
            if (productionOrderItemObj != null)
            {
                var allUsers = await usersManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();

                var productionProdctDescription = string.Empty;
                var productionProductObj = await productionProductRep.GetById(productionOrderItemObj.ProductionItemId ?? 0);
                if (productionProductObj != null)
                {
                    productionProdctDescription = productionProductObj.Description;
                }

                var productNumber = string.Empty;
                var productName = string.Empty;

                var productObj = await productPackageManipulations.GetById(productionOrderItemObj.Product_Id);
                if (productObj != null)
                {
                    productName = productObj.Name;
                    productNumber = productObj.Number;
                }

                var productionHistories = await productionHistory.GetMultiple(x => x.ProductionOrderItem_Id == id);
                IEnumerable<ProductionOrderItemHistoryViewModel> productionHistoriesList = mapper.Map<List<ProductionOrderItemHistoryViewModel>>(productionHistories);
                foreach (var item in productionHistoriesList)
                {
                    ProductinOrderItemHistoryWrapper historyWrapper = new ProductinOrderItemHistoryWrapper();
                    historyWrapper.Type = 1;
                    historyWrapper.Date = item.Date_On;
                    if(item.User_Id != null && item.User_Id != 0)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Id == item.User_Id);
                        if (userObj != null && !string.IsNullOrEmpty(userObj.Name)) item.User_Name = userObj.Name;
                    }
                    historyWrapper.History = JsonConvert.SerializeObject(item);
                    historyWrapper.Created_On = item.Created_On;
                    //var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);

                    //if (productObj != null)
                    //{
                    //    historyWrapper.Product_Number = productObj.Number;
                    //    historyWrapper.Product_Name = productObj.Name;
                    //}

                    historyWrapper.Product_Number = productNumber;
                    historyWrapper.Product_Name = productName;
                
                    historyWrapper.Product_Description = productionProdctDescription;

                    productinOrderItemHistoryWrapper.Add(historyWrapper);
                }

                var returnHistories = await returnProductionHistory.GetMultiple(x => x.Product_Production_Id == id);
                // var allProductionOrderItems = await productOrderItemsManipulations.GetAll();
                if (returnHistories != null)
                {
                    foreach (var item in returnHistories)
                    {
                        ProductinOrderItemHistoryWrapper historyWrapper = new ProductinOrderItemHistoryWrapper();
                        historyWrapper.Type = 2;
                        historyWrapper.Date = item.Date_On;
                        historyWrapper.History = JsonConvert.SerializeObject(item);
                        historyWrapper.Created_On = item.Created_On;

                        //var orderItemObj = allProductionOrderItems.FirstOrDefault(x => x.Id == item.Product_Production_Id);
                        //if (orderItemObj != null)
                        //{
                        //    var productObj = allProducts.FirstOrDefault(x => x.Id == orderItemObj.Product_Id);

                        //    if (productObj != null)
                        //    {
                        //        historyWrapper.Product_Number = productObj.Number;
                        //        historyWrapper.Product_Name = productObj.Name;
                        //    }
                        //}

                        historyWrapper.Product_Number = productNumber;
                        historyWrapper.Product_Name = productName;

                        historyWrapper.Product_Description = productionProdctDescription;

                        productinOrderItemHistoryWrapper.Add(historyWrapper);
                    }
                }
            } 
            else
            {
                return NotFound();
            }


            return productinOrderItemHistoryWrapper.OrderByDescending(x => x.Created_On).ToList();
        }

        [HttpGet]
        [Route("get_history_win/{winNumber}")]
        public async Task<ActionResult<List<ProductinOrderItemHistoryWrapper>>> GetWINHistoryAsync(
            [FromServices] IDBRepository<Product> productPackageManipulations,
            [FromServices] IDBRepository<ProductionOrder> productionOrderManipulations,
            [FromServices] IDBRepository<ProductionOrderItem> productionOrderItemManipulations,
            [FromServices] IDBRepository<ProductionOrderItemHistory> productionHistory,
            [FromServices] IDBRepository<OrderOverview> salesOrderMaterialManipulations,
            [FromServices] IDBRepository<Order> salesOrderManipulations,
            string winNumber)
        {
            var allProducts = await productPackageManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var allProductionOrderItems = await productionOrderItemManipulations.GetAll();
            var allOrders = await salesOrderManipulations.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var productionOrders = await productionOrderManipulations.GetAll();
            List<ProductinOrderItemHistoryWrapper> productinOrderItemHistoryWrapper = new List<ProductinOrderItemHistoryWrapper>();

            var productionHistories = await productionHistory.GetMultiple(x => x.WIN_Number == winNumber);
            var getSalesOrderMaterial = await salesOrderMaterialManipulations.GetSingle(x => x.WIN_Number == winNumber && x.Qty > 0);
            // var getSalesOrderMaterial = allOrderMaterials.ToList().Find(x => x.WIN_Number == winNumber && x.Qty > 0);
            foreach (var item in productionHistories)
            {
                ProductinOrderItemHistoryWrapper historyWrapper = new ProductinOrderItemHistoryWrapper();
                var orderItemObj = allProductionOrderItems.FirstOrDefault(x => x.Id == item.ProductionOrderItem_Id);
                if (orderItemObj != null)
                {
                    var orderObj = productionOrders.FirstOrDefault(x => x.Id == orderItemObj.Order_Id);
                    historyWrapper.Order_Number = orderObj.Number;
                }
                historyWrapper.Type = 1;
                historyWrapper.Date = item.Date_On;
                historyWrapper.History = JsonConvert.SerializeObject(item);
                historyWrapper.Created_On = item.Created_On;
                var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);

                if (productObj != null)
                {
                    historyWrapper.Product_Number = productObj.Number;
                    historyWrapper.Product_Name = productObj.Name;
                }
                historyWrapper.SalesOrderId = getSalesOrderMaterial != null ? getSalesOrderMaterial.Order_Id : 0;
                if (getSalesOrderMaterial != null)
                {
                    var getSalesOrder = allOrders.ToList().Find(x => x.Id == getSalesOrderMaterial.Order_Id);
                    if (getSalesOrder != null)
                    {
                        historyWrapper.SalesOrderNumber = getSalesOrder != null && getSalesOrder.Number != null ? getSalesOrder.Number.ToString() : string.Empty;
                    }
                }

                productinOrderItemHistoryWrapper.Add(historyWrapper);
            }
            return productinOrderItemHistoryWrapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionOrderItem>> GetAsync(int id)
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
        public async Task<ActionResult<ProductionOrderItem>> PostAsync(
            [FromServices] IDBRepository<ProductionOrder> productionOrderManipulation,
            [FromServices] IProductionOrderServices productionOrderServices,
            [FromServices] IDBRepository<ProductionOrderItemHistory> productionHistory,
            [FromServices] IDBRepository<ProductionProduct> productionProductRepo,
            [FromServices] IDBRepository<WorkflowState> workflowStateRepo,
            [FromServices] IAuthServices authServices,
            ProductionOrderItem obj)
        {
            if (obj.Id == 0)
            {
                var firstState = await workflowStateRepo.GetSingle(x => x.IsFirstStep);

                if (obj.User_Id == null || obj.User_Id == 0)
                {
                    obj.User_Id = authServices.GetUserId();
                }

                obj = await _commonManipulations.Add(obj);
                var planningHistory = await productionHistory.GetSingle(x => x.ProductionOrderItem_Id == obj.Id
                            && x.Product_Id == obj.Product_Id && firstState != null && x.Status == firstState.Id);
                if (planningHistory == null)
                {
                    var planningHistoryObj = new ProductionOrderItemHistory();
                    planningHistoryObj.Created_On = DateTime.Now.AddSeconds(-1);
                    planningHistoryObj.Date_On = obj.Date_On;
                    planningHistoryObj.ProductionOrderItem_Id = obj.Id;
                    planningHistoryObj.Product_Id = obj.Product_Id;
                    planningHistoryObj.Status = firstState != null ? firstState.Id : 0;
                    planningHistoryObj.User_Id = obj.User_Id;
                    planningHistoryObj.WIN_Number = obj.WIN_Number;
                    planningHistoryObj.WarehouseId = obj.WarehouseId;
                    planningHistoryObj.LocationId = obj.LocationId;
                    var productionProductObj = await productionProductRepo.GetSingle(x => x.Order_Id == obj.Order_Id && x.Product_Id == obj.Product_Id);
                    if (productionProductObj != null)
                    {
                        planningHistoryObj.In_Production = productionProductObj.Quantity;
                        planningHistoryObj.Produced = obj.In_Production;
                    }
                    await productionHistory.Add(planningHistoryObj);
                }
                await productionOrderServices.AddOrderItemHistory(obj);
            }
            else
            {
                var existingObj = await _commonManipulations.GetSingle(x => x.Id == obj.Id);
                obj = await _commonManipulations.Update(obj, new Dictionary<string, object>());
                if (productionOrderServices.IsOrderItemChanged(obj, existingObj))
                {
                    await productionOrderServices.AddOrderItemHistory(obj);
                }
            }

            var orderObj = await productionOrderManipulation.GetSingle(x => x.Id == obj.Order_Id);
            if (orderObj != null && orderObj.Status.Equals(Constants.ORDER_STATE_DRAFT))
            {
                orderObj.Status = Constants.ORDER_STATE_IN_PROGRESS;
                await productionOrderManipulation.Update(orderObj, new Dictionary<string, object>());
            }
            return obj;
        }


        [HttpPost]
        [Route("update_items_state/{order_id}")]
        public async Task<ActionResult<List<ProductionOrderItem>>> UpdateProductionAsync(
             [FromServices] IProductionOrderServices productionOrderServices,
             [FromServices] IDBRepository<WorkflowState> workflowStateRepo,
             [FromServices] IDBRepository<ProductWorkFlow> productWorkflowsRepo,
             [FromServices] IDBRepository<Product> productRepo,
             [FromServices] IDBRepository<ProductionProduct> productionProductRepo,
             [FromServices] IDBRepository<ProductionOrder> productionOrdRepo,
             [FromServices] IDBRepository<ProductWarehouseLocation> defaultProductWarehouseRepository,
             int order_id,
             [FromBody] ProductionOrderItemsChangeStateModel model)
        {
            var result = new List<ProductionOrderItem>();

            var orderObj = await productionOrdRepo.GetById(order_id);
            if (orderObj != null)
            {
                var orderItem = await _commonManipulations.GetById(model.OrderItemId);
                if (orderItem != null)
                {
                    var productionItemObj = await productionProductRepo.GetById(orderItem.ProductionItemId ?? 0);

                    if (productionItemObj != null)
                    {
                        if (model.WarehouseId == null || model.WarehouseId == 0)
                        {
                            var getDefaultWarehouseAndLocation = await defaultProductWarehouseRepository.GetSingle(x => x.ProductId == productionItemObj.Product_Id);
                            if (getDefaultWarehouseAndLocation != null)
                            {
                                model.WarehouseId = getDefaultWarehouseAndLocation.WarehouseId;
                                model.LocationId = getDefaultWarehouseAndLocation.LocationId;
                                // batch number will be sent in the payload itself!
                            }
                        }

                        // var workFlowObj = await productWorkflowsRepo.GetById(productObj.Workflow_Id ?? 0);

                        if (!string.IsNullOrEmpty(productionItemObj.WorkflowStates))
                        {
                            var workflowStates = new List<int>();
                            
                            try
                            {
                                workflowStates = JsonConvert.DeserializeObject<List<int>>(productionItemObj.WorkflowStates);

                            } 
                            catch
                            {
                                workflowStates = new List<int>();
                            }

                            if (workflowStates != null && workflowStates.Any())
                            {
                                var lastStatus = workflowStates.Last();

                                if (model.CompleteItem == true)
                                {
                                    model.NewStatusId = lastStatus;
                                }

                                if (workflowStates.Contains(model.NewStatusId))
                                {
                                    var workFlowStateObj = await workflowStateRepo.GetById(model.NewStatusId);

                                    if (workFlowStateObj != null)
                                    {
                                        var oldState = orderItem.Status;

                                        var newState = workFlowStateObj.Id;    

                                        if (oldState == lastStatus || newState == oldState)
                                        {
                                            // status is not changed or if the item is already completed, then don't do anythuing
                                        } 
                                        else
                                        {
                                            orderItem.Status = newState;
                                            if (!string.IsNullOrEmpty(model.Comments))
                                            {
                                                orderItem.Comments = model.Comments;
                                            }

                                            if (model.User_Id != null && model.User_Id > 0)
                                            {
                                                orderItem.User_Id = model.User_Id;
                                            }

                                            if (model.Date_On != null)
                                            {
                                                orderItem.Date_On = model.Date_On;
                                            }

                                            if (newState == lastStatus)
                                            {
                                                orderItem.Produced = orderItem.In_Production;
                                            }

                                            var newItem = await _commonManipulations.Update(orderItem);

                                            //add history
                                            await productionOrderServices.AddOrderItemHistory(newItem, true);

                                            result.Add(newItem);

                                            await productionOrderServices.UpdateOrderItemsAndAdjustStock(orderObj.Id, new List<ProductionOrderItem>() { newItem }, model.WarehouseId ?? 0, model.LocationId ?? 0, model.BatchNumber ?? string.Empty);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } 
            else
            {
                return NotFound();
            }
            

            return result;
        }

        [HttpPost]
        [Route("update_production")]
        public async Task<ActionResult<ProductionOrderItem>> UpdateProductionAsync(
             [FromServices] IProductionOrderServices productionOrderServices,
             [FromServices] IDBRepository<WorkflowState> workflowStateRepo,
            ProductionOrderItem obj, int new_status, int? warehouseId, int? locationId,
            string batchNumber)
        {
            var lastWorkState = await workflowStateRepo.GetSingle(x => x.IsLastStep);
            if (lastWorkState == null) lastWorkState = new WorkflowState();

            await productionOrderServices.UpdateOrderItemsAndAdjustStock(obj.Order_Id, new List<ProductionOrderItem> { obj }, warehouseId ?? 0, locationId ?? 0, batchNumber);

            if (obj != null && obj.Status != null)
            {
                if (obj.Status.Equals(lastWorkState.Id))
                {
                    obj.In_Production = obj.Produced;
                    obj = await _commonManipulations.Update(obj, new Dictionary<string, object>());
                }
                else
                {
                    //update status now
                    obj.Status = new_status;
                    obj.Production_State = Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_NOT_STARTED;
                    obj.Comments = string.Empty;
                    obj.In_Production = obj.Produced;
                    obj.Produced = null;
                    obj = await _commonManipulations.Update(obj, new Dictionary<string, object>());
                    //add history
                    await productionOrderServices.AddOrderItemHistory(obj, true);
                }
            }

            return obj;
        }

        [HttpPost]
        [Route("split_item")]
        public async Task<ActionResult<List<ProductionOrderItem>>> SplitAsync(
            [FromServices] IDBRepository<ProductionOrder> productionOrderManipulation,
            [FromServices] IProductionOrderServices productionOrderServices,
            decimal split_count,
            ProductionOrderItem productionOrderItem
            )
        {
            List<ProductionOrderItem> itemsTobeInserted = new List<ProductionOrderItem>();
            if (productionOrderItem.Id != 0)
            {
                var existingObj = await _commonManipulations.GetSingle(x => x.Id == productionOrderItem.Id);
                if (existingObj != null && existingObj.Date_On != null && existingObj.Date_On.Value.TimeOfDay.Seconds != 0)
                {
                    if (productionOrderItem.Date_On != null)
                    {
                        productionOrderItem.Date_On = productionOrderItem.Date_On.Value.Add(existingObj.Date_On.Value.TimeOfDay);
                    }
                }
                else
                {
                    if (productionOrderItem.Date_On != null)
                    {
                        productionOrderItem.Date_On = productionOrderItem.Date_On.Value.Add(DateTime.Now.TimeOfDay);
                    }
                }
                decimal actualCount = productionOrderItem.In_Production ?? 0;
                productionOrderItem.In_Production = split_count;
                itemsTobeInserted.Add(productionOrderItem);

                ProductionOrderItem newItem = MakeDuplicateItem(productionOrderItem);
                newItem.Id = 0;
                newItem.In_Production = actualCount;
                //insert into DB with actual count
                newItem = await _commonManipulations.Add(newItem);
                newItem.In_Production = actualCount - split_count;
                itemsTobeInserted.Add(newItem);
                await UpdateItemsWithSameDateOnAsync(newItem);
            }
            else
            {
                if (productionOrderItem.Date_On != null)
                {
                    productionOrderItem.Date_On = productionOrderItem.Date_On.Value.Add(DateTime.Now.TimeOfDay);
                }

                decimal actualCount = productionOrderItem.In_Production ?? 0;
                productionOrderItem.In_Production = split_count;
                itemsTobeInserted.Add(productionOrderItem);

                ProductionOrderItem newItem = MakeDuplicateItem(productionOrderItem);
                newItem.Id = 0;
                newItem.In_Production = actualCount - split_count;
                itemsTobeInserted.Add(newItem);
                await UpdateItemsWithSameDateOnAsync(newItem);
            }

            var newObjs = await productionOrderServices.UpdateOrderItemsAndAdjustStock(productionOrderItem.Order_Id, itemsTobeInserted, 0, 0, string.Empty);
            if (newObjs != null && newObjs.Count > 0)
            {
                var newObj = newObjs[0];
                //change order status to in_progress
                var orderObj = await productionOrderManipulation.GetSingle(x => x.Id == productionOrderItem.Order_Id);
                if (orderObj != null && orderObj.Status.Equals(Constants.ORDER_STATE_DRAFT))
                {
                    orderObj.Status = Constants.ORDER_STATE_IN_PROGRESS;
                    await productionOrderManipulation.Update(orderObj, new Dictionary<string, object>());
                }
            }
            return newObjs;
        }

        private async Task UpdateItemsWithSameDateOnAsync(ProductionOrderItem productionOrderItem)
        {

            var allExistingObjsList = await _commonManipulations.GetMultiple(x => x.Id != productionOrderItem.Id
                                && x.Order_Id == productionOrderItem.Order_Id
                                && x.Product_Id == productionOrderItem.Product_Id
                                && x.Date_On == productionOrderItem.Date_On);

            var allExistingObjs = allExistingObjsList.ToList();
            if (allExistingObjs != null && allExistingObjs.Count > 0)
            {
                for (int i = 0; i < allExistingObjs.Count; i++)
                {
                    var currentItem = allExistingObjs[i];
                    currentItem.Date_On = currentItem.Date_On.Value.AddSeconds(i + 1);
                    await _commonManipulations.Update(currentItem, new Dictionary<string, object>());
                }
            }
        }

        private ProductionOrderItem MakeDuplicateItem(ProductionOrderItem productionOrderItem)
        {
            ProductionOrderItem item = new ProductionOrderItem();
            item.Comments = productionOrderItem.Comments;
            item.Date_On = productionOrderItem.Date_On;
            if (item.Date_On != null && item.Date_On.Value.TimeOfDay.Seconds != 0)
            {
                item.Date_On = item.Date_On.Value.AddSeconds(1);
            }
            item.In_Production = productionOrderItem.In_Production;
            item.Order_Id = productionOrderItem.Order_Id;
            item.Produced = 0;// productionOrderItem.Produced;
            item.Product_Id = productionOrderItem.Product_Id;
            item.Status = productionOrderItem.Status;
            item.User_Id = productionOrderItem.User_Id;
            return item;
        }


        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<ProductionOrderItem>>> BulkSaveAsync(
            [FromServices] IProductionOrderServices productionOrderServices,
            int id, ProductionOrderItemBulkSave objs)
        {
            List<ProductionOrderItem> result = new List<ProductionOrderItem>();
            if (objs != null && objs.Items != null)
            {
                foreach (var item in objs.Items)
                {
                    if (item.Id == 0)
                    {
                        var newObj = await _commonManipulations.Add(item);
                        result.Add(newObj);
                        await productionOrderServices.AddOrderItemHistory(newObj);
                    }
                    else
                    {
                        var existingObj = await _commonManipulations.GetSingle(x => x.Id == item.Id);
                        var updatedObj = await _commonManipulations.Update(item, new Dictionary<string, object>());
                        if (productionOrderServices.IsOrderItemChanged(updatedObj, existingObj))
                        {
                            await productionOrderServices.AddOrderItemHistory(updatedObj);
                        }
                        result.Add(updatedObj);
                    }

                }
            }
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                /* //adjust received_qty in production product
                 var productionProduct = productionProductRepo.GetSingle(x => x.Order_Id == obj.Order_Id 
                                     && x.Product_Id == obj.Product_Id);
                 if(productionProduct != null)
                 {
                     productionProduct.Remaining_Qty = productionProduct.Remaining_Qty + obj.In_Production;
                     productionProductRepo.Update(productionProduct, new Dictionary<string, object>());
                 }*/

                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}

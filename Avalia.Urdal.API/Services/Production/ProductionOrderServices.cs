using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Avalia.Urdal.API.Services.Production
{
    public class ProductionOrderServices : IProductionOrderServices
    {
        private readonly IDBRepository<ProductionOrder> _orderManipulations;
        private readonly IDBRepository<ProductionProduct> _productionProductManipulations;
        private readonly IDBRepository<ProductionOrderItem> _orderItemsManipulations;
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<Warehouse> _wareHouseManipulations;
        private readonly IDBRepository<ProductWorkFlow> _workFlowManipulations;
        private readonly IDBRepository<WorkflowState> _workFlowStatesManipulations;
        private readonly IDBRepository<ProductPackage> _packageItemsManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<WarehouseLocation> _wareHouseLocationManipulations;
        private readonly IDBRepository<ProductionOrderItemHistory> _productionOrderItemHistoryManipulations;
        //private readonly IDBRepository<Tool> _toolsManipulations;
        private readonly IDBRepository<ProductUnit> _productUnitTypeManipulations;
        private readonly IDBRepository<User> _userManipulations;
        private readonly IDBRepository<ReturnProduction> _returnProductionManipulations;
        private readonly IDBRepository<ReturnProductionItem> _returnProductionItemsManipulations;
        private readonly IDBRepository<ProductionStockHistory> _stockHistoryManipulations;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IDBRepository<WorkflowState> _workflowStateManipulations;
        private readonly IDBRepository<OrderModelYear> _orderModelYearManipulations;
        private readonly IDBRepository<Order> _saleOrdersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryManipulations;
        private readonly IDBRepository<ProductWarehouseLocation> _productDefaultWarehouseLocationManipulations;
        private readonly IDBRepository<ProductionOrderChecklist> _checklistManipulations;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;

        public ProductionOrderServices(IDBRepository<ProductionOrder> orderManipulations,
            IDBRepository<ProductionProduct> productionProductManipulations,
            IDBRepository<ProductionOrderItem> orderItemsManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<Warehouse> wareHouseManipulations,
            IDBRepository<ProductWorkFlow> workFlowManipulations,
            IDBRepository<ProductPackage> packageItemsManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<WarehouseLocation> wareHouseLocationManipulations,
            IDBRepository<ProductionOrderItemHistory> productionOrderItemHistoryManipulations,
            //IDBRepository<Tool> toolsManipulations,
            IDBRepository<ProductUnit> productUnitTypeManipulations,
            IDBRepository<User> userManipulations,
            IDBRepository<ReturnProduction> returnProductionManipulations,
            IDBRepository<ReturnProductionItem> returnProductionItemsManipulations,
            IDBRepository<ProductionStockHistory> stockHistoryManipulations,
            IDBRepository<WorkflowState> workflowStateManipulations,
            IDBRepository<OrderModelYear> orderModelYearManipulations,
            IDBRepository<Order> saleOrdersRepository,
            IDBRepository<Customer> customersRepository,
            IDBProcedureRepository dBProcedureManipulations,
            IDBRepository<WorkflowState> workFlowStatesManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IDBRepository<ProductStockHistory> productStockHistoryManipulations,
            IDBRepository<ProductWarehouseLocation> productDefaultWarehouseLocationManipulations,
            IDBRepository<ProductionOrderChecklist> checklistManipulations,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _orderManipulations = orderManipulations;
            _productionProductManipulations = productionProductManipulations;
            _orderItemsManipulations = orderItemsManipulations;
            _productManipulations = productManipulations;
            _wareHouseManipulations = wareHouseManipulations;
            _workFlowManipulations = workFlowManipulations;
            _packageItemsManipulations = packageItemsManipulations;
            _stockManipulations = stockManipulations;
            _wareHouseLocationManipulations = wareHouseLocationManipulations;
            _productionOrderItemHistoryManipulations = productionOrderItemHistoryManipulations;
            //_toolsManipulations = toolsManipulations;
            _productUnitTypeManipulations = productUnitTypeManipulations;
            _userManipulations = userManipulations;
            _returnProductionManipulations = returnProductionManipulations;
            _returnProductionItemsManipulations = returnProductionItemsManipulations;
            _stockHistoryManipulations = stockHistoryManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _workflowStateManipulations = workflowStateManipulations;
            _orderModelYearManipulations = orderModelYearManipulations;
            _saleOrdersRepository = saleOrdersRepository;
            _customersRepository = customersRepository;
            _configuration = configuration;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _productStockHistoryManipulations = productStockHistoryManipulations;
            _checklistManipulations = checklistManipulations;
            _workFlowStatesManipulations = workFlowStatesManipulations;
            _productDefaultWarehouseLocationManipulations = productDefaultWarehouseLocationManipulations;
            _authServices = authServices;
        }

        public async Task<ProductionOrderView> GetProductionOrderView(int id)
        {
            var allChecklists = await _checklistManipulations.GetMultiple(x => x.ProductionOrder_Id == id);
            ProductionOrderView productionOrderView = new ProductionOrderView();
            var orderObj = await _orderManipulations.GetSingle(x => x.Id == id);
            if (orderObj != null)
            {
                productionOrderView.Order = orderObj;
                productionOrderView.Started_Products = new List<ProductionItem>();
                productionOrderView.Not_Started_Products = new List<ProductionItem>();

                if (orderObj.SaleOrderId != null && orderObj.SaleOrderId != 0)
                {
                    var saleOrderObj = await _saleOrdersRepository.GetSingle(x => x.Id == orderObj.SaleOrderId);
                    if (saleOrderObj != null)
                    {
                        productionOrderView.SaleOrderNumber = saleOrderObj.Number != null ? saleOrderObj.Number.ToString() : string.Empty;
                        productionOrderView.SaleOrderName = saleOrderObj.Name;
                        var customerObj = await _customersRepository.GetSingle(x => x.Id == saleOrderObj.CustomerId);
                        if (customerObj != null)
                        {
                            productionOrderView.SaleOrderCustomerName = customerObj.Name;
                        }
                        productionOrderView.SaleOrderSharepointId = saleOrderObj.SharePoint_Id;
                        productionOrderView.SaleOrderResponsibleId = saleOrderObj.Responsible_Id;
                        productionOrderView.SaleOrderParticipants = saleOrderObj.Participant;
                        productionOrderView.SaleOrderProjectLeadId = saleOrderObj.ProjectLead_Id;
                        productionOrderView.SaleOrderStatus = saleOrderObj.Status;
                    }
                }

                var products = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithWorkflowAndIsPackage>();
                var allWorkFlows = await _workFlowManipulations.GetAll();
                var allWorkFlowStates = await _workFlowStatesManipulations.GetAll();
                var allWarehouses = await _wareHouseManipulations.GetAll();
                var allProductDefaultWarehouse = await _productDefaultWarehouseLocationManipulations.GetAll();

                var allUnits = await _productUnitTypeManipulations.GetAll();

                var allProductionProducts = await _productionProductManipulations.GetMultiple(x => x.Order_Id == orderObj.Id);
                var allProductionItems = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == orderObj.Id);

                var allProductionOrderItemIds = allProductionItems.Select(x => x.Id).ToList();
                var allProductionOrderItemHistories = await _productionOrderItemHistoryManipulations.GetMultiple(x => allProductionOrderItemIds.Contains(x.ProductionOrderItem_Id));

                var allReturnProduction = await _returnProductionManipulations.GetMultiple(x => x.Order_Id == id);
                var allProductPackages = await _packageItemsManipulations.GetAll();
                var allUsers = await _userManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();

                int count = 1;
                foreach (var item in allProductionProducts)
                {
                    var product = products.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (product != null)
                    {
                        ProductionItem productionItem = new ProductionItem();
                        productionItem.Items = new List<ProductionOrderItemViewModel>();
                        productionItem.Id = item.Id;
                        productionItem.Description = item.Description;
                        productionItem.Product_Id = product.Id;
                        productionItem.Product_Barcode = product.Barcode;
                        productionItem.Product_Number = product.Number;
                        productionItem.Product_Name = product.Name;
                        productionItem.BatchRequired = product.BatchRequired;
                        productionItem.Quantity = item.Quantity ?? 0;
                        productionItem.Remaining_Qty = item.Remaining_Qty ?? 0;
                        productionItem.Started_On = item.Started_On;

                        productionItem.Workflow_Id = product.Workflow_Id;

                        var unitObj = allUnits.FirstOrDefault(x => x.Id == product.UnitId);
                        if (unitObj != null)
                        {
                            productionItem.Unit_Name = unitObj.Name;
                        }

                        // check if the package have copywin on it's contents
                        if (product.IsPackage)
                        {
                            var contents = allProductPackages.Where(x => x.PackageId == item.Product_Id).ToList();
                            var isPackageHaveCopyWin = contents.Any(x => x.IsCopyWin != null && (bool)x.IsCopyWin);
                            if (isPackageHaveCopyWin)
                            {
                                productionItem.IsCopyWin = true;
                            }
                            else
                            {
                                productionItem.IsCopyWin = false;
                            }
                        }

                        var productWorkFlow = allWorkFlows.FirstOrDefault(x => x.Id == product.Workflow_Id);
                        if (productWorkFlow != null)
                        {
                            productionItem.States = item.WorkflowStates; // productWorkFlow.States;
                            productionItem.Is_Generate_WIN = productWorkFlow.Is_Generate_WIN ?? false;
                            productionItem.ProductWorkflowBatchFormat = productWorkFlow.BatchNumberFormat;
                        }

                        //get possible warehouse
                        var defaultWarehouse = allProductDefaultWarehouse.FirstOrDefault(x => x.ProductId == product.Id);
                        if (defaultWarehouse != null)
                        {
                            var warehouseObj = allWarehouses.FirstOrDefault(x => x.Id == defaultWarehouse.WarehouseId);
                            if (warehouseObj != null)
                            {
                                productionItem.Possible_Warehouse_Id = warehouseObj.Id;
                            }
                        }
                        var currentProductItems = allProductionItems.Where(x => x.ProductionItemId == item.Id && x.Order_Id == orderObj.Id
                        && x.Product_Id == item.Product_Id).ToList();

                        if (currentProductItems != null && currentProductItems.Any())
                        {
                            foreach (var productionOrderItem in currentProductItems)
                            {
                                ProductionOrderItemViewModel productionOrderItemViewModel = new ProductionOrderItemViewModel();
                                productionOrderItemViewModel.Date_On = productionOrderItem.Date_On;
                                productionOrderItemViewModel.Id = productionOrderItem.Id;
                                productionOrderItemViewModel.In_Production = productionOrderItem.In_Production;
                                productionOrderItemViewModel.Order_Id = productionOrderItem.Order_Id;
                                productionOrderItemViewModel.Produced = productionOrderItem.Produced;
                                productionOrderItemViewModel.Product_Id = productionOrderItem.Product_Id;
                                productionOrderItemViewModel.Status = productionOrderItem.Status;
                                productionOrderItemViewModel.User_Id = productionOrderItem.User_Id;
                                productionOrderItemViewModel.User_Id = productionOrderItem.User_Id;
                                productionOrderItemViewModel.Production_State = productionOrderItem.Production_State;
                                productionOrderItemViewModel.ProductionItemId = productionOrderItem.ProductionItemId;
                                productionOrderItemViewModel.WIN_Number = productionOrderItem.WIN_Number;
                                productionOrderItemViewModel.Is_Defect_Product = productionOrderItem.Is_Defect_Product;
                                productionOrderItemViewModel.Defect_Comments = productionOrderItem.Defect_Comments;

                                // Set Username
                                if (productionOrderItem.User_Id != null && productionOrderItem.User_Id != 0)
                                {
                                    var userObj = allUsers.FirstOrDefault(x => x.Id == productionOrderItem.User_Id);
                                    productionOrderItemViewModel.User_Name = userObj?.Name;
                                }
                                
                                productionOrderItemViewModel.Product_Name = product.Name;
                                productionOrderItemViewModel.Product_Number = product.Number;
                                productionOrderItemViewModel.Product_Barcode = product.Barcode;
                                int status = 0;
                                if (productionOrderItem.Status != null)
                                {
                                    status = Convert.ToInt32(productionOrderItem.Status);
                                }
                                var workFlowState = allWorkFlowStates.FirstOrDefault(x => x.Id == status);
                                if (workFlowState != null)
                                {
                                    productionOrderItemViewModel.Status_Text = workFlowState.Name;

                                    if (workFlowState.IsLastStep)
                                    {
                                        productionOrderItemViewModel.Completed_At = allProductionOrderItemHistories.Where(x => x.ProductionOrderItem_Id == productionOrderItem.Id).Max(x => x.Date_On);
                                    }
                                }

                                productionOrderItemViewModel.ChecklistCount = allChecklists.Count(x => x.ProductionOrderItemId == productionOrderItem.Id);

                                productionOrderItemViewModel.CompletedChecklistPercentage = 0;

                                if (productionOrderItemViewModel.ChecklistCount > 0)
                                {
                                    decimal totalChecklistsCount = productionOrderItemViewModel.ChecklistCount;
                                    decimal completedChecklistCount = allChecklists.Count(x => x.ProductionOrderItemId == productionOrderItem.Id && x.Status == Constants.CHECKLIST_STATUS_COMPLETED);

                                    productionOrderItemViewModel.CompletedChecklistPercentage = (completedChecklistCount / totalChecklistsCount) * 100;
                                }

                                if (productionOrderItemViewModel.CompletedChecklistPercentage > 0) productionOrderItemViewModel.CompletedChecklistPercentage = Math.Round(productionOrderItemViewModel.CompletedChecklistPercentage, 2, MidpointRounding.AwayFromZero);


                                var currentProductReturnProduction = allReturnProduction.Where(x => x.Product_Production_Id == productionOrderItem.Id && x.Status != null && x.Status.Equals(productionOrderItem.Status));
                                if (currentProductReturnProduction != null && currentProductReturnProduction.Any())
                                {
                                    productionOrderItemViewModel.Having_Return_Production = true;
                                }

                                if ((productionItem.BatchRequired || productionItem.Is_Generate_WIN) && !productionItem.IsCopyWin)
                                {
                                    if (!string.IsNullOrEmpty(item.ImportedBatchNumber))
                                    {
                                        productionOrderItemViewModel.ProductBatchNumberFormat = item.ImportedBatchNumber;
                                    }
                                    else
                                    {
                                        productionOrderItemViewModel.ProductBatchNumberFormat = generateBatchNumberForProduction(productionItem, productionOrderView.Order.Number, count);
                                    }
                                }

                                productionItem.Items.Add(productionOrderItemViewModel);
                                count++;
                            }

                            productionOrderView.Started_Products.Add(productionItem);
                        }
                        else
                        {
                            if ((productionItem.BatchRequired || productionItem.Is_Generate_WIN) && !productionItem.IsCopyWin)
                            {
                                if (!string.IsNullOrEmpty(item.ImportedBatchNumber))
                                {
                                    productionItem.ProductWorkflowBatchFormat = item.ImportedBatchNumber;
                                }
                                else
                                {
                                    productionItem.ProductWorkflowBatchFormat = generateBatchNumberForProduction(productionItem, productionOrderView.Order.Number, count);
                                }
                            }
                            productionOrderView.Not_Started_Products.Add(productionItem);
                            count++;
                        }
                    }
                }
            }

            return productionOrderView;
        }

        private string generateBatchNumberForProduction(ProductionItem productionItem, string orderNumber,  int count)
        {
            // set product batch format!
            string productName = !string.IsNullOrEmpty(productionItem.Product_Name) ? Regex.Replace(productionItem.Product_Name.Trim(), @"\[\]|\s+", "") : string.Empty;
            if (productName.Length > 10)
            {
                productName = productName.Substring(0, 10);
            }
            string rowNumber = count.ToString().PadLeft(3, '0');
            string batchPlaceHolders = productionItem.ProductWorkflowBatchFormat.Replace("{prod_order_number}", orderNumber);
            batchPlaceHolders = batchPlaceHolders.Replace("{production_row_number}", rowNumber);
            batchPlaceHolders = batchPlaceHolders.Replace("{description}", productName);

            return batchPlaceHolders;
        }

        public async Task<List<ProductionOrderViewByProduct>> GetProductionOrderViewByProducts()
        {
            List<ProductionOrderViewByProduct> result = new List<ProductionOrderViewByProduct>();
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var allProductionProducts = await _productionProductManipulations.GetAll();
            var allProductionProductOrderIds = allProductionProducts.Select(x => x.Order_Id).ToList();

            var allProductionItems = await _orderItemsManipulations.GetAll();
            var allOrders = await _orderManipulations.GetAll();

            foreach (var item in allProductionProducts)
            {
                var orderObj = allOrders.FirstOrDefault(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    ProductionOrderViewByProduct productionOrderViewByProduct = new ProductionOrderViewByProduct();
                    productionOrderViewByProduct.Order_Id = orderObj.Id;
                    productionOrderViewByProduct.Order_Number = orderObj.Number;
                    productionOrderViewByProduct.Delivery_Date = orderObj.Delivery_Date;
                    productionOrderViewByProduct.End_Date = orderObj.End_Date;
                    productionOrderViewByProduct.Start_Date = orderObj.Start_Date;
                    productionOrderViewByProduct.Status = orderObj.Status;
                    productionOrderViewByProduct.Ordered = item.Quantity;

                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (productObj != null)
                    {
                        productionOrderViewByProduct.Product_Id = productObj.Id;
                        productionOrderViewByProduct.Product_Name = $"{productObj.Number} - {productObj.Name}";
                        var currentProductProductionItems = allProductionItems.Where(x => x.Product_Id == item.Product_Id && x.Order_Id == item.Order_Id && x.ProductionItemId == item.Id);
                        if (currentProductProductionItems != null && currentProductProductionItems.Any())
                        {
                            if (productionOrderViewByProduct.Started_Date == null)
                            {
                                productionOrderViewByProduct.Started_Date = currentProductProductionItems.OrderBy(x => x.Date_On).FirstOrDefault().Date_On;
                            }
                            productionOrderViewByProduct.In_Production = currentProductProductionItems.Sum(x => x.In_Production);
                            productionOrderViewByProduct.Produced = currentProductProductionItems.Sum(x => x.Produced);
                            productionOrderViewByProduct.In_Production = productionOrderViewByProduct.In_Production - productionOrderViewByProduct.Produced;
                            var winNumbers = currentProductProductionItems.Where(x => x.WIN_Number != null && !string.IsNullOrEmpty(x.WIN_Number)).Select(x => x.WIN_Number).ToList();
                            productionOrderViewByProduct.WIN_Number = JsonConvert.SerializeObject(winNumbers);
                        }
                    }
                    result.Add(productionOrderViewByProduct);
                }
            }
            return result;
        }

        public async Task<List<ProductionOrderViewByInProduction>> GetProductionOrderViewByInProductions()
        {
            List<ProductionOrderViewByInProduction> result = new List<ProductionOrderViewByInProduction>();
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var allProductionProducts = await _productionProductManipulations.GetAll();
            var allProductionItems = await _orderItemsManipulations.GetAll();
            var allOrders = await _orderManipulations.GetAll();
            var allUsers = await _userManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var allWorkflowStates = await _workflowStateManipulations.GetAll();

            var firstState = allWorkflowStates.FirstOrDefault(x => x.IsFirstStep);
            if (firstState == null) firstState = new WorkflowState();
            var lastState = allWorkflowStates.FirstOrDefault(x => x.IsLastStep);
            if (lastState == null) lastState = new WorkflowState();

            foreach (var item in allProductionProducts)
            {
                var orderObj = allOrders.FirstOrDefault(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    var currentProductProductionItems = allProductionItems.Where(x => x.Status != null && !x.Status.Equals(firstState.Id) && !x.Status.Equals(lastState.Id) &&
                    x.Product_Id == item.Product_Id && x.Order_Id == item.Order_Id).ToList();

                    if (currentProductProductionItems != null && currentProductProductionItems.Count > 0)
                    {
                        foreach (var productionItem in currentProductProductionItems)
                        {
                            ProductionOrderViewByInProduction productionOrderViewByProduct = new ProductionOrderViewByInProduction();
                            productionOrderViewByProduct.Order_Id = orderObj.Id;
                            productionOrderViewByProduct.Order_Number = orderObj.Number;
                            productionOrderViewByProduct.Status = productionItem.Status ?? 0;
                            var getStatus = allWorkflowStates.FirstOrDefault(x => x.Id == Convert.ToInt32(productionItem.Status));
                            //productionOrderViewByProduct.Status = orderObj.Status;
                            if (getStatus != null)
                            {
                                productionOrderViewByProduct.Status_Text = getStatus.Name;
                            }

                            productionOrderViewByProduct.Qty = item.Quantity;
                            productionOrderViewByProduct.Date = productionItem.Date_On;

                            var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                            if (productObj != null)
                            {
                                productionOrderViewByProduct.Product_Id = productObj.Id;
                                productionOrderViewByProduct.Product_Number = productObj.Number;
                                productionOrderViewByProduct.Product_Name = productObj.Name;

                            }
                            productionOrderViewByProduct.In_Production = productionItem.In_Production;
                            productionOrderViewByProduct.WIN_Number = productionItem.WIN_Number;

                            var userObj = allUsers.FirstOrDefault(x => x.Id == productionItem.User_Id);
                            if (userObj != null)
                            {
                                productionOrderViewByProduct.User = $"{userObj.Name}";
                            }

                            result.Add(productionOrderViewByProduct);
                        }
                    }
                }
            }
            return result;
        }

        public async Task<ProductionOrderReport> GetProductionOrderReport(ProductionOrderReportFilter filter)
        {
            ProductionOrderReport productionOrderReport = new ProductionOrderReport();
            var orderObj = await _orderManipulations.GetSingle(x => x.Id == filter.Order_Id);
            var getAllStates = await _workflowStateManipulations.GetAll();

            var firstState = getAllStates.FirstOrDefault(x => x.IsFirstStep);
            if (firstState == null) firstState = new WorkflowState();
            var lastState = getAllStates.FirstOrDefault(x => x.IsLastStep);
            if (lastState == null) lastState = new WorkflowState();

            if (orderObj != null)
            {
                productionOrderReport.Order = orderObj;
                //productionOrderReport.Tools = _toolsManipulations.GetAll();

                var allProducts = await _productManipulations.GetMultiple(x => !x.Number.StartsWith("99"));//27.05.2019 custom condition applied on request by Vitali
                var allProductionItems = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == orderObj.Id && x.Status != null && !x.Status.Equals(firstState.Id) && !x.Status.Equals(lastState.Id));
                var allPackageItems = await _packageItemsManipulations.GetAll();
                var allUnitTypes = await _productUnitTypeManipulations.GetAll();

                productionOrderReport.ProductionOrderReportPerStates = new List<ProductionOrderReportPerState>();

                var allProductionProducts = new List<ProductionProduct>();
                if (filter.Product_Id == 0)
                {
                    var productionProducts = await _productionProductManipulations.GetMultiple(x => x.Order_Id == orderObj.Id);
                    allProductionProducts = productionProducts.ToList();
                }
                else
                {
                    allProductionItems = allProductionItems.Where(x => x.Product_Id == filter.Product_Id).ToList();
                    var productionProducts = await _productionProductManipulations.GetMultiple(x => x.Order_Id == orderObj.Id && x.Product_Id == filter.Product_Id);
                    allProductionProducts = productionProducts.ToList();
                }

                var groupedByStatusAndProduct = allProductionItems.GroupBy(x => new { x.ProductionItemId, x.Product_Id, x.Status });
                foreach (var item in groupedByStatusAndProduct)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.Key.Product_Id);
                    if (productObj != null)
                    {
                        ProductionOrderReportPerState productionOrderReportPerState = new ProductionOrderReportPerState();
                        if (item.Key.Status != 0)
                        {
                            var getWorkflowState = getAllStates.FirstOrDefault(x => x.Id == item.Key.Status);
                            productionOrderReportPerState.State = getWorkflowState != null ? getWorkflowState.Name : "";
                        }
                        productionOrderReportPerState.Started_Date = item.FirstOrDefault().Date_On;
                        productionOrderReportPerState.Product = new ProductionOrderPerProduct();
                        productionOrderReportPerState.Product.Product_Id = productObj.Id;
                        productionOrderReportPerState.Product.Product_Number = productObj.Number;
                        productionOrderReportPerState.Product.Product_Name = productObj.Name;

                        ////product extra info
                        //productionOrderReportPerState.Product.Plan_Weight = productObj.Plan_Weight;
                        //productionOrderReportPerState.Product.Forging_Weight = productObj.Forging_Weight;
                        //productionOrderReportPerState.Product.Plan_Measure_1 = productObj.Plan_Measure_1;
                        //productionOrderReportPerState.Product.Plan_Measure_2 = productObj.Plan_Measure_2;
                        //productionOrderReportPerState.Product.Plan_Measure_3 = productObj.Plan_Measure_3;
                        //productionOrderReportPerState.Product.Forging_Measure_1 = productObj.Forging_Measure_1;
                        //productionOrderReportPerState.Product.Forging_Measure_2 = productObj.Forging_Measure_2;
                        //productionOrderReportPerState.Product.Forging_Measure_3 = productObj.Forging_Measure_3;
                        //productionOrderReportPerState.Product.Order_Measure_1 = productObj.Order_Measure_1;
                        //productionOrderReportPerState.Product.Order_Measure_2 = productObj.Order_Measure_2;

                        productionOrderReportPerState.Product.In_Production = item.Sum(x => x.In_Production);
                        productionOrderReportPerState.Product.Produced = item.Sum(x => x.Produced);

                        var productionItems = allProductionProducts.Where(x => x.Product_Id == productObj.Id && x.Order_Id == orderObj.Id);
                        if (productionItems != null)
                        {
                            productionOrderReportPerState.Product.Ordered = productionItems.Sum(x => x.Quantity);
                        }

                        productionOrderReportPerState.RawMaterials = new List<RawMaterialViewForProductionOrderReport>();
                        var currentProductRawMaterials = allPackageItems.Where(x => x.PackageId == productObj.Id
                                                && x.Operation_Type != null && x.Operation_Type.Equals(item.Key.Status)).ToList();
                        foreach (var materialItem in currentProductRawMaterials)
                        {
                            var materialObj = allProducts.FirstOrDefault(x => x.Id == materialItem.ProductId);
                            if (materialObj != null)
                            {
                                RawMaterialViewForProductionOrderReport rawMaterialView = new RawMaterialViewForProductionOrderReport();
                                rawMaterialView.Product_Id = productObj.Id;
                                rawMaterialView.RawMaterial_Id = materialObj.Id;
                                rawMaterialView.RawMaterial_Number = materialObj.Number;
                                rawMaterialView.RawMaterial_Name = materialObj.Name;
                                rawMaterialView.In_Production = productionOrderReportPerState.Product.In_Production * materialItem.Qty;
                                rawMaterialView.Produced = productionOrderReportPerState.Product.Produced * materialItem.Qty;
                                rawMaterialView.Rest = rawMaterialView.In_Production - rawMaterialView.Produced;
                                var unitObj = allUnitTypes.FirstOrDefault(x => x.Id == materialObj.UnitId);
                                if (unitObj != null)
                                {
                                    rawMaterialView.Unit = unitObj.Name;
                                }
                                productionOrderReportPerState.RawMaterials.Add(rawMaterialView);
                            }
                        }

                        productionOrderReport.ProductionOrderReportPerStates.Add(productionOrderReportPerState);
                    }
                }
            }
            return productionOrderReport;
        }

        public async Task<List<DailyProductionReport>> GetDailyProductionReports(DailyProductionRequest filter)
        {
            List<DailyProductionReport> dailyProductions = new List<DailyProductionReport>();
            var allProductionProducts = await _productionProductManipulations.GetAll();
            var allProductionItems = await _orderItemsManipulations.GetAll();
            if (filter != null)
            {
                if (filter.Products != null && filter.Products.Count > 0)
                {
                    allProductionItems = allProductionItems.Where(x => filter.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (filter.Employess != null && filter.Employess.Count > 0)
                {
                    allProductionItems = allProductionItems.Where(x => filter.Employess.Contains((int)x.User_Id)).ToList();
                }
                if (filter.Start != null)
                {
                    allProductionProducts = allProductionProducts.Where(x => x.Started_On != null && x.Started_On >= filter.Start).ToList();
                }
                if (filter.End != null)
                {
                    allProductionItems = allProductionItems.Where(x => x.Date_On != null && x.Date_On >= filter.Start).ToList();
                }
            }
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var allUsers = await _userManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
            foreach (var item in allProductionItems)
            {
                DailyProductionReport productionReport = new DailyProductionReport();
                var getProduct = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                var getUser = allUsers.FirstOrDefault(x => x.Id == item.User_Id);
                var getProductionProduct = allProductionProducts.FirstOrDefault(x => x.Product_Id == item.Product_Id && x.Order_Id == item.Order_Id);
                if (getProduct != null)
                {
                    productionReport.Product_Id = item.Product_Id;
                    productionReport.Product_Number = getProduct.Number;
                    productionReport.Product_Name = getProduct.Name;
                    productionReport.Started_On = getProductionProduct != null ? getProductionProduct.Started_On : null;
                    productionReport.Completed_On = item.Date_On;
                    productionReport.Completed_By = getUser != null ? getUser.Name : string.Empty;
                    productionReport.ProducedQty = item.Produced ?? 0;
                    productionReport.Qty = item.In_Production ?? 0;
                    productionReport.WIN_Number = item.WIN_Number;
                }
                dailyProductions.Add(productionReport);
            }
            return dailyProductions;
        }

        public async Task<List<StockAvailabilityModel>> GetStockAvailabilities(int orderId)
        {
            List<StockAvailabilityModel> result = new List<StockAvailabilityModel>();
            var productionProducts = await _productionProductManipulations.GetMultiple(x => x.Order_Id == orderId);
            var allProductionItems = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == orderId);
            var allPackageItems = await _packageItemsManipulations.GetAll();
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnit>();
            var allUnits = await _productUnitTypeManipulations.GetAll();
            var allStocks = await _stockManipulations.GetAll();
            foreach (var item in productionProducts)
            {
                var currentProducts = allPackageItems.Where(x => x.PackageId == item.Product_Id);
                foreach (var productItem in currentProducts)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == productItem.ProductId);
                    if (productObj != null)
                    {
                        var stocks = allStocks.Where(x => x.ProductId == productObj.Id);
                        var stockVal = stocks.Sum(x => x.OnStock);
                        StockAvailabilityModel stockAvailability = new StockAvailabilityModel();
                        stockAvailability.ProductId = productObj.Id;
                        stockAvailability.ProductName = productObj.Name;
                        stockAvailability.ProductNumber = productObj.Number;

                        var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                        if (unitObj != null)
                        {
                            stockAvailability.Unit = unitObj.Name;
                        }

                        stockAvailability.AvailableQty = stockVal;
                        decimal qty = item.Quantity ?? 0;
                        decimal packageQty = productItem.Qty ?? 0;

                        decimal producedQty = allProductionItems.Where(x => x.ProductionItemId == item.Id && x.Order_Id == orderId && x.Product_Id == item.Product_Id).Sum(x => x.Produced ?? 0);
                        decimal remainingToProduce = qty - producedQty;
                        if (remainingToProduce > 0)
                        {
                            var requiredQty = remainingToProduce * packageQty;
                            stockAvailability.RequiredQty = requiredQty;

                            result.Add(stockAvailability);
                        }
                    }
                }
            }

            List<StockAvailabilityModel> finalResult = new List<StockAvailabilityModel>();
            //group the rows by product
            if (result != null && result.Count > 0)
            {
                var groupedByProductList = result.GroupBy(x => x.ProductId);
                foreach (var groupedByProduct in groupedByProductList)
                {
                    var firstRecord = groupedByProduct.FirstOrDefault();
                    firstRecord.RequiredQty = groupedByProduct.Sum(x => x.RequiredQty);//sum only the required qty
                    finalResult.Add(firstRecord);
                }
            }
            finalResult = finalResult.OrderBy(x => x.ProductNumber).ToList();
            return finalResult;
        }

        public void AddOrderItemHistory(ProductionOrderItem newItem, bool add_a_sec_extra = false)
        {
            ProductionOrderItemHistory history = new ProductionOrderItemHistory();
            history.Date_On = newItem.Date_On;
            history.In_Production = newItem.In_Production;
            history.Produced = newItem.Produced;
            history.ProductionOrderItem_Id = newItem.Id;
            history.Product_Id = newItem.Product_Id;
            history.Status = newItem.Status;
            history.User_Id = _authServices.GetUserId(); // newItem.User_Id
            history.Created_On = DateTime.Now;
            history.ProductionItemId = newItem.ProductionItemId;
            history.WIN_Number = newItem.WIN_Number;
            history.WarehouseId = newItem.WarehouseId;
            history.LocationId = newItem.LocationId;
            history.Is_Defect_Product = newItem.Is_Defect_Product;
            history.Defect_Comments = newItem.Defect_Comments;
            if (add_a_sec_extra)
            {
                history.Created_On = history.Created_On.Value.AddSeconds(1);
            }
            history.Comments = newItem.Comments;

            _productionOrderItemHistoryManipulations.Add(history);
        }

        public async Task<ReturnProductsWrapper> GetRawMaterialsWhichCanBeReturned(int productId, int order_id, int product_production_id, string status)
        {

            var allWorkflowsList = await _workFlowManipulations.GetAll();
            var allWorkflows = allWorkflowsList.ToList();
            ReturnProductsWrapper returnProductsWrapper = new ReturnProductsWrapper();

            returnProductsWrapper.ExistingProducts = new List<ReturnProductExistingItem>();

            var products = new List<Product>();

            var productsInStock = await _dBProcedureManipulations.GetProductStockModels();
            var returnOrderObj = await _returnProductionManipulations.GetSingle(x => x.Order_Id == order_id && x.Product_Production_Id == product_production_id && x.Status != null && x.Status.Equals(status));

            decimal producedQty = 1;
            var productionItem = await _orderItemsManipulations.GetById(product_production_id);
            if (productionItem != null)
            {
                producedQty = productionItem.In_Production ?? 0;
            }
            if (producedQty == 0) producedQty = 1;

            var allProducts = await _productManipulations.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);

            // List<ProductPackage> packageItems = new List<ProductPackage>();
            var packageItems = await _packageItemsManipulations.GetMultiple(x => x.PackageId == productId && x.Operation_Type != null && x.Operation_Type.Equals(status));


            //get all return items
            {
                List<int> alreadyReturnedProducts = new List<int>();
                if (returnOrderObj != null)
                {
                    var returnOrderItems = await _returnProductionItemsManipulations.GetMultiple(x => x.ReturnProduction_Id == returnOrderObj.Id && x.Section != null && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_RETURN));
                    if (returnOrderItems != null && returnOrderItems.Any())
                    {
                        alreadyReturnedProducts = returnOrderItems.Select(x => x.Product_Id).ToList();
                    }
                }

                foreach (var item in packageItems)
                {
                    var rawMaterialObj = allProducts.FirstOrDefault(x => x.Id == (int)item.ProductId);
                    if (rawMaterialObj != null)
                    {
                        var getWorkFlow = allWorkflows.Find(x => x.Id == rawMaterialObj.Workflow_Id);
                        if (!alreadyReturnedProducts.Contains(rawMaterialObj.Id) && item.Qty <= 0)
                        {
                            if (!products.Any(x => x.Id == rawMaterialObj.Id))
                            {
                                var isBatch = rawMaterialObj.BatchRequired;
                                rawMaterialObj.BatchRequired = isBatch || getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN);
                                products.Add(rawMaterialObj);
                            }

                            ReturnProductExistingItem returnProductExistingItem = new ReturnProductExistingItem();
                            returnProductExistingItem.Product_Id = rawMaterialObj.Id;
                            returnProductExistingItem.Qty = item.Qty * producedQty;
                            returnProductExistingItem.OriginalQty = item.Qty;
                            returnProductExistingItem.IsCopyWin = item.IsCopyWin ?? false;

                            if (rawMaterialObj.StockItem == true)
                            {
                                returnProductExistingItem.ProductInStocks = productsInStock.Where(x => x.ProductId == rawMaterialObj.Id).ToList();
                            }
                            else
                            {
                                returnProductExistingItem.ProductInStocks = new List<DTO.Production.ProductStockModel>();
                            }

                            returnProductExistingItem.IsStockItem = rawMaterialObj.StockItem ?? false;
                            returnProductsWrapper.ExistingProducts.Add(returnProductExistingItem);
                        }
                    }
                }
            }

            returnProductsWrapper.TakeoutExistingProducts = new List<ReturnProductExistingItem>();

            //get all take items
            {
                List<int> alreadyReturnedProducts = new List<int>();
                if (returnOrderObj != null)
                {
                    var returnOrderItems = await _returnProductionItemsManipulations.GetMultiple(x => x.ReturnProduction_Id == returnOrderObj.Id && x.Section != null && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_TAKE));
                    if (returnOrderItems != null && returnOrderItems.Any())
                    {
                        alreadyReturnedProducts = returnOrderItems.Select(x => x.Product_Id).ToList();
                    }
                }

                packageItems = packageItems.Where(x => x.Qty > 0).ToList();

                foreach (var item in packageItems)
                {
                    var rawMaterialObj = allProducts.FirstOrDefault(x => x.Id == (int)item.ProductId);
                    if (rawMaterialObj != null)
                    {
                        var getWorkFlow = allWorkflows.Find(x => x.Id == rawMaterialObj.Workflow_Id);
                        if (!alreadyReturnedProducts.Contains(rawMaterialObj.Id))
                        {
                            if (!products.Any(x => x.Id == rawMaterialObj.Id))
                            {
                                var isBatch = rawMaterialObj.BatchRequired;
                                rawMaterialObj.BatchRequired = isBatch || getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN);
                                products.Add(rawMaterialObj);
                            }

                            ReturnProductExistingItem returnProductExistingItem = new ReturnProductExistingItem();
                            returnProductExistingItem.Product_Id = rawMaterialObj.Id;
                            returnProductExistingItem.Qty = item.Qty * producedQty;
                            returnProductExistingItem.OriginalQty = item.Qty;
                            returnProductExistingItem.IsCopyWin = item.IsCopyWin ?? false;

                            if (rawMaterialObj.StockItem == true)
                            {
                                returnProductExistingItem.ProductInStocks = productsInStock.Where(x => x.ProductId == rawMaterialObj.Id).ToList();
                            }
                            else
                            {
                                returnProductExistingItem.ProductInStocks = new List<DTO.Production.ProductStockModel>();
                            }
                            
                            returnProductExistingItem.IsStockItem = rawMaterialObj.StockItem ?? false;
                            returnProductsWrapper.TakeoutExistingProducts.Add(returnProductExistingItem);
                        }
                    }
                }
            }
            returnProductsWrapper.Products = products;
            return returnProductsWrapper;
        }

        public async Task<List<ProductionOrderItem>> UpdateOrderItemsAndAdjustStock(int orderId, List<ProductionOrderItem> items, int warehouseId, int locationId, string batchNumber)
        {
            List<ProductionOrderItem> resultItems = new List<ProductionOrderItem>();
            var existingItems = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == orderId);
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
            var allWareHouse = await _wareHouseManipulations.GetAll();
            var allPackageItems = await _packageItemsManipulations.GetAll();
            var allStocks = await _stockManipulations.GetAll();
            var allWareHouseLocations = await _wareHouseLocationManipulations.GetAll();
            var allWorkflowStates = await _workflowStateManipulations.GetAll();

            var firstState = allWorkflowStates.FirstOrDefault(x => x.IsFirstStep);
            if (firstState == null) firstState = new WorkflowState();
            var lastState = allWorkflowStates.FirstOrDefault(x => x.IsLastStep);
            if (lastState == null) lastState = new WorkflowState();

            bool productionCompleted = true;

            if (items.Count == 0)
            {
                productionCompleted = false;
            }

            var userId = _authServices.GetUserId();

            // int new_count = 0;
            foreach (var item in items)
            {
                if (item.Id == 0)
                {
                    /* if (item.Date_On != null)
                     {
                         new_count++;
                         item.Date_On = item.Date_On.Value.Add(DateTime.Now.TimeOfDay).AddMinutes(new_count);
                     }*/

                    item.Order_Id = orderId;
                    //this is a new item
                    if (item.Status != 0)
                    {
                        if (!item.Status.Equals(firstState.Id))
                        {
                            //05.03.20 - as said by Vitali : no need of adjusting stock here as it will be done from take out.
                            // AdjustStock(item, allProducts, allWareHouse, allPackageItems, allStocks, allWareHouseLocations);

                            productionCompleted = false;
                        }

                        if (item.Status.Equals(lastState.Id))
                        {
                            item.Production_State = Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED;
                            item.WarehouseId = warehouseId;
                            item.LocationId = locationId;
                            item.BatchNumber = batchNumber;
                            item.WIN_Number = batchNumber;
                            //add product to stock
                            await AddProductToStockAsync(item, allProducts.ToList(), allWareHouse.ToList(), allStocks.ToList(), allWareHouseLocations.ToList(), warehouseId, locationId, batchNumber);
                        }
                    }
                    else
                    {
                        productionCompleted = false;
                    }

                    var newObj = await _orderItemsManipulations.Add(item);
                    //Add history
                    AddOrderItemHistory(newObj);
                    resultItems.Add(newObj);
                }
                else
                {
                    var matchingExistingObj = existingItems.FirstOrDefault(x => x.Id == item.Id);
                    /*if(matchingExistingObj != null && matchingExistingObj.Date_On != null && item.Date_On != null)
                    {
                        item.Date_On = item.Date_On.Value.Date.Add(matchingExistingObj.Date_On.Value.TimeOfDay);
                    }*/

                    //05.03.20 - as said by Vitali : no need of adjusting stock here as it will be done from take out.
                    // AdjustStock(item, allProducts, allWareHouse, allPackageItems, allStocks, allWareHouseLocations);
                    productionCompleted = false;

                    if (item.Status.Equals(lastState.Id))
                    {
                        //item.User_Id = userId;

                        //item.Date_On = DateTime.Now;

                        item.Production_State = Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED;
                        item.WarehouseId = warehouseId;
                        item.LocationId = locationId;
                        item.BatchNumber = batchNumber;
                        item.WIN_Number = batchNumber;
                        //add product to stock
                        await AddProductToStockAsync(item, allProducts.ToList(), allWareHouse.ToList(), allStocks.ToList(), allWareHouseLocations.ToList(), warehouseId, locationId, batchNumber);
                    }

                    //Add history
                    if (IsOrderItemChanged(item, matchingExistingObj))
                    {
                        AddOrderItemHistory(item);
                    }

                    matchingExistingObj.Date_On = item.Date_On;
                    matchingExistingObj.Id = item.Id;
                    matchingExistingObj.In_Production = item.In_Production;
                    matchingExistingObj.Order_Id = item.Order_Id;
                    matchingExistingObj.Produced = item.Produced;
                    matchingExistingObj.Product_Id = item.Product_Id;
                    matchingExistingObj.Status = item.Status;
                    matchingExistingObj.User_Id = item.User_Id;
                    matchingExistingObj.Comments = item.Comments;
                    matchingExistingObj.Production_State = item.Production_State;
                    matchingExistingObj.BatchNumber = item.BatchNumber;
                    matchingExistingObj.WIN_Number = item.BatchNumber;
                    var updatedObj = await _orderItemsManipulations.Update(matchingExistingObj, new Dictionary<string, object>());

                    resultItems.Add(updatedObj);
                }
            }

            if (productionCompleted)
            {
                //update order to complete status
                var orderObj = await _orderManipulations.GetSingle(x => x.Id == orderId);
                if (orderObj != null)
                {
                    orderObj.Status = Constants.PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED;

                    //when order is completed, if any sale order is related, change the status of it
                    if (orderObj.SaleOrderId != null && orderObj.SaleOrderId != 0)
                    {
                        var saleOrderObj = await _saleOrdersRepository.GetSingle(x => x.Id == orderObj.SaleOrderId);
                        if (saleOrderObj != null)
                        {
                            saleOrderObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING; // it was shipped on ROTOSTOP, but check here with Vitali
                        }
                    }
                }

            }


            return resultItems;
        }

        public bool IsOrderItemChanged(ProductionOrderItem newItem, ProductionOrderItem oldItem)
        {
            if (newItem.Date_On != null && oldItem.Date_On == null)
            {
                return true;
            }
            if (newItem.Date_On == null && oldItem.Date_On != null)
            {
                return true;
            }
            if (newItem.Date_On != null && oldItem.Date_On != null && newItem.Date_On.Value.Date != oldItem.Date_On.Value.Date)
            {
                return true;
            }

            if (newItem.In_Production != oldItem.In_Production)
            {
                return true;
            }
            if (newItem.Produced != oldItem.Produced)
            {
                return true;
            }
            if (newItem.Status != oldItem.Status)
            {
                return true;
            }
            if (newItem.User_Id != oldItem.User_Id)
            {
                return true;
            }
            return false;
        }

        async Task IProductionOrderServices.AddOrderItemHistory(ProductionOrderItem newItem, bool add_a_sec_extra)
        {
            ProductionOrderItemHistory history = new ProductionOrderItemHistory();
            history.Date_On = newItem.Date_On;
            history.In_Production = newItem.In_Production;
            history.Produced = newItem.Produced;
            history.ProductionOrderItem_Id = newItem.Id;
            history.Product_Id = newItem.Product_Id;
            history.Status = newItem.Status;
            history.User_Id = newItem.User_Id;
            history.Created_On = DateTime.Now;
            history.ProductionItemId = newItem.ProductionItemId;
            history.WIN_Number = newItem.WIN_Number;
            history.WarehouseId = newItem.WarehouseId;
            history.LocationId = newItem.LocationId;
            history.Is_Defect_Product = newItem.Is_Defect_Product;
            history.Defect_Comments = newItem.Defect_Comments;
            if (add_a_sec_extra)
            {
                history.Created_On = history.Created_On.Value.AddSeconds(1);
            }
            history.Comments = newItem.Comments;

            await _productionOrderItemHistoryManipulations.Add(history);
        }

        public async Task<string> GetWINNumber(int productId, bool hasWinAlready, string batchFormat)
        {
            return await GenerateWINNumber(productId, hasWinAlready, batchFormat);
        }

        public async Task<bool> ReduceCountForProductAsync(int productId)
        {
            var product = await _productManipulations.GetSingle(x => x.Id == productId);
            if (product != null)
            {
                var productWorkflow = await _workFlowManipulations.GetSingle(x => x.Id == product.Workflow_Id);
                if (productWorkflow != null && productWorkflow.StartNumber != null && productWorkflow.LastCount > 0)
                {
                    if (productWorkflow.StartNumber == productWorkflow.LastCount)
                    {
                        productWorkflow.LastCount = null;
                    }
                    else if (productWorkflow.LastCount > productWorkflow.StartNumber)
                    {
                        productWorkflow.LastCount--;
                    }
                    await _workFlowManipulations.Update(productWorkflow);
                }
            }

            //var orderModelYearObj = await _orderModelYearManipulations.GetSingle(x => x.Id != 0);  //x => x.ProductIdd == productId //changed as asked by Vitali on 13.1.2022 #13496
            //if (orderModelYearObj != null)
            //{
            //    if (orderModelYearObj.Count > 0)
            //    {
            //        orderModelYearObj.Count--;
            //    }
            //    await _orderModelYearManipulations.Update(orderModelYearObj);
            //}
            return true;
        }

        public async Task<string> GenerateProductToProduceReport()
        {
            var listOfPackages = await _productManipulations.GetMultiple(x => x.IsPackage && x.Workflow_Id != null && x.Workflow_Id != 0);
            var allPackages = listOfPackages.ToList().OrderBy(x => x.Number);
            var allInCompleteOrders = await _orderManipulations.GetMultiple(x => x.Status != Constants.ORDER_STATE_RECEIVED);
            var allProductionProducts = await _productionProductManipulations.GetAll();
            var allProductionOrderItems = await _orderItemsManipulations.GetAll();//get all not completed items
            var allProductionOrders = await _orderManipulations.GetAll();

            List<ProductToProduceReportModelPerOrder> resultsPerOrder = new List<ProductToProduceReportModelPerOrder>();

            var groupedByOrderList = allProductionProducts.GroupBy(x => x.Order_Id).ToList();
            foreach (var groupedByOrder in groupedByOrderList)
            {
                var productionOrder = allProductionOrders.FirstOrDefault(x => x.Id == groupedByOrder.Key);
                if (productionOrder != null)
                {
                    foreach (var currentProductionProduct in groupedByOrder)
                    {
                        decimal qty = currentProductionProduct.Quantity ?? 0;
                        decimal producedQty = allProductionOrderItems.Where(x => x.ProductionItemId == currentProductionProduct.Id && x.Order_Id == currentProductionProduct.Order_Id && x.Product_Id == currentProductionProduct.Product_Id).Sum(x => x.Produced ?? 0);
                        decimal remainingToProduce = qty - producedQty;

                        var resultPerOrder = resultsPerOrder.FirstOrDefault(x => x.OrderId == productionOrder.Id);
                        if (resultPerOrder == null)
                        {
                            resultPerOrder = new ProductToProduceReportModelPerOrder();
                            resultPerOrder.OrderId = productionOrder.Id;
                            resultPerOrder.OrderNumber = productionOrder.Number;
                            resultPerOrder.CountInProducts = new Dictionary<int, decimal>();
                            resultPerOrder.CountInProducts.Add(currentProductionProduct.Product_Id, remainingToProduce);

                            resultsPerOrder.Add(resultPerOrder);
                        }
                        else
                        {
                            if (resultPerOrder.CountInProducts.ContainsKey(currentProductionProduct.Product_Id))
                            {
                                resultPerOrder.CountInProducts[currentProductionProduct.Product_Id] = resultPerOrder.CountInProducts[currentProductionProduct.Product_Id] + remainingToProduce;
                            }
                            else
                            {
                                resultPerOrder.CountInProducts.Add(currentProductionProduct.Product_Id, remainingToProduce);
                            }
                        }
                    }

                }
            }

            List<ProductToProduceReportModel> models = new List<ProductToProduceReportModel>();
            foreach (var item in allPackages)
            {
                ProductToProduceReportModel model = new ProductToProduceReportModel();
                model.ProductName = item.Number;
                model.CountInOrders = new Dictionary<string, decimal>();
                foreach (var resultPerOrder in resultsPerOrder)
                {
                    decimal sumPerOrder = 0;
                    if (resultPerOrder.CountInProducts.ContainsKey(item.Id))
                    {
                        sumPerOrder = resultPerOrder.CountInProducts.Where(x => x.Key == item.Id).Sum(x => x.Value);
                    }
                    model.CountInOrders.Add(resultPerOrder.OrderNumber, sumPerOrder);
                }
                model.Sum = model.CountInOrders.Sum(x => x.Value);
                models.Add(model);
            }

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Produkt/artikkelnr";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = "Ordrenr";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                row++;

                worksheet.Cells[$"B{row}"].Value = "Sum";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                foreach (var item in models)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.ProductName;
                    worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Sum);
                    if (item.CountInOrders != null)
                    {
                        int column = 2;
                        foreach (var orderCount in item.CountInOrders)
                        {
                            column++;
                            var colName = CommonHelper.GetExcelColumnName(column);
                            worksheet.Cells[$"{colName}2"].Value = orderCount.Key;
                            worksheet.Cells[$"{colName}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(orderCount.Value);
                        }
                    }
                }


                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GetOrderNumber()
        {
            string number = string.Empty;
            var prefix = _configuration["ProductionOrderNumberPrefix"];
            int numStarts = 1000;
            var allOrders = await _orderManipulations.GetMultiple(x => !x.IsCreatedFromSaleOrder);
            if (allOrders != null && allOrders.Any())
            {
                List<int> numbersList = new List<int>();
                foreach (var item in allOrders)
                {
                    if (!string.IsNullOrEmpty(item.Number) && item.Number.Contains(prefix))
                    {
                        var splitted = item.Number.Split(prefix)[1];
                        if (!string.IsNullOrEmpty(splitted))
                        {
                            numbersList.Add(Convert.ToInt32(splitted));
                        }
                    }
                }
                if (numbersList.Count > 0)
                {
                    numStarts = numbersList.Max();
                    numStarts = numStarts + 1;
                }
            }

            number = $"{prefix}{numStarts}";

            return number;
        }

        private async Task AddProductToStockAsync(ProductionOrderItem item, List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts,
            List<Warehouse> allWareHouse, List<Stock> allStocks,
            List<WarehouseLocation> warehouseLocations,
            int warehouseId, int locationId, string batchNumber)
        {
            var productionProducts = await _productionProductManipulations.GetAll();
            var allWorkFlows = await _workFlowManipulations.GetAll();
            var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
            if (productObj != null)
            {
                var wareHouseObj = new Warehouse();
                // wareHouseObj = allWareHouse.FirstOrDefault(x => x.Department_Id == productObj.Department_Id);
                if (warehouseId != 0) wareHouseObj.Id = warehouseId;
                if (wareHouseObj.Id > 0)
                {
                    decimal stockPrevoiusQty = 0;
                    decimal qtyChange = 0;
                    decimal stockAfterQty = 0;

                    if (productObj != null)
                    {
                        //always what comes from production order is a new qty for stock, so add it as a new receivedorder record
                        // warehouse received order
                        WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                        receivedOrder.LocationId = locationId;
                        receivedOrder.ProductId = item.Product_Id;
                        receivedOrder.WarehouseId = warehouseId;
                        receivedOrder.ReceivedOn = DateTime.Now;
                        receivedOrder.ReceivedBy = _authServices.GetUserId();
                        receivedOrder.Is_Defect_Batch = item.Is_Defect_Product;
                        receivedOrder.Is_WIN = true;
                        receivedOrder.ReceivedQty = item.Produced ?? 0;
                        receivedOrder.AdjustedQty = 0;
                        receivedOrder.OrderItemId = 0;
                        receivedOrder.IsFromProductionOrder = true;
                        receivedOrder.BatchNumber = batchNumber;
                        receivedOrder.CostPrice = productObj.CostPrice;
                        receivedOrder.CostPriceNOK = productObj.CostPrice;
                        receivedOrder.Discounted = productObj.CostPrice;
                        receivedOrder.DiscountedNOK = productObj.CostPrice;
                        await _receivedOrdersManipulations.Add(receivedOrder);

                        if(locationId != 0 && warehouseId != 0)
                        {
                            // Adjust directly to Stock Table
                            var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == item.Product_Id
                                && x.LocationId == locationId
                                && x.WarehouseId == warehouseId);

                            if (stockObj == null)
                            {
                                Stock stock = new Stock();
                                stock.OnStock = item.Produced ?? 0;
                                stock.ProductId = item.Product_Id;
                                stock.WarehouseId = warehouseId;
                                stock.LocationId = locationId;
                                await _stockManipulations.Add(stock);

                                qtyChange = item.Produced ?? 0;
                                stockAfterQty = stock.OnStock;
                                stockPrevoiusQty = 0;
                            }
                            else
                            {
                                stockPrevoiusQty = stockObj.OnStock;
                                stockObj.OnStock = stockObj.OnStock + (item.Produced ?? 0);
                                await _stockManipulations.Update(stockObj, new Dictionary<string, object>());

                                qtyChange = item.Produced ?? 0;
                                stockAfterQty = stockObj.OnStock;
                            }
                        }
                    }

                    await calculateTotalStockOfProductAsync(productObj);

                    qtyChange = item.Produced ?? 0;

                    //add history
                    DateTime date = DateTime.Now;
                    decimal weight = productObj.Weight ?? 0;
                    ProductionStockHistory history = new ProductionStockHistory();
                    history.Date = date;
                    history.Product_Id = item.Product_Id;
                    history.Qty_Change = qtyChange;
                    history.Stock_After = stockAfterQty;
                    history.Stock_Before = stockPrevoiusQty;
                    history.Transaction_Type = Constants.STOCK_TRANSACTION_TYPE_PRODUCED;
                    history.Weight = weight;
                    history.Transaction_Ref_Id = item.Order_Id;
                    await _stockHistoryManipulations.Add(history);

                    //need to add product stock history
                    await updateProductStockHistoryAsync(item, productObj);
                }
            }
        }

        private async Task updateProductStockHistoryAsync(ProductionOrderItem orderItem, DTO_ProductSimplifiedManageReturnAndTakeOut productObj)
        {
            ProductStockHistory stock = new ProductStockHistory();
            stock.OrderId = orderItem.Order_Id;
            stock.ProductId = orderItem.Product_Id;
            stock.WarehouseId = orderItem.WarehouseId ?? 0;
            stock.LocationId = orderItem.LocationId ?? 0;
            stock.BatchNumber = orderItem.BatchNumber;

            stock.Qty = orderItem.Produced ?? 0;

            stock.Date = DateTime.Now;
            stock.ReceivedDate = DateTime.Now;
            stock.Type = Constants.PRODUCTION;

            stock.OrderItemId = orderItem.Id;

            if (orderItem.LocationId != null)
            {
                var locationId = orderItem.LocationId ?? 0;
                var locationObj = await _wareHouseLocationManipulations.GetById(locationId);
                if (locationObj != null)
                {
                    stock.LocationName = locationObj.Name;
                }
            }

            if (productObj != null)
            {
                stock.CostPrice = productObj.CostPrice;
                stock.CostPriceNOK = productObj.CostPrice;
                stock.Discounted = productObj.CostPrice;
                stock.DiscountedNOK = productObj.CostPrice;
            }
            await _productStockHistoryManipulations.Add(stock);
        }

        private async Task calculateTotalStockOfProductAsync(DTO_ProductSimplifiedManageReturnAndTakeOut productObj)
        {
            var products = await _stockManipulations.GetMultiple(x => x.ProductId == productObj.Id);
            if (products != null)
            {
                if (productObj != null)
                {
                    var productModelObj = await _productManipulations.GetSingle(x => x.Id == productObj.Id);
                    if (productModelObj != null)
                    {
                        productModelObj.Available = products.Sum(x => x.OnStock);
                        await _productManipulations.Update(productModelObj);
                    }
                }
            }
        }

        public async Task<bool> ReduceCountForProduct(int productId)
        {
            // var currentYear = DateTime.Now.Year;
            var orderModelYearObj = await _orderModelYearManipulations.GetSingle(x => x.Id != 0);  //x => x.ProductIdd == productId //changed as asked by Vitali on 13.1.2022 #13496
            if (orderModelYearObj != null)
            {
                if (orderModelYearObj.Count > 0)
                {
                    orderModelYearObj.Count--;
                }
                await _orderModelYearManipulations.Update(orderModelYearObj);
            }
            return true;
        }

        private async Task<string> GenerateWINNumber(int productId, bool hasWINAlready, string batchFormat)
        {
            var productPrefix = string.Empty;
            var product = await _productManipulations.GetSingle(x => x.Id == productId);
            int increaseCount = 0;
            if (product != null)
            {
                productPrefix = product.WIN_Prefix;
                var productWorkflow = await _workFlowManipulations.GetSingle(x => x.Id == product.Workflow_Id);
                if (productWorkflow != null && productWorkflow.StartNumber != null)
                {
                    string format = batchFormat;
                    bool hasNumberPlaceholder = format.Contains("{number}");
                    // batchPlaceHolders.Replace("{description}", productName);

                    if (hasNumberPlaceholder && !hasWINAlready)
                    {
                        var startNumber = (productWorkflow.StartNumber - 1) ?? 0;
                        increaseCount = productWorkflow.LastCount != null ? productWorkflow.LastCount ?? 0 : startNumber;
                        increaseCount++;
                        productWorkflow.LastCount = increaseCount;
                        await _workFlowManipulations.Update(productWorkflow);
                    }

                    format = format.Replace("{number}", increaseCount.ToString());

                    var winOrBatchNumber = $"{productPrefix}{format}";
                    return winOrBatchNumber;
                }
                return productPrefix;
            }
            return string.Empty;

            //var orderModelYearObj = await _orderModelYearManipulations.GetSingle(x => x.Id != 0);  //x => x.ProductIdd == productId //changed as asked by Vitali on 13.1.2022 #13496
            //if (orderModelYearObj == null)
            //{
            //    orderModelYearObj = new OrderModelYear();
            //    orderModelYearObj.ProductIdd = productId;
            //    if (orderModelYearObj.Count == null)
            //    {
            //        orderModelYearObj.Count = 0;
            //    }
            //    orderModelYearObj.Count++;
            //    await _orderModelYearManipulations.Add(orderModelYearObj);
            //}
            //else
            //{
            //    if (orderModelYearObj.Count == null)
            //    {
            //        orderModelYearObj.Count = 0;
            //    }
            //    if (!hasWINAlready)
            //    {
            //        if (orderModelYearObj.Count == 9999)
            //        {
            //            orderModelYearObj.Count = 0;
            //        }
            //        orderModelYearObj.Count++;
            //        await _orderModelYearManipulations.Update(orderModelYearObj);
            //    }
            //}
            //var currentYear = DateTime.Now.Year;
            //var modelNumber = "";
            //var lastDigitOfYear = currentYear % 10;
            //var lastTwoDigitsOfModelYear = 0;

            //if (orderModelYearObj != null && orderModelYearObj.ModelYear > 0)
            //{
            //    lastTwoDigitsOfModelYear = orderModelYearObj.ModelYear % 100;
            //}
            //var getMonthAlphabet = "";
            //var productPrefix = string.Empty;
            //var product = await _productManipulations.GetSingle(x => x.Id == productId);
            //if (product != null)
            //{
            //    productPrefix = product.WIN_Prefix;
            //}
            //getMonthAlphabet = GetMonthAlphebet();
            //modelNumber = orderModelYearObj.Count.ToString().PadLeft(4, '0');
            //var winNumber = $"{productPrefix}{modelNumber}{getMonthAlphabet}{lastDigitOfYear}{lastTwoDigitsOfModelYear}";
            //return winNumber;
        }

        private string GetMonthAlphebet()
        {
            var getMonthNumber = DateTime.Now.ToString("MM");
            getMonthNumber = (Convert.ToInt32(getMonthNumber) - 1).ToString();
            char[] alphabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            return alphabets[Convert.ToInt32(getMonthNumber)].ToString();
        }
    }
}

using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        //private readonly IDBRepository<StockHistory> _stockHistoryManipulations;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IDBRepository<WorkflowState> _workflowStateManipulations;
        //private readonly IDBRepository<OrderModelYear> _orderModelYearManipulations;
        private readonly IDBRepository<Order> _saleOrdersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryManipulations;
        private readonly IDBRepository<ProductWarehouseLocation> _productDefaultWarehouseLocationManipulations;
        //private readonly IDBRepository<Checklist> _checklistManipulations;
        private readonly IConfiguration _configuration;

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
            //IDBRepository<StockHistory> stockHistoryManipulations,
            IDBRepository<WorkflowState> workflowStateManipulations,
            //IDBRepository<OrderModelYear> orderModelYearManipulations,
            IDBRepository<Order> saleOrdersRepository,
            IDBRepository<Customer> customersRepository,
            IDBProcedureRepository dBProcedureManipulations,
            IDBRepository<WorkflowState> workFlowStatesManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IDBRepository<ProductStockHistory> productStockHistoryManipulations,
            IDBRepository<ProductWarehouseLocation> productDefaultWarehouseLocationManipulations,
            //IDBRepository<Checklist> checklistManipulations,
            IConfiguration configuration)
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
            //_stockHistoryManipulations = stockHistoryManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _workflowStateManipulations = workflowStateManipulations;
            //_orderModelYearManipulations = orderModelYearManipulations;
            _saleOrdersRepository = saleOrdersRepository;
            _customersRepository = customersRepository;
            _configuration = configuration;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _productStockHistoryManipulations = productStockHistoryManipulations;
            //_checklistManipulations = checklistManipulations;
            _workFlowStatesManipulations = workFlowStatesManipulations;
            _productDefaultWarehouseLocationManipulations = productDefaultWarehouseLocationManipulations;
        }

        public async Task<ProductionOrderView> GetProductionOrderView(int id)
        {

            //var allChecklists = await _checklistManipulations.GetMultiple(x => x.ProductionOrder_Id == id);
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
                        var customerObj = await _customersRepository.GetSingle(x => x.Id == saleOrderObj.CustomerId);
                        if (customerObj != null)
                        {
                            productionOrderView.SaleOrderCustomerName = customerObj.Name;
                        }
                    }
                }

                var products = await _productManipulations.GetAll();
                var allWorkFlows = await _workFlowManipulations.GetAll();
                var allWorkFlowStates = await _workFlowStatesManipulations.GetAll();
                var allWarehouses = await _wareHouseManipulations.GetAll();
                var allProductDefaultWarehouse = await _productDefaultWarehouseLocationManipulations.GetAll();

                var allProductionProducts = await _productionProductManipulations.GetMultiple(x => x.Order_Id == orderObj.Id);
                var allProductionItems = await _orderItemsManipulations.GetAll();
                var allReturnProduction = await _returnProductionManipulations.GetMultiple(x => x.Order_Id == id);
                var allProductPackages = await _packageItemsManipulations.GetAll();

                foreach (var item in allProductionProducts)
                {
                    var product = products.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (product != null)
                    {
                        ProductionItem productionItem = new ProductionItem();
                        productionItem.Items = new List<ProductionOrderItemViewModel>();
                        productionItem.Id = item.Id;
                        productionItem.Product_Id = product.Id;
                        productionItem.Product_Name = $"{product.Number} - {product.Name}";
                        productionItem.BatchRequired = product.BatchRequired;
                        productionItem.Quantity = item.Quantity ?? 0;
                        productionItem.Remaining_Qty = item.Remaining_Qty ?? 0;
                        productionItem.Started_On = item.Started_On;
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
                            productionItem.States = productWorkFlow.States;
                            productionItem.Is_Generate_WIN = productWorkFlow.Is_Generate_WIN ?? false;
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
                        && x.Product_Id == item.Product_Id).OrderByDescending(x => x.Date_On).ToList();

                        if (currentProductItems != null && currentProductItems.Count > 0)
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
                                productionOrderItemViewModel.Production_State = productionOrderItem.Production_State;
                                productionOrderItemViewModel.ProductionItemId = productionOrderItem.ProductionItemId;
                                productionOrderItemViewModel.WIN_Number = productionOrderItem.WIN_Number;
                                productionOrderItemViewModel.Is_Defect_Product = productionOrderItem.Is_Defect_Product;
                                productionOrderItemViewModel.Defect_Comments = productionOrderItem.Defect_Comments;
                                productionOrderItemViewModel.Product_Name = product.Name;
                                productionOrderItemViewModel.Product_Number = product.Number;
                                int status = 0;
                                if (productionOrderItem.Status != null)
                                {
                                    status = Convert.ToInt32(productionOrderItem.Status);
                                }
                                var workFlowState = allWorkFlowStates.FirstOrDefault(x => x.Id == status);
                                if (workFlowState != null)
                                {
                                    productionOrderItemViewModel.Status_Text = workFlowState.Name;
                                }

                                //productionOrderItemViewModel.ChecklistCount = allChecklists.Count(x => x.ProductionOrderItemId == productionOrderItem.Id);

                                var currentProductReturnProduction = allReturnProduction.Where(x => x.Product_Production_Id == productionOrderItem.Id && x.Status != null && x.Status.Equals(productionOrderItem.Status));
                                if (currentProductReturnProduction != null && currentProductReturnProduction.Count() > 0)
                                {
                                    productionOrderItemViewModel.Having_Return_Production = true;
                                }
                                productionItem.Items.Add(productionOrderItemViewModel);
                            }

                            productionOrderView.Started_Products.Add(productionItem);
                        }
                        else
                        {
                            productionOrderView.Not_Started_Products.Add(productionItem);
                        }
                    }
                }
            }

            return productionOrderView;
        }

        public async Task<List<ProductionOrderViewByProduct>> GetProductionOrderViewByProducts()
        {
            List<ProductionOrderViewByProduct> result = new List<ProductionOrderViewByProduct>();
            var allProducts = await _productManipulations.GetAll();
            var allProductionProducts = await _productionProductManipulations.GetAll();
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
                        if (currentProductProductionItems != null && currentProductProductionItems.Count() > 0)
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
            var allProducts = await _productManipulations.GetAll();
            var allProductionProducts = await _productionProductManipulations.GetAll();
            var allProductionItems = await _orderItemsManipulations.GetAll();
            var allOrders = await _orderManipulations.GetAll();
            var allUsers = await _userManipulations.GetAll();
            var allWorkflowStates = await _workflowStateManipulations.GetAll();

            foreach (var item in allProductionProducts)
            {
                var orderObj = allOrders.FirstOrDefault(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    var currentProductProductionItems = allProductionItems.Where(x => x.Status != null && !x.Status.Equals(Constants.PRODUCTION_ORDER_STATE_PLAN) && !x.Status.Equals(Constants.PRODUCTION_ORDER_STATE_PACK) &&
                    x.Product_Id == item.Product_Id && x.Order_Id == item.Order_Id).ToList();

                    if (currentProductProductionItems != null && currentProductProductionItems.Count > 0)
                    {
                        foreach (var productionItem in currentProductProductionItems)
                        {
                            ProductionOrderViewByInProduction productionOrderViewByProduct = new ProductionOrderViewByInProduction();
                            productionOrderViewByProduct.Order_Id = orderObj.Id;
                            productionOrderViewByProduct.Order_Number = orderObj.Number;
                            productionOrderViewByProduct.Status = productionItem.Status;
                            var getStatus = allWorkflowStates.FirstOrDefault(x => x.Id == Convert.ToInt32(productionItem.Status));
                            productionOrderViewByProduct.Status = orderObj.Status;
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
            if (orderObj != null)
            {
                productionOrderReport.Order = orderObj;
                //productionOrderReport.Tools = _toolsManipulations.GetAll();

                var allProducts = await _productManipulations.GetMultiple(x => !x.Number.StartsWith("99"));//27.05.2019 custom condition applied on request by Vitali
                var allProductionItems = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == orderObj.Id && x.Status != null && !x.Status.Equals(Constants.PRODUCTION_ORDER_STATE_PLAN) && !x.Status.Equals(Constants.PRODUCTION_ORDER_STATE_PACK));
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
                        if (!string.IsNullOrEmpty(item.Key.Status))
                        {
                            var getWorkflowState = getAllStates.FirstOrDefault(x => x.Id == Convert.ToInt32(item.Key.Status));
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
            var allProducts = await _productManipulations.GetAll();
            var allUsers = await _userManipulations.GetAll();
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
            var allProducts = await _productManipulations.GetAll();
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

            var allProducts = await _productManipulations.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);

            // List<ProductPackage> packageItems = new List<ProductPackage>();
            var packageItems = await _packageItemsManipulations.GetMultiple(x => x.PackageId == productId && x.Operation_Type != null && x.Operation_Type.Equals(status));


            //get all return items
            {
                List<int> alreadyReturnedProducts = new List<int>();
                if (returnOrderObj != null)
                {
                    var returnOrderItems = await _returnProductionItemsManipulations.GetMultiple(x => x.ReturnProduction_Id == returnOrderObj.Id && x.Section != null && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_RETURN));
                    if (returnOrderItems != null && returnOrderItems.Count() > 0)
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
                            returnProductExistingItem.Qty = item.Qty;
                            returnProductExistingItem.IsCopyWin = item.IsCopyWin ?? false;
                            returnProductExistingItem.ProductInStocks = productsInStock.Where(x => x.ProductId == rawMaterialObj.Id).ToList();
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
                    if (returnOrderItems != null && returnOrderItems.Count() > 0)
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
                            returnProductExistingItem.Qty = item.Qty;
                            returnProductExistingItem.IsCopyWin = item.IsCopyWin ?? false;
                            returnProductExistingItem.ProductInStocks = productsInStock.Where(x => x.ProductId == rawMaterialObj.Id).ToList();
                            returnProductsWrapper.TakeoutExistingProducts.Add(returnProductExistingItem);
                        }
                    }
                }
            }
            returnProductsWrapper.Products = products;
            return returnProductsWrapper;
        }

        public Task<List<ProductionOrderItem>> UpdateOrderItemsAndAdjustStock(int orderId, List<ProductionOrderItem> items, int warehouseId, int locationId, string batchNumber)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsOrderItemChanged(ProductionOrderItem newItem, ProductionOrderItem oldItem)
        {
            throw new NotImplementedException();
        }

        Task IProductionOrderServices.AddOrderItemHistory(ProductionOrderItem newItem, bool add_a_sec_extra)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetWINNumber(int productId, bool hasWinAlready)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ReduceCountForProduct(int productId)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateProductToProduceReport()
        {
            throw new NotImplementedException();
        }

        public Task<string> GetOrderNumber()
        {
            throw new NotImplementedException();
        }
    }
}

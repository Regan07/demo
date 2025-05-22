using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Services;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class StockSnapshotServices : IStockSnapshotServices
    {
        private readonly IConfiguration _configuration; 
        public StockSnapshotServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void AddStockSnapshot(Tenant tenant)
        {
            try
            {
                string info = $"Started with Tenant: {tenant.Domain}, AddStockSnapshot()";
                Log.Info(info);

                DBRepository<StockSnapshot> snapshotRepo = new DBRepository<StockSnapshot>(_configuration, tenant);
                DBRepository<StockTransaction> stockTransactionRepo = new DBRepository<StockTransaction>(_configuration, tenant);
                DBRepository<ProductStockHistory> productStockHistory = new DBRepository<ProductStockHistory>(_configuration, tenant);

                var allTransactions = stockTransactionRepo.GetAll();

                var allProductsIds = allTransactions.Select(x => x.ProductId).Distinct().ToList();

                var allPositiveProductHistories = productStockHistory.GetMultiple(x => allProductsIds.Contains(x.ProductId) && x.Qty > 0 && (x.Qty + (x.SoldQty ?? 0)) > 0 && x.WarehouseId != 0 && x.LocationId != 0);

                foreach (var transaction in allTransactions)
                {
                    DateTime fromDate = transaction.Date;

                    DateTime currentDate = DateTime.Now;

                    var allProductStockHistories = productStockHistory.GetMultiple(x => x.ProductId == transaction.ProductId && x.ReceivedDate.Value >= fromDate && x.WarehouseId != 0 && x.LocationId != 0);

                    if (allProductStockHistories.Any())
                    {
                        var groupByProducts = allProductStockHistories.Where(x => x.ReceivedDate.Value.Date == fromDate.Date).GroupBy(x => new { x.WarehouseId, x.LocationId });

                        if (groupByProducts.Any())
                        {
                            foreach (var product in groupByProducts)
                            {
                                var lastPositivePurchases = allPositiveProductHistories.Where(x => x.ReceivedDate.Value.Date <= fromDate.Date && x.Qty > 0 && (x.Qty + (x.SoldQty ?? 0)) > 0 && x.ProductId == transaction.ProductId && x.WarehouseId == product.Key.WarehouseId && x.LocationId == product.Key.LocationId).OrderBy(x => x.ReceivedDate).ToList();

                                var allStockHistory = allPositiveProductHistories.Where(x => x.Qty > 0 && (x.Qty + (x.SoldQty ?? 0)) > 0 && x.ProductId == transaction.ProductId && x.WarehouseId == product.Key.WarehouseId && x.LocationId == product.Key.LocationId).OrderBy(x => x.ReceivedDate).ToList();

                                var existingSnapShot = snapshotRepo.GetLast(x => x.Date.Date < fromDate.Date && x.ProductId == transaction.ProductId && x.WarehouseId == product.Key.WarehouseId && x.LocationId == product.Key.LocationId);
                                decimal previousDayStock = existingSnapShot != null ? existingSnapShot.Quantity : 0;

                                if (existingSnapShot != null)
                                {
                                    string stockInfo = $"Prev day stock info: {existingSnapShot.Id} from date {fromDate.Date} and stock val {previousDayStock}";
                                    Log.Info(stockInfo);
                                }

                                decimal productStock = previousDayStock;

                                decimal currentCost = 0;
                                decimal currentStock = 0;

                                decimal costForTheDay = 0;

                                foreach (var currentItem in product)
                                {
                                    UpdatePriceFromCCSheet(currentItem, lastPositivePurchases, tenant);

                                    var stockReceived = currentItem.Qty;
                                    productStock += stockReceived;

                                    if (stockReceived < 0)
                                    {
                                        decimal stockToBeDeducted = Math.Abs(stockReceived);

                                        NegativeStockAndUpdateHistory(ref stockToBeDeducted, transaction.ProductId, product.Key.WarehouseId, product.Key.LocationId, allStockHistory, tenant);
                                    }
                                }

                                List<StockSnapshotPrice> entries = new List<StockSnapshotPrice>();
                                // calculate the price for the day!
                                PositiveStockCostCalculation(ref productStock, ref currentCost, ref currentStock, lastPositivePurchases, entries);

                                // Save/Update the snapshot for the current date
                                var snapShotExists = snapshotRepo.GetSingle(x => x.Date == fromDate && x.ProductId == transaction.ProductId && x.WarehouseId == product.Key.WarehouseId && x.LocationId == product.Key.LocationId);
                                if (snapShotExists != null)
                                {
                                    snapShotExists.Quantity = productStock;
                                    snapshotRepo.Update(snapShotExists);
                                    AddOrUpdateStockSnapshotPriceData(tenant, snapShotExists, entries);
                                }
                                else
                                {
                                    var addedRecord = snapshotRepo.Add(new StockSnapshot() { Date = fromDate.Date.Date, ProductId = transaction.ProductId, WarehouseId = product.Key.WarehouseId, LocationId = product.Key.LocationId, Quantity = productStock });
                                    AddOrUpdateStockSnapshotPriceData(tenant, addedRecord, entries);
                                }
                            }
                        }
                    }
                    stockTransactionRepo.Delete(transaction);
                }
            }
            catch (Exception ex)
            {
                // send the mail about the error!
                string error = $"Tenant: {tenant.Domain}, AddStockSnapshot() - {ex.ToString()}";
                Log.Info(error);

                SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                var smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration(tenant);

                var peopleToNotifyOnRentalIssues = _configuration["PeopleToNotifyOnRentalIssues"];
                var toAddressesToNotifyIssues = peopleToNotifyOnRentalIssues.Split(';').ToList();

                string envName = _configuration["EnvName"];

                MailSender.SendMailAsync(smtpConfiguration, "noreply@avalia.no", toAddressesToNotifyIssues, null, null, $"Critical: {envName} :: {tenant.Domain} - Adding snapshot", error, null);
            }
        }

        private void AddOrUpdateStockSnapshotPriceData(Tenant tenant, StockSnapshot stockSnapshot, List<StockSnapshotPrice> prices)
        {
            DBRepository<StockSnapshotPrice> snapshotPriceRepo = new DBRepository<StockSnapshotPrice>(_configuration, tenant);

            var stockPrices = snapshotPriceRepo.GetMultiple(x => x.StockSnapshotId == stockSnapshot.Id);

            if (stockPrices.Any())
            {
                snapshotPriceRepo.DeleteMultiple(x => x.StockSnapshotId == stockSnapshot.Id);
            }

            if (prices.Any())
            {
                prices.ForEach(entry => entry.StockSnapshotId = stockSnapshot.Id);

                snapshotPriceRepo.AddMultiple(prices);
            }
        }

        private void PositiveStockCostCalculation(ref decimal productStock, ref decimal currentCost, ref decimal currentStock, List<ProductStockHistory> lastPositivePurchases, List<StockSnapshotPrice> entries)
        {
            decimal leftStock = productStock;
            int count = 0;
            while (leftStock > 0)
            {
                count++;
                if (lastPositivePurchases.Any())
                {
                    foreach (var lastPurchase in lastPositivePurchases)
                    {
                        decimal costPrice = (lastPurchase.UpdatedDiscountedNOKFromCCSheet ?? 0) == 0 ? (lastPurchase.DiscountedNOK ?? 0) : (lastPurchase.UpdatedDiscountedNOKFromCCSheet ?? 0);
                        decimal availQty = lastPurchase.Qty + (lastPurchase.SoldQty ?? 0);
                        if (availQty > 0)
                        {
                            decimal stockDeducted = Math.Min(leftStock, availQty);
                            leftStock -= stockDeducted;

                            entries.Add(new StockSnapshotPrice() { ProductStockHistoryId = lastPurchase.Id, Qty = stockDeducted, CostPrice = costPrice });

                            currentCost += stockDeducted * costPrice;
                            currentStock += stockDeducted;
                        }

                        if (leftStock == 0) break;
                    }
                }

                if (count > 10)
                {
                    Console.WriteLine($"There is something going on this product  {(lastPositivePurchases.Any() ? lastPositivePurchases[0].ProductId : 0)}");
                    throw new Exception($"There is something going on this product  {(lastPositivePurchases.Any() ? lastPositivePurchases[0].ProductId : 0)}");
                }
            }
        }

        private void NegativeStockAndUpdateHistory(ref decimal stockToBeDeducted,
            int productId, int warehouseId, int locationId,
            List<ProductStockHistory> allProductStockHistories,
            Tenant tenant)
        {
            decimal leftStock = stockToBeDeducted;
            DBRepository<ProductStockHistory> _productStockHistoryManipulations = new DBRepository<ProductStockHistory>(_configuration, tenant);

            while (leftStock > 0)
            {
                int index = 0;

                var purchases = GetAvailablePurchases(allProductStockHistories, productId, warehouseId, locationId);

                if (!purchases.Any(x => x.Qty + (x.SoldQty ?? 0) > 0))
                {
                    break;
                }

                foreach (var lastPurchase in purchases)
                {
                    decimal availQty = lastPurchase.Qty + (lastPurchase.SoldQty ?? 0);
                    if (availQty > 0)
                    {
                        decimal stockDeducted = Math.Min(leftStock, availQty);
                        leftStock -= stockDeducted;

                        lastPurchase.SoldQty = ((lastPurchase.SoldQty ?? 0) + (stockDeducted * -1));
                        _productStockHistoryManipulations.Update(lastPurchase);

                        int findInAllPurchaseIndex = allProductStockHistories.FindIndex(x => x.Id == lastPurchase.Id);
                        if (findInAllPurchaseIndex != -1)
                        {
                            allProductStockHistories[findInAllPurchaseIndex].SoldQty = lastPurchase.SoldQty;
                        }

                        if (leftStock == 0) break;
                    }
                    index++;
                }
            }
        }

        private void UpdatePriceFromCCSheet(ProductStockHistory currentItem, List<ProductStockHistory> lastPositivePurchases, Tenant tenant)
        {
            if (currentItem.Type == "ccsheet" && currentItem.Qty == 0)
            {
                DBRepository<ProductStockHistory> _productStockHistoryManipulations = new DBRepository<ProductStockHistory>(_configuration, tenant);

                DBRepository<CCSheet> _ccsheetRepo = new DBRepository<CCSheet>(_configuration, tenant);
                DBRepository<CCSheetItem> _ccsheetItemRepo = new DBRepository<CCSheetItem>(_configuration, tenant);

                decimal stockQty = 0;
                var ccsheetObj = _ccsheetRepo.GetSingle(x => x.Id == currentItem.OrderId && x.WarehouseId == currentItem.WarehouseId);
                if (ccsheetObj != null)
                {
                    var sheetItems = _ccsheetItemRepo.GetMultiple(x => x.CCSheetId == ccsheetObj.Id && x.ProductId == currentItem.ProductId && x.LocationId == currentItem.LocationId && x.OnStock == x.Counted); // if has full count!
                    if (sheetItems.Any())
                    {
                        stockQty = sheetItems.Sum(x => x.OnStock);
                    }
                }

                decimal leftStockCount = stockQty;
                if (leftStockCount > 0)
                {
                    // update this current price to all the previous history!
                    foreach (var item in lastPositivePurchases)
                    {
                        leftStockCount -= item.Qty;
                        item.UpdatedDiscountedNOKFromCCSheet = currentItem.DiscountedNOK;
                        _productStockHistoryManipulations.Update(item);

                        int findInAllPurchaseIndex = lastPositivePurchases.FindIndex(x => x.Id == item.Id);
                        if (findInAllPurchaseIndex != -1)
                        {
                            lastPositivePurchases[findInAllPurchaseIndex].UpdatedDiscountedNOKFromCCSheet = item.UpdatedDiscountedNOKFromCCSheet;
                        }

                        if (leftStockCount == 0) break;
                    }
                }
            }
        }

        private List<ProductStockHistory> GetAvailablePurchases(
            List<ProductStockHistory> allProductStockHistories, int productId, int warehouseId, int locationId)
        {
            var purchases = allProductStockHistories.Where(x => x.Qty > 0 &&
                                                                (x.Qty + (x.SoldQty ?? 0)) > 0 &&
                                                                x.ProductId == productId &&
                                                                x.WarehouseId == warehouseId &&
                                                                x.LocationId == locationId)
                                                    .OrderBy(x => x.ReceivedDate)
                                                    .ToList();

            return purchases;
        }
    }
}

using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Linq;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using AutoMapper;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Services
{
    public class FIFOCostCalculationServices : IFIFOCostCalculationServices
    {
        private readonly IMapper _mapper;
        public FIFOCostCalculationServices(IMapper mapper)
        {
            _mapper = mapper;
        }

        #region FIFO_USED_UNDER_CCSHEET
        public FIFOStockValue CalculateWeightedAvgCost(List<WarehouseReceivedOrder> list, bool considerReserved, List<OrderOverviewSimplifiedModelForStockListPage> reservedList)
        {
            var warehouseReceivedOrders = _mapper.Map<List<WarehouseReceivedOrderWrapperForCost>>(list);

            decimal? reservedQty = 0;
            if (considerReserved && reservedList.Any())
            {
                // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                reservedQty = reservedList.Sum(x => (x.Qty ?? 0) - (x.PackedQty ?? 0));
            }

            FIFOStockValue fIFOStockValue = new FIFOStockValue();
            decimal totalStockCount = 0;
            decimal totalStockValue = 0;

            if (warehouseReceivedOrders == null || !warehouseReceivedOrders.Any())
            {
                return null;
            }

            foreach (var order in warehouseReceivedOrders)
            {
                if (order.AdjustedQty < 0)
                {
                    decimal stockToBeDeducted = Math.Abs(order.AdjustedQty ?? 0);

                    handleNegativeStockAndUpdateHistory(ref stockToBeDeducted, order.ProductId, order.WarehouseId, order.LocationId, warehouseReceivedOrders);
                }
            }

            // FILL THE RESERVEDQTY!
            decimal leftReserved = reservedQty ?? 0;
            deductReservedQty(ref leftReserved, warehouseReceivedOrders);

            calculatePositiveStockCost(ref totalStockCount, ref totalStockValue, warehouseReceivedOrders);

            decimal costPrice = totalStockCount > 0 ? totalStockValue / totalStockCount : 0;

            // Fallback only when considerReserved=false and stock is 0
            // This handles negative stock scenarios (oversold/over-adjusted)
            // When considerReserved=true, we must respect the deductions and not use fallback
            if (totalStockCount == 0 && !considerReserved)
            {
                totalStockCount = (list.Sum(x => x.ReceivedQty + x.AdjustedQty)) ?? 0;
            }
            fIFOStockValue.StockQty = totalStockCount;
            fIFOStockValue.CostPrice = costPrice;

            // Output results
            return fIFOStockValue;
        }

        private void calculatePositiveStockCost(ref decimal productStock, ref decimal currentCost, List<WarehouseReceivedOrderWrapperForCost> orders)
        {
            var positiveStockOrders = orders.Where(x => (x.ReceivedQty + (x.SoldQty ?? 0)) > 0).ToList();

            foreach (var lastPurchase in positiveStockOrders)
            {
                decimal netQty = (lastPurchase.ReceivedQty) + (lastPurchase.SoldQty ?? 0);
                decimal costPrice = lastPurchase.DiscountedNOK ?? 0;

                if (netQty > 0)
                {
                    currentCost += netQty * costPrice;
                    productStock += netQty;
                }
            }
        }

        private void handleNegativeStockAndUpdateHistory(ref decimal stockToBeDeducted, int productId, int warehouseId, int locationId, List<WarehouseReceivedOrderWrapperForCost> orders)
        {
            decimal remainingStock = stockToBeDeducted;

            var purchases = getAvailablePurchases(orders, productId, warehouseId, locationId);

            if (!purchases.Any())
            {
                return;
            }

            foreach (var purchase in purchases)
            {
                if (remainingStock <= 0) break;

                decimal availableQty = purchase.ReceivedQty + (purchase.SoldQty ?? 0);

                if (availableQty > 0)
                {
                    decimal stockDeducted = Math.Min(remainingStock, availableQty);
                    remainingStock -= stockDeducted;

                    purchase.SoldQty = (purchase.SoldQty ?? 0) - stockDeducted;
                }
            }
        }

        private List<WarehouseReceivedOrderWrapperForCost> getAvailablePurchases(List<WarehouseReceivedOrderWrapperForCost> orders, int productId, int warehouseId, int locationId)
        {
            return orders
                .Where(x => (x.ReceivedQty + (x.SoldQty ?? 0)) > 0 &&
                            x.ProductId == productId &&
                            x.WarehouseId == warehouseId &&
                            x.LocationId == locationId)
                .OrderBy(x => x.ReceivedOn)
                .ToList();
        }

        private void deductReservedQty(ref decimal reservedQty, List<WarehouseReceivedOrderWrapperForCost> warehouseReceivedOrders)
        {
            if (reservedQty <= 0 || warehouseReceivedOrders == null || !warehouseReceivedOrders.Any()) return;

            var positiveStockOrders = warehouseReceivedOrders.Where(order => (order.ReceivedQty + (order.SoldQty ?? 0)) > 0).ToList();

            foreach (var order in positiveStockOrders)
            {
                if (reservedQty <= 0) break;

                decimal netQty = order.ReceivedQty + (order.SoldQty ?? 0);
                if (netQty > 0)
                {
                    decimal stockDeducted = Math.Min(reservedQty, netQty);
                    reservedQty -= stockDeducted;
                    order.SoldQty = (order.SoldQty ?? 0) - stockDeducted;
                }
            }
        }
        #endregion
    }
}

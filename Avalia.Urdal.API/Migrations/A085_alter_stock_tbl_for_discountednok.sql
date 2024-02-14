ALTER TABLE WarehouseOrderItem
	Add DiscountedNOK decimal(18,2);

GO

UPDATE WarehouseOrderItem set Discounted = CostPrice where (Discount is null OR Discount <= 0);

GO

UPDATE WarehouseOrderItem set DiscountedNOK = ROUND((CostPriceNOK - ((CostPriceNOK * Discount) / 100)), 2);

GO

ALTER TABLE WarehouseReceivedOrder
	Add DiscountedNOK decimal(18,2);

GO


UPDATE WarehouseReceivedOrder set Discounted = CostPrice, DiscountedNOK = CostPriceNOK;

GO

ALTER TABLE ProductStockHistory
	Add Discounted decimal(18,2),
		DiscountedNOK decimal(18,2);
		
GO

UPDATE ProductStockHistory set Discounted = CostPrice, DiscountedNOK = CostPriceNOK;

GO

ALTER TABLE ProductStockTracking
	Add Discounted decimal(18,2),
		DiscountedNOK decimal(18,2);

GO

UPDATE ProductStockTracking set Discounted = CostPrice, DiscountedNOK = CostPriceNOK;

GO

ALTER TABLE WarehousePurchaseOrder
	Add Discounted decimal(18,2),
		DiscountedNOK decimal(18,2);

GO

UPDATE WarehousePurchaseOrder set Discounted = CostPrice, DiscountedNOK = CostPriceNOK;

GO

ALTER TABLE WarehouseAdjustOrder
	Add Discounted decimal(18,2),
		DiscountedNOK decimal(18,2);

GO

UPDATE WarehouseAdjustOrder set Discounted = CostPrice, DiscountedNOK = CostPriceNOK;

GO
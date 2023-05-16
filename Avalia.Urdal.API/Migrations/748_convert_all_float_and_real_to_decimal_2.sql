Alter table OrderProduct
alter column Qty  decimal(18,2) NOT NULL;

GO

-- Product
Alter table Product
alter column SalesPrice decimal(18,2);
 
Alter table Product
alter column CostPrice decimal(18,2);
 
Alter table Product
alter column Discount decimal(18,2);

Alter table Product
alter column Available decimal(18,2);

Alter table Product
alter column MinStock decimal(18,2);

Alter table Product
alter column OrderQty decimal(18,2);

Alter table Product
alter column [Length] decimal(18,2);

Alter table Product
alter column Width decimal(18,2);

Alter table Product
alter column Width decimal(18,2);

Alter table Product
alter column Thickness decimal(18,2);

Alter table Product
alter column [Weight] decimal(18,2);

Alter table Product
alter column Radius decimal(18,2);

Alter table Product
alter column Area decimal(18,2);

Alter table Product
alter column MinLength decimal(18,2);

Alter table Product
alter column MinWidth decimal(18,2);

Alter table Product
alter column MinThickness decimal(18,2);

Alter table Product
alter column [MaxLength] decimal(18,2);

Alter table Product
alter column MaxWidth decimal(18,2);

Alter table Product
alter column MaxThickness decimal(18,2);

Alter table Product
alter column BasePrice decimal(18,2);

Alter table Product
alter column SalesPriceIncVat decimal(18,2);

Alter table Product
alter column LeadTime decimal(18,2);

GO

-- WorkType
Alter table WorkType
alter column Price decimal(18,2);

Alter table WorkType
alter column Sale_Price decimal(18,2);

GO

-- WarehouseReceivedOrder
Alter table WarehouseReceivedOrder
alter column ReceivedQty decimal(18,2) NOT NULL;

Alter table WarehouseReceivedOrder
alter column AdjustedQty decimal(18,2);

Alter table WarehouseReceivedOrder
alter column UnitQty decimal(18,2);

Alter table WarehouseReceivedOrder
alter column CostPrice decimal(18,2);

Alter table WarehouseReceivedOrder
alter column CostPriceNOK decimal(18,2);

Alter table WarehouseReceivedOrder
alter column UsedQty decimal(18,2);

GO

--WarehousePurchaseOrder
Alter table WarehousePurchaseOrder
alter column ReceivedQty decimal(18,2) NOT NULL;

Alter table WarehousePurchaseOrder
alter column CostPrice decimal(18,2);

Alter table WarehousePurchaseOrder
alter column CostPriceNOK decimal(18,2);

Alter table WarehousePurchaseOrder
alter column UnitQty decimal(18,2);

GO

--WarehouseOrderItem
Alter table WarehouseOrderItem
alter column Qty decimal(18,2) NOT NULL;

Alter table WarehouseOrderItem
alter column PickedQty decimal(18,2);

Alter table WarehouseOrderItem
alter column ReceivedQty decimal(18,2);

Alter table WarehouseOrderItem
alter column OnStock decimal(18,2);

Alter table WarehouseOrderItem
alter column RestQty decimal(18,2);

Alter table WarehouseOrderItem
alter column MinQty decimal(18,2);

Alter table WarehouseOrderItem
alter column UnitQty decimal(18,2);

Alter table WarehouseOrderItem
alter column CostPrice decimal(18,2);

Alter table WarehouseOrderItem
alter column CostPriceNOK decimal(18,2);

GO

--WarehouseAdjustOrder
Alter table WarehouseAdjustOrder
alter column PickedQty decimal(18,2) NOT NULL;

Alter table WarehouseAdjustOrder
alter column CostPrice decimal(18,2);

Alter table WarehouseAdjustOrder
alter column CostPriceNOK decimal(18,2);

--User
Alter table [User]
alter column Cost_Per_Hour decimal(18,2);

--UnitMatrix
alter table [UnitMatrix]
alter column Qty decimal(18,2);

alter table [UnitMatrix]
alter column MinQty decimal(18,2);

alter table [UnitMatrix]
alter column OrderQty decimal(18,2);

--TripletexSupplierInvoice
Alter table TripletexSupplierInvoice
alter column Amount  decimal(18,2);

Alter table TripletexSupplierInvoice
alter column AmountExcludingVat  decimal(18,2);

Alter table TripletexSupplierInvoice
alter column AmountExVatFromERP  decimal(18,2);

--TransportationCost
Alter table TransportationCost
alter column Shipment  decimal(18,2);

Alter table TransportationCost
alter column Other  decimal(18,2);

--Stock
Alter table Stock
alter column OnStock  decimal(18,2) NOT NULL;

Alter table Stock
alter column OnOrder decimal(18,2) NOT NULL;

Alter table Stock
alter column Reserved  decimal(18,2);

--SmsSetting
Alter table SmsSetting
alter column HourValue decimal(18,2);

--ShopboxBasketItem
Alter table ShopboxBasketItem
alter column Total decimal(18,2);

Alter table ShopboxBasketItem
alter column Discount decimal(18,2);

Alter table ShopboxBasketItem
alter column Custom_Price decimal(18,2);

Alter table ShopboxBasketItem
alter column Total_No_Tax decimal(18,2);

Alter table ShopboxBasketItem
alter column Tax decimal(18,2);

Alter table ShopboxBasketItem
alter column Vat_Percentage decimal(18,2);

Alter table ShopboxBasketItem
alter column Total_No_Discount decimal(18,2);

Alter table ShopboxBasketItem
alter column Selling_Price decimal(18,2);

Alter table ShopboxBasketItem
alter column Selling_Price_No_Discount decimal(18,2);

GO

--ShopboxBasket
Alter table ShopboxBasket
alter column Total_Amount decimal(18,2);

Alter table ShopboxBasket
alter column Discount decimal(18,2);

Alter table ShopboxBasket
alter column Total_No_Discount decimal(18,2);

GO

--Refrigerant
Alter table Refrigerant
alter column GWP decimal(18,2);

GO

--Project

Alter table Project
alter column HoursEstimation decimal(18,2);

Alter table Project
alter column ExpectedCost decimal(18,2);

Alter table Project
alter column ExpectedSale decimal(18,2);

Alter table Project
alter column ExpectedEarning decimal(18,2);
GO
--ProductTax
Alter table ProductTax
alter column [Percentage] decimal(18,2) NOT NULL;

Alter table ProductTax
alter column Uni_Value decimal(18,2);
GO
--ProductSupplier
Alter table ProductSupplier
alter column SupplierPrice decimal(18,2);

Alter table ProductSupplier
alter column SupplierDiscount decimal(18,2);

Alter table ProductSupplier
alter column Discounted decimal(18,2);

Alter table ProductSupplier
alter column ShipmentAddon decimal(18,2);

Alter table ProductSupplier
alter column Other decimal(18,2);

Alter table ProductSupplier
alter column RealCost decimal(18,2);

Alter table ProductSupplier
alter column RealCostNOK decimal(18,2);

Alter table ProductSupplier
alter column LeadTime decimal(18,2);

GO

--ProductStockTracking
Alter table ProductStockTracking
alter column Qty decimal(18,2) NOT NULL;

Alter table ProductStockTracking
alter column CostPrice decimal(18,2);

Alter table ProductStockTracking
alter column CostPriceNOK decimal(18,2);

GO

--ProductStockHistory
Alter table ProductStockHistory
alter column Qty decimal(18,2) NOT NULL;

Alter table ProductStockHistory
alter column CostPrice decimal(18,2);

Alter table ProductStockHistory
alter column CostPriceNOK decimal(18,2);

GO

--ProductPriceList
Alter table ProductPriceList
alter column CostPrice decimal(18,2);

Alter table ProductPriceList
alter column GrossMargin decimal(18,2);

Alter table ProductPriceList
alter column Vat decimal(18,2);

Alter table ProductPriceList
alter column SalesPrice decimal(18,2);

GO
--ProductPriceImport
Alter table ProductPriceImport
alter column Qty decimal(18,2) NOT NULL;

Alter table ProductPriceImport
alter column CostPrice decimal(18,2);

GO

--ProductPriceHistory
Alter table ProductPriceHistory
alter column SupplierPrice decimal(18,2);

Alter table ProductPriceHistory
alter column Discounted decimal(18,2);

Alter table ProductPriceHistory
alter column RealCost decimal(18,2);

Alter table ProductPriceHistory
alter column RealCostNOK decimal(18,2);

Alter table ProductPriceHistory
alter column CostPrice decimal(18,2);

Alter table ProductPriceHistory
alter column GrosMargin decimal(18,2);

Alter table ProductPriceHistory
alter column SalePrice decimal(18,2);

Alter table ProductPriceHistory
alter column SalesPriceIncVat decimal(18,2);

GO

--ProductPackage
Alter table ProductPackage
alter column Qty decimal(18,2);

Alter table ProductPackage
alter column UnitCost decimal(18,2);

Alter table ProductPackage
alter column SalesPrice decimal(18,2);
GO
--ProductionStockHistory
Alter table ProductionStockHistory
alter column [Weight] decimal(18,2) NOT NULL;

Alter table ProductionStockHistory
alter column Qty_Change decimal(18,2) NOT NULL;

Alter table ProductionStockHistory
alter column Stock_Before decimal(18,2) NOT NULL;

Alter table ProductionStockHistory
alter column Stock_After decimal(18,2) NOT NULL;
GO
--ProductionProduct
Alter table ProductionProduct
alter column Quantity decimal(18,2);

Alter table ProductionProduct
alter column Remaining_Qty decimal(18,2);

GO

--ProductionOrderItemHistory
Alter table ProductionOrderItemHistory
alter column In_Production decimal(18,2);

Alter table ProductionOrderItemHistory
alter column Produced decimal(18,2);
GO
--ProductionOrderItem
Alter table ProductionOrderItem
alter column In_Production decimal(18,2);

Alter table ProductionOrderItem
alter column Produced decimal(18,2);

Alter table ProductionOrderItem
alter column Sold_Qty decimal(18,2);
GO
--ProductDiscount
Alter table ProductDiscount
alter column Price decimal(18,2) NOT NULL;

Alter table ProductDiscount
alter column Discount decimal(18,2) NOT NULL;
GO
--
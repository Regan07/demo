
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetSupplierProductAndPackages.sql' ,0);

--

ALTER TABLE ProductSupplier 
	ALTER COLUMN SupplierPrice decimal(18, 3) null;

ALTER TABLE ProductSupplier 
	ALTER COLUMN SupplierDiscount decimal(18, 2) null;

ALTER TABLE ProductSupplier 
	ALTER COLUMN Discounted decimal(18, 3) null;

ALTER TABLE ProductSupplier 
	ALTER COLUMN Other decimal(18, 2) null;


ALTER TABLE ProductSupplier 
	ALTER COLUMN RealCost decimal(18, 3) null;

ALTER TABLE ProductSupplier 
	ALTER COLUMN RealCostNOK decimal(18, 2) null;

--

ALTER TABLE WarehouseOrderItem 
	ALTER COLUMN CostPrice decimal(18, 3) null;

ALTER TABLE WarehouseOrderItem 
	ALTER COLUMN CostPriceNOK decimal(18, 2) null;

	
ALTER TABLE WarehouseOrderItem 
	ALTER COLUMN Discount decimal(18, 2) null;

ALTER TABLE WarehouseOrderItem 
	ALTER COLUMN Discounted decimal(18, 3) null;

	
ALTER TABLE WarehouseOrderItem 
	ALTER COLUMN DiscountedNOK decimal(18, 2) null;

--

ALTER TABLE WarehouseReceivedOrder 
	ALTER COLUMN CostPrice decimal(18, 3) null;

ALTER TABLE WarehouseReceivedOrder 
	ALTER COLUMN CostPriceNOK decimal(18, 2) null;

	
ALTER TABLE WarehouseReceivedOrder 
	ALTER COLUMN Discount decimal(18, 2) null;

ALTER TABLE WarehouseReceivedOrder 
	ALTER COLUMN Discounted decimal(18, 3) null;

	
ALTER TABLE WarehouseReceivedOrder 
	ALTER COLUMN DiscountedNOK decimal(18, 2) null;

--

ALTER TABLE ProductStockHistory 
	ALTER COLUMN CostPrice decimal(18, 3) null;

ALTER TABLE ProductStockHistory 
	ALTER COLUMN CostPriceNOK decimal(18, 2) null;

ALTER TABLE ProductStockHistory 
	ALTER COLUMN Discounted decimal(18, 3) null;

	
ALTER TABLE ProductStockHistory 
	ALTER COLUMN DiscountedNOK decimal(18, 2) null;

-- product

ALTER TABLE Product 
	ALTER COLUMN CostPrice decimal(18, 2) null;

ALTER TABLE Product 
	ALTER COLUMN SalesPrice decimal(18, 2) null;

	
ALTER TABLE Product 
	ALTER COLUMN SalesPriceIncVat decimal(18, 2) null;


ALTER TABLE Product 
	ALTER COLUMN BasePrice decimal(18, 2) null;
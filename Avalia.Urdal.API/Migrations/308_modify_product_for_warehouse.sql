Alter table Product 
Add
	[Type] varchar(50)
GO

Update Product Set [Type] = 'product'

EXEC sp_RENAME 'Product.SalePrice' , 'SalesPrice', 'COLUMN'
EXEC sp_RENAME 'Product.NetPrice' , 'CostPrice', 'COLUMN'

Alter table OrderOverview
Add
	[StockAdjusted] [bit] NULL,
	[IsFreight] [bit] NULL,
	[WarehouseId] [int] NULL,
	[LocationId] [int] NULL,
	[BatchNumber] [varchar](max) NULL,
	[SupplierId] [int] NULL,
	[IsPackage] [bit] NULL,
	[QtyAdjusted] [bit] NULL,
	[OriginalQty] [decimal](18, 2) NULL,
	[SupplierOrderId] [int] NULL,
	[SupplierOrderItemId] [int] NULL
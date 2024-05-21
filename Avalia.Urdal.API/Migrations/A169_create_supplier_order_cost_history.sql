CREATE TABLE [dbo].[SupplierOrderCostHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[OrderItemId] int NOT NULL,
	[OrderReceivedId] int NOT NULL,
	[UnitId] int,
	[UnitQty] decimal(18,2),
	[Costprice] decimal(18,2),
	[CostPriceNok] decimal(18,2),
	[Discounted] decimal(18,2),
	[DiscountedNok] decimal(18,2),
	[CreatedOn] datetime NOT NULL,
	[CreatedBy] int NOT NULL
 CONSTRAINT [PK_SupplierOrderCostHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
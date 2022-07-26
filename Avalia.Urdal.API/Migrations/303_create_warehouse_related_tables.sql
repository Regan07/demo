
GO
CREATE TABLE [dbo].[CCSheet](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[Comments] [varchar](max) NULL,
	[Status] [varchar](30) NULL,
	[HavingConflict] [bit] NULL,
	[EditCount] [int] NOT NULL,
	[CreatedOn] [datetime] NOT NULL,
	[ModifiedOn] [datetime] NOT NULL,
	[ModifiedBy] [int] NULL,
 CONSTRAINT [PK_CCSheet] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[CCSheetItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CCSheetId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[OnStock] [real] NOT NULL,
	[Counted] [real] NULL,
	[SalesPrice] [real] NULL,
 CONSTRAINT [PK_CCSheetItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[CCSheetItem]  WITH CHECK ADD  CONSTRAINT [FK_CCSheetItem_CCSheet] FOREIGN KEY([CCSheetId])
REFERENCES [dbo].[CCSheet] ([Id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[CCSheetItem] CHECK CONSTRAINT [FK_CCSheetItem_CCSheet]
GO


CREATE TABLE [dbo].[CurrencyList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL,
 CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[Currency](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CurrencyId] [int] NOT NULL,
	[ExchangeRate] [real] NOT NULL,
	[ValidFrom] [datetime] NOT NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK_CurrencyHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Currency]  WITH CHECK ADD  CONSTRAINT [FK_CurrencyHistory_Currency] FOREIGN KEY([CurrencyId])
REFERENCES [dbo].[CurrencyList] ([Id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[Currency] CHECK CONSTRAINT [FK_CurrencyHistory_Currency]
GO

CREATE TABLE [dbo].[CurrencyRateHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CurrencyId] [int] NOT NULL,
	[ExchangeRate] [real] NOT NULL,
	[ValidFrom] [datetime] NOT NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK_CurrencyRateHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[CustomerNetPrice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[SalesPrice] [real] NOT NULL,
	[ValidUntil] [datetime] NOT NULL,
 CONSTRAINT [PK_CustomerNetPrice] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Stock](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[OnStock] [real] NOT NULL,
	[OnOrder] [real] NOT NULL,
	[Reserved] [real] NULL,
 CONSTRAINT [PK_Stock] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[UnitMatrix](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NULL,
	[UnitId] [int] NULL,
	[Qty] [real] NULL,
	[MinQty] [real] NULL,
	[OrderQty] [real] NULL,
	[IsSaleUnit] [bit] NULL,
	[IsSupplier] [bit] NULL,
	[Ean] [varchar](250) NULL,
 CONSTRAINT [PK_UnitMatrix] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Warehouse](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[ResponsibleId] [int] NULL,
	[IsActive] [bit] NOT NULL,
	[NotificationMail] [varchar](max) NULL,
 CONSTRAINT [PK_Warehouse] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehouseAdjustOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[OrderItemId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[PickedQty] [real] NOT NULL,
	[AdjustedOn] [datetime] NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
 CONSTRAINT [PK_WarehouseAdjustOrder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehouseLocation](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NOT NULL,
 CONSTRAINT [PK_WarehouseLocation] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehouseOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [varchar](50) NULL,
	[Type] [varchar](30) NULL,
	[OrderDate] [date] NOT NULL,
	[SupplierId] [int] NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[DestinationWarehouseId] [int] NULL,
	[Priority] [varchar](15) NULL,
	[Status] [varchar](20) NULL,
	[Comments] [varchar](max) NULL,
	[Estimated_Date] [date] NULL,
	[Delivery_Date] [date] NULL,
	[CCSheet_Id] [int] NULL,
	[RequestSent] [bit] NOT NULL,
	[UpdatedOn] [datetime] NULL,
	[UpdatedBy] [int] NULL,
	[Responsible] [int] NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL,
 CONSTRAINT [PK_WarehouseOrder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[WarehouseOrderAttachment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[FileGuid] [varchar](400) NOT NULL,
	[FileOriginalName] [varchar](600) NOT NULL,
 CONSTRAINT [PK_WarehouseOrderAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehouseOrderItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[Qty] [real] NOT NULL,
	[PickedQty] [real] NULL,
	[ReceivedQty] [real] NULL,
	[Comments] [varchar](255) NULL,
	[OnStock] [real] NULL,
	[DeliveryDate] [date] NULL,
	[CustmerOrderMaterialId] [text] NULL,
	[CustomerOrderId] [int] NULL,
	[RestQty] [real] NULL,
	[UnitId] [int] NULL,
	[MinQty] [real] NULL,
	[UnitQty] [real] NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
 CONSTRAINT [PK_WarehouseOrderItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehousePurchaseOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[OrderItemId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[ReceivedQty] [real] NOT NULL,
	[ReceivedOn] [datetime] NOT NULL,
	[CustmerOrderMaterialId] [int] NOT NULL,
	[CustomerOrderId] [int] NOT NULL,
	[ExpiryDate] [datetime] NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
	[UnitQty] [real] NULL,
 CONSTRAINT [PK_WarehousePurchaseOrder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[WarehouseReceivedOrder](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[OrderItemId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[ReceivedQty] [real] NOT NULL,
	[AdjustedQty] [real] NULL,
	[ReceivedOn] [datetime] NOT NULL,
	[UnitQty] [real] NULL,
	[ExpiryDate] [datetime] NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
	[SupplierId] [int] NULL,
	[UsedQty] [real] NULL,
	[UsageInfo] [varchar](max) NULL,
 CONSTRAINT [PK_WarehouseReceivedOrder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductSupplier](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NULL,
	[SupplierId] [int] NOT NULL,
	[ArticleNumber] [varchar](50) NULL,
	[ArticleName] [varchar](255) NULL,
	[SupplierPrice] [real] NULL,
	[SupplierDiscount] [real] NULL,
	[Discounted] [real] NULL,
	[ShipmentAddon] [real] NULL,
	[Other] [real] NULL,
	[CurrencyId] [int] NULL,
	[RealCost] [real] NULL,
	[RealCostNOK] [real] NULL,
	[IsMain] [bit] NOT NULL,
	[LeadTime] [real] NULL,
	[UnitId] [int] NULL,
 CONSTRAINT [PK_ProductSupplier] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[ProductStockTracking](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[SupplierId] [int] NULL,
	[Type] [varchar](50) NOT NULL,
	[ProductId] [int] NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[Qty] [real] NOT NULL,
	[Date] [datetime] NOT NULL,
	[OrderItemId] [int] NULL,
	[FromLocation] [int] NULL,
	[LocationName] [varchar](255) NULL,
	[FromLocationName] [varchar](255) NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
	[CurrencyId] [int] NULL,
 CONSTRAINT [PK_ProductStockTracking] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductStockHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[Type] [varchar](50) NOT NULL,
	[ProductId] [int] NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[Qty] [real] NOT NULL,
	[Date] [datetime] NOT NULL,
	[OrderItemId] [int] NULL,
	[FromLocation] [int] NULL,
	[LocationName] [varchar](255) NULL,
	[FromLocationName] [varchar](255) NULL,
	[CostPrice] [real] NULL,
	[CostPriceNOK] [real] NULL,
 CONSTRAINT [PK_ProductStockHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductPriceImport](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[WayOfUpdate] [varchar](50) NOT NULL,
	[WarehouseId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[Qty] [real] NOT NULL,
	[Date] [datetime] NOT NULL,
	[OrderItemId] [int] NULL,
	[FromLocation] [int] NULL,
	[LocationName] [varchar](255) NULL,
	[FromLocationName] [varchar](255) NULL,
	[CostPrice] [real] NULL,
 CONSTRAINT [PK_ProductPriceImport] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductPriceHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[SupplierId] [int] NOT NULL,
	[WayOfUpdate] [varchar](50) NOT NULL,
	[PriceValidFrom] [datetime] NOT NULL,
	[SupplierPrice] [real] NULL,
	[Discounted] [real] NULL,
	[RealCost] [real] NULL,
	[RealCostNOK] [real] NULL,
	[CostPrice] [real] NULL,
	[GrosMargin] [real] NULL,
	[SalePrice] [real] NULL,
	[IsUpdated] [bit] NULL,
	[SalesPriceIncVat] [real] NULL,
 CONSTRAINT [PK_ProductPriceHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductPackage](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PackageId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[SupplierId] [int] NOT NULL,
	[Qty] [real] NULL,
	[Comments] [varchar](max) NULL,
	[UnitCost] [real] NULL,
	[SalesPrice] [real] NULL,
 CONSTRAINT [PK_ProductPackage] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[ProductBatchNumber](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Product_Id] [int] NOT NULL,
	[Date] [datetime] NULL,
	[Batch_Number] [varchar](80) NULL,
	[Is_Active] [bit] NULL,
	[Order_Id] [int] NULL,
 CONSTRAINT [PK_ProductBatchNumber] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
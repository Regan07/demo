
Drop table ProductPriceHistory;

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
CREATE TABLE [dbo].[ProductPaginationView](
	[ProductId] [int] NOT NULL,
	[Number] [varchar](255) NULL,
	[Name] [varchar](500) NULL,
	[Type] [varchar](50) NULL,
	[CostPrice] [decimal](18, 2) NULL,
	[SalesPrice] [decimal](18, 2) NULL,
	[Group_Id] [int] NULL,
	[UnitId] [int] NULL,
	[TypeId] [int] NULL,
	[Supplier_Id] [int] NULL,
	[Barcode] [varchar](80) NULL,
	[IsActive] [bit] NULL,
	[VATId] [int] NULL,
	[SalesAccountId] [int] NULL,
	[GrosMargin] [decimal](18, 2) NULL,
	[PriceValidFrom] [datetime] NULL,
	[IsPackage] [bit] NOT NULL,
	[SalesPriceIncVat] [decimal](18, 2) NULL,
	[ProductTypeName] [varchar](255) NULL,
	[ProductGroupName] [varchar](255) NULL,
	[ProductGroupNumber] [varchar](20) NULL,
	[AlternativeProductNumber_1] [varchar](255) NULL,
	[AlternativeProductNumber_2] [varchar](255) NULL,
	[SupplierName] [varchar](255) NULL,
	[SupplierArticleNumber] [varchar](255) NULL,
	[SupplierPrice] [decimal](18, 2) NULL,
	[ProductSupplierId] [int] NULL,
	[SalesAccountNumber] [int] NULL,
	[SalesAccountName] [varchar](255) NULL,
	[CostAccountId] [int] NULL,
	[CostAccountNumber] [int] NULL,
	[CostAccountName] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

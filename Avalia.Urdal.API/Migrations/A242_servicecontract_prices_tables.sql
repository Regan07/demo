CREATE TABLE [dbo].[ServiceContractFixedPriceAgreement](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] int NOT NULL,
	[ProductId] int NULL,
	[OrderType] int NULL,
	[CurrentPrice] decimal(18,2)
  CONSTRAINT [PK_ServiceContractFixedPriceAgreement] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[ServiceContractEarningAndDiscount](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] [int] NOT NULL,
	[ModuleType] [varchar](20) NOT NULL,
	[EarningOrDiscountType] [varchar](20) NOT NULL,
	GroupIds varchar(500),
	PercentageValue decimal(18,2)
 CONSTRAINT [PK_ServiceContractEarningAndDiscount] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[ServiceContractHourPricing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[SalePrice] DECIMAL(18, 2),
 CONSTRAINT [PK_ServiceContractHourPricing] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
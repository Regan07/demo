CREATE TABLE [dbo].[ServiceContractFixedPriceAgreementHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] int NOT NULL,
	[ServiceContractFixedPriceAgreementId] int NOT NULL,
	[ProductId] int NULL,
	[BeforeOrderType] int NULL,
	[OrderType] int NULL,
	[BeforeCurrentPrice] decimal(18,2),
	[CurrentPrice] decimal(18,2),
	[OriginalPrice] decimal(18,2),
	[BeforeOriginalPrice] decimal(18,2),
	[Action] varchar(100) NULL,
	[UserId] int NULL,
	[DateTime] datetime NULL,
	AdjustmentBy int NULL,
	IndexStartDate date NULL,
	StartIndex decimal(18, 2),
	CurrentIndex decimal(18, 2),
	ContractPercentage int NULL
  CONSTRAINT [PK_ServiceContractFixedPriceAgreementHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[ServiceContractHourPricingHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] [int] NOT NULL,
	[ServiceContractHourPricingHistoryId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[BeforeSalePrice] DECIMAL(18, 2),
	[SalePrice] DECIMAL(18, 2),
	[BeforeOriginalPrice] decimal(18,2),
	[OriginalPrice] decimal(18,2),
	[Action] varchar(100) NULL,
	[UserId] int NULL,
	[DateTime] datetime NULL,
	AdjustmentBy int NULL,
	IndexStartDate date NULL,
	StartIndex decimal(18, 2),
	CurrentIndex decimal(18, 2),
	ContractPercentage int NULL
 CONSTRAINT [PK_ServiceContractHourPricingHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
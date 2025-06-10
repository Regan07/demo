CREATE TABLE [dbo].[ServiceContractEarningAndDiscountHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ServiceContractId] [int] NOT NULL,
	[ServiceContractEarningAndDiscountHistoryId] [int] NOT NULL,
	[ModuleType] [varchar](100) NULL,
	[EarningOrDiscountType] [varchar](100) NULL,
	[BeforeGroupIds] [varchar](500) NULL,
	[GroupIds] [varchar](500) NULL,
	[BeforePercentageValue] DECIMAL(18, 2),
	[PercentageValue] DECIMAL(18, 2),
	[Action] varchar(100) NULL,
	[UserId] int NULL,
	[DateTime] datetime NULL
 CONSTRAINT [PK_ServiceContractEarningAndDiscountHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
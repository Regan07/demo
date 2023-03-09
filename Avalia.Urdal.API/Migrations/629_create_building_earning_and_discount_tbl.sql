CREATE TABLE [dbo].[BuildingEarningAndDiscount](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BuildingId] [int] NOT NULL,
	[ModuleType] [varchar](20) NOT NULL,
	[EarningOrDiscountType] [varchar](20) NOT NULL,
	GroupIds varchar(500),
	PercentageValue decimal(18,2)
 CONSTRAINT [PK_BuildingEarningAndDiscount] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
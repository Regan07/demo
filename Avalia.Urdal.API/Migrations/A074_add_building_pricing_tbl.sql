CREATE TABLE [dbo].[BuildingPricing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BuildingId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[SalePrice] DECIMAL(18, 2),
 CONSTRAINT [PK_BuildingPricing] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
CREATE TABLE [dbo].[ProductionProductUsage](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductionOrderId] [int] NOT NULL,
	[ProductId] [int]  NOT NULL,
	[WarehosueId] [int] NULL,
	[LocationId] [int] NULL,
	[Qty] decimal(18, 2),
	[IsUsed] [bit] NULL Default 0
 CONSTRAINT [PK_ProductionProductUsage] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

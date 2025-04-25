CREATE TABLE [dbo].[StockSnapshotPrice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[StockSnapshotId] int NOT NULL,
	[ProductStockHistoryId] int NOT NULL,
	[Qty] decimal(18, 2),
	[CostPrice] decimal(18, 4)
 CONSTRAINT [PK_StockSnapshotPric] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

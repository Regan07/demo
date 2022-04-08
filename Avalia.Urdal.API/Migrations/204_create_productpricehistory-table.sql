CREATE TABLE [dbo].[ProductPriceHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] int NOT NULL,
	[WayOfUpdate] [varchar](250) NULL,
	[SalePrice] float NULL,
	[NetPrice] float NULL,
	[DateOn] DateTime NULL,
	[UpdatedBy] int NOT NULL,
 CONSTRAINT [PK_ProductPriceHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
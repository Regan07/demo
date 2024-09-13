CREATE TABLE [dbo].[ProductAdditionalPrice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[CurrencyId] [int] NOT NULL,
	[SalePrice] [decimal](18, 2) NOT NULL,
	[UpdatedOn] datetime NOT NULL,
	[UpdatedBy] int NOT NULL
 CONSTRAINT [PK_ProductAdditionalPrice] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
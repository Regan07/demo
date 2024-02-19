
CREATE TABLE [dbo].[CustomerFixedPricing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[SalePrice] [decimal](18, 2) NULL,
 CONSTRAINT [PK_CustomerFixedPricing] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
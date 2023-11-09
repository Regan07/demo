CREATE TABLE [dbo].[OrderHourPricing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[Type] [varchar](100) NULL,
	[ProductId] [int] NULL,
	[WorkTypeId] [int] NULL,
	[SalePrice] DECIMAL(18, 2),
 CONSTRAINT [PK_OrderHourPricing] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO


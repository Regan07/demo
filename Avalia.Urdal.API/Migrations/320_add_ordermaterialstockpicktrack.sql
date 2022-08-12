CREATE TABLE [dbo].[OrderMaterialStockPickTrack](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderMaterialId] [int] NOT NULL,
	[ReceivedOrderId] [int] NOT NULL,
	[QtyPicked] [real] NOT NULL,
	[DateOn] [datetime] NULL,
 CONSTRAINT [PK_OrderMaterialStockPickTrack] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
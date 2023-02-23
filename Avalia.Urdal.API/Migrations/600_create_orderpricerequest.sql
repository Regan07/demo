CREATE TABLE [dbo].[OrderPriceRequest](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[SentBy] [int] NOT NULL,
	[DateOn] [datetime] NULL,
	[Subject] [varchar](1000) NULL,
	[FromEmail] [varchar](255) NULL,
	[ToEmail] [varchar](255) NULL,
	[SelectedOrderlineIds] [varchar](max) NULL,
 CONSTRAINT [PK_OrderPriceRequest] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
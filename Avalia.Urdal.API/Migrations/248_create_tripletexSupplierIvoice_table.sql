CREATE TABLE [dbo].[TripletexSupplierInvoice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IsImported] bit NOT NULL,
	[OrderLines] [varchar](max) NULL,
	[SupplierInvoiceId] int NOT NULL,
	[ProjectNumber] [varchar](200) NULL,
	[InvoiceNumber] [varchar](100) NULL,
	[InvoiceDate] [varchar](100) NULL,
 CONSTRAINT [PK_TripletexSupplierInvoice] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
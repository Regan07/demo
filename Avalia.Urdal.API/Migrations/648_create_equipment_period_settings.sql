CREATE TABLE [dbo].[PricePeriodForRental](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[Value] [varchar](255) NULL,
	[IsActive] [bit] NULL,
 CONSTRAINT [PK_PricePeriodForRental] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

INSERT [dbo].[PricePeriodForRental] ([Name], [Value], [IsActive]) 
	VALUES (N'1st -last', N'1_last', N'1'),
			(N'16th-15th', N'16_15', N'1'),
			(N'Mon - Last Sun', N'mon_last_sun', N'1'),
			(N'At the rental end', N'at_the_end', N'1')

GO

Alter table [Customer]
Add
	RentalInvoicePeriod varchar(255);

GO

Alter table [Order]
Add
	RentalInvoicePeriod varchar(255);

GO

CREATE TABLE [dbo].[OrderRentalEquipment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[EquipmentId] [int] NOT NULL,
	[Number] varchar(255),
	[SerialNumber] varchar(255),
	[RentStart] datetime,
	[RentEnd] datetime,
	[Comments] varchar(MAX),
	[PriceMonthly] decimal,
	[PriceOneTime] decimal,
	[IsPaused] bit,
	[PausedOn] datetime,
	[PausedBy] [int],
	[ResumedOn] datetime,
	[ResumedBy] [int],
	[Model] [int],
	[Barcode] varchar(255),
 CONSTRAINT [PK_OrderRentalEquipment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

CREATE TABLE [dbo].[OrderRentalEquipmentProduct](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RentalId] [int] NOT NULL,
	[RentalType] [varchar](50) NULL,
	[IsRecurring] [bit] NULL,
	[ProductId] [int] NOT NULL,
	[Qty] [real] NULL,
	[PriceExVat] [decimal] NULL,
	[PricePeriod] [varchar](20) NULL,
	[From] [datetime] NULL,
	[Until] [datetime] NULL,
	[IsInvoiced] [bit] NOT NULL,
	[InvoicedDate] [datetime] NULL,
	[Comments] [varchar](max) NULL,
 CONSTRAINT [PK_OrderRentalEquipmentProduct] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
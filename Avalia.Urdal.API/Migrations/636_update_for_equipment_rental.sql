Alter table EquipmentProduct
Add
	RentalType int,
	IsRecurring bit,
	PricePeriod varchar(20);

GO

CREATE TABLE [dbo].[RentalType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] varchar(80),
	[Value] varchar(50),
	IsActive bit
 CONSTRAINT [PK_RentalType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT [dbo].[RentalType] ([Name], [Value], [IsActive]) 
	VALUES (N'Recurring payment', N'recurring_payment', N'1'),
			(N'Preparation', N'preparation', N'1'),
			(N'Shipping', N'shipping', N'1'),
			(N'Others', N'others', N'1')

GO

Alter table OrderType
Add
	IsRental bit

GO

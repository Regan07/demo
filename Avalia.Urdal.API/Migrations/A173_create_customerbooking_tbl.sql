CREATE TABLE [dbo].[CustomerBooking](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MainBookingId] int NOT NULL,
	[CustomerId] int NOT NULL,
	[EquipmentId] int NOT NULL,
	[NotificationId] int NULL,
	[BookingLink] varchar(255) NULL,
	[BookingLinkViewed] datetime NULL,
	[Accepted] smallint NULL,
	[AcceptedStartTime] datetime NULL,
	[CustomerComment] text NULL,
	[RespondedOn] datetime NULL,
 CONSTRAINT [PK_CustomerBooking] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

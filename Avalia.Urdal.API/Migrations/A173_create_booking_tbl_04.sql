CREATE TABLE [dbo].[Booking](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] varchar(255) NULL,
	[UniqueId] varchar(255) NULL,
	[HangfireJobId] varchar(255) NULL,
	[BookingStatus] tinyint NULL,
	[ValidStartDate] date NULL,
	[ValidEndDate] date NULL,
	[BookingStart] date NULL,
	[BookingEnd] date NULL,
	[WorkHoursStart] varchar(255) NULL,
	[WorkHoursEnd] varchar(255) NULL,
	[AllowBookingUntil] datetime NULL,
	[MinSlotLength] decimal(18, 2) NULL,
	[MaximumOverlap] int NULL,
	[AutoCreateOrders] bit NULL,
	[OrderType] int NULL,
	[ZipStart] varchar(255) NULL,
	[ZipEnd] varchar(255) NULL,
	[Streets] text NULL,
	[Assignees] text NULL,
	[AssigneesQty] int NULL,
	[EquipmentQty] int NULL,
	[NotifyBySMS] bit NULL,
	[NotifyByEmail] bit NULL,
	[NotificationTemplateSMSId] int NULL,
	[NotificationTemplateEmailId] int NULL,
	[NotificationTime] datetime NULL,
	[NotificationSent] bit NULL
 CONSTRAINT [PK_Booking] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
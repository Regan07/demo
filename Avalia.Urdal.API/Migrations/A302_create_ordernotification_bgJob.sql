CREATE TABLE [dbo].[OrderNotificationScheduledJob](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] int not null,
	[NotificationSettingId] int not null,
	[HangfireJobId] varchar(250)
 CONSTRAINT [PK_OrderNotificationScheduledJob] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
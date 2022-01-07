CREATE TABLE [dbo].[NotificationsQueueEmail](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Rel_Id] [int] NOT NULL,
	[Notification_Type] [varchar](255) NOT NULL,
	[Notification_Status] [varchar](255) NULL,
	[ToEmailsAddress] [varchar](1000)  NULL,
	[Created_On] [datetime] NULL,
	[InProcess_On] [datetime] NULL,
	[Sent_On] [datetime] NULL,
	[Number_Of_try] [int]  NULL,
 CONSTRAINT [PK_NotificationsQueueEmail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

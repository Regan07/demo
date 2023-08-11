CREATE TABLE [dbo].[GraphSubscription](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [varchar](250) NOT NULL,
	[SubscriptionId] [varchar](250) NOT NULL,
	[ChangeType] [varchar](250) NULL,
	[Resource] [varchar](100) NULL,
	[NotificationUrl] [varchar](500) NULL,
	[ExpiresAt] [datetime] NULL,
	[Created_At] [datetime] NULL,
 CONSTRAINT [PK_GraphSubscription] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

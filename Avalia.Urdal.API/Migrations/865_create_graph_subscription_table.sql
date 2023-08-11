CREATE TABLE [dbo].[GraphSubscription](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [varchar](250) NOT NULL,
	[SubscriptionId] [varchar](250) NOT NULL,
	[ChangeType] [varchar](250),
	[Resource] [varchar](100),
	[NotificationUrl] [varchar](500),
	[ExpiresAt] datetime,
	[Created_At] datetime,
 CONSTRAINT [PK_GraphSubscription] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
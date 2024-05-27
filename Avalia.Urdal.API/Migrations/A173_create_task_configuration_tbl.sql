CREATE TABLE [dbo].[TaskModuleSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Default_True_NotificationAtCreation] [bit] NULL default 0,
	[Default_True_NotificationAtDeadline] [bit] NULL default 0,
 CONSTRAINT [PK_TaskModuleSetting]  PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

Alter Table [Todo]
	Add SendNotificationAtCreation bit default 0,
		SendNotificationAtDeadline bit default 0

GO
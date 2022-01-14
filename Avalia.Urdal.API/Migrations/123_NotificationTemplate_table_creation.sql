CREATE TABLE [dbo].[NotificationTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](255) NULL,
	[TypeCode] [varchar](255) NULL,
	[EmailTemplate] [varchar](max) NULL,
	[SMSTemplate] [varchar](500) NULL,
	[IsActive] [bit] NULL,
 CONSTRAINT [PK_NotificationTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

Go
Insert into NotificationTemplate (Title,TypeCode,EmailTemplate,SMSTemplate,IsActive) values ('Bank Guarantee','Bank_Guarantee','Dear User,<br/> This is a bank guarantee notification for order #{ProjectCode}. <br/> Thanks!','Dear User, This is a bank guarantee notification for order #{ProjectCode}, Thanks',1)
Insert into NotificationTemplate (Title,TypeCode,EmailTemplate,SMSTemplate,IsActive) values ('Task Reminder','Task_Reminder','Dear {Name},<br/> This is a task reminder notification for task #{TaskId}. <br/> Thanks!','Dear {Name}, This is a task reminder notification for task #{TaskId}.  Thanks!',1)
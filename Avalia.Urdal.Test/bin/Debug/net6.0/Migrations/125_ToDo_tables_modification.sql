GO
-- pass table name and object type to OBJECT_ID - a NULL is returned if there is no object id and DROP TABLE is ignored 
IF OBJECT_ID(N'dbo.ToDo', N'U') IS NOT NULL  
   DROP TABLE [dbo].[ToDo];  
GO
Create TABLE [dbo].[ToDo](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ToDoListId] [int] NULL,
	[Title] [varchar](500) NOT NULL,
	[TaskStatus] [varchar](255) NULL,
	[StartDate] [Date] NULL,
	[CompleteDate] [Date] NULL,
	[Description] [varchar](max) NULL,
	[DueDate] [Date] NULL,
	[CreatedBy] [int] NULL,
	[CreatedDate] [DateTime] NULL,
	[UpdatedBy] [int] NULL,
	[UpdatedDate] [DateTime] NULL,
	ReminderMe [bit] null,
	ReminderDateTime  [Date] NULL,
	IsReminderSent [bit] null,
	IsNotificationSent [bit] null,
	AddToMyDay [bit] null,
	Position [int] null,
	[AssignedTo] [int] NULL,
	[AssignedDate] [DateTime] NULL,
	[IsActive] [bit] NULL,

 CONSTRAINT [PK_ToDo] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

 
CREATE TABLE [dbo].[Appointment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] int NULL,
	[Name] varchar(255) NULL,
	[Type] int NULL,
	[Responsible] varchar(MAX) NULL,
	[ContactMadeOn] datetime NULL,
	[MobileNumber] varchar(255) NULL,
	[Email] varchar(255) NULL,
	[StartDate] datetime NULL,
	[StartAt] time NULL,
	[EndAt] time NULL,
	[Status] int NULL,
	[Description] varchar(MAX) NULL,
	[NotificationType] int NULL,
	[CreatedOn] Datetime NOT NULL,
	[CreatedBy] int NOT NULL,
	[UpdatedOn] Datetime NOT NULL,
	[UpdatedBy] int NOT NULL
 CONSTRAINT [PK_Appointment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
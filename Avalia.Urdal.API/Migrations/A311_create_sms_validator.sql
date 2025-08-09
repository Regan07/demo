CREATE TABLE [dbo].[ClickSendOwnNumber](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EmployeeId] int not null,
	[PhoneNumber] varchar(50) not null,
	[ClickSendOwnNumberId] varchar(255),
	[VerificationId] varchar(255),
	[Status] varchar(255),
	[ExpiresAt] datetime,
	[CreatedAt] datetime,
	[UpdatedAt] datetime
 CONSTRAINT [PK_ClickSendOwnNumber] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
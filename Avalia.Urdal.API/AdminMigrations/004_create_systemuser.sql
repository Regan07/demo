CREATE TABLE [dbo].[SystemUser](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[UserName] [varchar](255) NULL,
	[Password] [varchar](80) NULL,
	[Phone] [varchar](30) NULL,
	[Email] [varchar](255) NULL,
	[IsSharePointUser] bit null,
	[AuthenticationMethod] int null,
	[Tenants] varchar(max) null
 CONSTRAINT [PK_SystemUser] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
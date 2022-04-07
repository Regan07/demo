CREATE TABLE [dbo].[CoBuilderConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ApiUrl] [varchar](500) NULL,
	[UserName] varchar(250) NULL,
	[Password] [varchar](80) NULL,
	[APIKey] [varchar](500) NULL
 CONSTRAINT [PK_CoBuilderConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
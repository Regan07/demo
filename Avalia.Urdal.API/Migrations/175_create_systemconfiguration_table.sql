CREATE TABLE [dbo].[SystemConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ThemeColor] [varchar](20) NULL,
	[Logo] varchar(250) NULL,
	[FromEmailAddress] [varchar](250) NULL
 CONSTRAINT [PK_SystemConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
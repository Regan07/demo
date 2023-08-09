CREATE TABLE [dbo].[VismaLakksApiConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[API_Key] [varchar](1000),
	[API_Url] [varchar](1000),
	[CompanyNo] int
  CONSTRAINT [PK_VismaLakksApiConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT [dbo].[VismaLakksApiConfiguration] ([API_Key], [API_Url], [CompanyNo]) VALUES (N'c86476c2-a4e2-4e12-9248-a8a6bfa906fd', N'https://crm.lakkspesialisten.no/', 1)
GO

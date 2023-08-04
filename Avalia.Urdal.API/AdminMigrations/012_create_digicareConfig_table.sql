CREATE TABLE [dbo].[DigiCareApiConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [varchar](300) NOT NULL,
	[ClientSecret] [varchar](300) NOT NULL,
	[AuthUrl] [varchar](300) NOT NULL,
	[BaseUrl] [varchar](300) NOT NULL,
	[ResponsiblePersonEmails] [varchar](2000) NOT NULL,
	[LastEhfStatusNotifiedAt] datetime NULL
 CONSTRAINT [PK_DigiCareApiConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT [dbo].[DigiCareApiConfiguration] ([ClientId], [ClientSecret], [AuthUrl], [BaseUrl], [ResponsiblePersonEmails], [LastEhfStatusNotifiedAt]) VALUES (N'custom-client-35cadf36-5700-40cf-9097-d4400e6c3bf4', N'custom-cient-secret-03e912ed-6d5c-4650-99c5-3571542b9d5c', N'https://id.digicare.no/connect/token', N'https://ap-prod.digicare.no/api/', N'ruban@processdrive.com;vitali@avalia.no', NULL)
GO
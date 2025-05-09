--Create new table HubspotConfiguration with following fields: Id, AccessToken, SecretKey, also set Id as primary key and auto increment
CREATE TABLE [dbo].[HubspotConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccessToken] [varchar](255) NULL,
	[SecretToken] [varchar](255) NULL,
 CONSTRAINT [PK_HubspotConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

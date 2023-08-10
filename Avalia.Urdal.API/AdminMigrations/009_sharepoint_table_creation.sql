CREATE TABLE [dbo].[SharePointCredential](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Username] [varchar](255) NOT NULL,
	[AccessToken] [varchar](max),
	[RefreshToken] [varchar](max),
	[PWAAccessToken] [varchar](max),
	[PWARefreshToken] [varchar](max),
	[AccessTokenExpiresAt] datetime,
	[PWAAccessTokenExpiresAt] datetime
 CONSTRAINT [PK_SharePointCredential] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
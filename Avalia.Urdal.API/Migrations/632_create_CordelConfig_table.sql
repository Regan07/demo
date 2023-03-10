CREATE TABLE [dbo].[CordelConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[APIKey] [varchar](200),
	[BaseUrl] [varchar](500),
	[TenantId] [varchar](200),
	[UserName] [varchar](200),
	[Password] [varchar] (200),
	[AuthToken] [varchar](max),
	[LastSyncedAt] [DateTime],
	[AuthTokenExpiresAt] [DateTime],
	[RefreshTokenExpiresAt] [DateTime]
  CONSTRAINT [PK_CordelConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
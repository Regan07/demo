CREATE TABLE [dbo].[UniMicroConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [varchar](500) NULL,
	[ClientSecret] varchar(250) NULL,
	[APIUrl] [varchar](400) NULL,
	[IdToken] [varchar](max) NULL,
	[AccessToken] [varchar](max) NULL,
	[RefreshToken] [varchar](max) NULL,
	[ExpiresIn] datetime NULL
 CONSTRAINT [PK_UniMicroConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

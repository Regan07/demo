CREATE TABLE [dbo].[VismaSignApiConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BaseUrl] [varchar](300) NOT NULL,
	[ClientId] [varchar](300) NOT NULL,
	[ClientSecret] [varchar](300) NOT NULL,
	[AccessToken] [varchar](255) NULL,
	[ExpiresIn] datetime NULL,
	[Scope] [varchar](1000) NULL
 CONSTRAINT [PK_VismaSignApiConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


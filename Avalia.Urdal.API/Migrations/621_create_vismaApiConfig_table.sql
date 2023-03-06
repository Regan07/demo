CREATE TABLE [dbo].[VismaBusinessApiConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [varchar](1000),
	[ClientSecret] [varchar](1000),
	[DatabaseId] [varchar](1000),
	[AccessToken] [varchar] (max),
	[ExpiresAt] [DateTime]
  CONSTRAINT [PK_VismaBusinessApiConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
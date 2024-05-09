CREATE TABLE [dbo].[OfferStatusList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Status] [int] NOT NULL,
	[Name] [varchar](100) NULL,
	[Color] [varchar](255) NULL,
	[IsDefault] [bit] NULL Default 0,
	[IsInternal] [bit] NOT NULL Default 0,
	[IsClosed] [bit] NULL Default 0
 CONSTRAINT [PK_OfferStatusList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

CREATE TABLE [dbo].[AzureStorageSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ConnectionString] [varchar](2000) NULL,
	[ContainerName] [varchar](400) NULL,
	[Properties] [varchar](max) NULL
 CONSTRAINT [PK_AzureStorageSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

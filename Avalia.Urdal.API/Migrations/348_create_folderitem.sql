CREATE TABLE [dbo].[AzureFolderItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ParentId] int NULL,
	[Name] varchar(250) NULL,
	[BlobName] [varchar](400) NULL,
	[Properties] [varchar](max) NULL
 CONSTRAINT [PK_AzureFolderItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
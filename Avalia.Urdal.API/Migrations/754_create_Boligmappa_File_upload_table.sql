CREATE TABLE [dbo].[BoligmappaFileUploadHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BoligmappaNumber] [varchar](20) NOT NULL,
	[BoligmappaFileId] [int] NOT NULL,
	[OrderId] int not null,
	[FilePath] [varchar](2000)
 CONSTRAINT [PK_BoligmappaFileUploadHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
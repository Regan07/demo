CREATE TABLE [dbo].[HSEProcessDiagram](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DrawIO_Ref] [varchar](100) NOT NULL,
	[CreatedBy] int,
	[CreatedAt] DateTime,
	[Name] [varchar](300),
	[Description] [varchar](max)
 CONSTRAINT [PK_HSEProcessDiagram] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
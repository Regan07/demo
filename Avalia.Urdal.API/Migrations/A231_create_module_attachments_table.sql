CREATE TABLE [dbo].[ModuleAttachmentFile](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FileName] [varchar](2000) NULL,
	[FilePath] [varchar](2000) NULL,
	[Storage_Types] [int] NULL,
	[Record_Id] [int] NOT  NULL,
	[Position] [int] NULL,
	[Module_Id] [int] NOT  NULL,
 CONSTRAINT [PK_ModuleAttachmentFile] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
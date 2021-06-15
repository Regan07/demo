CREATE TABLE [dbo].[ChemicalListAttachment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChemicalListId] [int] NOT NULL,
	[FileOriginalName] [varchar](600) NULL,
	[FileGuid] [varchar](400) NOT NULL,
 CONSTRAINT [PK_ChemicalListAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[ExpertiseAttachment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ExpertiseId] [int] NOT NULL,
	[FileOriginalName] [varchar](600) NULL,
	[FileGuid] [varchar](400) NOT NULL,
 CONSTRAINT [PK_ExpertiseAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
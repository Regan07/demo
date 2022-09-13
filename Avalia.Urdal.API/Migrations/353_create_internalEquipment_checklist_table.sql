CREATE TABLE [dbo].[InternalEquipmentChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[InternalEquipment_Id] [int] NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Name] [varchar](255) NULL,
	[Form_Id] [varchar](50) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Status] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[IncludeFillAndDrain] [bit] NULL,
	[Checklist_Template_Id] [int] NULL,
	[NameEdited] [bit] NULL,
 CONSTRAINT [PK_InternalEquipmentChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
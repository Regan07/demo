CREATE TABLE [dbo].[ProductionOrderChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Checklist_Id] [varchar](max) NOT NULL,
	[Checklist_Template_Id] [int] NOT NULL,
	[Form_Id] [varchar](max) NOT NULL,
	[Product_Id] [int] NOT NULL,
	[ProductionOrder_Id] [int] NOT NULL,
	[ProductionOrderItemId] [int] NOT NULL,
	[ProductionOrderItemStatus] [int] NULL,
	[Module] [int] NULL,
	[Name] [varchar](255) NULL,
	[PdfTemplatePath] [varchar](max) NULL,
	[TemplateOriginalName] [varchar](max) NULL,
	[Status] [int] NOT NULL,
	[ChecklistHeader] [varchar](max) NULL,
	[ChecklistFooter] [varchar](max) NULL,
	[Created_On] [datetime] NOT NULL,
	[Created_By] [int] NOT NULL,
	[Updated_On] [datetime] NOT NULL,
	[Updated_By] [int] NOT NULL,
 CONSTRAINT [PK_ProductionOrderChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

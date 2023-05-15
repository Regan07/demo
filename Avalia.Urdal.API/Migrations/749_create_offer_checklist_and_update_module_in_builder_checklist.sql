Update CheckList 
	Set Module = 15 Where Module = 4
Go


CREATE TABLE [dbo].[OfferChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Offer_Id] [int] NOT NULL,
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
	[AzureSharePath] [varchar](2000) NULL,
	[Is_Approved] [bit] NULL,
	[Created_By] [int] NULL,
	[Created_On] [datetime] NULL,
	[HasOpenDeviation] [bit] NULL,
	[ChecklistProgressPercentage] [decimal](8, 4) NULL,
	[DeviationId] [int] NULL,
 CONSTRAINT [PK_OfferChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
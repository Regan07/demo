
IF NOT EXISTS(SELECT 1 FROM sys.columns 
    WHERE Name = N'InspectionBy'
    AND Object_ID = Object_ID(N'SystemConfiguration'))
BEGIN
	Alter table SystemConfiguration
	Add 
		InspectionBy varchar(50)
END
Go
-- Set default value

Update SystemConfiguration
	Set InspectionBy = 'inspection_by_order'
Go

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Inspection')
BEGIN
	
	-- Create inspection table
	CREATE TABLE [dbo].[Inspection](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Name] [varchar](255),
		[ControlNumber] [varchar](255),
		[InspectedBy] int,
		[Date]	datetime,
		[LastInspected] datetime,
		[NextInspection] datetime,
		TimeInterval int,
		OrderId int,
		CustomerId int,
		[Status] varchar(50),
		CustomerSignature varchar(max),
		EquipmentId int,
		CreatedBy int,
		ModifiedBy int,
		CreatedAt datetime,
		ModifiedAt datetime

	 CONSTRAINT [PK_Inspection] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
Go

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InspectionChecklist')
BEGIN
	-- Inspection checklist
	CREATE TABLE [dbo].[InspectionChecklist](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Checklist_Id] [varchar](50) NOT NULL,
		[Checklist_Template_Id] [int] NOT NULL,
		[Form_Id] [varchar](50) NOT NULL,
		[Inspection_Id] [int] NOT NULL,
		[Module] [int] NULL,
		[Name] [varchar](255) NULL,
		[AzureSharePath] [varchar](2000) NULL,
		[NameEdited] [bit] NULL,
		[SharePoint_Id] [varchar](100) NULL,
		[PdfTemplatePath] [varchar](max) NULL,
		[TemplateOriginalName] [varchar](max) NULL,
		[Status] [int] NOT NULL,
		[ChecklistHeader] [varchar](max) NULL,
		[ChecklistFooter] [varchar](max) NULL,
		[Created_On] [datetime] NOT NULL,
		[Created_By] [int] NOT NULL,
		[Updated_On] [datetime] NOT NULL,
		[Updated_By] [int] NOT NULL,
		[ChecklistProgressPercentage] decimal(8,4),
	 CONSTRAINT [PK_InspectionChecklist] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


-- Add Inspection menu page
INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
		VALUES ('Inspections', 'Inspections', 1, '/inspections', 'inspections' , 'mdi-package-variant-closed-check',
		(Select (Order_No + 1) FROM [dbo].[WebPage] where path = '/equipments' and Is_Setting_Page != 1 and Is_Mobile_Page != 1), 0, 0, 0, 'layout.inspections', 'Inspections', 'Inspections');

Go
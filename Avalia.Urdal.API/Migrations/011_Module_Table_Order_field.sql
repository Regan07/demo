Alter table [Modules]
Add [Order] [int] NULL;

Alter table [Expertise]
Add [SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL;

Alter table [ChemicalList]
Add [SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL;
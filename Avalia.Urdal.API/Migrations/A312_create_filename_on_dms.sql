CREATE TABLE [dbo].[ModuleFoldersForDMS](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module_Id] [int] NOT  NULL,
	[Module_Name] varchar(255),
	[FolderName] [varchar](2000) NULL,
	[CreatedAt] datetime,
	[CreatedBy] int,
	[UpdatedBy] int,
	[UpdatedAt] datetime
 CONSTRAINT [PK_ModuleFoldersForDMS] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

INSERT INTO [ModuleFoldersForDMS] 
(Module_Id, Module_Name, FolderName, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy)
VALUES 
(1, 'message.folderName.order', 'Ordre', GETDATE(), -100, GETDATE(), -100),
(2, 'message.folderName.customer', 'Kunder', GETDATE(), -100, GETDATE(), -100),
(3, 'message.folderName.equipment', 'Anlegg', GETDATE(), -100, GETDATE(), -100),
(4, 'message.folderName.offer', 'Tilbud', GETDATE(), -100, GETDATE(), -100),
(5, 'message.folderName.project', 'Prosjekter', GETDATE(), -100, GETDATE(), -100),
(6, 'message.folderName.employee', 'Ansattmappe', GETDATE(), -100, GETDATE(), -100),
(7, 'message.folderName.building', 'Anleggsadresser', GETDATE(), -100, GETDATE(), -100),
(8, 'message.folderName.events', 'Events', GETDATE(), -100, GETDATE(), -100),
(9, 'message.folderName.chemicalList', 'Chemical List', GETDATE(), -100, GETDATE(), -100),
(10, 'message.folderName.expertise', 'Expertise', GETDATE(), -100, GETDATE(), -100),
(11, 'message.folderName.hse', 'HSE', GETDATE(), -100, GETDATE(), -100),
(12, 'message.folderName.tasks', 'Tasks', GETDATE(), -100, GETDATE(), -100),
(13, 'message.folderName.product', 'Produkter', GETDATE(), -100, GETDATE(), -100),
(15, 'message.folderName.internalEquipment', 'Internt utstyr', GETDATE(), -100, GETDATE(), -100),
(18, 'message.folderName.productionOrder', 'ProductionOrdre', GETDATE(), -100, GETDATE(), -100),
(20, 'message.folderName.inspection', 'Inspection', GETDATE(), -100, GETDATE(), -100),
(21, 'message.folderName.lead', 'Lead', GETDATE(), -100, GETDATE(), -100),
(22, 'message.folderName.expenses', 'Expenses', GETDATE(), -100, GETDATE(), -100),
(28, 'message.folderName.serviceContract', 'Servicekontrakt', GETDATE(), -100, GETDATE(), -100);

GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (N'Sharepoint foldernames', N'Sharepoint foldernames', 1, N'/dms_foldernames', NULL, NULL, N'mdi-folder-edit-outline', 58, 0, (select Parent_Id from [WebPage] where Path = '/system_config'), 1)

GO

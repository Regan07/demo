INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Service contract', N'Servicekontrakt', N'Service contract', N'Service contract', 1, N'servicecontracts', N'/servicecontracts' ,N'mdi-diversify', (SELECT TOP 1 (Order_No) FROM WebPage WHERE Path = '/buildings' AND TranslationKey = 'facilities.address') + 1, 0, 0, 0, 'layout.servicecontract')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Service contract', N'Servicekontrakt', N'Service contract', N'Service contract', 1, N'servicecontracts_settings', NULL ,N'mdi-diversify', (Select TOP 1 (Order_No) From WebPage where Path = '/leads_settings') + 1, 0, 0, 1, 'layout.servicecontract')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'General settings', N'Firma informasjon', N'General settings', N'General settings', 1, N'servicecontract_general_settings', '/servicecontract_settings' ,N'mdi-cog-outline', 1, 0, (Select TOP 1 (Id)
 From WebPage where [ModuleId] = 'servicecontracts_settings'), 1, 'settings.generalSettings')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
VALUES (N'Type', N'Type', N'Type', N'Type', 1, N'servicecontract_type', '/servicecontract_type' ,N'mdi-format-list-bulleted-type', 2, 0, (Select TOP 1 (Id) From WebPage where [ModuleId] = 'servicecontracts_settings'), 1, 'common.type')
GO
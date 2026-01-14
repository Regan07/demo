INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
                VALUES (N'Equipment report', N'Equipment report', N'Equipment report', N'Equipment report', 1, N'equipment_lastinspection_report', '/equipment_lastinspection_report' ,N'mdi-developer-board', (Select (Order_No) From WebPage where Path = '/invoice_report'), 0, (Select (Parent_Id) From WebPage where Path = '/invoice_report'), 0, 'common.equipmentreport')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
                VALUES (N'Inspection report', N'Inspection report', N'Inspection report', N'Inspection report', 1, N'inspection_report', '/inspection_report' ,N'mdi-text-box-check-outline', (Select (Order_No) From WebPage where Path = '/equipment_lastinspection_report'), 0, (Select (Parent_Id) From WebPage where Path = '/equipment_lastinspection_report'), 0, 'common.inspectionreport')
GO
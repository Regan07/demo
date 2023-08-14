INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
                VALUES (N'Checklist', N'Checklist', N'Checklist', N'Checklist', 1, N'hms_checklist', '/hms_checklist' ,N'mdi-clipboard-check-outline', (Select (Order_No) From WebPage where Path = '/hse_wheel'), 0, 0, 0, 'layout.checklists')
GO

Update [dbo].[WebPage]
	Set Parent_Id = (Select Id from WebPage where ModuleId = 'hse')
where ModuleId = 'hms_checklist'

Go
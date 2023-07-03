INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
                VALUES (N'Process', N'Process', N'Process', N'Process', 1, N'hms_process', 'hms_process' ,N'mdi-drawing', (Select (Order_No) From WebPage where Path = '/hse_wheel'), 0, 0, 0, 'layout.process')
GO

Update [dbo].[WebPage]
	Set Parent_Id = (Select Id from WebPage where ModuleId = 'hse')
where ModuleId = 'hms_process'

Go
INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], ModuleId, [Url], Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey) 
		VALUES (N'Equipment kickback', N'Equipment kickback', N'Equipment kickback', N'Equipment kickback', 1, N'/equipmentkickback_reports',
			N'equipmentkickback_reports', NULL,
			N'mdi-chart-box', 25, 0, (SELECT Id FROM [dbo].[WebPage] WHERE ModuleId = 'reports'), 0, N'common.equipmentKickback')
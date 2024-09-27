INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Expertise', N'Expertise', N'Expertise', N'Expertise', 'hse.expertise', 1, NULL, 'Expertise', NULL, N'mdi-head-cog-outline', 60, 0, 0, 1)
GO

INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Expertise progress', N'Expertise progress', N'Expertise progress', N'Expertise progress', 'hse.expertiseprogress', 1, '/expertise_progress', NULL, NULL, N'mdi-chart-areaspline', 2, 0,  (SELECT Id
    FROM [dbo].[WebPage]
    WHERE ModuleId = 'Expertise' AND Is_Setting_Page = 1), 1)
GO
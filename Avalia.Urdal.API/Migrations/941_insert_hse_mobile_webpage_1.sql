INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'HMS', N'HSE', N'HSE', N'HSE', 'layout.hse', 1, NULL, 'hse', NULL, N'mdi-hand-heart', 11, 1, 0, 0)
GO

-- Update Hse module's Parent_Id --
Update [dbo].[WebPage]
  Set Parent_Id = (Select Top(1) Id FROM [dbo].[WebPage] Where Is_Mobile_Page = 1 AND TranslationKey = 'layout.hse')
Where Is_Mobile_Page = 1 AND ModuleId Like '%hse_%'

Go
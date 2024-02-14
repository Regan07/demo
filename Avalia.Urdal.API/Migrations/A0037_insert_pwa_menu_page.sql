INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Production', N'Production', N'Production', N'Production', 'layout.production', 0, '/production', '', NULL, N'mdi-cart', (Select Top(1) (Order_No + 1) from WebPage Where Is_Mobile_Page = 1 Order by Order_No Desc), 1, 0, 0)
GO
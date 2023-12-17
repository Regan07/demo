INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Rental', N'Rental', N'Rental', N'Rental', 'equipment.rental', 1, NULL, 'rental', NULL, N'mdi-cart-variant', 60, 0, 0, 1)
GO

INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'General settings', N'General settings', N'General settings', N'General settings', 'settings.generalSettings', 1, '/rental_settings', NULL, NULL, N'mdi-cogs', 1, 0,  (SELECT Id
    FROM [dbo].[WebPage]
    WHERE ModuleId = 'rental' AND Is_Setting_Page = 1), 1)
GO


INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Price periods', N'Price periods', N'Price periods', N'Price periods', 'equipment.pricePeriod', 1, '/rental_priceperiods', NULL, NULL, N'mdi-cash', 2, 0,  (SELECT Id
    FROM [dbo].[WebPage]
    WHERE ModuleId = 'rental' AND Is_Setting_Page = 1), 1)
GO
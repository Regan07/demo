INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('Clicksend configuration', 'Clicksend configuration', 1, '/clicksend_configuration', NULL, NULL, 'mdi-message-settings', 0, 0, 0, 1,'layout.clicksendConfiguration');
GO

Update [dbo].[WebPage] Set
	[Order_No] = (Select (Order_No - 1) from [Urdal].[dbo].[WebPage] where Path = '/sms_settings')
Where path = '/clicksend_configuration'
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('System settings', 'System innstillinger', 'System settings', 'System settings', 1, 'mdi-cog', (Select (Order_No + 1) from WebPage where Path = '/general_settings'), 0, 0, 1,'layout.systemSettings');
GO

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/clicksend_configuration'

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/sms_settings'

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/sharepoint'

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/dmssettings'

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/translation'

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and TranslationKey = 'layout.systemSettings') where Path = '/integrations'
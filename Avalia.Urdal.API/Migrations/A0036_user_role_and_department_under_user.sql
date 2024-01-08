INSERT [WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('User', 'User', 'User', 'User', 1, 'mdi-account', (Select (Order_No + 1) from WebPage where Is_Setting_Page = 1 AND Icon = 'mdi-account-cog' AND TranslationKey = 'layout.crmSettings'), 0, 0, 1,'hse.user');
GO

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'User' and TranslationKey = 'hse.user') where Path = '/userrole'
Go

Update WebPage 
set Parent_Id = (Select Id from WebPage where Name_EN = 'User' and TranslationKey = 'hse.user') where Path = '/departments'
Go

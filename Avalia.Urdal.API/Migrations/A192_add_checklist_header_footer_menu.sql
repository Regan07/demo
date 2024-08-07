INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Header', 'Header', 1, '/checklist_header', 'checklistheader', 'mdi-page-layout-header', 65, 0, 
	(select Top(1) Parent_Id from [WebPage] where Path = '/checklist_period'), 1, 'settings.header', 'Header', 'Header')

GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Footer', 'Footer', 1, '/checklist_footer', 'checklistfooter', 'mdi-page-layout-footer', 65, 0, 
	(select Top(1) Parent_Id from [WebPage] where Path = '/checklist_period'), 1, 'settings.footer', 'Footer', 'Footer')

GO
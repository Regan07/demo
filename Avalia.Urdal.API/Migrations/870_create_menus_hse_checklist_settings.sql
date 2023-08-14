INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Category', 'Category', 1, '/checklist_category', 'checklistcategory', 'mdi-family-tree', 64, 0, 
	(select Parent_Id from [WebPage] where Path = '/checklist_forms'), 1, 'settings.checklistCategory', 'Category', 'Category')

GO



INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Period', 'Period', 1, '/checklist_period', 'checklistperiod', 'mdi-archive-clock-outline', 64, 0, 
	(select Parent_Id from [WebPage] where Path = '/checklist_forms'), 1, 'settings.checklistPeriod' ,'Period', 'Period')

GO
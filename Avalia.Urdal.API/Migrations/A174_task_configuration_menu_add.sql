INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Task configuration', 'Task configuration', 'Task configuration', 'Task configuration', 1, '/task_configuration', 'mdi-wrench', 'task_configuration',
		61, (select Parent_Id from WebPage where Path = '/task_status'), 1, 0);
GO
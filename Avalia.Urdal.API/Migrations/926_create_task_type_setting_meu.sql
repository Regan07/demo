INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Tasks', 'Oppgaver', 'Tasks', 'Tasks', 1, '', 'mdi-view-list-outline', 'tasks_settings',
		60, 0, 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Task type', 'Task type', 'Task type', 'Task type', 1, '/task_type', 'mdi-format-list-bulleted-type', 'task_type_settings',
		61, (select Id from WebPage where ModuleId = 'tasks_settings'), 1, 0);
GO

Update WebPage Set Parent_Id = (select Id from WebPage where ModuleId = 'tasks_settings') WHERE Path = '/task_status'
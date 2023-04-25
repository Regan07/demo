INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Production order', 'Production order', 'Production order', 0, '/production_order', 'mdi-cart', 'production_order',
		7, 0, 0, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('In production', 'In production', 'In production', 0, '/in_production', 'mdi-bulletin-board', 'in_production',
		7, 0, 0, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Product workflow', 'Product workflow', 'Product workflow', 0, '/product_workflow', 'mdi-hexagon-multiple', 'product_workflow',
		36, (select Id from WebPage where TranslationKey = 'layout.products' AND Is_Setting_Page = 1), 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Workflow states', 'Workflow states', 'Workflow states', 0, '/workflow_states', 'mdi-vector-square', 'workflow_states',
		37, (select Id from WebPage where TranslationKey = 'layout.products' AND Is_Setting_Page = 1), 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Work order columns', 'Work order columns', 'Work order columns', 0, '/work_order_columns', 'mdi-view-list', 'work_order_cols',
		38, (select Id from WebPage where TranslationKey = 'layout.products' AND Is_Setting_Page = 1), 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Calendar', 'Kalender', 'Calendar', 0, '/calendar_settings', 'mdi-calendar-text', 'calendar_settings',
		60, 0, 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Meeting type', 'Møtetype', 'Meeting type', 0, '/meeting_type', 'mdi-calendar-check', 'meeting_type',
		61, (select Id from WebPage where ModuleId = 'calendar_settings'), 1, 0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('Meeting status', 'Møtestatus', 'Meeting status', 0, '/meeting_status', 'mdi-calendar-today', 'meeting_status',
		62, (select Id from WebPage where ModuleId = 'calendar_settings'), 1, 0);
GO
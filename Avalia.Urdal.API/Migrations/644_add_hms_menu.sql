INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('HSE Wheel', 'HMS Wheel', 1, '/hse_wheel', 'hms_wheel', 'mdi-movie-roll', 22, 0, 11,0);
GO

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Icon, ModuleId,
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('HSE', 'HMS', 1, 'mdi-movie-roll', 'hms_wheel_settings_menu', 58, 0, 0, 1);
GO

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('HSE Wheel', 'HMS Wheel', 1, 'hms_wheel_settings', 'mdi-movie-roll', 'hms_wheel_settings', 58, 0,
			(select Id from WebPage where ModuleId = 'hms_wheel_settings_menu'), 1);
GO

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('HSE Circle', 'HMS Circle', 1, 'hms_circle_settings', 'mdi-checkbox-blank-circle-outline', 'hms_circle_settings', 59, 0, 
		(select Id from WebPage where ModuleId = 'hms_wheel_settings_menu'), 1);
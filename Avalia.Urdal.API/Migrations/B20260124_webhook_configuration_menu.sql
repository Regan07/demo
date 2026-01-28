INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, 
		Order_No, Parent_Id, Is_Setting_Page)
		VALUES ('Webhooks configuration', 'Webhooks-konfigurasjon', 0, '/webhook_configuration', 'webhook_config', 'mdi-cloud-braces', (Select Order_No from WebPage where [Path] = '/dms_foldernames'), (Select Id from WebPage where [TranslationKey] = 'layout.systemSettings'), 1);

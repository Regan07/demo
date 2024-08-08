INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
	VALUES('Related equipment type', 'Relatert utstyr', 1, '/related_equipment_type', 'relatedequipmenttype', 'mdi-cards-variant', 65, 0, 
	(select Top(1) Parent_Id from [WebPage] where Path = '/refrigerants'), 1, 'settings.relatedEquipmentType', 'Related equipment type', 'Related equipment type')

GO
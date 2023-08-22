-- Add Inspection menu page
INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW)
		VALUES ('Inspections', 'Inspections', 1, '/inspections', 'inspections' , 'mdi-package-variant-closed-check',
		22, 1, 0, 0, 'layout.inspections', 'Inspections', 'Inspections');
Go
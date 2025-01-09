INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
VALUES ('Inspection', 'Inspection', 1, '/inspection', 'mdi-package-variant-closed-check', 55, 0, 0,1);


INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
VALUES ('Inspection types', ' Inspeksjonstype', 1, '/inspection-types', 'mdi-package-variant-closed', 55, 0, 0,1);


Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Path = '/inspection') where Path = '/inspection-types'
Go

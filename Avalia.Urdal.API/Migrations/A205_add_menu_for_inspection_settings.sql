INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
VALUES ('General', ' General', 1, '/general_inspection', 'mdi-package', 54, 0, 0,1);


Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Path = '/inspection') where Path = '/general_inspection'
Go

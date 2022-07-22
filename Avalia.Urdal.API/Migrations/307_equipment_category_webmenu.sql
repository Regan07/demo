  IF NOT EXISTS (select * from WebPage where Path like '%/machinecategories')
   BEGIN
      INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('Machine category', 'Machine category', 1, '/machinecategories', 'mdi-family-tree', 35, 0, 0,1);
   END

   Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/equipmenttypes') where Path = '/machinecategories'
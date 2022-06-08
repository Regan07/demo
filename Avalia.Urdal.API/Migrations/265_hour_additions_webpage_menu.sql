  IF NOT EXISTS (select * from WebPage where Path like '%/additions')
   BEGIN
      INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('Additions', 'Additions', 1, '/additions', 'mdi-clipboard-plus', 41, 0, 0,1);
   END

   Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/worktypes') where Path = '/additions'
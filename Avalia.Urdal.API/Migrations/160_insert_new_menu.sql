  IF NOT EXISTS (select * from WebPage where Path like '%/tripletex')
   BEGIN
      INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('Tripletex', 'Tripletex', 0, '/tripletex', 'mdi-hexagon-multiple', 55, 0, 0,1);
   END



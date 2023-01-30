  IF NOT EXISTS (select * from WebPage where Path like '%/order_status_list')
   BEGIN
      INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
		VALUES ('Order status', 'Ordre status', 1, '/order_status_list', 'mdi-list-status', 41, 0, 0,1);
   END

   Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/order-type') where Path = '/order_status_list'
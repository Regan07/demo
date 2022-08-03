
INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Warehouse', 'Lager', 1, '/w_h/stocks', 'warehouse', 'mdi-archive', 7, 0, 0, 0, 'layout.warehouse');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Warehouse', 'Lager', 1, NULL, 'mdi-archive', 45, 0, 0, 1, 'layout.warehouse');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Warehouse', 'Lager', 1, '/waerhouse_settings', 'mdi-archive', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'layout.warehouse');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Warehouse locations', 'Lagerlokasjon', 1, '/warehouse_location', 'mdi-map-marker-plus', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'equipment.location');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Sales Accounts', 'Salgskonto', 1, '/salesaccounts', 'mdi-sale', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'layout.salesAccount');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Currencies', 'Valutakurser', 1, '/currencies', 'mdi-currency-eur', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'product.currency');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Gross margin', 'Avanse', 1, '/grossmargins', 'mdi-margin', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'products.grossMargin');

INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon, 
		Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
		VALUES ('Discount groups', 'Rabbat grupper', 1, '/discountgroups', 'mdi-percent', 46, 0, (select Id from WebPage where TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Path is null), 1, 'warehouse.discountGroup');
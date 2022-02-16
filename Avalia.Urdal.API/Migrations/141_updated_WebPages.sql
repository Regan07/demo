update WebPage set Icon='mdi-view-list' where Path='/order_category' and  Is_Setting_Page=1
Go
update WebPage set Name_EN='Projects' where Path='/orders' and  Is_Setting_Page=0
 Go
update WebPage set Name_EN='Invoice email',Name_NO='Faktura e-post' where Path='/invoice_settings' and  Is_Setting_Page=1
Go
update WebPage set Name_NO=N'Timehåndtering' where [Path]='/timer' and  Is_Setting_Page=0
Update WebPage Set ModuleId = 'hse_measures' Where ModuleId = 'hse_deviation_measures'
Go

Delete from WebPage where Path = '/equipment_economy' and Name_NO = 'Equipment Economy'
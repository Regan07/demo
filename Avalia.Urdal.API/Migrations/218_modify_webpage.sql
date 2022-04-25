Update WebPage Set ModuleId = 'standardreports' WHERE Path = '/standardreports'
Update WebPage Set ModuleId = 'order_reports' WHERE Path = '/order_reports'
Update WebPage Set ModuleId = 'product_reports' WHERE Path = '/product_reports'
Update WebPage Set ModuleId = 'equipments_reports' WHERE Path = '/equipments_reports'

Update WebPage Set ModuleId = 'reports' WHERE Name_EN = 'Reports'
Update WebPage Set ModuleId = 'hse' WHERE Name_EN = 'HSE'

Update WebPage Set ModuleId = 'event_report' WHERE Path = '/event_report'
Update WebPage Set ModuleId = 'chemical_list' WHERE Path = '/chemical_list'
Update WebPage Set ModuleId = 'expertise' WHERE Path = '/expertise'
Update WebPage Set ModuleId = 'documents' WHERE Path = '/hse_documents' AND Is_Mobile_Page = 0
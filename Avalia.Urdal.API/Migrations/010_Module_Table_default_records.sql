INSERT INTO [Modules]([Type], [Name], [Path], [Url], [IsEnabled], [ModuleId], [Icon])
VALUES
	(1, 'message.order.myOrders', '/orders?type=1', null, 1, 'orders', 'mdi-clipboard-list'),
    (1, 'message.order.unassigned', '/orders?type=2', null, 1, 'orders', 'mdi-clipboard-outline'),
    (1, 'message.layout.customers', '/customers', null, 1, 'customer', 'mdi-account-multiple'),
    (1, 'message.layout.equipments', '/equipments', null, 1, 'equipments', 'mdi-developer-board'),
    (1, 'message.equipment.buildings', '/buildings', null, 1, 'buildings', 'mdi-office-building'),
    (1, 'message.layout.chemicalList', '/chemical_list', null, 1, 'hse', 'mdi-chemical-weapon'),
    (1, 'message.layout.expertise', '/expertise', null, 1, 'hse', 'mdi-clipboard-list'),
    (1, 'message.layout.timer', '/timer', null, 1, 'timer', 'mdi-av-timer');
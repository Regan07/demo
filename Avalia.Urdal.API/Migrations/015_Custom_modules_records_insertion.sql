INSERT INTO [Modules]([Type], [Name], [Path], [Url], [IsEnabled], [ModuleId], [Icon])
VALUES
	(1, 'message.layout.order', '/orders', null, 1, 'orders', 'mdi-clipboard-list'),
    (1, 'message.order.hseDocuments', '/hse_documents', null, 1, 'hse', 'mdi-file'),
    (2, 'Custom 1', '', '', 1, null, 'mdi-nut'),
    (2, 'Custom 2', '', '', 1, null, 'mdi-nut'),
    (2, 'Custom 3', '', '', 1, null, 'mdi-nut'),
    (2, 'Custom 4', '', '', 1, null, 'mdi-nut');

DELETE FROM [Modules] WHERE [Name] = 'message.order.unassigned' OR [Name] = 'message.order.myOrders';
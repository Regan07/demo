INSERT INTO [Modules]([Type], [Name], [Path], [Url], [IsEnabled], [ModuleId], [Icon])
VALUES
	(1, 'message.order.myOrders', '/orders?type=1', null, 1, 'orders', 'mdi-clipboard-list'),
    (1, 'message.order.unassigned', '/orders?type=2', null, 1, 'orders', 'mdi-clipboard-outline');

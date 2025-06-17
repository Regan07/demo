Delete from FieldCustomization Where Module = 'building'

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('building', 'short_name', 'message.settings.shortName', 1, 1, 1, 1, 'field'),
    ('building', 'address', 'message.customer.address', 2, 1, 1, 1, 'field'),
    ('building', 'zip', 'message.customer.zip', 3, 1, 1, 0, 'field'),
    ('building', 'city', 'message.customer.poststed', 4, 1, 1, 0, 'field'),
    ('building', 'serviceinterval', 'message.equipment.serviceInterval', 5, 1, 1, 0, 'field'),
    ('building', 'last_visit', 'message.equipment.lastVisit', 6, 1, 1, 0, 'field'),
    ('building', 'planned_visit', 'message.equipment.plannedVisit', 7, 1, 1, 0, 'field'),
    ('building', 'comment', 'message.timer.comments', 8, 1, 1, 0, 'field'),
    ('building', 'productgroupids', 'message.customer.productGroup', 9, 1, 1, 0, 'field');

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('building', 'panel_servicecontracts', 'message.layout.servicecontract', 9, 1, 1, 0, 'panel'),
	('building', 'panel_customers', 'message.layout.customers', 10, 1, 1, 0, 'panel'),
	('building', 'panel_equipments', 'message.layout.equipments', 11, 1, 1, 0, 'panel'),
	('building', 'panel_offers', 'message.common.Offers', 12, 1, 1, 0, 'panel'),
	('building', 'panel_orders', 'message.common.Orders', 12, 1, 1, 0, 'panel'),
	('building', 'panel_deviations', 'message.order.deviations', 14, 1, 1, 0, 'panel'),
	('building', 'panel_ownerhistory', 'message.common.ownerHistory', 15, 1, 1, 0, 'panel');

GO



INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('building', 'tab_earninganddiscount', 'message.pricesInfo.pricesAndFinance', 17, 1, 1, 0, 'tab'),
	('building', 'tab_documents', 'message.layout.documents', 18, 1, 1, 0, 'tab');
GO
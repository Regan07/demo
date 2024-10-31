INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [Type])
VALUES 
	('order', 'shipmentid', 'message.layout.shipments', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'deliveryterm') - 1, 1, 'field');
GO
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('order', 'shipmentid', 'message.layout.shipments', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'deliveryterm') - 1, 0, 0, 'field');
GO
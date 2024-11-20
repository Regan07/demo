INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA])
VALUES 
	('offer', 'projectaddressid', 'message.order.projectAddress', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'deliveryaddress' And [Module] = 'offer') + 1, 1, 1);
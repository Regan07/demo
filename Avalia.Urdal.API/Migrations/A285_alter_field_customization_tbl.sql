INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('customer', 'create_facility_address', 'message.customer.createAsFacilityAddress', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'isblacklisted' AND [Module] = 'customer') + 1, 1, 1, 'field');
GO
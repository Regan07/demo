
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('customer', 'isblacklisted', 'message.customer.blacklisted', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'isactive' And [Module] = 'customer') + 1, 1, 1, 'field');
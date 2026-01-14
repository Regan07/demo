ALTER TABLE Customer
	ADD LastServiceDate datetime NULL,
		NextServiceDate datetime NULL;
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('customer', 'lastservicedate', 'message.customer.lastservicedate', (select TOP(1) MAX(OrderIndex) from FieldCustomization where [Module] = 'customer') + 1, 0, 0, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('customer', 'nextservicedate', 'message.customer.nextservicedate', (select TOP(1) MAX(OrderIndex) from FieldCustomization where [Module] = 'customer') + 1, 0, 0, 'field');
GO
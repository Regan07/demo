INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('equipment', 'servicecontractid', 'message.layout.servicecontract', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'isserviceagreement'), 1, 1, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('order', 'servicecontractid', 'message.layout.servicecontract', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'equipment_id') + 1, 1, 1, 'field');
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('offer', 'servicecontractid', 'message.layout.servicecontract', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'projectlead_id') + 1, 1, 1, 'field');
GO
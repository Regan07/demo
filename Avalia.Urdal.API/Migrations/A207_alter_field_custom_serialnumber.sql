INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [IsVisibleInPwa], [Type])
VALUES 
	('order', 'equipmentserialnumber', 'message.equipment.serialNumber', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'equipmentpnr') + 1, 0, 0, 0, 'field');

GO 
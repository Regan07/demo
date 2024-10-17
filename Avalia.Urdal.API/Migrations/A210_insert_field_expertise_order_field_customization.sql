INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [Type])
VALUES 
	('order', 'fieldofexpertiseid', 'message.common.fieldOfExpertise', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'departmentid') + 1, 0, 'field');
GO
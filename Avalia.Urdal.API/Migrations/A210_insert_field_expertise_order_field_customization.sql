INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
	('order', 'field_of_expertise_id', 'message.common.fieldOfExpertise', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'standard_id') + 1, 0);

GO
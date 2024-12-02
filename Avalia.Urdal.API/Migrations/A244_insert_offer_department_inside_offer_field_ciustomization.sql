INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('offer', 'departmentid', 'message.user.department', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'projectlead_id' And [Module] = 'offer') + 1, 1, 1, 'field');

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('offer', 'fieldofexpertiseid', 'message.common.fieldOfExpertise', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'projectlead_id' And [Module] = 'offer') + 2, 1, 1, 'field');
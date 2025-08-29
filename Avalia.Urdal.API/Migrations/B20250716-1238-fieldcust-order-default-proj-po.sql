UPDATE [dbo].[FieldCustomization]
SET 
	[FieldType] = 'project'
WHERE [Module] = 'order'
  AND [FieldName] = 'project_id';

GO

UPDATE [dbo].[FieldCustomization]
SET 
	[FieldType] = 'powerofficedepartment'
WHERE [Module] = 'order'
  AND [FieldName] = 'powerofficedepartmentcodeid';
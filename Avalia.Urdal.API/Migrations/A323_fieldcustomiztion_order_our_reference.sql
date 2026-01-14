UPDATE [dbo].[FieldCustomization]
SET 
	[FieldType] = 'user',
	[DefaultValue] = -1
WHERE [Module] = 'Order'
  AND [FieldName] = 'our_reference';
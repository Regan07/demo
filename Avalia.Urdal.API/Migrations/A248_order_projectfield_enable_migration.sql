IF NOT EXISTS (
   SELECT value FROM OPENJSON((SELECT TOP 1 EnabledModules FROM [SystemConfiguration])) WHERE value = 'projects'
)
BEGIN
	Update FieldCustomization Set IsVisible = 0, IsVisibleInPwa = 0 Where Type = 'field' and Module = 'order' and FieldName = 'projectlead_id';

	Update FieldCustomization Set IsVisible = 0, IsVisibleInPwa = 0 Where Type = 'field' and Module = 'order' and FieldName = 'project_id';
END
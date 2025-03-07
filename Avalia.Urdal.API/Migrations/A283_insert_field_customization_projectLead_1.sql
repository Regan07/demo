ALTER TABLE [FieldCustomization]
	ADD 
		FieldType varchar(100);

GO

Update FieldCustomization Set FieldType = 'user' Where Module = 'order' and Type = 'field' and FieldName = 'projectlead_id';
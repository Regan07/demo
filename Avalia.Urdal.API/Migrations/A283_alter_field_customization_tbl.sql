ALTER TABLE [FieldCustomization]
	ADD 
		DefaultValue varchar(5000),
		FieldType varchar(50);


Go

Update FieldCustomization Set FieldType = 'user' Where Module = 'order' and Type = 'field' and FieldName = 'projectlead_id';
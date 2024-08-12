Alter table [EquipmentDetailType]
Add
	NumericValue decimal(18, 2),
	OptionValue varchar(max);

Go

Alter Table EquipmentDetail
	Add 
		InputType varchar(20),
		MinNumericValue decimal(18, 2),
		MaxNumericValue decimal(18, 2),
		Options varchar(max);

Go


Update EquipmentDetail Set InputType = 'text';


Go
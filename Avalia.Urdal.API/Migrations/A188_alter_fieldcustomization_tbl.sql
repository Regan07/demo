Alter table [FieldCustomization]
Add
	IsVisibleInPwa bit,
	[Type] varchar(30);

Go


Update [FieldCustomization] Set [Type] = 'field';

Go

Update [FieldCustomization] Set [IsVisibleInPwa] = [IsVisible];

Go
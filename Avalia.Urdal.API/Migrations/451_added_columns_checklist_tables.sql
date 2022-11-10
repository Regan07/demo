Alter table [OrderChecklist]
Add [Created_By] int,
	[Created_On] [datetime];

Alter table [EquipmentChecklist]
Add [Created_By] int,
	[Created_On] [datetime];

Alter table [InternalEquipmentChecklist]
Add [Created_By] int,
	[Created_On] [datetime];
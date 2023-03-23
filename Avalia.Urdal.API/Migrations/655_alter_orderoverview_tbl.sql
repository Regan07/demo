Alter table OrderProduct
Add
	[EquipmentRentalId] int,
	[EquipmentRentalProductId] int;

GO

Alter table OrderOverview
Add
	[EquipmentRentalId] int,
	[EquipmentRentalProductId] int;

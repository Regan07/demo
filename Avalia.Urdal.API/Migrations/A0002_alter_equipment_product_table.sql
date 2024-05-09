Alter table OrderRentalEquipmentProduct
Add
	[IsInsurance] bit,
	[InsuranceCostType] varchar(30),
	[InsuranceValue] decimal(18, 2),
	[ParentId] int;

Alter table EquipmentProduct
Add
	[IsInsurance] bit,
	[InsuranceCostType] varchar(30),
	[InsuranceValue] decimal(18, 2),
	[ParentId] int;

Alter table [Order]
Add
	ServiceContractId int NULL
GO

Alter table [Offer]
Add
	ServiceContractId int NULL
GO

Alter table [Equipment]
Add
	ServiceContractId int NULL
GO

Alter table [EquipmentPaginationView]
Add
	ServiceContractId int NULL
GO

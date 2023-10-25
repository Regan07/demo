ALTER TABLE EquipmentProduct
	 Add IsRentalProduct bit NOT NULL DEFAULT(0);

GO

UPDATE EquipmentProduct set IsRentalProduct = 1;

GO

ALTER TABLE Customer
	 Add IntegrationErrorMessage varchar(MAX);

GO
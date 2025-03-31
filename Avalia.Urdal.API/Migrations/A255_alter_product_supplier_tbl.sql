ALTER TABLE ProductSupplier
	ADD TypeOfOther varchar(25),
		TypeOfShipment varchar(25);

GO

UPDATE ProductSupplier SET TypeOfOther = '%', TypeOfShipment = '%';
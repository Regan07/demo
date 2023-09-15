ALTER TABLE DrainFill
	ADD DrainWarehouseId int,
		DrainLocationId int,
		FillWarehouseId int,
		FillLocationId int;

GO

ALTER TABLE DrainFillHistory
	ADD DrainWarehouseId int,
		DrainLocationId int,
		FillWarehouseId int,
		FillLocationId int;

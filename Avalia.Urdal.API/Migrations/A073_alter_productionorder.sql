Alter table ProductionOrder
Add
	IsCreatedFromSaleOrder bit NOT NULL DEFAULT(0);

GO

UPDATE ProductionOrder set IsCreatedFromSaleOrder = 0;

GO
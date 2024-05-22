ALTER TABLE WarehouseOrder
	ADD SaleOrderId int;

GO

ALTER TABLE OrderOverview
	ADD IsSupplierOrderCreatedByBackOrder bit;
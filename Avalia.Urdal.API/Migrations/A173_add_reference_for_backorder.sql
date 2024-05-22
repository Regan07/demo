ALTER TABLE WarehouseOrder
	ADD SaleOrderId int;

GO

ALTER TABLE WarehouseOrderItem
	ADD IsCreatedFromBackOrder bit;

GO

ALTER TABLE OrderOverview
	ADD IsSupplierOrderCreatedByBackOrder bit;
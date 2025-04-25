ALTER TABLE WarehouseOrder
	ADD CustomerContactId int;

GO

ALTER TABLE [SystemConfiguration]
	ADD SetCustomerContactOnSupplierOrder bit not null default 0;
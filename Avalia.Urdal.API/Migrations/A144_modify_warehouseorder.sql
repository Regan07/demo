Alter table WarehouseOrder
Add
	CurrencyId int;

GO

--set currencyid on all existing supplier orders

Update WarehouseOrder Set WarehouseOrder.CurrencyId = IIF(Customer.CurrencyId is null OR Customer.CurrencyId = 0, (Select CurrencyList.Id from CurrencyList where CurrencyList.Name = 'NOK'), Customer.CurrencyId)
FROM WarehouseOrder
LEFT JOIN Customer On Customer.Id = WarehouseOrder.SupplierId 
Where WarehouseOrder.Type = 'supplier'
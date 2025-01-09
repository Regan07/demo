Alter table WarehouseOrder
Add
	CurrencyExchangeRate decimal(18,5)

GO

--Update exisitng warehouse orders
Update WarehouseOrder Set CurrencyExchangeRate = (Select TOP(1) Currency.ExchangeRate from Currency where Currency.CurrencyId = WarehouseOrder.CurrencyId AND Currency.ValidFrom  <= GETDATE() Order by ValidFrom desc)
GO

ALTER TABLE [Customer]
DROP COLUMN InvoiceCurrencyId;

GO

Update [Order] set [InvoiceCurrencyId] = (
		select case when CurrencyId is null 
		THEN
		(select Id from CurrencyList where CurrencyList.Name = 'NOK')
		ELSE CurrencyId
		END
		from Customer where Customer.Id = [Order].CustomerId) where [InvoiceCurrencyId] is null
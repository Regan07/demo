Update [Order] set [InvoiceCurrencyId] = (
		select case when InvoiceCurrencyId is null 
		THEN
		(select Id from CurrencyList where CurrencyList.Name = 'NOK')
		ELSE InvoiceCurrencyId
		END
		from Customer where Customer.Id = [Order].CustomerId) where InvoiceCurrencyId is null
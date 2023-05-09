Alter table [Offer]
Add [InvoiceCurrencyId] [int] NULL;
Go


Update [Offer] set [InvoiceCurrencyId] = (
		select case when CurrencyId is null 
		THEN
		(select Id from CurrencyList where CurrencyList.Name = 'NOK')
		ELSE CurrencyId
		END
		from Customer where Customer.Id = [Offer].Customer_Id
	) where [InvoiceCurrencyId] is null
Go
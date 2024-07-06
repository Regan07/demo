Alter table Customer
	Add CustomerType varchar(50);
GO

Update Customer Set CustomerType = IIF(Customer.IsPrivateCustomer = 1, 'private', 'company')

Update Customer Set IsCustomer = IIF(Customer.IsPrivateCustomer = 1, 1, 0)
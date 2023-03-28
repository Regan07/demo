Alter table RentalType
Add
	IsRecurring bit NULL;

GO

Update RentalType set IsRecurring = 1 where [Value] = 'recurring_payment'

Go
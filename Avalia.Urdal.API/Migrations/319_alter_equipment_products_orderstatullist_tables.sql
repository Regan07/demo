Alter table [Product]
Add
	InsuranceRate decimal(18, 2)

Alter table [Equipment]
Add
	AvaliableForRental bit NOT NULL DEFAULT 0

Alter table [OrderStatusList]
Add
	Color varchar(255)

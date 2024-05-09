Alter table [Order]
Add
	OrderDate datetime,
	DeliveryDate datetime,
	DeliveryTerm varchar(max);


Alter table [Offer]
Add
	DeliveryDate datetime,
	DeliveryTerm varchar(max);
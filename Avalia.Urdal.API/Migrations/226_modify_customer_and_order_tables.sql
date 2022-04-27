Alter table Customer
Add
	Address varchar(255),
	PostCode varchar(25),
	City varchar(100);
	
Alter table [Order]
Add
	CustomerEmail varchar(255),
	CustomerPhone varchar(80)


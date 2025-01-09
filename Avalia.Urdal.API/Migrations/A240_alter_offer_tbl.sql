Alter table Offer
Add
	ProjectAddressId int
GO

Update Offer Set ProjectAddressId = DeliveryAddress;


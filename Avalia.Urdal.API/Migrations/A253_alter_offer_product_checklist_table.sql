Alter table OfferOrderOverview
Add
	OfferChecklistId int;

GO

Alter table OfferProduct
Add
	OfferChecklistId int;
GO

Alter table OrderOverview
Add
	OrderChecklistId int;

GO

Alter table OrderProduct
Add
	OrderChecklistId int;
GO
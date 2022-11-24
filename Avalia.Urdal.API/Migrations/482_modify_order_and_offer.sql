Alter table [Order]
Add
	ChildOfferId int
GO

sp_rename '[Order].OfferId', 'ParentOfferId', 'COLUMN';

GO

Alter table [Offer]
Add
	ParentOrderId int
GO

sp_rename 'Offer.OrderId', 'ChildOrderId', 'COLUMN';

GO
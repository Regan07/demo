Alter table [BoligmappaConfiguration]
Add
	RefreshToken_ExpiresIn datetime

GO

Alter table [Order]
	Add
		Boligmappa_PropertyName varchar(200)
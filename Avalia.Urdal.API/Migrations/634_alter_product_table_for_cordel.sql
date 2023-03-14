ALTER TABLE Customer DROP COLUMN CordelId;
ALTER TABLE Contact DROP COLUMN CordelId;
ALTER TABLE CustomerAddress DROP COLUMN CordelId;

Alter table [Customer]
Add
	Cordel_Id int;

Alter table [Contact]
Add
	Cordel_Id int;

Alter table [Product]
Add
	Cordel_Id [varchar] (200);
Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'DeclinedComments'
          AND Object_ID = Object_ID(N'Offer'))
BEGIN
Alter table Offer
Add
	DeclinedComments varchar(max)

END


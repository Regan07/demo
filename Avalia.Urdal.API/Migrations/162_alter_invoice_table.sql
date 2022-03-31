Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Order_Id'
          AND Object_ID = Object_ID(N'Invoice'))
BEGIN

Alter table [Invoice]
Add 
	Tripletex_Order_Id varchar(100),
	Tripletex_Order_Url varchar(1000);
END


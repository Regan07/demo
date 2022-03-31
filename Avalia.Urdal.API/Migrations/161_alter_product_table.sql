Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Supplier_Id'
          AND Object_ID = Object_ID(N'Product'))
BEGIN
Alter table [Product]
Add 
	Tripletex_Supplier_Id varchar(100),
	Tripletex_Supplier_Url varchar(1000); 
END


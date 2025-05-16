ALTER TABLE Product
	ADD ProductVariantName varchar(255);

GO

UPDATE Product SET ProductVariantName = [Name];
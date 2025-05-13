
ALTER TABLE OrderOverview 
	ALTER COLUMN Discount decimal(18, 4) null;

ALTER TABLE OfferOrderOverview 
	ALTER COLUMN Discount decimal(18, 4) null;


ALTER TABLE OrderProduct 
	ALTER COLUMN Discount decimal(18, 4) null;

ALTER TABLE OfferProduct 
	ALTER COLUMN Discount decimal(18, 4) null;
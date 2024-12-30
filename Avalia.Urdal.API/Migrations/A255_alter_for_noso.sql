ALTER TABLE CustomerAddress ALTER COLUMN Address2 VARCHAR (255);

GO 

ALTER TABLE OfferOrderOverview
	ADD AttachDataSheet bit,
		GeneratedCode varchar(50);
ALTER TABLE ProductWorkFlow
	ADD BatchNumberFormat varchar(max);

GO

UPDATE ProductWorkFlow set BatchNumberFormat = '{prod_order_number}{production_row_number}{description}'

GO

ALTER TABLE ProductionProduct
	ADD ImportedBatchNumber varchar(255);
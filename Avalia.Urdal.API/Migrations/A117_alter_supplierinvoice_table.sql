-- Step 1: Drop the unique constraint
-- ALTER TABLE TripletexSupplierInvoice
--DROP CONSTRAINT unique_key_SupplierInvoiceId;

--Go

-- Step 1: Drop the index
--DROP INDEX idx_supplierinvoiceid_notnull ON TripletexSupplierInvoice;

--GO

ALTER TABLE TripletexSupplierInvoice
ALTER COLUMN SupplierInvoiceId BIGINT;

GO

-- Step 3: Recreate the index
--CREATE INDEX idx_supplierinvoiceid_notnull ON TripletexSupplierInvoice(SupplierInvoiceId);

-- Step 3: Recreate the unique constraint
--ALTER TABLE TripletexSupplierInvoice
--ADD CONSTRAINT unique_key_SupplierInvoiceId UNIQUE (SupplierInvoiceId);
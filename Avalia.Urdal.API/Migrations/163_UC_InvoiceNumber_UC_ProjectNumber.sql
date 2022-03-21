IF OBJECT_ID('dbo.[UC_InvoiceNumber]') IS NOT NULL 
 begin
    ALTER TABLE dbo.[Invoice] DROP CONSTRAINT UC_InvoiceNumber
   end
Go
ALTER TABLE Invoice
ADD CONSTRAINT UC_InvoiceNumber UNIQUE (Number);

GO
IF OBJECT_ID('dbo.[UC_ProjectNumber]') IS NOT NULL 
 begin
    ALTER TABLE dbo.[Project] DROP CONSTRAINT UC_ProjectNumber
   end
Go
ALTER TABLE Project
ALTER COLUMN  Number int;
Go
ALTER TABLE Project
ADD CONSTRAINT UC_ProjectNumber UNIQUE (Number); 
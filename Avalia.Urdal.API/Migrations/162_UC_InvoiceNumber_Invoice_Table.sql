Go
truncate table  Invoice 
truncate table  InvoiceActivity 
truncate table  InvoiceAttachment_File 
truncate table  InvoiceChecklist 
truncate table  InvoiceHistory 
truncate table  InvoiceItem 
Go
ALTER TABLE Invoice
ADD CONSTRAINT UC_InvoiceNumber UNIQUE (Number);
GO
ALTER TABLE Project
ADD CONSTRAINT UC_ProjectNumber UNIQUE (Number);
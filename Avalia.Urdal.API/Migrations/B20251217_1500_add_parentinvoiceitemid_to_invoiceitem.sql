-- Add ParentInvoiceItemId field to InvoiceItem table for tracking parent invoice items in credit notes
ALTER TABLE [dbo].[InvoiceItem]
ADD [ParentInvoiceItemId] INT NULL;

-- Add RelatedOrders field to TripletexSupplierInvoice table
ALTER TABLE [dbo].[TripletexSupplierInvoice]
ADD [RelatedOrders] varchar(255) NULL;

GO
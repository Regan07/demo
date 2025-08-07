-- Migration: Add VoucherType field to TripletexSupplierInvoice table
-- Date: 2025-08-06
-- Description: Adds VoucherType varchar(50) field to store voucher type information

ALTER TABLE [dbo].[TripletexSupplierInvoice]
ADD [VoucherType] VARCHAR(50) NULL;

GO

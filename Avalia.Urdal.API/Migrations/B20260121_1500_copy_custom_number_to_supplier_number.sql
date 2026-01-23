-- Migration: Copy Custom_Number to Supplier_Number for existing customer records
-- Date: 2026-01-21
-- Description: Updates all customer records to set Supplier_Number = Custom_Number where Supplier_Number is NULL

UPDATE Customer 
SET Supplier_Number = Custom_Number 
WHERE Supplier_Number IS NULL 
  AND Custom_Number IS NOT NULL;

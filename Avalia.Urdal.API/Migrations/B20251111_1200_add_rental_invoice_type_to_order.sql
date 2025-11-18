IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Order'
      AND COLUMN_NAME = 'RentalInvoiceType'
)
BEGIN
    ALTER TABLE [Order] 
    ADD RentalInvoiceType varchar(30) NULL;
END

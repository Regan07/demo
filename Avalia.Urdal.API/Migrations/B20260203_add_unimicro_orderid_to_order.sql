-- Add UniMicro_OrderId column to Order table for storing UniMicro Order reference
-- This is separate from UniMicro_Id which is used for UniMicro Project reference

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Order]') AND name = 'UniMicro_OrderId')
BEGIN
    ALTER TABLE [dbo].[Order]
    ADD UniMicro_OrderId INT NULL;
    
    PRINT 'Column UniMicro_OrderId added to Order table successfully';
END
ELSE
BEGIN
    PRINT 'Column UniMicro_OrderId already exists in Order table';
END
GO

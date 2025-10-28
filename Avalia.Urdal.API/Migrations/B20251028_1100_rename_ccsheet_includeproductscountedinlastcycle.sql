-- Rename the column from IncludeProductsCountedInLastCycle to ExcludeProductsCountedInLastCycle
-- This is to fix the inverted logic where the column name was misleading
-- The column should EXCLUDE products from last count, not INCLUDE them

IF EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CCSheet]') 
    AND name = 'IncludeProductsCountedInLastCycle'
)
BEGIN
    EXEC sp_rename 'dbo.CCSheet.IncludeProductsCountedInLastCycle', 'ExcludeProductsCountedInLastCycle', 'COLUMN';
    PRINT 'Successfully renamed column from IncludeProductsCountedInLastCycle to ExcludeProductsCountedInLastCycle';
END
ELSE
BEGIN
    PRINT 'Column IncludeProductsCountedInLastCycle does not exist, skipping rename operation';
END
GO

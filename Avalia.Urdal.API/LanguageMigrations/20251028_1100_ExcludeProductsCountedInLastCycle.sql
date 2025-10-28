-- Update translation key and values for the renamed ExcludeProductsCountedInLastCycle field
-- The old key was misleading, renaming to match the actual behavior

-- First, delete the old translation if it exists
IF EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'ccsheet' AND [Key] = 'includeProductsCountedInLastCycle')
BEGIN
    DELETE FROM [dbo].[Translation] WHERE [SectionKey] = 'ccsheet' AND [Key] = 'includeProductsCountedInLastCycle'
    PRINT 'Deleted old translation key: includeProductsCountedInLastCycle'
END

-- Insert the new translation with corrected key and clearer descriptions
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'ccsheet' AND [Key] = 'includeProductsNotCountedInLastCycle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (
        N'ccsheet',
        N'includeProductsNotCountedInLastCycle',
        N'Include only products that have not been counted in last cycle count.',
        N'Velg kun produkter som ikke var telt ved siste varetelling.',
        N'Include only products that have not been counted in last cycle count.',
        N'Include only products that have not been counted in last cycle count.'
    )
    PRINT 'Successfully inserted new translation key: includeProductsNotCountedInLastCycle'
END
ELSE
BEGIN
    PRINT 'Translation key includeProductsNotCountedInLastCycle already exists, skipping insertion'
END
GO

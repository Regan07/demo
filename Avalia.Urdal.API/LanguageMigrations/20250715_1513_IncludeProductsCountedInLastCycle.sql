IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'ccsheet' AND [Key] = 'includeProductsCountedInLastCycle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (
        N'ccsheet',
        N'includeProductsCountedInLastCycle',
        N'Include only products that have been counted in last cycle count.',
        N'Velg kun produkter som ikke var telt ved siste varetelling.',
        N'Include only products that have been counted in last cycle count.',
        N'Include only products that have been counted in last cycle count.'
    )
END
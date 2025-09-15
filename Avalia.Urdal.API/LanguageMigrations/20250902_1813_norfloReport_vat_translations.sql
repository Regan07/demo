-- Adding VAT-exclusive and VAT-inclusive amount translations for norfloReport section
-- Date: 2025-09-02
-- Purpose: Add VAT-exclusive amount and VAT-inclusive amount translations for Norflo report template

-- VAT-exclusive amount translation
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'vatExclusiveAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'vatExclusiveAmount', N'VAT-exclusive amount', N'VAT-exclusive amount', N'VAT-exclusive amount', N'VAT-exclusive amount')
END;

-- VAT-inclusive amount translation
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'vatInclusiveAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'vatInclusiveAmount', N'VAT-inclusive amount', N'VAT-inclusive amount', N'VAT-inclusive amount', N'VAT-inclusive amount')
END;

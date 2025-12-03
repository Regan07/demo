-- Add translation for quarterly invoicing setting
-- Migration: B20251202_1200_add_quarterly_invoicing_translations
-- Date: 2025-12-02
-- Description: Adds translation for the quarterly invoicing checkbox in rental settings and quarter period option

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'rental' AND [Key] = 'enabledQuarterlyInvoicing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) 
    VALUES (N'rental', N'enabledQuarterlyInvoicing', N'Enable Quarterly Invoicing', N'Aktiver kvartalsfakturering');
END;
GO

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'quarter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) 
    VALUES (N'common', N'quarter', N'Quarter', N'Kvartal');
END;
GO

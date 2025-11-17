-- Migration: Add translation for mass inspection send
-- Date: 2025-11-10
-- Description: Add translation key for mass inspection send mail template title

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'massInspectionSend')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'common', N'massInspectionSend', N'Mass Inspection Send', N'Masse inspeksjons send', N'Mass Inspection Send', N'Mass Inspection Send')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'offer' AND [Key] = 'offerPdf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'offer', N'offerPdf', N'Offer pdf', N'Offer pdf', N'Offer pdf', N'Offer pdf')
END;

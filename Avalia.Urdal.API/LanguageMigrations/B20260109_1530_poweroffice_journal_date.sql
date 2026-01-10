-- Add translation for PowerOffice journal date selection dialog title
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'selectJournalDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'selectJournalDate', N'Select Journal Date', N'Velg journaldato', N'Velg journaldato', N'Välj journaldatum')
END;

-- Add translation for PowerOffice journal date field label
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'journalDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'journalDate', N'Journal Date', N'Journaldato', N'Journaldato', N'Journaldatum')
END;

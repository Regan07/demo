
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'zipFromTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'zipFromTo', N'Zip from-to', N'Postnr fra-til', N'Zip from-to', N'Zip from-to')
END;

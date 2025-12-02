IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'includeOrderedOnAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'admin', N'includeOrderedOnAvailable', N'Include purchased qty into Available stock calculation', N'Inkluder innkjøpsordre i beregning av Tilgjengelig antall', N'Include purchased qty into Available stock calculation', N'Include purchased qty into Available stock calculation')
END;
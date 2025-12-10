IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'reports' AND [Key] = 'dataUpdatedDuringNight')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'reports', N'dataUpdatedDuringNight', N'Data is updated during the night. Latest values are from yesterday.', N'Lagerverdi er oppdateres ila natta. Dvs at beholdning er fra i går.', N'Data is updated during the night. Latest values are from yesterday.', N'Data is updated during the night. Latest values are from yesterday.')
END;

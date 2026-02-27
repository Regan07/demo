IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'allDoneClose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'allDoneClose', N'All done! Close', N'Ferdig! Lukk', N'All done! Close', N'All done! Close')
END;

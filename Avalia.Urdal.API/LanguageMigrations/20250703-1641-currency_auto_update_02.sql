IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'enableSourceChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'enableSourceChange', N'Enable changing of currency source', N'Enable changing of currency source')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'sourceChannge')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'sourceChannge', N'Currency source change', N'Currency source change')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'setManually')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'setManually', N'Manually set the rates', N'Set valutakurser manuelt')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'useDailyRates')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'useDailyRates', N'Use daily rates from Norges Bank', N'Bruk Norges bank sine kurs  (Oppdateres daglig)')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'doNotRound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'doNotRound', N'', N'')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'lastUpdateNorges')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'lastUpdateNorges', N'Live rates from Norges Bank', N'Norges Bank kurser fra')
    END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'Live rates from Norges Bank', 
        [No_Value] = 'Norges Bank kurser fra', 
        [Po_Value] = 'Live rates from Norges Bank', 
        [Sw_Value] = 'Live rates from Norges Bank'
        WHERE [SectionKey] = 'currency' AND [Key] = 'lastUpdateNorges';   
GO
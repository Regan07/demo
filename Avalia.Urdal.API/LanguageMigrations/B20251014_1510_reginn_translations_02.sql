IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'reginn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'integration', N'reginn', N'Reginn', N'Reginn', N'Reginn', N'Reginn')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reginn' AND [Key] = 'wouldYouLikeToConnect')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reginn', N'wouldYouLikeToConnect', N'Would you like to connect to this equipment?', N'Ønsker du å koble til dette utstyret?', N'Would you like to connect to this equipment?', N'Would you like to connect to this equipment?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reginn' AND [Key] = 'yesAndSetValues')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reginn', N'yesAndSetValues', N'Yes and set values', N'Ja og sett verdier', N'Yes and set values', N'Yes and set values')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reginn' AND [Key] = 'yesAndSetValuesInReginn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reginn', N'yesAndSetValuesInReginn', N'Yes and set values in Reginn', N'Ja og oppdater Reginn', N'Yes and set values in Reginn', N'Yes and set values in Reginn')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reginn' AND [Key] = 'apikey')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reginn', N'apikey', N'API Key', N'API Key', N'API Key', N'API Key')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reginn' AND [Key] = 'apisecret')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reginn', N'apisecret', N'API Secret', N'API Secret', N'API Secret', N'API Secret')
END;
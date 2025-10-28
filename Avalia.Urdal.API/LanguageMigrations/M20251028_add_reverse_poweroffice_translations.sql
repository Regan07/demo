-- Add translations for PowerOffice reverse functionality

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'order' AND [Key] = 'reverseOnPowerOffice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'reverseOnPowerOffice', N'Reverse on PowerOffice', N'Tilbakefør på PowerOffice', N'Odwróć w PowerOffice', N'Återför på PowerOffice')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'order' AND [Key] = 'reversedFromPowerOfficeSuccessfully')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'reversedFromPowerOfficeSuccessfully', N'Successfully reversed from PowerOffice', N'Vellykket tilbakeført fra PowerOffice', N'Pomyślnie odwrócono z PowerOffice', N'Framgångsrikt återfört från PowerOffice')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'order' AND [Key] = 'powerofficeValidationWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'powerofficeValidationWarning', N'Some of the selected lines are missing an inventory cost account and will not be sent to PowerOffice. Do you want to continue?', N'Noen av de valgte linjene mangler lagerkostnadskonto og vil ikke bli sendt til PowerOffice. Vil du fortsette?', N'Some of the selected lines are missing an inventory cost account and will not be sent to PowerOffice. Do you want to continue?', N'Some of the selected lines are missing an inventory cost account and will not be sent to PowerOffice. Do you want to continue?')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'invalidProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'invalidProducts', N'Invalid Products', N'Ugyldige produkter', N'Invalid Products', N'Invalid Products')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'areYouSureYouWantToReverse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'areYouSureYouWantToReverse', N'Are you sure you want to reverse?', N'Er du sikker på at du vil tilbakeføre?', N'Are you sure you want to reverse?', N'Are you sure you want to reverse?')
END;
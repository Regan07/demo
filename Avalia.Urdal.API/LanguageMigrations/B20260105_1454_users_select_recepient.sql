IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'selectRecepient')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'selectRecepient', N'Select recepients', N'Velg mottakere', N'Select recepients', N'Select recepients')
END;
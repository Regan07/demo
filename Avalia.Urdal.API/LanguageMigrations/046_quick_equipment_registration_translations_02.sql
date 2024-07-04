IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'next')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'next', N'Next', N'Next')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'saveAndNewEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'saveAndNewEquipment', N'Save and new equipment', N'Lagre og nytt utstyr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustDoNotShowInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustDoNotShowInfo', N'Show create equipment window immediately after the new customer is created.', N'Gir mulighet for å opprette nytt utstyr/anlegg umiddelbart etter at ny kunde er opprettet.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'equipmentSectionCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'equipmentSectionCustomer', N'New equipment section when adding customer', N'Nytt utstyr for nye kunder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustDoNotShow')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustDoNotShow', N'Do not show', N'Ikke vis')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustShow')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustShow', N'Show new equipment section', N'Vis side for nytt utstyr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustTypeShowFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustTypeShowFor', N'Customer type to show for', N'Vis for kunder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustPrivate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustPrivate', N'Private', N'Private')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustCompany')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustCompany', N'Company', N'Company')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'eqSecCustBoth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'eqSecCustBoth', N'Both', N'Both')
END;
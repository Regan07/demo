-- Migration script for machineCheckListFirstPage translations

-- organizationNumber
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'organizationNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'organizationNumber', N'Org. Nr.', N'Org. Nr.', N'Org. Nr.', N'Org. Nr.')
END;

-- telefon
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'telefonShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'telefonShort', N'TLF', N'TLF', N'TLF', N'TLF')
END;

-- telefon
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'telefon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'telefon', N'TELEFON', N'TELEFON', N'TELEFON', N'TELEFON')
END;
-- email
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'email', N'E-POST', N'E-POST', N'E-POST', N'E-POST')
END;

-- documentNumber
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'documentNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'documentNumber', N'Dokument nr.', N'Dokument nr.', N'Dokument nr.', N'Dokument nr.')
END;

-- date
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'date')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'date', N'Dato', N'Dato', N'Dato', N'Dato')
END;

-- version
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'version')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'version', N'Versjon', N'Versjon', N'Versjon', N'Versjon')
END;

-- certificateNumber
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'certificateNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'certificateNumber', N'Certificate number', N'Certificate number', N'Certificate number', N'Certificate number')
END;

-- company
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'company')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'company', N'FIRMA/EIER', N'FIRMA/EIER', N'FIRMA/EIER', N'FIRMA/EIER')
END;

-- contactPerson
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'contactPerson')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'contactPerson', N'KONTAKTPERSON', N'KONTAKTPERSON', N'KONTAKTPERSON', N'KONTAKTPERSON')
END;

-- avdSted
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'avdSted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'avdSted', N'AVD./STED', N'AVD./STED', N'AVD./STED', N'AVD./STED')
END;

-- address
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'address')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'address', N'ADRESSE', N'ADRESSE', N'ADRESSE', N'ADRESSE')
END;

-- activity
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'activity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'activity', N'SAK. VIRKSOMHET', N'SAK. VIRKSOMHET', N'SAK. VIRKSOMHET', N'SAK. VIRKSOMHET')
END;

-- certification
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'certification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'certification', N'SERTIFISERINGSORGAN', N'SERTIFISERINGSORGAN', N'SERTIFISERINGSORGAN', N'SERTIFISERINGSORGAN')
END;

-- activityDepartment
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'activityDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'activityDepartment', N'SAK. VIRKSOMHET AVD.', N'SAK. VIRKSOMHET AVD.', N'SAK. VIRKSOMHET AVD.', N'SAK. VIRKSOMHET AVD.')
END;

-- inspector
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'inspector')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'inspector', N'KONTROLLØR', N'KONTROLLØR', N'KONTROLLØR', N'KONTROLLØR')
END;

-- fabricat
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'fabricat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'fabricat', N'MERKE', N'MERKE', N'MERKE', N'MERKE')
END;

-- model
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'model')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'model', N'MODEL', N'MODEL', N'MODEL', N'MODEL')
END;

-- serienr
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'serienr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'serienr', N'SERIENR', N'SERIENR', N'SERIENR', N'SERIENR')
END;

-- internnr
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'internnr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'internnr', N'INTERNNR', N'INTERNNR', N'INTERNNR', N'INTERNNR')
END;

-- arsmodel
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'arsmodel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'arsmodel', N'ÅRSMODELL', N'ÅRSMODELL', N'ÅRSMODELL', N'ÅRSMODELL')
END;

-- timeteller
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'timeteller')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'timeteller', N'TIMETELLER', N'TIMETELLER', N'TIMETELLER', N'TIMETELLER')
END;

-- customerreferencenumber
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'customerreferencenumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'customerreferencenumber', N'KUNDENS REFERANSENR', N'KUNDENS REFERANSENR', N'KUNDENS REFERANSENR', N'KUNDENS REFERANSENR')
END;

-- checkpointComments
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'notesAndComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'notesAndComments', N'MERKNADER/KOMMENTARER', N'MERKNADER/KOMMENTARER', N'MERKNADER/KOMMENTARER', N'MERKNADER/KOMMENTARER')
END;

-- correctedDate
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'correctedDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'correctedDate', N'UTBEDRET DATO', N'UTBEDRET DATO', N'UTBEDRET DATO', N'UTBEDRET DATO')
END;
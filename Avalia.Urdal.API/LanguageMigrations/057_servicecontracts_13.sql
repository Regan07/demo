IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'servicecontract')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'servicecontract', N'Service contract', N'Servicekontrakt', N'Servicekontrakt', N'Servicekontrakt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'startingnumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'startingnumber', N'Contract starting number', N'Contract starting number', N'Contract starting number', N'Contract starting number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'configuration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'configuration', N'Service contract settings', N'Service contract settings', N'Service contract settings', N'Service contract settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'createTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'createTitle', N'Add Service contract', N'Add Service contract', N'Add Service contract', N'Add Service contract')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'updateTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'updateTitle', N'Update Service contract', N'Update Service contract', N'Update Service contract', N'Update Service contract')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'ended')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'ended', N'Ended', N'Avsluttet', N'Ended', N'Ended')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'interval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'interval', N'Interval', N'Intervall', N'Interval', N'Interval')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'selectmonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'selectmonth', N'Select month', N'Velg måned', N'Select month', N'Select month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'equipmentexistconfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'equipmentexistconfirmation', N'Would you like to add existing equipment at the selected address to this service contract? ', N'Vil du legge til kundens anlegg på denne addressen til denne avtalen?', N'Would you like to add existing equipment at the selected address to this service contract?', N'Would you like to add existing equipment at the selected address to this service contract?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'fixedpriceagreement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'fixedpriceagreement', N'Fixed price agreement', N'Fixed price agreement', N'Fixed price agreement', N'Fixed price agreement')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'servicecontractnumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'servicecontractnumber', N'Service contract number', N'Service contract number', N'Service contract number', N'Service contract number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'facilityaddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'facilityaddress', N'Facility address', N'Anleggets adresse', N'Facility address', N'Facility address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'currentprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'currentprice', N'Current price', N'Current price', N'Current price', N'Current price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'fpa_tooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'fpa_tooltip', N'Select order type to add the selected product to orders. The description and price will be set on order.', N'Valgt ordretype vil bestemme beskrivelse og pris som blir lagt til fast pris ordre.', N'Select order type to add the selected product to orders. The description and price will be set on order.', N'Select order type to add the selected product to orders. The description and price will be set on order.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'duplicateproduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'duplicateproduct', N'Duplicate product found', N'Duplicate product found', N'Duplicate product found', N'Duplicate product found')
END;
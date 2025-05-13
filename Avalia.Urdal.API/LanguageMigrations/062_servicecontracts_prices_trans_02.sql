IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'adjustmentby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'adjustmentby',
        N'Adjustments to service contracts will be made by',
        N'Serviceavtale priser vil bli',
        N'Adjustments to service contracts will be made by',
        N'Adjustments to service contracts will be made by'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'adjustmentbypriceindex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'adjustmentbypriceindex',
        N'Consumer price index',
        N'Indeksregulert',
        N'Consumer price index',
        N'Consumer price index'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'adjustmentbypriceindexinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'adjustmentbypriceindexinfo',
        N'When this selected it will be mandatory to set a start index for each servicecontract. It will be the base for future price adjustments.',
        N'Alle serviceavtaler vil ha en start indeks og startpris som skal brukes til fremtidige prisjusteringer',
        N'When this selected it will be mandatory to set a start index for each servicecontract. It will be the base for future price adjustments.',
        N'When this selected it will be mandatory to set a start index for each servicecontract. It will be the base for future price adjustments.'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'adjustmentbypercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'adjustmentbypercentage',
        N'% adjustment',
        N'% justert',
        N'% adjustment',
        N'% adjustment'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'adjustmentbypercentageinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'adjustmentbypercentageinfo',
        N'%adjustment will use the latest price stored on the contract to calculate new price',
        N'%-justering vil bruke siste tilgjengelige pris til beregning av ny pris',
        N'%adjustment will use the latest price stored on the contract to calculate new price',
        N'%adjustment will use the latest price stored on the contract to calculate new price'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'originalprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'originalprice',
        N'Original price',
        N'Opprinnelig pris',
        N'Original price',
        N'Original price'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'indexstartdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'indexstartdate',
        N'Index start date',
        N'Index start date',
        N'Index start date',
        N'Index start date'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'startindex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'startindex',
        N'Start index',
        N'Start index',
        N'Start index',
        N'Start index'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'currentindex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'currentindex',
        N'Current index',
        N'Current index',
        N'Current index',
        N'Current index'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'contractpercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'contractpercentage',
        N'Contract %',
        N'Avtale %',
        N'Contract %',
        N'Contract %'
    )
END
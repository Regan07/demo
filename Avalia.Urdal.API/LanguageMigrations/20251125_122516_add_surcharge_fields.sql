IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surcharges')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surcharges', N'Surcharges', N'Surcharges', N'Surcharges', N'Surcharges')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surchargeType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surchargeType', N'Surcharge Type', N'Surcharge Type', N'Surcharge Type', N'Surcharge Type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surchargePercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surchargePercentage', N'Surcharge (%)', N'Surcharge (%)', N'Surcharge (%)', N'Surcharge (%)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surchargeAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surchargeAmount', N'Surcharge (Amount)', N'Surcharge (Amount)', N'Surcharge (Amount)', N'Surcharge (Amount)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surchargeCap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surchargeCap', N'Cap (Limit)', N'Cap (Limit)', N'Cap (Limit)', N'Cap (Limit)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'percentageMustBeBetween0And100')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'percentageMustBeBetween0And100', N'Percentage must be between 0 and 100', N'Prosent må være mellom 0 og 100', N'Percentage must be between 0 and 100', N'Percentage must be between 0 and 100')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'surchargeValueExceedsCap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'surchargeValueExceedsCap', N'Surcharge value exceeds cap limit', N'Tilleggsverdi overskrider maks grense', N'Surcharge value exceeds cap limit', N'Surcharge value exceeds cap limit')
END;

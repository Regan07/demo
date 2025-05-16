IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'serviceIntervalFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'serviceIntervalFrom',
        N'Service interval from',
        N'Service interval from',
        N'Service interval from',
        N'Service interval from'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'serviceIntervalTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'serviceIntervalTo',
        N'Service interval to',
        N'Service interval to',
        N'Service interval to',
        N'Service interval to'
    )
END


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'requireFacilityInterval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'requireFacilityInterval',
        N'Require intervall in facility address',
        N'Intervall er påkrevd i anleggsadresse',
        N'Require intervall in facility address',
        N'Require intervall in facility address'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'building' AND [Key] = 'facilityIntervalTooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'building', N'facilityIntervalTooltip',
        N'Interval is not set for this facility address. Click to set.',
        N'Serviceintervall er ikke satt. Klikk for å endre.',
        N'Interval is not set for this facility address. Click to set.',
        N'Interval is not set for this facility address. Click to set.'
    )
END

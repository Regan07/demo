IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'setCurrentDateOnNextInspectionNotApprovedOnChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'admin', N'setCurrentDateOnNextInspectionNotApprovedOnChecklist', N'Set next inspection to current date when checklist is not approved', N'Sett neste kontroll til dagens dato naar sjekkliste ikke er godkjent', N'Set next inspection to current date when checklist is not approved', N'Set next inspection to current date when checklist is not approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'set_current_date_on_next_inspection_not_approved_on_checklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'portalinfo', N'set_current_date_on_next_inspection_not_approved_on_checklist', N'Set next inspection to current date when checklist is not approved', N'Sett neste kontroll til dagens dato naar sjekkliste ikke er godkjent', N'Set next inspection to current date when checklist is not approved', N'Set next inspection to current date when checklist is not approved')
END;

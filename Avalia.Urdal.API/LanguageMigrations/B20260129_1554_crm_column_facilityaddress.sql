IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'facilitybuilding')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'customer',
        N'facilitybuilding',
        N'Facility building',
        N'Facility building',
        N'Facility building',
        N'Facility building')
END;

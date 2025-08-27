IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hidedescriptioninehf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'hidedescriptioninehf', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'hidedescriptioninehf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'hidedescriptioninehf', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura', N'Exclude invoice note in EHF/eFaktura')
END;
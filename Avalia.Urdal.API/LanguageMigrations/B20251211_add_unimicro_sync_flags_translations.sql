-- Add translation for Sync Order to UniMicro checkbox
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncOrderToUni')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'integration', N'syncOrderToUni', N'Sync orders to UniMicro', N'Synkroniser ordre til UniMicro', N'Synkroniser ordre til UniMicro', N'Synkronisera order till UniMicro')
END;

-- Add translation for Sync Hours to UniMicro checkbox
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncHoursToUni')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'integration', N'syncHoursToUni', N'Sync hours to UniMicro', N'Synkroniser timer til UniMicro', N'Synkroniser timer til UniMicro', N'Synkronisera timmar till UniMicro')
END;

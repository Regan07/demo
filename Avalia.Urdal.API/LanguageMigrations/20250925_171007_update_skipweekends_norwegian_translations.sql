-- Language migration for updating SkipWeekends dropdown Norwegian translations
-- Updating NO_Value for the skipWeekends dropdown options

-- Update Norwegian translation for "None" option to "Ingen"
UPDATE [dbo].[Translation] 
SET [No_Value] = N'Ingen'
WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'none';

-- Update Norwegian translation for "Weekends" option to "Helg"
UPDATE [dbo].[Translation] 
SET [No_Value] = N'Helg'
WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'weekends';

-- Update Norwegian translation for "Saturday" option to "Lørdag"
UPDATE [dbo].[Translation] 
SET [No_Value] = N'Lørdag'
WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'saturday';

-- Update Norwegian translation for "Sunday" option to "Søndag"
UPDATE [dbo].[Translation] 
SET [No_Value] = N'Søndag'
WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'sunday';

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'rental' AND [Key] = 'skip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'rental', N'skip', N'Skip', N'Skipp', N'Skip', N'Skip')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipmentdetail' AND [Key] = 'isRentalCalendarFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipmentdetail', N'isRentalCalendarFilter', N'Use as filter in rental calendar', N'Use as filter in rental calendar', N'Use as filter in rental calendar', N'Use as filter in rental calendar')
END;
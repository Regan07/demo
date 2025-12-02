IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'estimatedHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'servicecontract', N'estimatedHours', N'Estimated service hours', N'Estimated service hours', N'Estimated service hours', N'Estimated service hours')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showInspectionStatusAsWatermark')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'admin', N'showInspectionStatusAsWatermark', N'Show inspection status as watermark', N'Show inspection status as watermark', N'Show inspection status as watermark', N'Show inspection status as watermark')
END;
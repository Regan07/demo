IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'showInPWAMyOrderPage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'showInPWAMyOrderPage', N'Show in My orders on mobile', N'Vis i mine ordre på mobil', N'Show in My orders on mobile', N'Show in My orders on mobile')
END;

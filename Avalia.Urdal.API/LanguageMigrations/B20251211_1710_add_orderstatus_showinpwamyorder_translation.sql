IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'showInPWAMyOrderPage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'showInPWAMyOrderPage', N'Show in PWA (My orders)', N'Vis i PWA (Mine ordre)', N'Show in PWA (My orders)', N'Visa i PWA (Mina order)')
END;

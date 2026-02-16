IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packingSlipNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'packingSlipNo', N'Packing Slip No.', N'Packing Slip No.', N'Packing Slip No.', N'Packing Slip No.')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packingListNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'packingListNo', N'Packing List No.', N'Pakkeliste nr.', N'Packing List No.', N'Packing List No.')
END;
GO

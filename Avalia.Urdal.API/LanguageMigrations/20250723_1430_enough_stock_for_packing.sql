IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'enoughStockForPacking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'enoughStockForPacking', N'Enough stock for packing', N'Nok beholdning for pl', N'Enough stock for packing', N'Enough stock for packing')
END;

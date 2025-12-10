
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatus' AND [Key] = 'releaseReservedStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'orderStatus', N'releaseReservedStock', N'Release reserved products', N'Release reserved products', N'Release reserved products', N'Release reserved products')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'releaseReservedStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'orderStatusInfo', N'releaseReservedStock', N'Qty is released from reserved on stock list', N'Qty is released from reserved on stock list', N'Qty is released from reserved on stock list', N'Qty is released from reserved on stock list')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'calculateDistanceOnOrder')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'calculateDistanceOnOrder', N'Calculate distance on order', N'Calculate distance on order')
    END;
ELSE 
    BEGIN
        UPDATE [dbo].[Translation] SET [En_Value] = 'Calculate qty from', [No_Value] = 'Beregn avstand fra' where [SectionKey] = 'product' AND [Key] = 'calculateDistanceOnOrder'
    END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'useAddress')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'useAddress', N'Select address to use', N'Select address to use')
    END;
ELSE 
    BEGIN
        UPDATE [dbo].[Translation] SET [En_Value] = 'Select address', [No_Value] = 'Velg adresse' where [SectionKey] = 'product' AND [Key] = 'useAddress'
    END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'customerAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'customerAddress', N'Customer address', N'Customer address')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'projectAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'projectAddress', N'Project address', N'Project address')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'calculatedDistance')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'overview', N'calculatedDistance', N'Calculated distance', N'Calculated distance')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'google')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'google', N'Google', N'Google')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'calculateDistanceInfo')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'calculateDistanceInfo', N'Distance is always calculated to the company address when product is added to order.', N'Avstanden beregnes til selskapets adresse. N' + NCHAR(229) + N'r produktet legges til ordre.')
    END;
ELSE 
    BEGIN
        UPDATE [dbo].[Translation] SET [En_Value] = N'Distance is always calculated to the company address when product is added to order.', [No_Value] = N'Avstanden beregnes til selskapets adresse. N' + NCHAR(229) + N'r produktet legges til ordre.' WHERE [SectionKey] = 'product' AND [Key] = 'calculateDistanceInfo'
    END;
GO
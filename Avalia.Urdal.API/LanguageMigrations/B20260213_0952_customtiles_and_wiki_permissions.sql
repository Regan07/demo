IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'permissions',
        N'canCreateForCustomer',
        N'Can create for Customer',
        N'Can create for Customer',
        N'Can create for Customer',
        N'Can create for Customer'
    )
END;

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'permissions',
        N'canCreateForOrder',
        N'Can create for Order',
        N'Can create for Order',
        N'Can create for Order',
        N'Can create for Order'
    )
END;

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'permissions',
        N'canCreateForOffer',
        N'Can create for Offer',
        N'Can create for Offer',
        N'Can create for Offer',
        N'Can create for Offer'
    )
END;

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'permissions',
        N'canCreateForEquipment',
        N'Can create for Equipment',
        N'Can create for Equipment',
        N'Can create for Equipment',
        N'Can create for Equipment'
    )
END;
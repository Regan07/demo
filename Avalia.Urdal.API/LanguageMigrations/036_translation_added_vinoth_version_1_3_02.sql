IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'checklistSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'checklistSettings',
    N'Checklist setting',
    N'Checklist setting',
    N'Checklist setting',
    N'Checklist setting'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customerSign', N'Customer signature', N'Customer signature',  N'Customer signature', N'Customer signature')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'responsibleSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'responsibleSign', N'Responsible signature', N'Responsible signature',  N'Responsible signature', N'Responsible signature')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inspectorSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'inspectorSign', N'Inspector signature', N'Inspector signature',  N'Inspector signature', N'Inspector signature')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'footerDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'footerDescription',
    N'Footer description',
    N'Footer description',
    N'Footer description',
    N'Footer description'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'privateCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'privateCustomer',
    N'Private customer',
    N'Private customer',
    N'Private customer',
    N'Private customer'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'enterpriseCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'enterpriseCustomer',
    N'Enterprise customer',
    N'Enterprise customer',
    N'Enterprise customer',
    N'Enterprise customer'
)
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'isCancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'isCancelled', N'Is cancelled', N'Is cancelled', N'Is cancelled', N'Is cancelled')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'isRemovedFromOrderList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'common', N'isRemovedFromOrderList', N'Removed from order list', N'Removed from order list', N'Removed from order list', N'Removed from order list')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatus' AND [Key] = 'cancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatus', N'cancelled', N'Cancelled', N'Kansellert', N'Cancelled', N'Cancelled')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'name')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'name', N'Set order status name', N'Set order status name', N'Set order status name', N'Set order status name')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'position')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'position', N'Set order status position', N'Set order status position', N'Set order status position', N'Set order status position')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'userrolesaccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'userrolesaccess', N'Set user role access', N'Set user role access', N'Set user role access', N'Set user role access')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'color')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'color', N'Set color', N'Set color', N'Set color', N'Set color')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'isdefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'isdefault', N'Set default order status', N'Set default order status', N'Set default order status', N'Set default order status')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'isclosed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'isclosed', N'Set order as closed', N'Set order as closed', N'Set order as closed', N'Set order as closed')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'setsenddate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'setsenddate', N'Set end date', N'Set end date', N'Set end date', N'Set end date')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'excludefromresourcecalendar')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'excludefromresourcecalendar', N'Hide order from the resource planner/calendar', N'Hide order from the resource planner/calendar', N'Hide order from the resource planner/calendar', N'Hide order from the resource planner/calendar')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'restrictinvoicecreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'restrictinvoicecreation', N'Disable invoice creation', N'Disable invoice creation', N'Disable invoice creation', N'Disable invoice creation')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'isresponsibleorparticipantrequired')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'isresponsibleorparticipantrequired', N'Make Is responsible/Participants required', N'Make Is responsible/Participants required', N'Make Is responsible/Participants required', N'Make Is responsible/Participants required')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'isnotplanned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'isnotplanned', N'Set order as not planned', N'Set order as not planned', N'Set order as not planned', N'Set order as not planned')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'wheninvoicing_setorderstatus_as_invoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'wheninvoicing_setorderstatus_as_invoiced', N'When invoicing, set order status to invoiced', N'When invoicing, set order status to invoiced', N'When invoicing, set order status to invoiced', N'When invoicing, set order status to invoiced')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'setwhenpartiallypicked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'setwhenpartiallypicked', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.', N'Når en ordre er delvis fakturert vil denne statusen bli satt automatisk.', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'islocked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'islocked', N'Set order as locked', N'Set order as locked', N'Set order as locked', N'Set order as locked')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'iscancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'iscancelled', N'Set order as cancelled', N'Set order as cancelled', N'Set order as cancelled', N'Set order as cancelled')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'isremovedfromorderlist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'isremovedfromorderlist', N'Hide the order from all order list', N'Hide the order from all order list', N'Hide the order from all order list', N'Hide the order from all order list')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'cansendnotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'cansendnotification', N'Can send notification', N'Can send notification', N'Can send notification', N'Can send notification')
END;
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orderStatusInfo' AND [Key] = 'setprojectstatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'orderStatusInfo', N'setprojectstatus', N'Set project status', N'Set project status', N'Set project status', N'Set project status')
END;
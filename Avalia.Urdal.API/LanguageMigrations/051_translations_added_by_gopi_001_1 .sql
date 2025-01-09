IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'employee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'employee', N'Employee', N'Employee', N'Employee', N'Employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'usageHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'usageHistory', N'Usage history', N'Usage history', N'Usage history', N'Usage history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkin', N'Check in', N'Lever inn', N'Check in', N'Check in')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkout')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkout', N'Check out', N'Lever ut', N'Check out', N'Check out')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'available')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'available', N'Available', N'Available', N'Available', N'Available')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'notAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'notAvailable', N'Not avaliable', N'Not avaliable', N'Not avaliable', N'Not avaliable')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkedOutStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkedOutStatus', N'Check out status', N'Bruksstatus', N'Check out status', N'Check out status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'checkout')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'checkout', N'Check out equipment to employee', N'Lever ut utstyr til ansatt', N'Check out equipment to employee', N'Check out equipment to employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkinby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkinby', N'Checked in by', N'Checked in by', N'Checked in by', N'Checked in by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkoutby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkoutby', N'Checked out by', N'Checked out by', N'Checked out by', N'Checked out by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkinat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkinat', N'Checked in at', N'Checked in at', N'Checked in at', N'Checked in at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalequipment' AND [Key] = 'checkoutat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalequipment', N'checkoutat', N'Checked out at', N'Checked out at', N'Checked out at', N'Checked out at')
END;
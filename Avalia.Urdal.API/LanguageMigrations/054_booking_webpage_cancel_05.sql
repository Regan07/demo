IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'cancelAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'cancelAppointment', N'Cancel', N'Avbryt', N'Cancel', N'Cancel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'cancelAppointmentMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'cancelAppointmentMessage', N'Are you sure you want to cancel the selected customer booking?', N'Are you sure you want to cancel the selected customer booking?', N'Are you sure you want to cancel the selected customer booking?', N'Are you sure you want to cancel the selected customer booking?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'cancelMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'cancelMessage', N'Thank you. You have cancelled the appointment.', N'Thank you. You have cancelled the appointment.', N'Thank you. You have cancelled the appointment.', N'Thank you. You have cancelled the appointment.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'respondAccepted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'respondAccepted', N'Accepted', N'Accepted', N'Accepted', N'Accepted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'respondDeclined')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'respondDeclined', N'Declined', N'Declined', N'Declined', N'Declined')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'respondCancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'respondCancelled', N'Cancelled', N'Cancelled', N'Cancelled', N'Cancelled')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'moduleStatusCancelled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'moduleStatusCancelled', N'Cancelled', N'Cancelled')
END;
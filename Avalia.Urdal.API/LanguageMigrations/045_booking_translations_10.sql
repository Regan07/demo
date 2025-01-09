IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'booking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'booking', N'Booking', N'Booking')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookings', N'Bookings', N'Bookings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'addBooking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'addBooking', N'Create new booking', N'Create new booking')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'updateBooking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'updateBooking', N'Update booking', N'Update booking')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'name')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'name', N'Name', N'Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'status')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'status', N'Status', N'Status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingStatus', N'Booking status', N'Booking status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'validStartDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'validStartDate', N'Valid start date', N'Valid start date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'validEndDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'validEndDate', N'Valid end date', N'Valid end date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingStart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingStart', N'Booking start', N'Booking start')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingEnd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingEnd', N'Booking end', N'Booking end')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'workHoursStart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'workHoursStart', N'Work hours start', N'Work hours start')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'workHoursEnd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'workHoursEnd', N'Work hours end', N'Work hours end')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'allowBookingUntil')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'allowBookingUntil', N'Allow booking until', N'Allow booking until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'slotLength')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'slotLength', N'Slot length', N'Slot length')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'maximumOverlap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'maximumOverlap', N'Maximum overlap', N'Maximum overlap')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'autoCreateOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'autoCreateOrders', N'Auto create orders', N'Auto create orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'orderType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'orderType', N'Order type', N'Order type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'zipStart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'zipStart', N'ZIP from', N'ZIP from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'zipEnd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'zipEnd', N'ZIP to', N'ZIP to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'streets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'streets', N'Streets', N'Streets')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'assignees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'assignees', N'Assignees', N'Assignees')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'assigneesQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'assigneesQty', N'Assignees qty', N'Assignees qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'equipmentQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'equipmentQty', N'Equipment qty', N'Equipment qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'notifyBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'notifyBy', N'Notify by', N'Notify by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'sms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'sms', N'SMS', N'SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'email', N'Email', N'Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'notificationTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'notificationTime', N'Notify at', N'Notify at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'notificationSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'notificationSent', N'Notification sent', N'Notification sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingLink', N'Booking link', N'Booking link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'accepted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'accepted', N'Accepted', N'Accepted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'acceptedStartTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'acceptedStartTime', N'Accepted start time', N'Accepted start time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'customerComment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'customerComment', N'Customer comment', N'Customer comment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'respondedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'respondedOn', N'Responded on', N'Responded on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'equipmentStatusValid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'equipmentStatusValid', N'Equipment status valid', N'Equipment status valid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'from')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'from', N'From', N'From')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'until')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'until', N'Until', N'Until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingPeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingPeriod', N'Booking period', N'Booking period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'workHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'workHours', N'Work hours', N'Work hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'startTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'startTime', N'Start time', N'Start time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'endTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'endTime', N'End time', N'End time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookingArea')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookingArea', N'Booking area', N'Booking area')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'assignOrderTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'assignOrderTo', N'Assign order to', N'Assign order to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'totalEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'totalEquipment', N'Total equipment', N'Total equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'qty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'qty', N'Qty', N'Qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'selectSMSTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'selectSMSTemplate', N'Select SMS template', N'Select SMS template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'selectEmailTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'selectEmailTemplate', N'Select Email template', N'Select Email template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'totalNotificationsToSend')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'totalNotificationsToSend', N'Total notifications to send by each channel', N'Total notifications to send by each channel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'generateOrderOnAccept')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'generateOrderOnAccept', N'Generate order on accept', N'Generate order on accept')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'bookAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'bookAppointment', N'Book an appointment', N'Book tid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'declineAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'declineAppointment', N'Decline', N'Avvis')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'selectTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'selectTime', N'Select time', N'Velg klokkeslett')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'selectTimeMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'selectTimeMessage', N'Tidspunkt vi kommer på kan avvike noe fra valgt klokkeslett.', N'Tidspunkt vi kommer på kan avvike noe fra valgt klokkeslett.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'additionalInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'additionalInformation', N'Additional information', N'Tilleggsinformasjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'appointMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'appointMessage', N'Thank you. Your appointment has been successfully scheduled.', N'Thank you. Your appointment has been successfully scheduled.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'declineMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'declineMessage', N'Thank you. You have opted not to confirm an appointment.', N'Thank you. You have opted not to confirm an appointment.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'linkExpired')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'linkExpired', N'Link expired', N'Link er utløpt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'book')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'book', N'Book', N'Book')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'includeAlreadyBooked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'includeAlreadyBooked', N'Include already booked equipments', N'Include already booked equipments')
END;
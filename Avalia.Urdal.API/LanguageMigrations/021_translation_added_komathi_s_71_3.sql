IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'defaultDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'defaultDashboard', N'Default dashboard', N'Default dashboard', N'Default dashboard', N'Default dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sensorDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sensorDashboard', N'Sensor dashboard', N'Sensor dashboard', N'Sensor dashboard', N'Sensor dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'pckasseDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'pckasseDashboard', N'PcKasse dashboard', N'PcKasse dashboard', N'PcKasse dashboard', N'PcKasse dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'qualityManagement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'qualityManagement', N'Quality Management', N'Quality Management', N'Quality Management', N'Quality Management')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmMoveEvent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'confirmMoveEvent', N'Are you sure you want to update?', N'Are you sure you want to update?', N'Are you sure you want to update?', N'Are you sure you want to update?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addAppointment', N'Add appointment', N'Add appointment', N'Add appointment', N'Add appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updateAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'updateAppointment', N'Update appointment', N'Update appointment', N'Update appointment', N'Update appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendByEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sendByEmail', N'Send by email', N'Send by email', N'Send by email', N'Send by email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendBySms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sendBySms', N'Send by sms', N'Send by sms', N'Send by sms', N'Send by sms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'oneHour')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'oneHour', N'1 Hr', N'1 Hrs', N'1 Hr', N'1 Hr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'thirtyMin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'thirtyMin', N'30 mins', N'30 mins', N'30 mins', N'30 mins')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'reminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'reminder', N'Reminder', N'Remainder', N'Remainder', N'Remainder')
END;
-----------------------------------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'updateProcess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'updateProcess', N'Update process', N'Update process', N'Update process', N'Update process')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'addProcess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'addProcess', N'Add process', N'Add process', N'Add process', N'Add process')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'showForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'showForm', N'Show form', N'Show form', N'Show form', N'Show form')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'hideForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'hideForm', N'Hide form', N'Hide form', N'Hide form', N'Hide form')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'hseProcess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'hseProcess', N'HSE Process', N'HSE Process', N'HSE Process', N'HSE Process')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createChecklistPeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'createChecklistPeriod', N'Create checklist period', N'Create checklist period', N'Create checklist period', N'Create checklist period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateChecklistPeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateChecklistPeriod', N'Update checklist period', N'Update checklist period', N'Update checklist period', N'Update checklist period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createChecklistCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'createChecklistCategory', N'Create checklist category', N'Create checklist category', N'Create checklist category', N'Create checklist category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateChecklistCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateChecklistCategory', N'Update checklist category', N'Update checklist category', N'Update checklist category', N'Update checklist category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notComplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notComplete', N'Not complete', N'Not complete', N'Not complete', N'Not complete')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'category')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'category', N'Category', N'Category', N'Category', N'Category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'period')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'period', N'Period', N'Period', N'Period', N'Period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'assignedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'assignedTo', N'Assigned to', N'Assigned to', N'Assigned to', N'Assigned to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'listView')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'listView', N'List view', N'List view', N'List view', N'List view')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'skillView')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'skillView', N'Skill view', N'Skill view', N'Skill view', N'Skill view')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'createdFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'createdFrom', N'Created from', N'Created from', N'Created from', N'Created from')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'createdTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'createdTill', N'Created till', N'Created till', N'Created till', N'Created till')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updatedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'updatedFrom', N'Updated from', N'Updated from', N'Updated from', N'Updated from')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updatedTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'updatedTill', N'Updated till', N'Updated till', N'Updated till', N'Updated till')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'deadlineFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'deadlineFrom', N'Deadline from', N'Deadline from', N'Deadline from', N'Deadline from')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'deadlineTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'deadlineTill', N'Deadline till', N'Deadline till', N'Deadline till', N'Deadline till')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'showCount', N'Show count', N'Show count', N'Show count', N'Show count')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'dragAndImagesHere')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'dragAndImagesHere', N'Drag and drops images here', N'Drag and drops images here', N'Drag and drops images here', N'Drag and drops images here')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'rememberRecepients')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'rememberRecepients', N'Remember recepients', N'Remember recepients', N'Remember recepients', N'Remember recepients')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'saveAndNotify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'saveAndNotify', N'Save & notify', N'Save & notify', N'Save & notify', N'Save & notify')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sendNotification', N'Send notification', N'Send notification', N'Send notification', N'Send notification')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'unitPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'unitPrice', N'Unit price', N'Unit price', N'Unit price', N'Unit price')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isDefaultInProtocol')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isDefaultInProtocol', N'Is default protocol', N'Is default protocol', N'Is default protocol', N'Is default protocol')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sendMail', N'Send email', N'Send email', N'Send email', N'Send email')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'customerOrLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'customerOrLead', N'Customer/Lead', N'Customer/Lead', N'Customer/Lead', N'Customer/Lead')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'statusBefore')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'statusBefore', N'Status before', N'Status before', N'Status before', N'Status before')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'statusAfter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'statusAfter', N'Status after', N'Status after', N'Status after', N'Status after')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'madeBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'madeBy', N'Made by', N'Made by', N'Made by', N'Made by')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isNoteMade')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isNoteMade', N'Is note made', N'Is note made', N'Is note made', N'Is note made')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'enablePhoneCallInfoTracking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'enablePhoneCallInfoTracking', N'Enable phone call tracking', N'Enable phone call tracking', N'Enable phone call tracking', N'Enable phone call tracking')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'callsToday')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'callsToday', N'Calls today', N'Calls today', N'Calls today', N'Calls today')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lead', N'Lead', N'Lead', N'Lead', N'Lead')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'checklistFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'checklistFor', N'Checklist for', N'Sjekklister for', N'Checklist for', N'Checklist for')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'fromTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'fromTemplate', N'From template', N'Fra mal', N'From Template', N'From Template')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'currentChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'currentChecklist', N'Current checklist', N'Gjeldende sjekklister', N'Current checklist', N'Current checklist')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'copyFromExisting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'copyFromExisting', N'Copy from existing', N'Kopi av eksisterende', N'Copy from existing', N'Copy from existing')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'equipmentNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'equipmentNumber', N'Equipment number', N'Equipment number', N'Equipment number', N'Equipment number')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'customerFormTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'customerFormTemplate', N'Customer form template', N'Customer form template', N'Customer form template', N'Customer form template')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'simplifiedForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'simplifiedForm', N'Simplified form', N'Simplified form', N'Simplified form', N'Simplified form')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lakks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lakks', N'Lakkspesialisten', N'Lakkspesialisten', N'Lakkspesialisten', N'Lakkspesialisten')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'default')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'default', N'Default', N'Default', N'Default', N'Default')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showSimplifiedVersion')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'showSimplifiedVersion', N'Show simplified form version', N'Show simplified form version', N'Show simplified form version', N'Show simplified form version')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'deviationMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'deviationMessage', N'Deviation message', N'Deviation message', N'Deviation message', N'Deviation message')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'akonto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'akonto', N'Akonto', N'Akonto', N'Akonto', N'Akonto')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'automaticLeadtatusChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'automaticLeadtatusChange', N'Change lead status automatically', N'Change lead status automatically', N'Change lead status automatically', N'Change lead status automatically')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'leadStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'leadStatus', N'Lead status', N'Lead status', N'Lead status', N'Lead status')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'noteNotSaved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'noteNotSaved', N'Note is not saved you still want to close ?', N'Note is not saved you still want to close ?', N'Note is not saved you still want to close ?', N'Note is not saved you still want to close ?')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showFacilitiesAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showFacilitiesAddress', N'Show facilities address', N'Show facilities address', N'Show facilities address', N'Show facilities address')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'setAsCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'setAsCompleted', N'Set as completed', N'Set as completed', N'Set as completed', N'Set as completed')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'me')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'me', N'Me', N'Me', N'Me', N'Me')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'me')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'me', N'Me', N'Me', N'Me', N'Me')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'thisEventOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'thisEventOnly', N'This Appointment Only', N'This Appointment Only', N'This Appointment Only', N'This Appointment Only')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'upcomingEvents')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'upcomingEvents', N'This and upcoming appointments', N'This and upcoming appointments', N'This and upcoming appointments', N'This and upcoming appointments')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'allEventsInSeries')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'allEventsInSeries', N'All events in the series', N'All events in the series', N'All events in the series', N'All events in the series')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'kickback')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'kickback', N'Kickback', N'Kickback', N'Kickback', N'Kickback')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'salesAccountName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'salesAccountName', N'Sale account name', N'Sale account name', N'Sale account name', N'Sale account name')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'salesAccountNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'salesAccountNumber', N'Sale account number', N'Sale account number', N'Sale account number', N'Sale account number')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'autoAddToInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'autoAddToInvoice', N'Auto add to invoice', N'Auto add to invoice', N'Auto add to invoice', N'Auto add to invoice')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'enableProductStockItem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'enableProductStockItem', N'Keep product stock item enabled', N'Keep product stock item enabled', N'Keep product stock item enabled', N'Keep product stock item enabled')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'paymentHeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'paymentHeader', N'Select type and date of payment', N'Velg type og betalingsdato ', N'Select type and date of payment', N'Select type and date of payment')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'enableProductStockItem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'bank', N'Bank', N'Bank', N'Bank', N'Bank ')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'enableProductStockItem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'cashier', N'Cashier', N'Kassa', N'Cashier', N'Cashier')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerClub')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customerClub', N'Customer club', N'Kundeklubb', N'Customer club', N'Customer club')
END
	
    IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'insuranceProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'insuranceProduct', N'Insurance product', N'Insurance product', N'Insurance product', N'Insurance product')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'rentalCalendarHeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'rentalCalendarHeader', N'Choose name combination for rental calendar', N'Choose name combination for rental calendar', N'Choose name combination for rental calendar', N'Choose name combination for rental calendar')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'rentalEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'rentalEquipment', N'Rental Equipment', N'Rental Equipment', N'Rental Equipment', N'Rental Equipment')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'enableSkipWeekends')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'enableSkipWeekends', N'Enable skip weekends', N'Enable skip weekends', N'Enable skip weekends', N'Enable skip weekends')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'enableSkipHolidays')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'enableSkipHolidays', N'Enable skip holidays', N'Enable skip holidays', N'Enable skip holidays', N'Enable skip holidays')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'supplierOrderCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'supplierOrderCreated', N'Supplier order created', N'Supplier order created', N'Supplier order created', N'Supplier order created')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'supplierOrderCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'supplierOrderCreated', N'Supplier order created', N'Supplier order created', N'Supplier order created', N'Supplier order created')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'isKickback')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'isKickback', N'Is kickback', N'Is kickback', N'Is kickback', N'Is kickback')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'inputProductNumberOrBarcode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'inputProductNumberOrBarcode', N'Input product number or barcode', N'Input product number or barcode', N'Input product number or barcode', N'Input product number or barcode')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadAddress', N'Lead address', N'Lead address', N'Lead address', N'Lead address')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'defaultText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'defaultText', N'Default text', N'Default text', N'Default text', N'Default text')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'fillDescriptionFromProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'fillDescriptionFromProduct', N'Fill description from product', N'Fill description from product', N'Fill description from product', N'Fill description from product')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'rentalEndDateWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'rentalEndDateWarning', N'At least one of the products is exceeding the until date than the selected end date, please correct it', N'At least one of the products is exceeding the until date than the selected end date, please correct it', N'At least one of the products is exceeding the until date than the selected end date, please correct it', N'At least one of the products is exceeding the until date than the selected end date, please correct it')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'rentalStartDateWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'rentalStartDateWarning', N'At least one of the products is exceeding the from date than the selected start date, please correct it', N'At least one of the products is exceeding the from date than the selected start date, please correct it',  N'At least one of the products is exceeding the from date than the selected start date, please correct it', N'At least one of the products is exceeding the from date than the selected start date, please correct it')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'assignmentAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'assignmentAddress', N'Assignment address', N'Oppdragsadresse',  N'Assignment address', N'Assignment address')
END

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'checklistFieldDeleteMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'checklistFieldDeleteMsg', N'Deleting this will cause data loss', N'Deleting this will cause data loss',  N'Deleting this will cause data loss', N'Deleting this will cause data loss')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'proceedWithNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'proceedWithNew', N'Proceed with new', N'Proceed with new',  N'Proceed with new', N'Proceed with new')
END


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'oneTimePrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'oneTimePrice', N'One time price', N'Engangspris',  N'One time price', N'One time price')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'weeklyTotalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'weeklyTotalPrice', N'Weekly total price ex VAT', N'Weekly total price ex VAT',  N'Weekly total price ex VAT', N'Weekly total price ex VAT')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'dayTotalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'dayTotalPrice', N'Day total price ex VAT', N'Day total price ex VAT',  N'Day total price ex VAT', N'Day total price ex VAT')
END

   IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isNotPlanned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isNotPlanned', N'Is not planned', N'Is not planned',  N'Is not planned', N'Is not planned')
END      
   
  IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'numberOfMailsPerTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'numberOfMailsPerTemplate', N'Number of mails sent per template', N'Number of mails sent per template',  N'Number of mails sent per template', N'Number of mails sent per template')
END  

  IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'mailsChart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'mailsChart', N'Mails chart', N'Mails chart',  N'Mails chart', N'Mails chart')
END 

  IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'circleno')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'circleno', N'Circle no', N'Circle no',  N'Circle no', N'Circle no')
END 

  IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'pricingWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'pricingWarning', N'This will override existing cost price of employees', N'This will override existing cost price of employees',  N'This will override existing cost price of employees', N'This will override existing cost price of employees')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'incomplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'incomplete', N'Incomplete', N'Incomplete',  N'Incomplete', N'Incomplete')
END 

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

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'signature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'signature', N'Signature', N'Signature',  N'Signature', N'Signature')
END 


 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'productionWork')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'productionWork', N'Production work', N'Production work',  N'Production work', N'Production work')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'inspectionInterval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'inspectionInterval', N'Inspection interval', N'Inspection interval',  N'Inspection interval', N'Inspection interval')
END 


 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'repairedAndApproved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'repairedAndApproved', N'Repaired and approved', N'Repaired and approved',  N'Repaired and approved', N'Repaired and approved')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'totalCo2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'totalCo2', N'Total Co2', N'Total Co2',  N'Total Co2', N'Total Co2')
END 

  IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'numberOfCircles')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'numberOfCircles', N'Number of circles', N'Number of circles',  N'Number of circles', N'Number of circles')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'refrigerantDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'refrigerantDetails', N'Refrigerant Details', N'Kuldemedie',  N'Refrigerant Details', N'Refrigerant Details')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'relatedEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'relatedEquipmentType', N'Related equipment type', N'Related equipment type',  N'Related equipment type', N'Related equipment type')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'previousControlDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'previousControlDate', N'Previous control date', N'Previous control date',  N'Previous control date', N'Previous control date')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'nextControlDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'nextControlDate', N'Next control date', N'Next control date',  N'Next control date', N'Next control date')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'addHeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'addHeader', N'Add header', N'Add header',  N'Add header', N'Add header')
END


 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'updateHeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'updateHeader', N'Update header', N'Update header',  N'Update header', N'Update header')
END
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'addFooter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'addFooter', N'Add header', N'Add header',  N'Add header', N'Add header')
END

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'updateFooter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'updateFooter', N'Update footer', N'Update footer',  N'Update footer', N'Update footer')
END
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'header')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'header', N'Header', N'Header',  N'Header', N'Header')
END
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'footer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'footer', N'Footer', N'Footer',  N'Footer', N'Footer')
END
 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'allowFlexibleHeaderAndFooter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'allowFlexibleHeaderAndFooter', N'Allow flexible header', N'Allow flexible header',  N'Allow flexible header', N'Allow flexible header')
END
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'relatedEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'relatedEquipmentType', N'Related equipment type', N'Related equipment type',  N'Related equipment type', N'Related equipment type')
END
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'relatedEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'relatedEquipment', N'Related equipment', N'Relatert utstyr',  N'Related equipment', N'Related equipment')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'hasRelatedEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'hasRelatedEquipment', N'Has related equipment', N'Has related equipment',  N'Has related equipment', N'Has related equipment')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'addEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'hasRelatedEquipment', N'Add related equipment', N'Add related equipment',  N'Add related equipment', N'Add related equipmen')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'updateEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'hasRelatedEquipment', N'Update related equipment', N'Update related equipment',  N'Update related equipment', N'Update related equipment')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'saveWithoutOrgNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'saveWithoutOrgNumber', N'Are you sure you want to save without organization number ?', N'Are you sure you want to save without organization number ?',  N'Are you sure you want to save without organization number ?', N'Are you sure you want to save without organization number ?')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'enableLoggedHoursInCalendar')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'timer', N'enableLoggedHoursInCalendar', N'Enable hour view on calendar', N'Enable hour view on calendar',  N'Enable hour view on calendar', N'Enable hour view on calendar')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'addToCalendar')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'task', N'addToCalendar', N'Add to calendar', N'Add to calendar',  N'Add to calendar', N'Add to calendar')
END
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'controllType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'controllType', N'Controll type', N'Kontrolltype',  N'Controll type', N'Controll type')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'intervalInMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'intervalInMonth', N' Intervall in month', N'Intervall in month',  N'Intervall in month', N'Intervall in month')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'setDueDateToEndOfMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'setDueDateToEndOfMonth', N'Set due date to end of month', N'Set frist til slutten av måned.', N'Set due date to end of month',  N'Set due date to end of month')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'periodicControl')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'periodicControl', N'Periodic control', N'Periodisk kontroll',  N'Periodic control', N'Periodic control')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'yearlyControl')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'yearlyControl', N'Yearly control', N'Sakkyndig kontroll',  N'Yearly control', N'Yearly control')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionType', N'Inpsection control type', N'Inpsection control type',  N'Inpsection control type', N'Inpsection control type')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionSettings', N'Inspection settings', N'Inspection settings',  N'Inspection settings', N'Inspection settings')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionTypeInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionTypeInfo', N'IIf "Sakkyndig kontroll" is selected next inspection date will be set to the end of the month and logic other logic for due date calculation will be applied.', N'Ved valg av Sakkyndig kontroll vil frist for neste kontroll vill bli satt til slutten av måneden og ellers følge andre krav for beregning av frist for neste kontroll som er definert for Sakkyndig kontroll',  N'If "Sakkyndig kontroll" is selected next inspection date will be set to the end of the month and logic other logic for due date calculation will be applied.', N'If "Sakkyndig kontroll" is selected next inspection date will be set to the end of the month and logic other logic for due date calculation will be applied.')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'controlTypeNotExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'controlTypeNotExists', N'Not all equipment has selected control type. Inspections will not be created for that equipment', N'Noen av valgte maskiner/anlegg ikke har valgt kontrolltype. Inspeksjon vill ikke bli opprettet for disse.',  N'Not all equipment has selected control type. Inspections will not be created for that equipment', N'Not all equipment has selected control type. Inspections will not be created for that equipment')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'haschecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'haschecklist', N'Has checklist', N'Has checklist',  N'Has checklist', N'Has checklist')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'hasControlType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'hasControlType', N'Has control type', N'Has control type',  N'Has control type', N'Has control type')
END

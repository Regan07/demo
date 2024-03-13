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
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'reminder', N'Remainder', N'Remainder', N'Remainder', N'Remainder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'controlNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'controlNumber', N'Control number', N'Control number', N'Control number', N'Control number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'inspectionDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'equipment', N'inspectionDate', N'Inspection date', N'Inspection date', N'Inspection date', N'Inspection date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inspectedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'inspectedBy', N'Inspection by', N'Inspection by', N'Inspection by', N'Inspection by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'defaultInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
     VALUES (N'admin', N'defaultInspection', N'Default inspection', N'Default inspection', N'Default inspection', N'Default inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'inspectionByOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'inspectionByOrder', N'Inspection by order', N'Inspection by order', N'Inspection by order', N'Inspection by order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notControlled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notControlled', N'Not controlled', N'Not controlled', N'Not controlled', N'Not controlled')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notApproved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notApproved', N'Not approved', N'Not approved', N'Not approved', N'Not approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'approved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'approved', N'Approved', N'Approved', N'Approved', N'Approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'repairedApproved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'repairedApproved', N'Repaired approved', N'Repaired approved', N'Repaired approved', N'Repaired approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'overdue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'Overdue', N'Overdue', N'Overdue', N'Overdue', N'Overdue')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addInspection', N'Add inspection', N'Add inspection', N'Add inspection', N'Add inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updateInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'updateInspection', N'Update inspection', N'Update inspection', N'Update inspection', N'Update inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'equipmentInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'equipmentInspection', N'Equipment inspection', N'Equipment inspection', N'Equipment inspection', N'Equipment inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableOrDisableModule')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableOrDisableModule', N'Enable or disable module', N'Enable or disable module', N'Enable or disable module', N'Enable or disable module')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'dailyChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'dailyChecklist', N'Daily checklist', N'Daily checklist', N'Daily checklist', N'Daily checklist')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'fillDailyChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'fillDailyChecklist', N'Fill daily checklist', N'Fill daily checklist', N'Fill daily checklist', N'Fill daily checklist')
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

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'finalizeMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'finalizeMessage', N'Cannot finalize/approve before inspection date', N'Cannot finalize/approve before inspection date', N'Cannot finalize/approve before inspection date', N'Cannot finalize/approve before inspection date')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'inspectionStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'inspectionStatus', N'Inspection status', N'Inspection status', N'Inspection status', N'Inspection status')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'productionWork')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'Production work', N'Production work', N'Production work', N'Production work', N'Production work')
END;


	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'createInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'createInspection', N'Create inspection', N'Create inspection', N'Create inspection', N'Create inspection')
END;

	IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'changeVideoSource')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'changeVideoSource', N'Change video source', N'Change video source', N'Change video source', N'Change video source')
END;

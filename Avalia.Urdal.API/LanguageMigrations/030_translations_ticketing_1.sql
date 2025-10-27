IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'filters')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'filters', N'Filters', N'Filtre', N'Filters', N'Filters')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'unread')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'unread', N'Unread', N'Ulest', N'Unread', N'Unread')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mailbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mailbox', N'MailBox', N'Postkasse', N'MailBox', N'MailBox')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'createTask')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'createTask', N'Create task', N'Create task', N'Create task', N'Create task')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'createTicket')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'createTicket', N'Create Ticket', N'Lag billett', N'Create Ticket', N'Create Ticket')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noData', N'No data available', N'Ingen data tilgjengelig', N'No data available', N'No data available')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'missingTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'missingTickets', N'Missing tickets?', N'Missing tickets?', N'Missing tickets?', N'Missing tickets?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'doSync')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'doSync', N'Do sync', N'DoSync', N'Do sync', N'Do sync')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noUserAssigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noUserAssigned', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'lastModified')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'lastModified', N'Last modified', N'Last modified', N'Last modified', N'Last modified')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'lastReceivedorsent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'lastReceivedorsent', N'Last received/sent', N'Last received/sent', N'Last received/sent', N'Last received/sent')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'resultsPerPage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'resultsPerPage', N'Results per page', N'Results per page', N'Results per page', N'Results per page')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'notAssigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'notAssigned', N'Not Assigned', N'Ikke tildelt', N'Not Assigned', N'Not Assigned')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'tickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'tickets', N'Tickets', N'Saker', N'Tickets', N'Tickets')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'tasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'tasks', N'Tasks', N'Oppgaver', N'Tasks', N'Tasks')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'changeStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'changeStatus', N'Change Status', N'Endre status', N'Change Status', N'Change Status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'changePriority')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'changePriority', N'Change Priority', N'Endre prioritet', N'Change Priority', N'Change Priority')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'assignTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'assignTo', N'Assign To', N'Tildel til', N'Assign To', N'Assign To')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'allActive')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'allActive', N'All active', N'All active', N'All active', N'All active')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'myOpenTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'myOpenTickets', N'My open tickets', N'My open tickets', N'My open tickets', N'My open tickets')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'unassingedTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'unassingedTickets', N'Unassigned tickets', N'Unassigned tickets', N'Unassigned tickets', N'Unassigned tickets')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'allTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'allTickets', N'All tickets', N'All tickets', N'All tickets', N'All tickets')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'statusSet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'statusSet', N'Status set to', N'Status set to', N'Status set to', N'Status set to')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'statusChanged')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'statusChanged', N'Status changed from', N'Status changed from', N'Status changed from', N'Status changed from')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'assignedtoMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'assignedtoMessage', N'You are assigned to', N'You are assigned to', N'You are assigned to', N'You are assigned to')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'prioritySet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'prioritySet', N'Priority set to', N'Priority set to', N'Priority set to', N'Priority set to')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'priorityChanged')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'priorityChanged', N'Priority changed from', N'Priority changed from', N'Priority changed from', N'Priority changed from')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'categorySet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'categorySet', N'Category set to', N'Category set to', N'Category set to', N'Category set to')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'categoryChanged')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'categoryChanged', N'Category changed from', N'Category changed from', N'Category changed from', N'Category changed from')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'ticketMerge')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'ticketMerge', N'Tickets Merge', N'Sammenslåing av saker', N'Tickets Merge', N'Tickets Merge')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'chooseParentTicket')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'chooseParentTicket', N'Choose Parent Ticket', N'Velg Forelderbillett', N'Choose Parent Ticket', N'Choose Parent Ticket')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'merge')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'merge', N'Merge', N'Slå sammen', N'Merge', N'Merge')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'changeAssignedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'changeAssignedTo', N'Change Assigned To', N'Endre tildelt til', N'Change Assigned To', N'Change Assigned To')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'deletingMailTicket')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'deletingMailTicket', N'Warning: Deleting Mail Ticket(s)', N'Warning: Deleting Mail Ticket(s)', N'Warning: Deleting Mail Ticket(s)', N'Warning: Deleting Mail Ticket(s)')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'areYouSureWantToDeleteTicket')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'areYouSureWantToDeleteTicket', N'Are you sure you want to delete this mail ticket(s)?', N'Are you sure you want to delete this mail ticket(s)?', N'Are you sure you want to delete this mail ticket(s)?', N'Are you sure you want to delete this mail ticket(s)?')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'cannotBeUndone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'cannotBeUndone', N'This action cannot be undone.', N'This action cannot be undone.', N'This action cannot be undone.', N'This action cannot be undone.')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'newTicketFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'newTicketFound', N'New ticket found', N'New ticket found', N'New ticket found', N'New ticket found')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'merged')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'merged', N'Merged', N'Slått sammen', N'Merged', N'Merged')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mails', N'mails', N'mails', N'mails', N'mails')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mail', N'mail', N'post', N'mail', N'mail')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'reply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'reply', N'Reply', N'Reply', N'Reply', N'Reply')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'replyAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'replyAll', N'Reply all', N'Reply all', N'Reply all', N'Reply all')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'forward')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'forward', N'Forward', N'Forward', N'Forward', N'Forward')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'attachments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'attachments', N'Attachments', N'Vedlegg', N'Attachments', N'Attachments')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'attachFiles')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'attachFiles', N'Attach files', N'Attach files', N'Attach files', N'Attach files')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'attachFilesFromSharepoint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'attachFilesFromSharepoint', N'Attach files from sharepoint', N'Attach files from sharepoint', N'Attach files from sharepoint', N'Attach files from sharepoint')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'clickOrDragAndDropFiles')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'clickOrDragAndDropFiles', N'Click or drag & drop files to upload', N'Click or drag & drop files to upload', N'Click or drag & drop files to upload', N'Click or drag & drop files to upload')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'clickHere')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'clickHere', N'Click Here', N'Click Here', N'Click Here', N'Click Here')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'filesAdded')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'filesAdded', N'Files added', N'Files added', N'Files added', N'Files added')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'task')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'task', N'Task', N'Oppgave', N'Task', N'Task')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'conversation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'conversation', N'Conversation', N'Conversation', N'Conversation', N'Conversation')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'personalNotes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'personalNotes', N'Personal notes', N'Personal notes', N'Personal notes', N'Personal notes')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'reminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'reminder', N'Reminder', N'Reminder', N'Reminder', N'Reminder')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noComments', N'No comments added', N'No comments added', N'No comments added', N'No comments added')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noHistoriesFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noHistoriesFound', N'No histories found', N'No histories found', N'No histories found', N'No histories found')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noNotesAdded')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noNotesAdded', N'No notes added', N'No notes added', N'No notes added', N'No notes added')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'gettingFolders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'gettingFselectTicketsolders', N'Getting folders', N'Getting folders', N'Getting folders', N'Getting folders')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noFolders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noFolders', N'No folders found', N'No folders found', N'No folders found', N'No folders found')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'notify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'notify', N'Notify', N'Notify', N'Notify', N'Notify')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noReminders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noReminders', N'No reminders added', N'No reminders added', N'No reminders added', N'No reminders added')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'autoReply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'autoReply', N'Auto reply', N'Auto reply', N'Auto reply', N'Auto reply')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateTicketReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateTicketReminder', N'Update reminder', N'Update reminder', N'Update reminder', N'Update reminder')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addTicketReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addTicketReminder', N'Add reminder', N'Add reminder', N'Add reminder', N'Add reminder')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'properties')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'properties', N'Properties', N'Egenskaper', N'Properties', N'Properties')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noUserAssigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noUserAssigned', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?', N'No user has been assigned to this ticket. Would you like to set the active user as assigned to?')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'deleteConfirmTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'deleteConfirmTickets', N'Are you sure you want to delete these tickets ?', N'Er du sikker på at du vil slette disse billettene?', N'Are you sure you want to delete these tickets ?', N'Are you sure you want to delete these tickets ?')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'deleteMailsTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'deleteMailsTo', N'Delete mails too?', N'Vil du slette e-post også?', N'Delete mails too?', N'Delete mails too?')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'deleteNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'deleteNote', N'Choosing this option will delete mails permanently', N'Hvis du velger dette alternativet, slettes e-post permanent', N'Choosing this option will delete mails permanently', N'Choosing this option will delete mails permanently')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'convertToTicket')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'convertToTicket', N'Convert to ticket', N'Convert to ticket', N'Convert to ticket', N'Convert to ticket')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'convertToTask')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'convertToTask', N'Convert to task', N'Convert to task', N'Convert to task', N'Convert to task')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mergeSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mergeSuccess', N'Merged Successfully', N'Fusjonert vellykket', N'Merged Successfully', N'Merged Successfully')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'syncSuccessful')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'syncSuccessful', N'Synced Successfully', N'Synced Successfully', N'Synced Successfully', N'Synced Successfully')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addedSucess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addedSucess', N'Added successfully !', N'Lagt til vellykket!', N'Added successfully !', N'Added successfully !')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mailboxOrConversationReferenceMissing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mailboxOrConversationReferenceMissing', N'Mailbox or Conversation reference is missing!', N'Mailbox or Conversation reference is missing!', N'Mailbox or Conversation reference is missing!', N'Mailbox or Conversation reference is missing!')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'enterComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'enterComments', N'Please enter comments', N'Please enter comments', N'Please enter comments', N'Please enter comments')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'selectTickets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'selectTickets', N'Select tickets', N'Velg billetter', N'Select tickets', N'Select tickets')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mailAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mailAddress', N'Mail address', N'Mail address', N'Mail address', N'Mail address')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'isDomain')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'isDomain', N'Is domain', N'Is domain', N'Is domain', N'Is domain')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateFilter', N'Update address filter', N'Update address filter', N'Update address filter', N'Update address filter')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addFilter', N'Add address filter', N'Add address filter', N'Add address filter', N'Add address filter')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateTicketCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateTicketCategory', N'Update ticket category', N'Update ticket category', N'Update ticket category', N'Update ticket category')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addTicketCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addTicketCategory', N'Add ticket category', N'Add ticket category', N'Add ticket category', N'Add ticket category')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'autoReply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'autoReply', N'Auto reply', N'Auto reply', N'Auto reply', N'Auto reply')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updatePriority')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updatePriority', N'Update Priority', N'Oppdater prioritet', N'Update Priority', N'Update Priority')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addPriority')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addPriority', N'Add Priority', N'Legg til prioritet', N'Add Priority', N'Add Priority')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'isOpen')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'isOpen', N'Is Open', N'Is Open', N'Is Open', N'Is Open')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'canClose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'canClose', N'Can close', N'Kan lukkes', N'Can close', N'Can close')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'canReOpenOnWhenClosed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'canReOpenOnWhenClosed', N'Canreopen when closed', N'Canreopen when closed', N'Canreopen when closed', N'Canreopen when closed')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'canReOpenOnAllStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'canReOpenOnAllStatus', N'Canreopen on all status', N'Canreopen on all status', N'Canreopen on all status', N'Canreopen on all status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'sendAutoReply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'sendAutoReply', N'Send auto reply', N'Send auto reply', N'Send auto reply', N'Send auto reply')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateTicketStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateTicketStatus', N'Update Ticket Status', N'Oppdater saksstatus', N'Update Ticket Status', N'Update Ticket Status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addTicketStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addTicketStatus', N'Add Ticket Status', N'Legg til ticket status', N'Add Ticket Status', N'Add Ticket Status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'daysToNotify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'daysToNotify', N'Days to notify status not changed', N'Days to notify status not changed', N'Days to notify status not changed', N'Days to notify status not changed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'autoAssignTicketStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'autoAssignTicketStatus', N'Auto assign status', N'Auto assign status', N'Auto assign status', N'Auto assign status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'autoAutoAssignTicketUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'autoAutoAssignTicketUser', N'Auto assign user', N'Auto assign user', N'Auto assign user', N'Auto assign user')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateAutoassignStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateAutoassignStatus', N'Update auto assign status', N'Update auto assign status', N'Update auto assign status', N'Update auto assign status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addAutoassignStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addAutoassignStatus', N'Add auto assign status', N'Add auto assign status', N'Add auto assign status', N'Add auto assign status')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateAutoassignUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateAutoassignUser', N'Update auto assign user', N'Update auto assign user', N'Update auto assign user', N'Update auto assign user')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addAutoassignUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addAutoassignUser', N'Add auto assign user', N'Add auto assign user', N'Add auto assign user', N'Add auto assign user')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'emailAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'emailAddress', N'Email address / domain', N'Email address / domain', N'Email address / domain', N'Email address / domain')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'is')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'is', N'is', N'er', N'is', N'is')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'updateMailConfig')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'updateMailConfig', N'Update Mail Configuration', N'Oppdater e-post konfigurasjon', N'Update Mail Configuration', N'Update Mail Configuration')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'addMailConfig')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'addMailConfig', N'Add Mail Configuration', N'Legg til e-postkonfigurasjon', N'Add Mail Configuration', N'Add Mail Configuration')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'syncfrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'syncfrom', N'Sync date', N'Sync dato', N'Sync date', N'Sync date')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'synctime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'synctime', N'Sync time', N'Sync tid', N'Sync time', N'Sync time')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'dosync')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'dosync', N'DoSync', N'DoSync', N'DoSync', N'DoSync')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'dontSendAutoreply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'dontSendAutoreply', N'Dont send autoreply', N'Dont send autoreply', N'Dont send autoreply', N'Dont send autoreply')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'dontSendNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'dontSendNotification', N'Dont send notification', N'Dont send notification', N'Dont send notification', N'Dont send notification')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'testConnection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'testConnection', N'Test Connection', N'Test kobling', N'Test Connection', N'Test Connection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'changePassword')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'changePassword', N'Change Password', N'Bytt passord', N'Change Password', N'Change Password')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'pleaseSelectDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'pleaseSelectDate', N'Please select date', N'Please select date', N'Please select date', N'Please select date')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'noConfigFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'noConfigFound', N'No configuration is found', N'No configuration is found', N'No configuration is found', N'No configuration is found')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'custom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'custom', N'Custom', N'Custom', N'Custom', N'Custom')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'reAuthorize')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'reAuthorize', N'Reauthorize', N'Reauthorize', N'Reauthorize', N'Reauthorize')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'syncManually')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'syncManually', N'Sync emails manually', N'Sync emails manually', N'Sync emails manually', N'Sync emails manually')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'sync')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'sync', N'Sync', N'Sync', N'Sync', N'Sync')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'formName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'formName', N'Form name', N'Form name', N'Form name', N'Form name')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'createdAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'createdAt', N'Created at', N'Laget kl.', N'Created at', N'Created at')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'published')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'published', N'Published', N'Published', N'Published', N'Published')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'goToList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'goToList', N'Go to list', N'Go to list', N'Go to list', N'Go to list')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'syncedSuccessfully')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'syncedSuccessfully', N'Synced successfully', N'Synced successfully', N'Synced successfully', N'Synced successfully')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'connectionSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'connectionSuccess', N'Connection successful!', N'Tilkobling vellykket!', N'Connection successful!', N'Connection successful!')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'connectionFail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'connectionFail', N'Connection failed!', N'Tilkoblingen mislyktes!', N'Connection failed!', N'Connection failed!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'requestFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'requestFailed', N'Request failed', N'Request failed', N'Request failed', N'Request failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'enableTicketingSolution')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'enableTicketingSolution', N'Enable ticketing solution', N'Enable ticketing solution', N'Enable ticketing solution', N'Enable ticketing solution')
END;
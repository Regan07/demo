-- Insert new notification template for Order assignee
INSERT INTO NotificationTemplate (Title, TypeCode, Subject, EmailTemplate, SMSTemplate, IsActive) 
VALUES (
    'message.notification.userAssignedNotification',
    'Order_User_Assigned',
    'Order assignee - #{OrderNumber} - {OrderName}',
    '<p>Hi {EmployeeName},&nbsp;</p><p>You are assigned to order <a target="_blank" rel="noopener noreferrer" href="{OrderLink}">#{OrderNumber} - {OrderName}</a>.</p>',
    NULL,
    1
)
GO

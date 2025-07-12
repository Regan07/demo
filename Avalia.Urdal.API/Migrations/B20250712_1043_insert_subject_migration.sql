Update NotificationTemplate Set Subject = 'Bank guarantee notification order #{ProjectCode}' Where TypeCode = 'Bank_Guarantee';


Update NotificationTemplate Set Subject = 'Task #{Task} - Due Date Reminder' Where TypeCode = 'Due_Task_Reminder';

Update NotificationTemplate Set Subject = 'Expertise expires reminder for {Title}' Where TypeCode = 'Expertise_Expires_Reminder';
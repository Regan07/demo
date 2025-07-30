Update NotificationTemplate Set Subject = 'Bank guarantee notification order #{ProjectCode}' Where TypeCode = 'Bank_Guarantee';


Update NotificationTemplate Set Subject = 'Task #{Task} - Due Date Reminder' Where TypeCode = 'Due_Task_Reminder';

Update NotificationTemplate Set Subject = 'Expertise expires reminder for {Title}' Where TypeCode = 'Expertise_Expires_Reminder';

Insert into NotificationTemplate 
		(Title, TypeCode, [Subject], EmailTemplate, SMSTemplate, IsActive, [NotifyBefore]) 
	values 
		('Equipment due date notification to Customer',
		
		'Equipment_Due_Date_Notification_For_Customer',

		'Equipment {Machine} - Due date reminder',
		
		'Dear {customer_name},<br/>
		 This is a reminder that your equipment, {Machine}, service due date on {Next_Visit}.<br/>
		 Thanks!',

		'Dear {customer_name}, This is a reminder that your equipment {Machine}, service due date on {Next_Visit}. Thanks!', 0, 30);
GO
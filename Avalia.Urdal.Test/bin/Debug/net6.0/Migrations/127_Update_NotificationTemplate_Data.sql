Delete from NotificationTemplate where TypeCode='Task_Reminder'
GO
Insert into NotificationTemplate (Title,TypeCode,EmailTemplate,SMSTemplate,IsActive) values ('Task Reminder Due','Due_Task_Reminder','Dear {Name},<br/> This is a task reminder notification for task #{Task}. <br/> Thanks!','Dear {Name}, This is a task reminder notification for task #{Task}.  Thanks!',1)
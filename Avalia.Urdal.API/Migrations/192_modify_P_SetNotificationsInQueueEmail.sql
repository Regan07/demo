Go
update [WebPage] set Name_NO=N'Stoffkartotek',Name_EN=N'Chemical list' where Path like '%/chemical_list'

Go
IF NOT EXISTS (select * from NotificationTemplate where TypeCode = 'Expertise_Expires_Reminder')
   BEGIN
  Insert into NotificationTemplate (Title,TypeCode,EmailTemplate,SMSTemplate,IsActive) values ('Expertise Expires Reminder','Expertise_Expires_Reminder','Dear User,<br/> This is an expertise expires reminder notification for expertise #{Title}. It will be expired on {ExpireDate} <br/> Thanks!','Dear User,<br/> This is an expertise expires reminder notification for expertise #{Title}. It will be expired on {ExpireDate} Thanks!',1)
   END
Go
alter Proc [dbo].[P_SetNotificationsInQueueEmail]    
as    
insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)    
select  ord.Id,'Bank_Guarantee' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0  from [Order]  as ord    
WHERE NOT EXISTS    
(SELECT id      
   FROM  NotificationsQueueEmail notfy    
   WHERE notfy.Rel_Id = ord.Id    and notfy.Notification_Type='Bank_Guarantee')    
 and Bank_Guarantee_Date IS NOT NULL    
and Bank_Guarantee_Date=CAST (DATEADD(day,+10,GETDATE()) AS DATE)    
    
-- set notifications if is exists but Bank Guarantee date is changed    
--insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)    
--select  ord.Id,'Bank_Guarantee' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0  from [Order]  as ord    
--WHERE  EXISTS    
--(SELECT id      
--   FROM  NotificationsQueueEmail notfy    
--   WHERE notfy.Rel_Id = ord.Id    and notfy.Notification_Type='Bank_Guarantee'    
--    and Bank_Guarantee_Date<>CAST (DATEADD(day,+10,notfy.Created_On) AS DATE)    
--   )    
-- and Bank_Guarantee_Date IS NOT NULL    
--and Bank_Guarantee_Date=CAST (DATEADD(day,+10,GETDATE()) AS DATE)    
    
---ToDO/Task Notifications    
insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)    
SELECT toDo.Id,'Due_Task_Reminder' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0     
  FROM  [ToDo] as toDo    
  inner join  
  ToDoStatusType as ToStatusType on ToStatusType.Id=toDo.TaskStatusId  
  
  and  NOT EXISTS    
(SELECT id      
   FROM  NotificationsQueueEmail notfy    
   WHERE notfy.Rel_Id = toDo.Id    and notfy.Notification_Type='Due_Task_Reminder'    
    and toDo.DueDate=CAST ((notfy.Created_On) AS DATE)      
   )    
    
 and DueDate is not null     
  and DueDate=CAST ((getdate()) AS DATE) and ToStatusType.IsIncludeDueNotification=1


  ---------- expertise reminders
  insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)  
  select Exper.Id,'Expertise_Expires_Reminder' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0  from Expertise as  Exper 
    where  NOT EXISTS    
(SELECT id      
   FROM  NotificationsQueueEmail notfy    
   WHERE notfy.Rel_Id = Exper.Id    and notfy.Notification_Type='Expertise_Expires_Reminder'    
    and Exper.[Notification]=CAST (DATEADD(day,+1,GETDATE()) AS DATE)       
   )  
   and Exper.[Notification] is not null and  CAST([Notification] AS DATE) = CAST (DATEADD(day,+1,GETDATE()) AS DATE)  
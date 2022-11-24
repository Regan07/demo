ALTER TABLE ToDo
DROP COLUMN  TaskStatus;
Go
ALTER TABLE ToDo
ADD TaskStatusId int null;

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
insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)  
select  ord.Id,'Bank_Guarantee' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0  from [Order]  as ord  
WHERE  EXISTS  
(SELECT id    
   FROM  NotificationsQueueEmail notfy  
   WHERE notfy.Rel_Id = ord.Id    and notfy.Notification_Type='Bank_Guarantee'  
    and Bank_Guarantee_Date<>CAST (DATEADD(day,+10,notfy.Created_On) AS DATE)  
   )  
 and Bank_Guarantee_Date IS NOT NULL  
and Bank_Guarantee_Date=CAST (DATEADD(day,+10,GETDATE()) AS DATE)  
  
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
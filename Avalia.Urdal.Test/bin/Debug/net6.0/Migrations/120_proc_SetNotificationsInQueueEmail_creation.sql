Create Proc P_SetNotificationsInQueueEmail
as
insert into NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)
select  ord.Id,'Bank_Guarantee' as Notification_Type,'pending' as Notification_Status,getdate() as Created_On,0  from [Order]  as ord
WHERE NOT EXISTS
(SELECT id  
   FROM  NotificationsQueueEmail notfy
   WHERE notfy.Rel_Id = ord.Id    and notfy.Notification_Type='Bank_Guarantee')
 and Bank_Guarantee_Date IS NOT NULL
and Bank_Guarantee_Date=CAST (DATEADD(day,+10,GETDATE()) AS DATE)

--select * from NotificationsQueueEmail

--truncate table NotificationsQueueEmail
ALTER PROC [dbo].[P_SetNotificationsInQueueEmail] AS    

INSERT INTO NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)    
	SELECT  ord.Id,'Bank_Guarantee' as Notification_Type,'pending' as Notification_Status,GETDATE() as Created_On,0  from [Order]  as ord    
		WHERE NOT EXISTS    
		(SELECT id FROM  NotificationsQueueEmail notfy WHERE notfy.Rel_Id = ord.Id AND notfy.Notification_Type='Bank_Guarantee')    
		AND Bank_Guarantee_Date IS NOT NULL    
		AND Bank_Guarantee_Date=CAST (DATEADD(day,+10,GETDATE()) AS DATE)    
    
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
    

-------------------- ToDO/Task Due_date Reminder    
  INSERT INTO NotificationsQueueEmail (rel_id, Notification_Type, Notification_Status, Created_On,Number_Of_try)    
	  
	  SELECT toDo.Id,'Due_Task_Reminder' AS Notification_Type,'pending' AS Notification_Status, GETDATE() AS Created_On, 0 
	  
		FROM  [ToDo] AS toDo    
	    INNER JOIN   ToDoStatusType as ToStatusType on ToStatusType.Id=toDo.TaskStatusId  
  
		AND NOT EXISTS (SELECT id FROM  NotificationsQueueEmail notfy 
				   WHERE notfy.Rel_Id = toDo.Id AND notfy.Notification_Type='Due_Task_Reminder' AND toDo.DueDate <= CAST ((notfy.Created_On) AS DATE))
		AND DueDate IS NOT NULL
		AND DueDate <= CAST((GETDATE()) AS DATE) 
		AND ToStatusType.IsIncludeDueNotification = 1 
		AND ToStatusType.IsOpen = 1
		 
	     
-------------------- Expertise reminders
  INSERT INTO NotificationsQueueEmail (rel_id,Notification_Type,Notification_Status,Created_On,Number_Of_try)  
  SELECT Exper.Id,'Expertise_Expires_Reminder' AS Notification_Type,'pending' AS Notification_Status,GETDATE() AS Created_On,0  FROM Expertise AS  Exper 
    WHERE  NOT EXISTS    
	(SELECT id FROM  NotificationsQueueEmail notfy  WHERE notfy.Rel_Id = Exper.Id AND notfy.Notification_Type='Expertise_Expires_Reminder'    
		AND Exper.[Notification]=CAST (DATEADD(day,+1,GETDATE()) AS DATE))  
   AND Exper.[Notification] IS NOT NULL 
   AND  CAST([Notification] AS DATE) = CAST (DATEADD(day,+1,GETDATE()) AS DATE)
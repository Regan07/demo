UPDATE [User]
SET [User].ReceiveSystemNotification = 1
WHERE [User].IsAdmin = 1 OR [User].Role_Id IN (1, 2)
ALTER TABLE NotificationTemplate 
    ADD 
        Placeholders VARCHAR(MAX),
		Subject varchar(max),
        NotifyBefore INT,
        NotifyBeforeBy VARCHAR(10); -- e.g., 'day' or 'month'
Go

Update NotificationTemplate Set IsActive = 1;

Update NotificationTemplate Set IsActive = 0 Where TypeCode = 'Bank_Guarantee';
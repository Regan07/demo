IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'notifySMSCustCont')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'notifySMSCustCont', N'Notify SMS', N'Notify SMS', N'Notify SMS', N'Notify SMS')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'notifyEmailCustCont')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'notifyEmailCustCont', N'Notify Email', N'Notify Email', N'Notify Email', N'Notify Email')
END;

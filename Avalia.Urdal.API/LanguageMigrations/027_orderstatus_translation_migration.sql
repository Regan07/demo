
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'toBeAssigned')
BEGIN
	INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'toBeAssigned', N'To be assigned', N'To be assigned');
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'onGoing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'onGoing', N'On going', N'On going');
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'completed', N'Completed', N'Completed');
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'controlled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'controlled', N'Controlled', N'Controlled');
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'invoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'invoiced', N'Invoiced', N'Invoiced');
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'onService')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'onService', N'On service', N'On service');
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'paused')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderStatus', N'paused', N'Paused', N'Paused');
END;

Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1) [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'toBeAssigned'), 
	No_Value = (Select TOP(1) [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'toBeAssigned') 
		Where SectionKey = 'orderStatus' AND [Key] = 'toBeAssigned'
GO

Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1) [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'onGoing'), 
	No_Value = (Select TOP(1) [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'onGoing') 
		Where SectionKey = 'orderStatus' AND [Key] = 'onGoing'
GO

Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1) [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'completed'), 
	No_Value = (Select TOP(1) [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'completed') 
		Where SectionKey = 'orderStatus' AND [Key] = 'completed'
GO


Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1)  [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'controlled'), 
	No_Value = (Select TOP(1)  [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'controlled') 
		Where SectionKey = 'orderStatus' AND [Key] = 'controlled'
GO


Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1)  [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'invoiced'), 
	No_Value = (Select TOP(1)  [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'invoiced') 
		Where SectionKey = 'orderStatus' AND [Key] = 'invoiced'
GO


Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1)  [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'onService'), 
	No_Value = (Select TOP(1)  [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'onService') 
		Where SectionKey = 'orderStatus' AND [Key] = 'onService'
GO


Update [dbo].[Translation] Set 
	En_Value = (Select TOP(1)  [Translation].En_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'paused'), 
	No_Value = (Select TOP(1)  [Translation].No_Value FROM [Translation] WHERE SectionKey = 'common' AND [Key] = 'paused') 
		Where SectionKey = 'orderStatus' AND [Key] = 'paused'
GO


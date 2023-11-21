DELETE FROM [dbo].[ListConfiguration] Where Module = 'lead_list'
Go

INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES
(N'[ "organizationnumber", "name", "contactname", "email", "phone", "leadstatus", "responsiblename", "nextappointmentstartdate", "nextvisitdate", "actions", "lastnoteaddedat", "hasEmailSentToCustomer" ]', N'lead_list')
GO

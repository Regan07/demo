ALTER TABLE [ListConfiguration]
	Add UserId int default -1;

Go

Update ListConfiguration Set UserId = -1;

GO

INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module], [UserId]) VALUES (N'["number","status_name","customer_name","followup","serial_number","answeredmessageText","actions","machine","equipmentareaname"]', N'customer_portal_equipments_list', -1)
GO
INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'order_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'offer_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'internalequipment_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'productionorder_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'hse_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'equipment_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO
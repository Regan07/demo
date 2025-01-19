 
INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'inspection_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))
GO
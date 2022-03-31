  IF NOT EXISTS (select * from WebPage where Path like '%/projects')
   BEGIN
		INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
		VALUES (68, N'Project', N'Prosjekter', 0, N'/projects', NULL, NULL, N'mdi-alpha-p-circle-outline', 55, 0, 0, 0)
   END

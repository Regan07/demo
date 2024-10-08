IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'makeReposibleMandatoryWhenOrderStartdateAndEnddateAreFilled')
 BEGIN
 	 INSERT [dbo].[Translation] ([SectionKey], [Key],[En_Value], [No_Value], [Po_Value]) VALUES (N'admin', N'makeReposibleMandatoryWhenOrderStartdateAndEnddateAreFilled', N'Make responsible mandatory when order startdate and enddate are filled', N'Make responsible mandatory when order startdate and enddate are filled', N'Make responsible mandatory when order startdate and enddate are filled')
 END; 
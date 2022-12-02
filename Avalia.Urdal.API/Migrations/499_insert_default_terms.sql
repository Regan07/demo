INSERT [dbo].[DefaultTermAndContent] ([LocationId], [Content], [ModifiedOn], [Title], [ModuleId]) VALUES (1, N'', NULL, N'Standard order text', 1)
GO
INSERT [dbo].[DefaultTermAndContent] ([LocationId], [Content], [ModifiedOn], [Title], [ModuleId]) VALUES (2, N'', NULL, N'Standard delivery terms', 1)
GO
INSERT [dbo].[DefaultTermAndContent] ([LocationId], [Content], [ModifiedOn], [Title], [ModuleId]) VALUES (3, N'', NULL, N'Standard offer text', 4)
GO
INSERT [dbo].[DefaultTermAndContent] ([LocationId], [Content], [ModifiedOn], [Title], [ModuleId]) VALUES (4, N'', NULL, N'Standard delivery terms', 4)
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('Default terms & content', 'Default terms & content', 1, '/default_term_contents', 'default_term_contents', NULL, 'mdi-checkbook', 24, 0, 0, 1,'layout.defaultTermAndContents');

GO
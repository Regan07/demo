GO  
Truncate table WebPage
GO
SET IDENTITY_INSERT [dbo].[WebPage] ON 
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (1, N'Dashboard', N'Dashbord', 1, N'/dashboard', NULL, NULL, N'mdi-gauge', 1, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (2, N'CRM', N'CRM', 1, N'/customers', NULL, NULL, N'mdi-account-multiple', 2, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (3, N'Employees', N'Ansatte', 1, N'/employees', NULL, NULL, N'mdi-account-box', 3, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (4, N'Facilities address', N'Anleggsadresse', 1, N'/buildings', NULL, NULL, N'mdi-office-building', 4, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (5, N'Equipment', N'Anlegg', 1, N'/equipments', NULL, NULL, N'mdi-developer-board', 5, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (6, N'Projects', N'Prosjekter', 1, N'/orders', NULL, NULL, N'mdi-clipboard-list', 6, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (7, N'Invoice', N'Faktura', 1, N'/invoice', NULL, NULL, N'mdi-cash-usd', 7, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (8, N'Tasks', N'Oppgaver', 1, N'/tasks', NULL, NULL, N'mdi-view-list-outline', 8, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (9, N'Products', N'Produkter', 1, N'/products', NULL, NULL, N'mdi-shape-plus', 9, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (10, N'Time Management', N'Timehåndtering', 1, N'/timer', NULL, NULL, N'mdi-av-timer', 10, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (11, N'HMS', N'HSE', 1, NULL, NULL, NULL, N'mdi-hand-heart', 11, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (12, N'Event Reporting', N'Hendelsesrapportering', 1, N'/event_report', NULL, NULL, N'mdi-comment-alert-outline', 12, 0, 11, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (13, N'Chemical List', N'Chemical List', 1, N'/chemical_list', NULL, NULL, N'mdi-chemical-weapon', 13, 0, 11, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (14, N'Expertise', N'Kompetanse', 1, N'/expertise', NULL, NULL, N'mdi-head-cog-outline', 14, 0, 11, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (15, N'Documents', N'Dokumenter', 1, N'/hse_documents', NULL, NULL, N'mdi-file', 15, 0, 11, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (16, N'Reports', N'Rapporter', 1, N'null', NULL, NULL, N'mdi-chart-arc', 16, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (17, N'Hour Reports', N'Hour Reports', 1, N'/standardreports', NULL, NULL, N'mdi-calendar-multiple-check', 17, 0, 16, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (18, N'Projects', N'Prosjekter', 1, N'/order_reports', NULL, NULL, N'mdi-cart', 18, 0, 16, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (19, N'Product usage', N'Vareforbruk', 1, N'/product_reports', NULL, NULL, N'mdi-archive', 19, 0, 16, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (20, N'Equipment Overview', N'Anleggsoversikt', 1, N'/equipments_reports', NULL, NULL, N'mdi-developer-board', 20, 0, 16, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (21, N'Logg', N'Logg', 1, N'/logs', NULL, NULL, N'mdi-console', 21, 0, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (22, N'General Settings', N'Firma informasjon', 1, N'/general_settings', NULL, NULL, N'mdi-cogs', 22, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (23, N'Invoice email', N'Faktura e-post', 1, N'/invoice_settings', NULL, NULL, N'mdi-cog-transfer-outline', 23, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (24, N'Notification Template', N'Notification Template', 1, N'/notification_template', NULL, NULL, N'mdi-bell', 24, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (25, N'Tasks Status', N'Tasks Status', 1, N'/task_status', NULL, NULL, N'mdi-cards', 25, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (26, N'Checklists', N'Sjekklister', 1, NULL, NULL, NULL, N'mdi-card-bulleted-settings', 26, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (27, N'Forms', N'Skjemaer', 1, N'/checklist_forms', NULL, NULL, N'mdi-checkbox-multiple-marked-outline', 27, 0, 26, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (28, N'Properties', N'Egenskaper', 1, N'/properties', NULL, NULL, N'mdi-buffer', 28, 0, 26, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (29, N'Products', N'Produkter', 1, NULL, NULL, NULL, N'mdi-widgets-outline', 29, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (30, N'Product Type', N'Produkttype', 1, N'/product_type', NULL, NULL, N'mdi-cards', 30, 0, 29, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (31, N'Product Units', N'Produktenheter', 1, N'/product_units', NULL, NULL, N'mdi-unity', 31, 0, 29, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (32, N'Product taxes', N'MVA satser', 1, N'/product_tax', NULL, NULL, N'mdi-format-text', 32, 0, 29, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (33, N'Product Groups', N'Produktgrupper', 1, N'/product_group', NULL, NULL, N'mdi-google-circles-extended', 33, 0, 29, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (34, N'Equipment', N'Anlegg', 1, NULL, NULL, NULL, N'mdi-card-bulleted-settings', 34, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (35, N'Equipment Type', N'Anleggstype', 1, N'/equipmenttypes', NULL, NULL, N'mdi-file-tree', 35, 0, 34, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (36, N'Model', N'Modell', 1, N'/equipmentmodel', NULL, NULL, N'mdi-globe-model', 36, 0, 34, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (37, N'Fabricate', N'Fabrikat', 1, N'/equipmentfabricate', NULL, NULL, N'mdi-view-dashboard-variant', 37, 0, 34, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (38, N'Timer', N'Timer', 1, NULL, NULL, NULL, N'mdi-timer-outline', 38, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (39, N'Worktypes', N'worktypes', 1, N'/worktypes', NULL, NULL, N'mdi-gamepad', 39, 0, 37, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (40, N'Absence types', N'Absence types', 1, N'/absencetypes', NULL, NULL, N'mdi-vector-difference', 40, 0, 37, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (41, N'Project', N'Prosjekt', 1, NULL, NULL, NULL, N'mdi-order-bool-ascending', 41, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (42, N'Project Type', N'Prosjek Type', 1, N'/order-type', NULL, NULL, N'mdi-format-list-bulleted-type', 42, 0, 41, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (43, N'Contract', N'Kontrakt', 1, N'/order_category', NULL, NULL, N'mdi-view-list', 43, 0, 41, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (44, N'Standard', N'Standard', 1, N'/standard-type', NULL, NULL, N'mdi-format-list-bulleted-type', 44, 0, 41, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (45, N'Documents', N'Dokumenter', 1, NULL, NULL, NULL, N'mdi-file-cloud', 45, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (46, N'Template', N'Mal', 1, N'/document_templates', NULL, NULL, N'mdi-book', 46, 0, 45, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (47, N'Event Reporting', N'Hendelsesrapportering', 1, NULL, NULL, NULL, N'mdi-comment-alert-outline', 47, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (48, N'Notification', N'Varsling', 1, N'/event_notification', NULL, NULL, N'mdi-bell', 48, 0, 47, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (49, N'Category', N'Katehoriers', 1, N'/event_category', NULL, NULL, N'mdi-view-list', 49, 0, 47, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (50, N'Location', N'evenReports', 1, N'/event_location', NULL, NULL, N'mdi-crosshairs-gps', 50, 0, 47, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (51, N'Expertise Type', N'Kompetanse Type', 1, N'/expertise_type', NULL, NULL, N'mdi-chemical-weapon', 51, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (52, N'Custom Tiles', N'Egendefinerte fliser', 1, N'/custom_tiles', NULL, NULL, N'mdi-view-module', 52, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (53, N'Sharepoint', N'Sharepoint', 1, N'/sharepoint', NULL, NULL, N'mdi-cloud-sync', 53, 0, 0, 1)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (54, N'Customers', N'Kunder', 1, N'/customers', N'customer', NULL, N'mdi-account-multiple', 9, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (55, N'Equipment', N'Anlegg', 1, N'/equipments', N'equipments', NULL, N'mdi-developer-board', 10, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (56, N'Buildings', N'Anleggsadresse', 1, N'/buildings', N'buildings', NULL, N'mdi-office-building', 11, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (57, N'Chemical List', N'Stoffkartotek', 1, N'/chemical_list', N'hse', NULL, N'mdi-chemical-weapon', 12, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (58, N'Expertise', N'Kompetanse Type', 1, N'/expertise', N'hse', NULL, N'mdi-clipboard-list', 13, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (59, N'Timer', N'Timer', 1, N'/timer', N'timer', NULL, N'mdi-av-timer', 14, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (60, N'Projects', N'Prosjekter', 1, N'/orders', N'orders', NULL, N'mdi-clipboard-list', 1, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (61, N'HSE Documents', N'HMS Dokumenter', 1, N'/hse_documents', N'hse', NULL, N'mdi-file', 2, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (62, N'My Projects', N'Mine Prosjekter', 1, N'/orders?type=1', N'orders', NULL, N'mdi-clipboard-list', 7, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (63, N'Unassigned', N'Ledige Prosjekter', 1, N'/orders?type=2', N'orders', NULL, N'mdi-clipboard-outline', 8, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (64, N'Event Reporting', N'Hendelsesrapportering', 1, N'/event_report', N'hse', NULL, N'mdi-file-table-box-multiple-outline', 15, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (65, N'Calender', N'Kalender', 1, N'/resourcechart', N'chart', NULL, N'mdi-calendar-weekend-outline', 16, 1, 0, 0)
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (66, N'Permissions', N'Tillatelser', 1, N'/permissions', NULL, NULL, N'mdi-alpha-p-circle-outline', 54, 0, 0, 1)
SET IDENTITY_INSERT [dbo].[WebPage] OFF
GO


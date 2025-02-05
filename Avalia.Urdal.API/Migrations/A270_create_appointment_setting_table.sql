CREATE TABLE [dbo].[AppointmentSettings](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AppointmentNamePlaceholders] [varchar](MAX) NULL
 CONSTRAINT [PK_AppointmentSettings] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, IsEnabled, Path, Icon, ModuleId,
		Order_No, Parent_Id, Is_Setting_Page, Is_Mobile_Page)
		VALUES ('General settings', 'General settings', 'General settings', 1, '/appointment_settings', 'mdi-cogs', 'appointment_settings',
		60, (select Id from WebPage where ModuleId = 'calendar_settings'), 1, 0);
GO


INSERT [dbo].[AppointmentSettings] ([AppointmentNamePlaceholders]) VALUES (N'["customer_name"]')

GO
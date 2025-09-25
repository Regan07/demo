CREATE TABLE [dbo].[CalendarSettings](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MainWorkHourStart] [varchar](50) NULL,
	[MainWorkHourEnd] [varchar](50) NULL
 CONSTRAINT [PK_CalendarSettings] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

GO

INSERT [dbo].[CalendarSettings] ([MainWorkHourStart], [MainWorkHourEnd]) VALUES (N'06:00', N'17:00')

GO
CREATE TABLE [dbo].[SmsSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderType] int NULL,
	[ByHourOrTime] varchar(255) NULL,
	[TimeValue] varchar(10) NULL,
	[HourValue] real NULL,
	[SmsContent] varchar(1000) NULL
 CONSTRAINT [PK_SmsSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
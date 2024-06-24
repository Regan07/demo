CREATE TABLE [dbo].[BookingStatus](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_BookingStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

INSERT INTO [dbo].[BookingStatus]
	([Name] ,[IsActive], [IsDefault]) VALUES ('Open', 1, 1)
GO

INSERT INTO [dbo].[BookingStatus]
	([Name] ,[IsActive], [IsDefault]) VALUES ('Closed', 1, 0)
GO

INSERT INTO [dbo].[BookingStatus]
	([Name] ,[IsActive], [IsDefault]) VALUES ('Cancelled', 1, 0)
GO
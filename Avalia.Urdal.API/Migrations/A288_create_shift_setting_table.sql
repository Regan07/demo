CREATE TABLE [dbo].[ShiftSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL DEFAULT 1,
	[IsDefault] [bit] NULL,
	[IsLocked] [bit] NOT NULL DEFAULT 1,
	[IsPreviousDayLocked] [bit] NOT NULL DEFAULT 1,
	[From] [varchar](255),
	[To] [varchar](255),
 CONSTRAINT [PK_ShiftSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

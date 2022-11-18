CREATE TABLE [dbo].[TwentyFourSevenConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Username] [varchar](500) NULL,
	[Password] [varchar](500) NULL,
	[ApplicationId] [varchar](500) NULL,
	[IdentityId] [varchar](500) NULL,
	[SessionId] [varchar](500) NULL
 CONSTRAINT [PK_TwentyFourSevenConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
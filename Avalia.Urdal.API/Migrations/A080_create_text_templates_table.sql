CREATE TABLE [dbo].[TextTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Action] [varchar](100),
	[Content] [varchar] (max),
	[CreatedBy] [int] NULL,
	[CreatedAt] datetime,
 CONSTRAINT [PK_TextTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
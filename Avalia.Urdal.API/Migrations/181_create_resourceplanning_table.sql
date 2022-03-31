CREATE TABLE [dbo].[ResourcePlanning](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[EmployeeId] [int] NOT NULL,
	[DateOn] [DateTime] NOT NULL,
	[StartAt] [varchar](12) NULL,
	[EndAt] [varchar](12) NULL,
 CONSTRAINT [PK_ResourcePlanning] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
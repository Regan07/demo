CREATE TABLE [dbo].[VismaConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Department] [varchar](50) NULL,
	[Label] [varchar](50) NULL,
	[ContractType] [varchar](50) NULL,
	[OrderType] [varchar](50) NULL,
	[RentalNo] [varchar](50) NULL,
	[AccountSet] [varchar](50) NULL,
	[Username] [varchar](50) NULL,
	[Password] [varchar](50) NULL,
	[Address] [varchar](100) NULL,
	[Is_Sftp] [bit] NULL,
 CONSTRAINT [PK_VismaConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
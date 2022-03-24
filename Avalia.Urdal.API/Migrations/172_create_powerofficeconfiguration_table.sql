CREATE TABLE [dbo].[PowerOfficeConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationKey] [varchar](100) NULL,
	[ClientKey] [varchar](100) NULL,
	[Environment] int NULL,
	[AccountCode] int null,
	[VatCode] varchar(5) null,
	[DebitAccountCode] int null,
	[CreditAccountCode] int null,
	[DebitVatCode] varchar(5) null,
	[CreditVatCode] varchar(5) null,
	[DepartmentCode] varchar(5) null,
	[CurrencyCode] varchar(8) null
 CONSTRAINT [PK_PowerOfficeConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
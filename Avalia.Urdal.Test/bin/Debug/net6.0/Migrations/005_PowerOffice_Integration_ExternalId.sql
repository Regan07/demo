Alter table [InvoiceItem]
Add [External_Id] varchar(100);

Alter table [Invoice]
Add [External_Id] varchar(100);

Alter table [Product]
Add [External_Id] varchar(100);

Alter table [Contact]
Add [External_Id] varchar(100),
	[Customer_Type] varchar(100),
	[Web] varchar(100);

CREATE TABLE [dbo].[ContactAddress](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Contact_Id] [int] NOT NULL,
	[Type] [int] NULL,
	[Address1]  [varchar](400) NULL,
	[Address2] [varchar](400) NULL,
	[Post] [varchar](600) NULL,
	[City] [varchar](400) NULL,
	[Municipality] [varchar](max) NULL,
	[Country] [varchar](400) NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_ContactAddress] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
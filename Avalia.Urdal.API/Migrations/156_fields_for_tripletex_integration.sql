Alter table Customer
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

Alter table CustomerAddress
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

Alter table Contact
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

Alter table Product
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);


Alter table ProductUnit
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

CREATE TABLE [dbo].[TripletexSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Session_Token] varchar(1000) NULL,
	[Session_Token_Valid_Till] datetime NULL
 CONSTRAINT [PK_TripletexSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

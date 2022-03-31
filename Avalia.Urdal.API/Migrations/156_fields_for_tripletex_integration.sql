Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'Customer'))
BEGIN
Alter table Customer
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END

Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'CustomerAddress'))
BEGIN
Alter table CustomerAddress
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END

Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'Contact'))
BEGIN
Alter table Contact
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END

Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'Product'))
BEGIN
Alter table Product
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END
Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'ProductUnit'))
BEGIN
Alter table ProductUnit
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END

IF OBJECT_ID(N'dbo.TripletexSetting', N'U') IS NOT NULL  
   DROP TABLE [dbo].[TripletexSetting];  
Go

CREATE TABLE [dbo].[TripletexSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Session_Token] varchar(1000) NULL,
	[Session_Token_Valid_Till] datetime NULL
 CONSTRAINT [PK_TripletexSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

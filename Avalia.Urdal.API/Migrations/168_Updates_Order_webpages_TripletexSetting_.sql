IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'TripletexSetting')
BEGIN
    
CREATE TABLE [dbo].[TripletexSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Session_Token] varchar(1000) NULL,
	[Session_Token_Valid_Till] datetime NULL,
	Api_Url varchar(100) NULL,
	Consumer_Token varchar(1000) NULL,
	Employee_Token varchar(1000) NULL
 CONSTRAINT [PK_TripletexSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'Order'))
BEGIN
  
	ALTER TABLE [Order]
	ADD Tripletex_Id  varchar(100) null,Tripletex_Url varchar(1000) null
END
Go 
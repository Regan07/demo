-- Check if the table exists and drop it if it does
IF OBJECT_ID('dbo.EquipmentPaginationView', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.EquipmentPaginationView;
END
GO


-- testing env already has ChangeLog taBLE

-- Create the new table
CREATE TABLE EquipmentPaginationView (

EquipmentId int not null,
Number varchar(100) not null,
Agreement_Number varchar(80),

Barcode varchar(100) not null,
Serial_Number  varchar(100),
Refrigerant_Volume decimal(18, 2),
AvailableForRental bit not null,

Install_Date datetime,
Warrenty_Due datetime,
Hours_Per_Visit decimal(18, 2),
SharePoint_Id  varchar(100),
CategoryId int,

Checklist_Id int,
NextService datetime,
LastService datetime,
Machine  varchar(255),
Comment  varchar(max),

Type_Id int,
Location varchar(max),
Info varchar(max),
IsActive bit,
IsServiceAgreement bit,
AirVolume_Supply bigint,
AirVolume_Deduction bigint,

ServiceInterval int,
FollowUp datetime,
Year int,
Pnr int,
RentalPercentage int,
AnsweredMessage  varchar(max),

CalculatedNextVisitDate DateTime,
Responsible_Id DateTime,
Customer_Id int,
Building_Id int,

Model_Id int,
Fabricate_Id int,
Status_Id int,
--
Customer_Name  varchar(255),
Customer_Custom_Number int,
Customer_Phone varchar(20),
Customer_Email varchar(50),
Customer_Zip varchar(30),

--
--
Fabricate_Name varchar(250),
Model_Name varchar(250),
Category_Name varchar(250),
Type_Name varchar(250),
Status_Name varchar(250),


Building_Name varchar(1000),
Building_Zip varchar(255),
Building_City varchar(255),

--
Responsible_Name varchar(255),

-- 
LastSmsSent datetime,
LastMailSent datetime,

--
OffersCount int,


LastNoteAddedAt datetime,
Customer_District_Address varchar(250),

Refrigerant_Name varchar(255)


PRIMARY KEY CLUSTERED 
(
	[EquipmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


INSERT INTO [ChangeLog] (ChangeID, TableName, OperationType, PrimaryKeyValue, Processed) Values ()
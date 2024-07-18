CREATE TABLE [dbo].[EquipmentPaginationView](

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
Customer_Id int,
Building_Id int,
ServiceInterval int,
FollowUp datetime,
Year int,
Pnr int,
RentalPercentage int,
AnsweredMessage  varchar(max),

Model_Id int,
Fabricate_Id int,
Status_Id int,
--
CalculatedLastVisitDate datetime,
CalculatedNextVisitDate datetime,
--
Refrigerant_Name varchar(255),
--
RentedOut bit,
RentedOrderId int,
RentedOrderNumber int,
RentedOrderName varchar(255),
RentedOrderYourReference  varchar(255),
RentedOrderCustomerName  varchar(255),
EquipmentStatusId int,
EquipmentStatus  varchar(255),
Building_Zip varchar(255),
Building_City varchar(255),
IsChecklistCreated bit,
Building_Name varchar(1000),
--
Customer_Name  varchar(255),
Customer_Custom_Number int,
Customer_Phone varchar(20),
Customer_Email varchar(50),
Customer_Zip varchar(30),
--
Fabricate_Name varchar(250),
Model_Name varchar(250),
Category_Name varchar(250),
Type_Name varchar(250),
Status_Name varchar(250),
--
LastNoteAddedAt datetime,
Customer_District_Address varchar(250),
--
Last_Visit datetime,
Next_Visit datetime,
--
EquipmentInspectionStatus varchar(50),
ScheduledDate datetime,
-- 
LastSmsSent datetime,
LastMailSent datetime,
--
NextInspectionDate datetime,	
LastInspectionDate datetime,
--
OffersCount int
PRIMARY KEY CLUSTERED 
(
	[EquipmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
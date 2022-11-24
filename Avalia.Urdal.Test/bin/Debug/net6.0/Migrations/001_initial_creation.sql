GO
/****** Object:  UserDefinedFunction [dbo].[SplitString]    Script Date: 11.06.2021 03.33.14 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
Create FUNCTION [dbo].[SplitString]
(    
      @Input NVARCHAR(MAX),
      @Character CHAR(1)
)
RETURNS @Output TABLE (
      Item NVARCHAR(1000)
)
AS
BEGIN
      DECLARE @StartIndex INT, @EndIndex INT

      SET @StartIndex = 1
      IF SUBSTRING(@Input, LEN(@Input) - 1, LEN(@Input)) <> @Character
      BEGIN
            SET @Input = @Input + @Character
      END

      WHILE CHARINDEX(@Character, @Input) > 0
      BEGIN
            SET @EndIndex = CHARINDEX(@Character, @Input)

            INSERT INTO @Output(Item)
            SELECT SUBSTRING(@Input, @StartIndex, @EndIndex - 1)

            SET @Input = SUBSTRING(@Input, @EndIndex + 1, LEN(@Input))
      END

      RETURN
END
GO
/****** Object:  Table [dbo].[AbsenceType]    Script Date: 11.06.2021 03.33.14 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AbsenceType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[Position] [int] NULL,
	[Active] [bit] NULL,
	[IsDefault] [bit] NULL,
	[IsBillable] [bit] NULL,
	[Type] [int] NULL,
 CONSTRAINT [PK_AbsenceType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AirExtractAndSupply]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AirExtractAndSupply](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Equipment_Id] [int] NOT NULL,
	[Category] [int] NOT NULL,
	[Type] [int] NOT NULL,
	[Supplier_Id] [int] NULL,
	[Product_Id] [int] NULL,
	[Qty] [real] NULL,
 CONSTRAINT [PK_AirExtractAndSupply] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Building]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Building](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Address] [varchar](255) NULL,
	[Short_Name] [varchar](255) NULL,
	[Zip] [varchar](80) NULL,
	[City] [varchar](100) NULL,
	[Comment] [varchar](max) NULL,
	[Visits_Qty_Year] [int] NULL,
	[Hours_Per_Visit] [real] NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL,
 CONSTRAINT [PK_Building] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BuildingContact]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BuildingContact](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Building_Id] [int] NOT NULL,
	[Contact_Id] [int] NOT NULL,
 CONSTRAINT [PK_BuildingContact] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BuildingHistory]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BuildingHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Building_Id] [int] NOT NULL,
	[Customer_Id] [int] NOT NULL,
	[Date_Changed_On] [datetime] NOT NULL,
 CONSTRAINT [PK_BuildingHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CheckList]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CheckList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module] [int] NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Form_Id] [varchar](50) NOT NULL,
	[Status] [int] NOT NULL,
	[IncludeFillAndDrain] [bit] NULL,
 CONSTRAINT [PK_CheckList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CommonChecklist]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CommonChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Form_Id] [varchar](50) NOT NULL,
	[Name] [varchar](255) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Status] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
 CONSTRAINT [PK_CommonChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CommonSetting]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CommonSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Lock_Month_On] [int] NULL,
	[Mininum_Hours] [real] NULL,
	[OrganizationNumber] [varchar](80) NULL,
	[PartyIdentification] [varchar](80) NULL,
	[PartyName] [varchar](80) NULL,
	[StreetName] [varchar](80) NULL,
	[CityName] [varchar](80) NULL,
	[CountryIdentificationCode] [varchar](80) NULL,
	[PostalZone] [varchar](80) NULL,
	[ContactName] [varchar](80) NULL,
	[ContactTelephone] [varchar](80) NULL,
	[ContactEmail] [varchar](80) NULL,
	[Financial_Payment_Identifier] [varchar](80) NULL,
	[Financial_Payment_Identifier_International] [varchar](80) NULL,
	[Financial_Institution_Branch] [varchar](80) NULL,
	[Company_Information] [varchar](max) NULL,
	[Post_Address] [varchar](250) NULL,
	[VAT] [varchar](50) NULL,
	[Standard_Invoice_Text] [varchar](max) NULL,
 CONSTRAINT [PK_CommonSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Contact]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Contact](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Id] [int] NOT NULL,
	[FirstName] [varchar](255) NULL,
	[LastName] [varchar](255) NULL,
	[Email] [varchar](255) NULL,
	[Telephone] [varchar](50) NULL,
	[MobilePhone] [varchar](50) NULL,
	[Note] [varchar](255) NULL,
	[Position] [int] NULL,
	[IsActive] [bit] NULL,
 CONSTRAINT [PK_Contact] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Customer]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Customer](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[Email] [varchar](255) NULL,
	[Phone] [varchar](80) NULL,
	[Website] [varchar](400) NULL,
	[OrganizationNumber] [varchar](50) NULL,
	[Industry] [varchar](400) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[PaymentTerm] [int] NULL,
	[PaymentMethod] [int] NULL,
	[Vat] [varchar](20) NULL,
	[Company_Id] [int] NULL,
	[Hours_Discount_Rate] [real] NULL,
	[Supply_Discount_Rate] [real] NULL,
	[Description] [varchar](max) NULL,
	[IsSupplier] [bit] NULL,
	[IsCustomer] [bit] NULL,
	[IsActive] [bit] NULL,
	[Custom_Number] [int] NULL,
	[Agreement_Number] [varchar](80) NULL,
	[Contact_Id] [int] NULL,
	[Invoice_Email] [varchar](400) NULL,
	[BeltsDiscount] [real] NULL,
 CONSTRAINT [PK_Company] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerAddress]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerAddress](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Id] [int] NOT NULL,
	[Type] [int] NULL,
	[Address1] [varchar](255) NULL,
	[Address2] [varchar](50) NULL,
	[PostCode] [varchar](25) NULL,
	[City] [varchar](100) NULL,
	[Country] [varchar](80) NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_CustomerAddress] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerBuilding]    Script Date: 11.06.2021 03.33.15 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerBuilding](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Id] [int] NOT NULL,
	[Building_Id] [int] NOT NULL,
	[Contacts] [varchar](max) NULL,
 CONSTRAINT [PK_CustomerBuilding] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerEquipment]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerEquipment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Customer_Id] [int] NOT NULL,
	[Building_Id] [int] NOT NULL,
	[Equipment_Id] [int] NOT NULL,
 CONSTRAINT [PK_CustomerEquipment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerIndustry]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerIndustry](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Position] [int] NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_CustomerIndustry] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerPriority]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerPriority](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Position] [int] NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_CustomerPriority] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CustomerShipment]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CustomerShipment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Position] [int] NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_CustomerShipment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DocumentTemplate]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DocumentTemplate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Module] [int] NOT NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
 CONSTRAINT [PK_DocumentTemplate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DrainFill]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DrainFill](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChecklistId] [int] NOT NULL,
	[DrainProductId] [int] NOT NULL,
	[DrainQty] [real] NOT NULL,
	[DrainPrice] [real] NOT NULL,
	[FillProductId] [int] NOT NULL,
	[FillQty] [real] NOT NULL,
	[FillPrice] [real] NOT NULL,
	[DateOn] [datetime] NOT NULL,
	[TimeAt] [varchar](15) NULL,
	[UserId] [int] NOT NULL,
	[Comments] [varchar](400) NULL,
	[CertificateNumber] [varchar](80) NULL,
	[DrainFillType] [int] NULL,
 CONSTRAINT [PK_DrainFill] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DrainFillHistory]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DrainFillHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DrainFillId] [int] NOT NULL,
	[DrainProductId] [int] NOT NULL,
	[DrainQty] [real] NOT NULL,
	[DrainPrice] [real] NOT NULL,
	[FillProductId] [int] NOT NULL,
	[FillQty] [real] NOT NULL,
	[FillPrice] [real] NOT NULL,
	[DateOn] [datetime] NOT NULL,
	[TimeAt] [varchar](15) NULL,
	[UserId] [int] NOT NULL,
	[Comments] [varchar](400) NULL,
	[CertificateNumber] [varchar](80) NULL,
 CONSTRAINT [PK_DrainFillHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Equipment]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Equipment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [varchar](100) NOT NULL,
	[Agreement_Number] [varchar](80) NULL,
	[Machine] [varchar](255) NULL,
	[Fabricate_Id] [int] NULL,
	[Model_Id] [int] NULL,
	[Type_Id] [int] NULL,
	[Serial_Number] [varchar](100) NULL,
	[Checklist_Id] [int] NULL,
	[Refrigerant_Id] [int] NULL,
	[Refrigerant_Volume] [real] NULL,
	[Cooling_Performance] [varchar](255) NULL,
	[Heat_Performance] [varchar](255) NULL,
	[Unit_Placement] [varchar](max) NULL,
	[Info] [varchar](max) NULL,
	[Comment] [varchar](max) NULL,
	[Barcode] [varchar](100) NULL,
	[Warrenty_Due] [datetime] NULL,
	[Install_Date] [datetime] NULL,
	[IsActive] [bit] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[Customer_Id] [int] NULL,
	[Building_Id] [int] NULL,
	[Hours_Per_Visit] [real] NULL,
	[GWP] [real] NULL,
	[CO2] [real] NULL,
	[Leak_Check] [real] NULL,
 CONSTRAINT [PK_Equipment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EquipmentChecklist]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EquipmentChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Equipment_Id] [int] NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Name] [varchar](255) NULL,
	[Form_Id] [varchar](50) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Order_Id] [int] NULL,
	[Status] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[IncludeFillAndDrain] [bit] NULL,
 CONSTRAINT [PK_EquipmentChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EquipmentFabricate]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EquipmentFabricate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_EquipmentFabricate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EquipmentModel]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EquipmentModel](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
	[FabricateId] [int] NULL,
 CONSTRAINT [PK_EquipmentModel] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EquipmentType]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EquipmentType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_EquipmentType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Holiday]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Holiday](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Year] [int] NOT NULL,
	[En_Name] [varchar](255) NULL,
	[No_Name] [varchar](255) NULL,
	[Date] [datetime] NOT NULL,
 CONSTRAINT [PK_Holiday] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Hour]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Hour](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Type] [varchar](15) NULL,
	[Order_Id] [int] NULL,
	[Work_Id] [int] NULL,
	[User_Id] [int] NULL,
	[State] [varchar](20) NULL,
	[Comments] [text] NULL,
	[Start_Date] [datetime] NULL,
	[End_Date] [datetime] NULL,
	[Amount] [real] NULL,
	[Break_Hr] [real] NULL,
	[Location] [varchar](255) NULL,
	[Created_At] [datetime] NULL,
	[Updated_At] [datetime] NULL,
	[Report_Id] [int] NULL,
	[Not_Approved_Comment] [text] NULL,
	[Parent_Id] [int] NULL,
	[ExternalSystem_Id] [int] NULL,
	[AbsenceType_Id] [int] NULL,
	[Invoice_Id] [int] NULL,
	[To_Invoice] [real] NULL,
	[Updated_By] [int] NULL,
 CONSTRAINT [PK_Hour] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Invoice]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Invoice](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Number] [int] NULL,
	[Type] [int] NOT NULL,
	[Customer_Id] [int] NULL,
	[Your_Reference] [varchar](255) NULL,
	[Our_Reference] [int] NULL,
	[Invoice_Date] [datetime] NULL,
	[Due_Date] [datetime] NULL,
	[Completed_Date] [datetime] NULL,
	[Status] [varchar](20) NULL,
	[Completion_Type] [int] NULL,
	[Payment_Term] [int] NULL,
	[Has_CreditNote] [bit] NULL,
	[Total_Sum] [decimal](18, 2) NULL,
	[Rounding_Value] [decimal](18, 2) NULL,
	[Grand_Total] [decimal](18, 2) NULL,
	[Comments] [varchar](max) NULL,
	[Modified_On] [datetime] NULL,
	[Modified_By] [int] NULL,
	[Invoice_Ref] [int] NULL,
	[Exported_For_Uni] [bit] NOT NULL,
	[Your_Contact] [varchar](255) NULL,
	[Tasks_Performed] [varchar](max) NULL,
	[DG_Percentage] [decimal](18, 2) NULL,
	[Is_Akonto] [bit] NULL,
	[DG_Sum] [decimal](18, 2) NULL,
 CONSTRAINT [PK_Invoice] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceActivity]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceActivity](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Invoice_Id] [int] NOT NULL,
	[Date_On] [datetime] NOT NULL,
	[UserId] [int] NOT NULL,
	[Type] [int] NOT NULL,
	[Subject] [varchar](255) NOT NULL,
	[Recepient] [varchar](400) NULL,
 CONSTRAINT [PK_InvoiceActivity] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceAttachment]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceAttachment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Invoice_Id] [int] NOT NULL,
	[Receipt_Picture_Path] [varchar](max) NULL,
	[Receipt_Picture_Name] [varchar](max) NULL,
 CONSTRAINT [PK_InvoiceAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceChecklist]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Invoice_Id] [int] NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Form_Id] [varchar](50) NOT NULL,
 CONSTRAINT [PK_InvoiceChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceHistory]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Invoice_Id] [int] NOT NULL,
	[Number] [int] NULL,
	[Type] [int] NOT NULL,
	[Customer_Id] [int] NULL,
	[Your_Reference] [varchar](255) NULL,
	[Our_Reference] [int] NULL,
	[Invoice_Date] [datetime] NULL,
	[Due_Date] [datetime] NULL,
	[Completed_Date] [datetime] NULL,
	[Status] [varchar](20) NULL,
	[Completion_Type] [int] NULL,
	[Payment_Term] [int] NULL,
	[Has_CreditNote] [bit] NULL,
	[Total_Sum] [decimal](18, 2) NULL,
	[Rounding_Value] [decimal](18, 2) NULL,
	[Grand_Total] [decimal](18, 2) NULL,
	[Comments] [varchar](max) NULL,
	[Modified_On] [datetime] NULL,
	[Modified_By] [int] NULL,
	[Invoice_Ref] [int] NULL,
	[Exported_For_Uni] [bit] NOT NULL,
	[Your_Contact] [varchar](255) NULL,
	[Tasks_Performed] [varchar](max) NULL,
 CONSTRAINT [PK_InvoiceHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceItem]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Invoice_Id] [int] NOT NULL,
	[Product_Id] [int] NULL,
	[Description] [varchar](1000) NULL,
	[Qty] [decimal](18, 2) NULL,
	[Base_Price] [decimal](18, 2) NULL,
	[Price] [decimal](18, 2) NULL,
	[Discount] [decimal](18, 2) NULL,
	[Vat] [decimal](18, 2) NULL,
	[Sum_Ex_Vat] [decimal](18, 2) NULL,
	[Comments] [varchar](max) NULL,
	[Parent_Row] [int] NULL,
	[Cost] [decimal](18, 2) NULL,
	[DB] [decimal](18, 2) NULL,
	[Is_Parent_Row] [bit] NULL,
	[Hour_Ref_Id] [int] NULL,
	[Color] [varchar](30) NULL,
	[Net_Price] [decimal](18, 2) NULL,
	[Order_Index] [int] NULL,
	[DG] [decimal](18, 2) NULL,
	[Unit_Id] [int] NULL,
	[Entered_Qty] [decimal](18, 2) NULL,
	[Is_Hour_Or_UsedProduct] [bit] NULL,
	[Number] [varchar](50) NULL,
	[Is_Akonto] [bit] NULL,
 CONSTRAINT [PK_InvoiceItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceItemHistory]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceItemHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceHistory_Id] [int] NOT NULL,
	[Product_Id] [int] NULL,
	[Description] [varchar](1000) NULL,
	[Qty] [decimal](18, 2) NULL,
	[Base_Price] [decimal](18, 2) NULL,
	[Price] [decimal](18, 2) NULL,
	[Discount] [decimal](18, 2) NULL,
	[Vat] [decimal](18, 2) NULL,
	[Sum_Ex_Vat] [decimal](18, 2) NULL,
	[Comments] [varchar](max) NULL,
	[Parent_Row] [int] NULL,
	[Cost] [decimal](18, 2) NULL,
	[DB] [decimal](18, 2) NULL,
	[Is_Parent_Row] [bit] NULL,
	[Hour_Ref_Id] [int] NULL,
	[Color] [varchar](30) NULL,
	[Net_Price] [decimal](18, 2) NULL,
	[Order_Index] [int] NULL,
	[DG] [decimal](18, 2) NULL,
	[Unit_Id] [int] NULL,
	[Entered_Qty] [decimal](18, 2) NULL,
	[Is_Hour_Or_UsedProduct] [bit] NULL,
	[Number] [varchar](50) NULL,
 CONSTRAINT [PK_InvoiceItemHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InvoiceSetting]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InvoiceSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[From_Email] [varchar](255) NULL,
	[Mail_Subject] [varchar](255) NULL,
	[Mail_Body] [varchar](max) NULL,
	[Mail_Signature] [varchar](max) NULL,
 CONSTRAINT [PK_InvoiceSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MonthLock]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MonthLock](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Year] [int] NOT NULL,
	[Month] [int] NOT NULL,
	[For_All] [bit] NOT NULL,
	[User_Id] [int] NULL,
 CONSTRAINT [PK_MonthLock] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Order]    Script Date: 11.06.2021 03.33.16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Order](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerId] [int] NOT NULL,
	[Number] [int] NULL,
	[Name] [varchar](255) NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
	[Category_Id] [int] NULL,
	[Status] [int] NULL,
	[Type_Id] [int] NULL,
	[Responsible_Id] [int] NULL,
	[Description] [varchar](max) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[SharePoint_Link] [varchar](1000) NULL,
	[Heading] [varchar](255) NULL,
	[Tasks_Performed] [varchar](max) NULL,
	[ProjectLead_Id] [int] NULL,
	[Contact_Id] [int] NULL,
	[Your_Reference] [varchar](255) NULL,
	[Created_On] [datetime] NULL,
	[Created_By] [int] NULL,
	[Participant] [varchar](255) NULL,
	[Responsible_Status] [varchar](255) NULL,
	[Participant_Status] [varchar](max) NULL,
	[UserWhoChangedToControlled] [int] NULL,
	[Payment_Term] [int] NULL,
 CONSTRAINT [PK_Order_1] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderBuilding]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderBuilding](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Building_Id] [int] NOT NULL,
 CONSTRAINT [PK_OrderBuilding] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderCategory]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderCategory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_OrderCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderChecklist]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Name] [varchar](255) NULL,
	[Form_Id] [varchar](50) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Status] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[IncludeFillAndDrain] [bit] NULL,
 CONSTRAINT [PK_OrderChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderEquipment]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderEquipment](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Equipment_Id] [int] NOT NULL,
 CONSTRAINT [PK_OrderEquipment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderOverview]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderOverview](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Order_Id] [int] NOT NULL,
	[Entry_Type] [int] NOT NULL,
	[Entry_Id] [int] NOT NULL,
	[Number] [varchar](50) NULL,
	[Description] [varchar](1000) NULL,
	[Qty] [decimal](18, 2) NULL,
	[To_Invoice] [decimal](18, 2) NULL,
	[Net_Price] [decimal](18, 2) NULL,
	[Base_Price] [decimal](18, 2) NULL,
	[Unit_Id] [int] NULL,
	[Discount] [decimal](18, 2) NULL,
	[Vat] [decimal](18, 2) NULL,
	[Sum_Ex_Vat] [decimal](18, 2) NULL,
	[Price] [decimal](18, 2) NULL,
	[Cost] [decimal](18, 2) NULL,
	[DB] [decimal](18, 2) NULL,
	[DG] [decimal](18, 2) NULL,
	[Invoice_Id] [int] NULL,
	[Is_Excluded] [bit] NULL,
	[Order_Index] [int] NULL,
	[Comments] [varchar](max) NULL,
	[Is_Parent_Row] [bit] NULL,
	[Parent_Row] [int] NULL,
	[Is_Akonto] [bit] NULL,
	[Entered_Qty] [decimal](18, 2) NULL,
	[Is_Hour_Or_UsedProduct] [bit] NULL,
	[Color] [varchar](30) NULL,
	[Created_On] [datetime] NULL,
	[Created_By] [int] NULL,
	[Modified_On] [datetime] NULL,
	[Modified_By] [int] NULL,
	[Invoice_Item_Id] [int] NULL,
	[Product_Id] [int] NULL,
	[Is_Rate] [bit] NULL,
	[IsTaxRow] [bit] NULL,
	[RelatedTaxProductRowId] [int] NULL,
 CONSTRAINT [PK_OrderOverview] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderParticipantStatus]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderParticipantStatus](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[UserId] [int] NOT NULL,
	[State] [int] NOT NULL,
 CONSTRAINT [PK_OrderParticipantStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderProduct]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderProduct](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[ProductId] [int] NULL,
	[Product_Text] [varchar](255) NULL,
	[UserId] [int] NOT NULL,
	[Qty] [real] NOT NULL,
	[DateUsed] [datetime] NULL,
	[Invoice_Id] [int] NULL,
	[Price] [real] NULL,
	[Invoice_Item_Id] [int] NULL,
	[Supplier_Id] [int] NULL,
	[Cost] [real] NULL,
	[Comments] [varchar](max) NULL,
 CONSTRAINT [PK_OrderProduct] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderType]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_OrderType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Product]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Product](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [varchar](30) NULL,
	[Name] [varchar](255) NOT NULL,
	[SalePrice] [real] NULL,
	[Description] [text] NULL,
	[Comment] [varchar](max) NULL,
	[ProductTax_Id] [int] NULL,
	[NetPrice] [real] NULL,
	[Group_Id] [int] NULL,
	[UnitId] [int] NULL,
	[TypeId] [int] NULL,
	[Supplier_Id] [int] NULL,
	[Package_Qty] [int] NULL,
	[Barcode] [varchar](80) NULL,
	[IsActive] [bit] NULL,
	[Discount] [real] NULL,
	[Is_Rate] [bit] NOT NULL,
	[Tax] [decimal](18, 2) NULL,
 CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductDiscount]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductDiscount](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Product_Id] [int] NOT NULL,
	[Price] [real] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Discount] [real] NOT NULL,
	[Date_Start] [datetime] NOT NULL,
	[Date_End] [datetime] NOT NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_ProductDiscount] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductGroup]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductGroup](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_ProductGroup] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductPriceList]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductPriceList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[CostPrice] [real] NULL,
	[GrossMargin] [real] NULL,
	[Vat] [real] NULL,
	[SalesPrice] [real] NULL,
	[ValidFrom] [datetime] NULL,
	[CreatedAt] [datetime] NULL,
 CONSTRAINT [PK_ProductPriceList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductTax]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductTax](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Percentage] [real] NOT NULL,
	[Uni_Value] [real] NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_ProductTax] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductType]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
	[GasType] [bit] NULL,
 CONSTRAINT [PK_ProductType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProductUnit]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProductUnit](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_ProductUnit] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Refrigerant]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Refrigerant](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
	[GWP] [real] NULL,
 CONSTRAINT [PK_Refrigerant] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SharePointCredential]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SharePointCredential](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[User_Id] [int] NOT NULL,
	[Username] [varchar](255) NOT NULL,
	[Password] [varchar](80) NOT NULL,
 CONSTRAINT [PK_SharePointCredential] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SharePointSetting]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SharePointSetting](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BaseUrl] [varchar](1000) NULL,
	[SiteUrl] [varchar](400) NULL,
	[List_Name] [varchar](100) NULL,
	[Crm_Base_Folder_Id] [varchar](100) NULL,
	[Properties] [varchar](1000) NULL,
	[ContentType] [varchar](100) NULL,
	[Document_Template_Folder_Id] [varchar](100) NULL,
	[Order_Base_Folder_Id] [varchar](100) NULL,
	[Customer_Base_Folder_Id] [varchar](100) NULL,
	[Equipment_Base_Folder_Id] [varchar](100) NULL,
	[UserName] [varchar](255) NULL,
	[Password] [varchar](255) NULL,
 CONSTRAINT [PK_SharePointSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UniMicroReport]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UniMicroReport](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[From_Date] [datetime] NOT NULL,
	[Till_Date] [datetime] NOT NULL,
	[Updated_On] [datetime] NOT NULL,
	[Updated_By] [int] NOT NULL,
	[Status] [int] NULL,
	[Sent_On] [datetime] NULL,
 CONSTRAINT [PK_UniMicroReport] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UniMicroReportHoursTrack]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UniMicroReportHoursTrack](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Report_Id] [int] NOT NULL,
	[Hour_Id] [int] NOT NULL,
 CONSTRAINT [PK_UniMicroReportHoursTrack] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UniMicroSettings]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UniMicroSettings](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CustomerNumber] [varchar](255) NOT NULL,
	[SystemEmailAddress] [varchar](255) NULL,
	[CsvDelimiter] [varchar](25) NULL,
 CONSTRAINT [PK_UniMicroSettings] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[User]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[User](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[UserName] [varchar](255) NULL,
	[Password] [varchar](255) NULL,
	[Email] [varchar](255) NULL,
	[IsAdmin] [bit] NULL,
	[Role_Id] [int] NULL,
	[Ext_Employee_Number] [varchar](50) NULL,
	[Ext_Employee_Name] [varchar](255) NULL,
	[Is_Employee] [bit] NULL,
	[Initial] [varchar](10) NULL,
	[Mobile] [varchar](20) NULL,
	[Employee_Number] [varchar](20) NULL,
	[Is_Active] [bit] NULL,
	[FGassCertified] [datetime] NULL,
	[CertificateNumber] [varchar](80) NULL,
 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserImage]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserImage](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[FilePath] [varchar](400) NOT NULL,
 CONSTRAINT [PK_UserImage] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserRole]    Script Date: 11.06.2021 03.33.17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserRole](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[Position] [int] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_UserRole] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WorkType]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WorkType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NULL,
	[Position] [int] NULL,
	[Active] [bit] NULL,
	[IsDefault] [bit] NULL,
	[IsBillable] [bit] NULL,
	[Ext_Salary_Code] [varchar](50) NULL,
	[Ext_Account_No] [varchar](50) NULL,
	[Price] [real] NULL,
	[Sale_Price] [real] NULL,
	[Number] [varchar](50) NULL,
	[IsOvertime] [bit] NULL,
 CONSTRAINT [PK_WorkType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  StoredProcedure [dbo].[P_GetBuildingPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- ALTER date: <ALTER Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetBuildingPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	Building.Id,
	Building.Short_Name,
	Building.Address,
	Building.City,
	Building.Zip,
	Building.Hours_Per_Visit,
	Building.Visits_Qty_Year,
	IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 'multiple', 
		(Select Customer.Name FROM Customer Where Customer.Id = 
				(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id))
				) AS Customer_Name
	From Building
	)
	Select
	COUNT(*) AS Total
	FROM Records
	WHERE
        (
        Short_Name LIKE '%'+@search+'%'
        OR Address LIKE '%'+@search+'%'
        OR City LIKE '%'+@search+'%'
		OR Zip LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Visits_Qty_Year LIKE '%'+@search+'%'
        OR Customer_Name LIKE '%'+@search+'%'
        )
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetCustomerEquipmentPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetCustomerEquipmentPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@customer_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	Equipment.Machine,
	IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 AND [Order].StartDate >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit
	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Customer_Id =  @customer_id
	)
	SELECT
		COUNT(*) as Total
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetEquipmentPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetEquipmentPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@fromdate varchar(50),
    @tilldate varchar(50),
	@buildingid int,
	@plannedfilter int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH EquipmentRecords AS
    (
    SELECT 
    Equipment.Id,
    Equipment.Number,
    Equipment.Agreement_Number,
    Equipment.Barcode,
    Equipment.Serial_Number,
    Equipment.Refrigerant_Volume,
    Equipment.Install_Date,
    Equipment.Warrenty_Due,
    Equipment.Hours_Per_Visit,
    Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
	Refrigerant.Name as Refrigerant_Name,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] 
		Where [Order].StartDate < CONVERT(DATETIME, @fromdate, 102) 
				AND  [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id) 
						Order By [Order].StartDate desc) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] 
			Where [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) 
					AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 
					AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
					Order By [Order].StartDate asc)  AS Next_Visit,
	IIF(@buildingid = 0, @buildingid, Equipment.Building_Id) AS BuildingFilter
	FROM Equipment
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id


	),
	Records AS (
		Select
		Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        Hours_Per_Visit,
        Building_Name,
        Building_Id,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
		Checklist_Id,
		Machine,
		Refrigerant_Name,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), Next_Visit) AS Planned_VisitFilter,
		Next_Visit,
		BuildingFilter,
	IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
			IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
										AND [Order].StartDate > DATEADD(month, (12/(select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, '1950-01-01 00:00:00'), null, Next_Visit)))
										> 0, 0, 1)) AS UnplannedCount,

    IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 
		IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
			IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
			)
			) AS PlannedIn3MonthsCount
		
		FROM EquipmentRecords
		
	)
	
    SELECT
        COUNT(*) as Total
    FROM Records
    WHERE
	Planned_VisitFilter >= CONVERT(DATETIME, @fromdate, 102) AND Planned_VisitFilter <= CONVERT(DATETIME, @tilldate, 102)
	AND
	BuildingFilter = @buildingid
	AND (
        Number LIKE '%'+@search+'%'
        OR Agreement_Number LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR Serial_Number LIKE '%'+@search+'%'
        OR Refrigerant_Volume LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
        OR Warrenty_Due LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
        OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
        OR Fabricate_Name LIKE '%'+@search+'%'
        OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
		OR Refrigerant_Name LIKE '%'+@search+'%'
		)
	AND (
		@plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0 
						      WHEN @plannedfilter = 1 THEN UnplannedCount
							  WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
		                      END
	)
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetExternalReports]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- ALTER date: <ALTER Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetExternalReports]
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	UniMicroReport.Id,
	UniMicroReport.Updated_By,
	UniMicroReport.Updated_On,
	UniMicroReport.From_Date,
	UniMicroReport.Till_Date,
	[User].Name AS ALTERd_By_Name,
	UniMicroReport.Status,
	UniMicroReport.Sent_On
	FROM UniMicroReport
	LEFT JOIN [User] ON UniMicroReport.Updated_By = [User].Id
	ORDER BY UniMicroReport.Updated_On DESC
END

/*    ==Scripting Parameters==

    Source Server Version : SQL Server 2016 (13.0.4206)
    Source Database Engine Edition : Microsoft SQL Server Express Edition
    Source Database Engine Type : Standalone SQL Server

    Target Server Version : SQL Server 2017
    Target Database Engine Edition : Microsoft SQL Server Standard Edition
    Target Database Engine Type : Standalone SQL Server
*/

/****** Object:  StoredProcedure [dbo].[P_GetHoursWithFilters]    Script Date: 09-10-2019 10:42:42 AM ******/
SET ANSI_NULLS ON
GO
/****** Object:  StoredProcedure [dbo].[P_GetHoursWithFiltersForReport]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Author,,Name>
-- Create date: <Create Date,,>
-- Description:    <Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetHoursWithFiltersForReport]
    -- Add the parameters for the stored procedure here
    @type varchar(15),
    @state varchar(20),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @orders varchar(MAX),
	@customers varchar(MAX),
    @employees varchar(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT 
        Hour.Id,
        Hour.Type,
        Hour.User_Id,
        Hour.Work_Id,
        Hour.State,
        Hour.Comments,
        Hour.Start_Date,
        Hour.End_Date,
        Hour.Amount,
        Hour.Break_Hr,
        Hour.Created_At,
        Hour.Updated_At,
        Hour.Not_Approved_Comment,
        Hour.Parent_Id,
        Hour.ExternalSystem_Id,
        Hour.AbsenceType_Id,
		Hour.Invoice_Id,
		Hour.To_Invoice,
		[Order].Id AS Order_Id,
		[Order].Number AS OrderNumber,
		[Order].Name AS OrderName,
		[Order].Description AS OrderDescription,
		[Order].SharePoint_Id as SharePoint_Id,
		[Order].Responsible_Id,
		[Order].Participant, 
		[Order].ProjectLead_Id,
		[Order].Status,
        IIF(@type = '', @type, Hour.Type) AS TypeFilter,
        IIF(@state = '', @state, Hour.State) AS StateFilter,
        IIF(@orders = '', 0, Hour.Order_Id) AS OrderFilter,
        IIF(@employees = '', 0, Hour.User_Id) AS EmployeeFilter,
		IIF(@customers = '', 0, [Order].CustomerId) AS CustomerFilter
        FROM Hour
		LEFT JOIN [Order] ON Hour.Order_Id = [Order].Id
		LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
        WHERE
        (Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102)
        AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))
    )

    SELECT 
    Records.Id,
    Records.Type,
    User_Id,
	Work_Id,
    State,
    Comments,
    Records.Start_Date,
    Records.End_Date,
    Amount,
    Break_Hr,
    Records.Created_At,
    Records.Updated_At,
    Not_Approved_Comment,
    Records.Parent_Id,
    Records.ExternalSystem_Id,
    Records.AbsenceType_Id,
	Records.Invoice_Id,
	Records.To_Invoice,
	Records.Order_Id,
	Records.OrderNumber,
    Records.OrderName,
    Records.OrderDescription,
	Records.SharePoint_Id as SharePoint_Id,
	Records.Responsible_Id,
	Records.Participant, 
	Records.ProjectLead_Id,
	Records.Status,
    WorkType.Name AS WorkTypeName,
	WorkType.Number as WorkTypeNumber,
	WorkType.IsOvertime,
    AbsenceType.Name AS AbsenceTypeName,
    [dbo].[User].Name AS EmployeeName,
	Customer.Name AS CustomerName,
    Customer.Id AS CustomerId,
    CASE 
        WHEN State = 'not_delivered' THEN 'Ikke levert'
        WHEN State = 'delivered' THEN 'levert'
        WHEN State = 'not_approved' THEN 'Ikke godkjent'
        WHEN State = 'approved' THEN 'Godkjent'
    END AS State_Name
    From
    Records
    LEFT JOIN [Order] ON Records.Order_Id = [Order].Id
	LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
    LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id
    LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id
    LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id
    WHERE
        
    TypeFilter = @type
    AND StateFilter = @state
    AND (EmployeeFilter IN (SELECT * FROM [dbo].SplitString(@employees, ','))) 
	AND (OrderFilter IN (SELECT * FROM [dbo].SplitString(@orders, ','))) 
	AND (CustomerFilter IN (SELECT * FROM [dbo].SplitString(@customers, ','))) 
	Order by Records.Start_Date
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetHoursWithFiltersInDetails]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Author,,Name>
-- Create date: <Create Date,,>
-- Description:    <Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetHoursWithFiltersInDetails]
    -- Add the parameters for the stored procedure here
    @type varchar(15),
    @state varchar(20),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @orders varchar(MAX),
    @employees varchar(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT 
        Hour.Id,
        Hour.Type,
        Hour.Order_Id,
        Hour.User_Id,
        Hour.Work_Id,
        Hour.State,
        Hour.Comments,
        Hour.Start_Date,
        Hour.End_Date,
        Hour.Amount,
        Hour.Break_Hr,
        Hour.Created_At,
        Hour.Updated_At,
        Hour.Not_Approved_Comment,
        Hour.Parent_Id,
        Hour.ExternalSystem_Id,
        Hour.AbsenceType_Id,
		Hour.Invoice_Id,
		Hour.To_Invoice,
        IIF(@type = '', @type, Hour.Type) AS TypeFilter,
        IIF(@state = '', @state, Hour.State) AS StateFilter,
        IIF(@orders = '', 0, Hour.Order_Id) AS OrderFilter,
        IIF(@employees = '', 0, Hour.User_Id) AS EmployeeFilter
        FROM Hour
        WHERE
        (Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102)
        AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))
    )

    SELECT 
    Records.Id,
    Records.Type,
    User_Id,
	Work_Id,
    State,
    Comments,
    Records.Start_Date,
    Records.End_Date,
    Amount,
    Break_Hr,
    Records.Created_At,
    Records.Updated_At,
    Not_Approved_Comment,
    Records.Parent_Id,
    Records.ExternalSystem_Id,
    Records.AbsenceType_Id,
	Records.Invoice_Id,
	To_Invoice,
    [Order].Id AS Order_Id,
	[Order].Number AS OrderNumber,
    [Order].Name AS OrderName,
	[Order].Description AS OrderDescription,
    WorkType.Name AS WorkTypeName,
	WorkType.Number as WorkTypeNumber,
	WorkType.IsOvertime,
    AbsenceType.Name AS AbsenceTypeName,
    [dbo].[User].Name AS EmployeeName,
	Customer.Name AS CustomerName,
    Customer.Id AS CustomerId,

    CASE 
        WHEN State = 'not_delivered' THEN 'Ikke levert'
        WHEN State = 'delivered' THEN 'levert'
        WHEN State = 'not_approved' THEN 'Ikke godkjent'
        WHEN State = 'approved' THEN 'Godkjent'
    END AS State_Name
    From
    Records
    LEFT JOIN [Order] ON Records.Order_Id = [Order].Id
	LEFT JOIN [Customer] ON Customer.Id = [Order].CustomerId
    LEFT JOIN AbsenceType ON Records.AbsenceType_Id = AbsenceType.Id
    LEFT JOIN WorkType ON Records.Work_Id = WorkType.Id
    LEFT JOIN [dbo].[User] ON Records.User_Id = [dbo].[User].Id
    WHERE
    TypeFilter = @type
    AND StateFilter = @state
    AND (EmployeeFilter IN (SELECT * FROM [dbo].SplitString(@employees, ','))) 
	AND (OrderFilter IN (SELECT * FROM [dbo].SplitString(@orders, ',')))
	Order by Records.Start_Date
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetInvoiceEHFResult]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:        <Author,,Name>
-- Create date: <Create Date,,>
-- Description:    <Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetInvoiceEHFResult]
    -- Add the parameters for the stored procedure here
    @invoice_id int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

 

    -- Insert statements for procedure here
    SELECT Invoice.Id, Invoice.Customer_Id, Invoice.Number, Invoice.Invoice_Date, Invoice.Your_Reference, Invoice.Your_Contact, 
	Invoice.Due_Date, Invoice.Due_Date, Invoice.Completed_Date, Invoice.Payment_Term, Invoice.Total_Sum, Invoice.Rounding_Value,
    Customer.Name as CompanyName, 
	(Select TOP(1) CustomerAddress.Address1 FROM CustomerAddress Where CustomerAddress.Customer_Id = Customer.Id) As Address, 
	Customer.Phone, Customer.Email, 
	(Select TOP(1) CustomerAddress.City FROM CustomerAddress Where CustomerAddress.Customer_Id = Customer.Id) As City, 
	(Select TOP(1) CustomerAddress.PostCode FROM CustomerAddress Where CustomerAddress.Customer_Id = Customer.Id) As Post, 
	Customer.Custom_Number, Customer.OrganizationNumber As Customer_Number, 
	Customer.OrganizationNumber as CustomerVAT,
	[Order].Number As Order_Number,
	Parent_Invoice.Number AS Ref_Invoice_Number
    FROM Invoice 
	LEFT JOIN Customer ON Customer.Id = Invoice.Customer_Id 
	LEFT JOIN Invoice AS Parent_Invoice ON Parent_Invoice.Id = Invoice.Invoice_Ref
	LEFT JOIN [Order] ON [Order].Id = Invoice.Order_Id
    WHERE Invoice.Id = @invoice_id
    
    SELECT InvoiceItem.Id as InvoiceItem_Id, InvoiceItem.Product_Id, InvoiceItem.Qty, InvoiceItem.Price, InvoiceItem.Vat, InvoiceItem.Sum_Ex_Vat, 
    ProductUnit.Name as UnitName, InvoiceItem.Description as ProductDescription, InvoiceItem.Comments, 
	IIF(InvoiceItem.Number is null, Product.Number, InvoiceItem.Number) as Number,
	InvoiceItem.Product_Id as Product_Id FROM InvoiceItem
	LEFT JOIN Product ON InvoiceItem.Product_Id = Product.Id 
    LEFT JOIN ProductUnit ON ProductUnit.Id = InvoiceItem.Unit_Id
    WHERE InvoiceItem.Invoice_Id = @invoice_id AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)

 

    SELECT ROUND(SUM(InvoiceItem.Sum_Ex_Vat), 2) as Invoice_Sum_Ex_Total FROM InvoiceItem WHERE InvoiceItem.Invoice_Id = @invoice_id 
					AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)
    SELECT ROUND(SUM(InvoiceItem.Sum_Ex_Vat * InvoiceItem.Vat / 100), 2) as Invoice_MVA FROM InvoiceItem WHERE InvoiceItem.Invoice_Id = @invoice_id
					AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)

 

    SELECT * FROM [dbo].[CommonSetting]
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetMyOrders]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetMyOrders]
	-- Add the parameters for the stored procedure here
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
    -- Insert statements for procedure here
	WITH Records AS (
		SELECT 
	DISTINCT
	[Order].Id,
	[Order].CustomerId,
	[Order].Number,
	[Order].Name,
	[Order].StartDate,
	[Order].EndDate,
	[Order].Category_Id,
	[Order].Status,
	[Order].Type_Id,
	[Order].Responsible_Id,
	[Order].Description,
	[Order].Updated_On,
	[Order].Updated_By,
	[Order].SharePoint_Id,
	[Order].SharePoint_Link,
	[Order].Heading,
	[Order].Participant,
	[Order].Tasks_Performed,
	[Order].ProjectLead_Id,
	CP.Name AS CustomerName,
	Responsible_Status,
	(Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	WHERE
	@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
	OR
	[Order].Responsible_Id = @user_id
	OR
	[Order].ProjectLead_Id = @user_id
	)

	SELECT
	Records.Id,
	Records.CustomerId,
	Records.Number,
	Records.Name,
	Records.StartDate,
	Records.EndDate,
	Records.Category_Id,
	Records.Status,
	Records.Type_Id,
	Records.Responsible_Id,
	Records.Description,
	Records.Updated_On,
	Records.Updated_By,
	Records.SharePoint_Id,
	Records.SharePoint_Link,
	Records.Heading,
	Records.Participant,
	Records.Tasks_Performed,
	Records.ProjectLead_Id,
	Records.CustomerName
	FROM 
	Records
	WHERE 
	(
	( Records.Participant_State != 3 AND Records.Participant_State != 4 AND Records.Participant_State != 5)
	OR
	( 
		( (select JSON_VALUE (Records.Responsible_Status, '$.state') ) != 3
			AND (select JSON_VALUE (Records.Responsible_Status, '$.state') ) != 4
			AND (select JSON_VALUE (Records.Responsible_Status, '$.state') ) != 5
		)
	)
	)
	AND
	(
	Records.Status != 3 AND Records.Status != 4 AND Records.Status != 5
	)
	
END;
GO
/****** Object:  StoredProcedure [dbo].[P_GetMyOrdersIncludingCompletedOrders]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetMyOrdersIncludingCompletedOrders]
	-- Add the parameters for the stored procedure here
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS (
		SELECT 
	DISTINCT
	[Order].Id,
	[Order].CustomerId,
	[Order].Number,
	[Order].Name,
	[Order].StartDate,
	[Order].EndDate,
	[Order].Category_Id,
	[Order].Status,
	[Order].Type_Id,
	[Order].Responsible_Id,
	[Order].Description,
	[Order].Updated_On,
	[Order].Updated_By,
	[Order].SharePoint_Id,
	[Order].SharePoint_Link,
	[Order].Heading,
	[Order].Participant,
	[Order].Tasks_Performed,
	[Order].ProjectLead_Id,
	CP.Name AS CustomerName,
	Responsible_Status,
	(Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	WHERE
	(
		@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
		OR
		[Order].Responsible_Id = @user_id
		OR
		[Order].ProjectLead_Id = @user_id
	)
	AND
	[Order].Status != 1
	)

	SELECT
	Records.Id,
	Records.CustomerId,
	Records.Number,
	Records.Name,
	Records.StartDate,
	Records.EndDate,
	Records.Category_Id,
	Records.Status,
	Records.Type_Id,
	Records.Responsible_Id,
	Records.Description,
	Records.Updated_On,
	Records.Updated_By,
	Records.SharePoint_Id,
	Records.SharePoint_Link,
	Records.Heading,
	Records.Participant,
	Records.Tasks_Performed,
	Records.ProjectLead_Id,
	Records.CustomerName,
	IIF(Records.Participant_State = 3 OR Records.Participant_State = 4 OR Records.Participant_State = 5, 1, 
		IIF((select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 3
			OR (select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 4
			OR (select JSON_VALUE (Records.Responsible_Status, '$.state') ) = 5, 1,
			IIF(Records.Status = 3 OR Records.Status = 4 OR Records.Status = 5, 1, 0))) AS IsCompleted
	FROM 
	Records
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetMyOrdersWithGlobalState]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetMyOrdersWithGlobalState]
	-- Add the parameters for the stored procedure here
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS (
		SELECT 
	DISTINCT
	[Order].Id,
	[Order].CustomerId,
	[Order].Number,
	[Order].Name,
	[Order].StartDate,
	[Order].EndDate,
	[Order].Category_Id,
	[Order].Status,
	[Order].Type_Id,
	[Order].Responsible_Id,
	[Order].Description,
	[Order].Updated_On,
	[Order].Updated_By,
	[Order].SharePoint_Id,
	[Order].SharePoint_Link,
	[Order].Heading,
	[Order].Participant,
	[Order].Tasks_Performed,
	[Order].ProjectLead_Id,
	CP.Name AS CustomerName,
	Responsible_Status,
	(Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	WHERE
	@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
	OR
	[Order].Responsible_Id = @user_id
	OR
	[Order].ProjectLead_Id = @user_id
	)

	SELECT
	Records.Id,
	Records.CustomerId,
	Records.Number,
	Records.Name,
	Records.StartDate,
	Records.EndDate,
	Records.Category_Id,
	Records.Status,
	Records.Type_Id,
	Records.Responsible_Id,
	Records.Description,
	Records.Updated_On,
	Records.Updated_By,
	Records.SharePoint_Id,
	Records.SharePoint_Link,
	Records.Heading,
	Records.Participant,
	Records.Tasks_Performed,
	Records.ProjectLead_Id,
	Records.CustomerName
	FROM 
	Records
	WHERE 
	
	Records.Status != 3 AND Records.Status != 4 AND Records.Status != 5
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrderEquipmentPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrderEquipmentPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	Equipment.Machine,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 AND [Order].StartDate >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit
	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id)
	)
	SELECT
		COUNT(*) as Total
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrderOverview]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrderOverview]
	-- Add the parameters for the stored procedure here
	@order_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	OrderOverview.Id,
	OrderOverview.Order_Id,
	OrderOverview.Entry_Type,
	OrderOverview.Entry_Id,
	OrderOverview.Number,
	OrderOverview.Description,
	OrderOverview.Qty,
	OrderOverview.To_Invoice,
	OrderOverview.Net_Price,
	OrderOverview.Base_Price,
	OrderOverview.Unit_Id,
	OrderOverview.Discount,
	OrderOverview.Vat,
	OrderOverview.Sum_Ex_Vat,
	OrderOverview.Price,
	OrderOverview.Cost,
	OrderOverview.DB,
	OrderOverview.DG,
	OrderOverview.Invoice_Id,
	OrderOverview.Is_Excluded,
	OrderOverview.Order_Index,
	OrderOverview.Comments,
	OrderOverview.Is_Parent_Row,
	OrderOverview.Parent_Row,
	OrderOverview.Is_Akonto,
	OrderOverview.Entered_Qty,
	OrderOverview.Is_Hour_Or_UsedProduct,
	OrderOverview.Color,
	Invoice.Number as Invoiced,
	OrderOverview.Created_By,
	OrderOverview.Created_On,
	OrderOverview.Modified_By,
	OrderOverview.Modified_On,
	OrderOverview.Invoice_Item_Id,
	OrderOverview.Product_Id,
	OrderOverview.Is_Rate,
	OrderOverview.IsTaxRow,
	OrderOverview.RelatedTaxProductRowId,
	CreatedUser.Initial as CreatedByInitial,
	ModifiedUser.Initial as ModifiedByInitial,
	ProductUnit.Name UnitName
	FROM OrderOverview 
	LEFT JOIN Invoice ON OrderOverview.Invoice_Id = Invoice.Id
	LEFT JOIN [User] CreatedUser ON CreatedUser.Id = OrderOverview.Created_By
	LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = OrderOverview.Modified_By
	LEFT JOIN ProductUnit ON OrderOverview.Unit_Id = ProductUnit.Id
	where OrderOverview.Order_Id = @order_id order by OrderOverview.Order_Index asc
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrderPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:	<Pagination Count for Orders>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrderPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@customerid int,
	@responsibleid varchar(max),
	@projectleadid int,
	@typeid int,
	@status varchar(MAX)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
			[Order].Id,
			Number,
			[Order].Name,
			Type_Id,
			StartDate,
			CP.Name AS CustomerName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
			US.Initial AS ResponsibleName,
			OT.Name AS Type,
			Status,
			Heading,
			[Order].Description,
			Tasks_Performed,
			Participant,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
			 IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
			IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, Status) AS StatusFilter
			FROM [Order]
			LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
			LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
			LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
	)
	SELECT
		COUNT(*) as Total
	FROM Records
	WHERE
	CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
	AND ( (ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ',')))
			OR 
		  (ParticipantCount > 0)
		)
	AND TypeFilter = @typeid
	AND 
		(
		Id LIKE '%'+@search+'%'
		OR Number LIKE '%'+@search+'%'
		OR Name LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
		OR CustomerName LIKE '%'+@search+'%'
		OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
		OR Type LIKE '%'+@search+'%'
		OR Status LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
		OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN 
					(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
		
		)
		AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))) 
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrderPaginationTotalCountForPWA]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:	<Pagination Count for Orders>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrderPaginationTotalCountForPWA]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@customerid int,
	@responsibleid varchar(max),
	@projectleadid int,
	@typeid int,
	@status varchar(MAX),
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT 
			[Order].Id,
			Number,
			[Order].Name,
			Type_Id,
			StartDate,
			CP.Name AS CustomerName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
			US.Initial AS ResponsibleName,
			OT.Name AS Type,
			Status,
			Heading,
			[Order].Description,
			Tasks_Performed,
			Participant,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
			IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
			IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, Status) AS StatusFilter,
			IIF(@status = '', 0, (select JSON_VALUE (Responsible_Status, '$.state'))) AS Responsible_StatusFilter,
			IIF(@status = '', 0, (Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id)) AS Participant_StatusFilter
            
			FROM [Order]
			LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
			LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] P ON P.Id = Participant
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
			LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
			WHERE
			@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
			OR
			[Order].Responsible_Id = @user_id
			OR
			[Order].ProjectLead_Id = @user_id
	)
	SELECT
		COUNT(*) as Total
	FROM Records
	WHERE
	CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
	AND ( (ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ',')))
			OR 
		  (ParticipantCount > 0)
		)
	AND TypeFilter = @typeid
	AND 
		(
		Id LIKE '%'+@search+'%'
		OR Number LIKE '%'+@search+'%'
		OR Name LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
		OR CustomerName LIKE '%'+@search+'%'
		OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
		OR Type LIKE '%'+@search+'%'
		OR Status LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
		OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN 
					(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
		
		)
		AND (Responsible_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))
			OR Participant_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))
		AND StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrders]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrders]
	-- Add the parameters for the stored procedure here
	@status int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	[Order].Id,
	[Order].CustomerId,
	[Order].Number,
	[Order].Name,
	[Order].StartDate,
	[Order].EndDate,
	[Order].Category_Id,
	[Order].Status,
	[Order].Type_Id,
	[Order].Responsible_Id,
	[Order].Description,
	[Order].Updated_On,
	[Order].Updated_By,
	[Order].SharePoint_Id,
	[Order].SharePoint_Link,
	[Order].Heading,
	[Order].Participant,
	[Order].ProjectLead_Id,
	[Order].Tasks_Performed,
	CP.Name AS CustomerName
	FROM [Order]
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
	Where
	[Order].Status = @status
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetOrdersInEquipment]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Subash C (subashdbc@gmail.com)>
-- ALTER date: <17.07.2020>
-- Description:	<Get Orders which is related to an equipment>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetOrdersInEquipment]
	-- Add the parameters for the stored procedure here
	@term varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	if exists (SELECT 
			[Order].Id,
			Number,
			[Order].Name,
			StartDate,
			Customer.Name as CustomerName,
			[Order].Description,
			Status
		From [dbo].[Order]
		LEFT JOIN Customer ON Customer.Id = CustomerId
		AND
		(
			[Order].Name LIKE '%'+@term+'%'
			OR Number LIKE '%'+@term+'%'
			OR CONVERT(VARCHAR(25), StartDate, 126) LIKE '%'+@term+'%'
			OR Customer.Name LIKE '%'+@term+'%'
			OR [Order].Description LIKE '%'+@term+'%'
			OR Status LIKE '%'+@term+'%'
		)
	)
		SELECT 
			[Order].Id,
			Number,
			[Order].Name,
			StartDate,
			Customer.Name as CustomerName,
			[Order].Description,
			Status
		From [dbo].[Order]
		LEFT JOIN Customer ON Customer.Id = CustomerId
		AND
		(
			[Order].Name LIKE '%'+@term+'%'
			OR Number LIKE '%'+@term+'%'
			OR CONVERT(VARCHAR(25), StartDate, 126) LIKE '%'+@term+'%'
			OR Customer.Name LIKE '%'+@term+'%'
			OR [Order].Description LIKE '%'+@term+'%'
			OR Status LIKE '%'+@term+'%'
		)
	else SELECT 
		Equipment.Id as EquipmentId,
		OrderData.*,
		Customer.Name as CustomerName,
		UserData.Name as ResponsibleName,
		OT.Name as TypeName
	FROM Equipment
	LEFT JOIN OrderEquipment AS OrderEquipmentData ON OrderEquipmentData.Equipment_Id = Equipment.Id
	LEFT JOIN [dbo].[Order] AS OrderData ON OrderData.Id = OrderEquipmentData.Order_Id
	LEFT JOIN Customer ON Customer.Id = OrderData.CustomerId
	LEFT JOIN [dbo].[User] AS UserData ON UserData.Id = OrderData.Responsible_Id
	LEFT JOIN [dbo].[OrderType] OT ON OT.Id = OrderData.Type_Id
	WHERE Equipment.Barcode = @term OR Equipment.Number = @term OR Equipment.Serial_Number = @term
END
GO
/****** Object:  StoredProcedure [dbo].[P_GetProductPaginationTotalCount]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:	<Pagination Count for Products>
-- =============================================
CREATE PROCEDURE [dbo].[P_GetProductPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@typeid int,
	@groupid int,
	@supplierid int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	WITH Records AS
	(
		SELECT
			[Product].Id,
			Number,
			[Product].Name,
			Barcode,
			SalePrice,
			NetPrice,
			PG.Name AS GroupName,
			PT.Name AS TypeName,
			ProductUnit.Name AS UnitName,
			Product.Description,
			[Product].IsActive,
			LEFT(Customer.Name, 50) As Supplier_Name,
			IIF(@typeid = 0, @typeid, TypeId) AS TypeFilter,
			IIF(@groupid = 0, @groupid, Group_Id) AS GroupFilter,
			IIF(@supplierid = 0, @supplierid, Supplier_Id) AS SupplierFilter
			FROM [Product]
			LEFT JOIN [dbo].[ProductGroup] PG ON PG.Id = Group_Id
			LEFT JOIN [dbo].[ProductType] PT ON PT.Id = TypeId
			LEFT JOIN [dbo].[Customer] ON [dbo].[Customer].Id = Supplier_Id
			LEFT JOIN [dbo].[ProductUnit] ON [dbo].[ProductUnit].Id = UnitId
	)
	SELECT
		COUNT(*) as Total
	FROM Records
	WHERE
	TypeFilter = @typeid
	AND GroupFilter = @groupid
	AND SupplierFilter = @supplierid
	AND 
		(
		Id LIKE '%'+@search+'%'
		OR Number LIKE '%'+@search+'%'
		OR Name LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR SalePrice LIKE '%'+@search+'%'
		OR NetPrice LIKE '%'+@search+'%'
		OR GroupName LIKE '%'+@search+'%'
		OR TypeName LIKE '%'+@search+'%'
		OR UnitName LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Supplier_Name LIKE '%'+@search+'%'
		)
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateBuildings]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateBuildings]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	Building.Id,
	Building.Short_Name,
	Building.Address,
	Building.City,
	Building.Zip,
	Building.Hours_Per_Visit,
	Building.Visits_Qty_Year,
	IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 'multiple', 
		(Select Customer.Name FROM Customer Where Customer.Id = 
				(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id))
				) AS Customer_Name,
	IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 0, 
		(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id)
				) AS CustomerId
	From Building
	)
	Select
	Id,
	Short_Name,
	Address,
	City,
	Zip,
	Hours_Per_Visit,
	Visits_Qty_Year,
	Customer_Name,
	CustomerId
	FROM Records
	WHERE
        (
        Short_Name LIKE '%'+@search+'%'
        OR Address LIKE '%'+@search+'%'
        OR City LIKE '%'+@search+'%'
		OR Zip LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Visits_Qty_Year LIKE '%'+@search+'%'
        OR Customer_Name LIKE '%'+@search+'%'
        )
    ORDER BY
    CASE WHEN @sortcolumn = 'short_name' AND @order = 0 THEN Short_Name END ASC,
    CASE WHEN @sortcolumn = 'short_name' AND @order = 1 THEN Short_Name END DESC,
    CASE WHEN @sortcolumn = 'address' AND @order = 0 THEN Address END ASC,
    CASE WHEN @sortcolumn = 'address' AND @order = 1 THEN Address END DESC,
    CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN City END ASC,
    CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN City END DESC,
	CASE WHEN @sortcolumn = 'zip' AND @order = 0 THEN Zip END ASC,
    CASE WHEN @sortcolumn = 'zip' AND @order = 1 THEN Zip END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 0 THEN Visits_Qty_Year END ASC,
    CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 1 THEN Visits_Qty_Year END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateCustomerEquipments]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateCustomerEquipments]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@customer_id int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	 Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 AND [Order].StartDate >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit

	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Customer_Id =  @customer_id
	)
	SELECT
		Id,
		Number,
		Agreement_Number,
		Barcode,
		Serial_Number,
		Refrigerant_Volume,
		Install_Date,
		Warrenty_Due,
		Hours_Per_Visit,
		Building_Name,
		Building_Id,
		SharePoint_Id,
    SharePoint_Link,
		Fabricate_Name,
		Model_Name,
		Checklist_Id,
		Machine,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
	ORDER BY 
	CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
	CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateEquipments]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Author,,Name>
-- Create date: <Create Date,,>
-- Description:    <Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@fromdate varchar(50),
    @tilldate varchar(50),
	@buildingid int,
	@plannedfilter int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

 

    -- Insert statements for procedure here
    WITH EquipmentRecords AS
    (
    SELECT 
    Equipment.Id,
    Equipment.Number,
    Equipment.Agreement_Number,
    Equipment.Barcode,
    Equipment.Serial_Number,
    Equipment.Refrigerant_Volume,
    Equipment.Install_Date,
    Equipment.Warrenty_Due,
    Equipment.Hours_Per_Visit,
    Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
	Refrigerant.Name as Refrigerant_Name,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] 
		Where [Order].StartDate < CONVERT(DATETIME, @fromdate, 102) 
				AND  [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id) 
						Order By [Order].StartDate desc) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] 
			Where [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) 
					AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 
					AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
					Order By [Order].StartDate asc)  AS Next_Visit,
	IIF(@buildingid = 0, @buildingid, Equipment.Building_Id) AS BuildingFilter
	FROM Equipment
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id
	),
	Records AS (
		Select
		Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        Hours_Per_Visit,
        Building_Name,
        Building_Id,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
		Checklist_Id,
		Machine,
		Refrigerant_Name,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), Next_Visit) AS Planned_VisitFilter,
		Next_Visit,
		BuildingFilter,
	IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
			IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
										AND [Order].StartDate > DATEADD(month, (12/(select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, '1950-01-01 00:00:00'), null, Next_Visit)))
										> 0, 0, 1)) AS UnplannedCount,

    IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 
		IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
			IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
			)
			) AS PlannedIn3MonthsCount
		
		FROM EquipmentRecords
	
	)
	
    SELECT
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        Hours_Per_Visit,
        Building_Name,
        Building_Id,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
		Checklist_Id,
		Machine,
		Refrigerant_Name,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit,
		UnplannedCount,
		PlannedIn3MonthsCount
    FROM Records
    WHERE
	Planned_VisitFilter >= CONVERT(DATETIME, @fromdate, 102) AND Planned_VisitFilter <= CONVERT(DATETIME, @tilldate, 102)
	AND
	BuildingFilter = @buildingid
	
	AND (
        Number LIKE '%'+@search+'%'
        OR Agreement_Number LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR Serial_Number LIKE '%'+@search+'%'
        OR Refrigerant_Volume LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
        OR Warrenty_Due LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
        OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
        OR Fabricate_Name LIKE '%'+@search+'%'
        OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
		OR Refrigerant_Name LIKE '%'+@search+'%'
		)
	AND (
		@plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0 
						      WHEN @plannedfilter = 1 THEN UnplannedCount
							  WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
		                      END
	)
    ORDER BY 
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateOrderEquipments]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateOrderEquipments]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@order_id int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	 Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 AND [Order].StartDate >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit
	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id)
	)
	SELECT
		Id,
		Number,
		Agreement_Number,
		Barcode,
		Serial_Number,
		Refrigerant_Volume,
		Install_Date,
		Warrenty_Due,
		Hours_Per_Visit,
		Building_Name,
		Building_Id,
		Fabricate_Name,
		Model_Name,
		SharePoint_Id,
    SharePoint_Link,
	Checklist_Id,
	Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit,
		Machine
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
	ORDER BY 
	CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
	CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateOrders]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:    <Pagination for Orders>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateOrders]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @customerid int,
    @responsibleid  varchar(max),
	@projectleadid int,
    @typeid int,
	@status varchar(MAX)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
            [Order].Type_Id,
            StartDate,
			CustomerId,
            CP.Name AS CustomerName,
            US.Initial AS ResponsibleName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
            [Order].Responsible_Id,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Description,
			Tasks_Performed,
            OT.Name AS Type,
            Status,
			Participant,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = [Order].Id) FOR JSON AUTO
			) AS Buildings,
            IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
             IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
            IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, Status) AS StatusFilter
            FROM [Order]
            LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
            LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
            LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
    )
    SELECT
        Id,
        Number,
        Name,
        Type_Id,
		CustomerId,
        CustomerName,
        ResponsibleName,
		ProjectLead_Name,
		ProjectLead_Id,
        Responsible_Id,
        SharePoint_Id,
		Heading,
        StartDate,
        Type,
        Status,
		Description,
		Buildings,
		Tasks_Performed,
		Participant,
		Participant_Name
    FROM Records
    WHERE
    CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
   AND ( (ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ',')))
			OR 
		  (ParticipantCount > 0)
		)
    AND TypeFilter = @typeid
    AND
        (
        Number LIKE '%'+@search+'%'
        OR Name LIKE '%'+@search+'%'
        OR CustomerName LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
        OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
        OR Type LIKE '%'+@search+'%'
        OR Status LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
        OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
        )
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))) 
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC,
	CASE WHEN @sortcolumn = 'participant_name' AND @order = 0 THEN Participant_Name END ASC,
    CASE WHEN @sortcolumn = 'participant_name' AND @order = 1 THEN Participant_Name END DESC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,
    CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
    CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
    CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'heading' AND @order = 0 THEN Heading END ASC,
    CASE WHEN @sortcolumn = 'heading' AND @order = 1 THEN Heading END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 0 THEN Tasks_Performed END ASC,
    CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 1 THEN Tasks_Performed END DESC,
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateOrdersForPWA]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:    <Pagination for Orders>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateOrdersForPWA]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @customerid int,
    @responsibleid varchar(max),
	@projectleadid int,
    @typeid int,
	@status varchar(MAX),
	@user_id int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
            [Order].Type_Id,
            StartDate,
            CP.Name AS CustomerName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
            US.Initial AS ResponsibleName,
            [Order].Responsible_Id,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Description,
			Tasks_Performed,
            OT.Name AS Type,
            Status,
			Participant,
			IIF([Order].Status = 1, 2, 
					IIF([Order].Responsible_Id = @user_id, 1, 
							IIF([Order].ProjectLead_Id = @user_id, 1,
								IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)))
							) AS Is_My_Order_Or_UnAssigned,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = [Order].Id) FOR JSON AUTO
			) AS Buildings,
            IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
            IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
            IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, Status) AS StatusFilter,
			IIF(@status = '', 0, (select JSON_VALUE (Responsible_Status, '$.state'))) AS Responsible_StatusFilter,
			IIF(@status = '', 0, (Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id)) AS Participant_StatusFilter
            FROM [Order]
            LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
            LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
            LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
			WHERE
			@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
			OR
			[Order].Responsible_Id = @user_id
			OR
			[Order].ProjectLead_Id = @user_id
    )
    SELECT
        Id,
        Number,
        Name,
        Type_Id,
        CustomerName,
		ProjectLead_Name,
		ProjectLead_Id,
        ResponsibleName,
        Responsible_Id,
        SharePoint_Id,
		Heading,
        StartDate,
        Type,
        Status,
		Description,
		Buildings,
		Tasks_Performed,
		Participant,
		Participant_Name,
		Is_My_Order_Or_UnAssigned
    FROM Records
    WHERE
    CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
    AND ( (ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ',')))
			OR 
		  (ParticipantCount > 0)
		)
    AND TypeFilter = @typeid
    AND
        (
        Number LIKE '%'+@search+'%'
        OR Name LIKE '%'+@search+'%'
        OR CustomerName LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
        OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
        OR Type LIKE '%'+@search+'%'
        OR Status LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
        OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
        )
	AND (Responsible_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))
			OR Participant_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))
	AND StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC,
	CASE WHEN @sortcolumn = 'participant_name' AND @order = 0 THEN Participant_Name END ASC,
    CASE WHEN @sortcolumn = 'participant_name' AND @order = 1 THEN Participant_Name END DESC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,
    CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
    CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
    CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'heading' AND @order = 0 THEN Heading END ASC,
    CASE WHEN @sortcolumn = 'heading' AND @order = 1 THEN Heading END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 0 THEN Tasks_Performed END ASC,
    CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 1 THEN Tasks_Performed END DESC,
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateProducts]    Script Date: 11.06.2021 03.33.18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        <Subash C (subashdbc@gmail.com)>
-- Create date: <17.07.2020>
-- Description:    <Pagination for Products>
-- =============================================
CREATE PROCEDURE [dbo].[P_PaginateProducts]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @typeid int,
    @groupid int,
    @supplierid int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT
            [Product].Id,
            Number,
            [Product].Name,
            Barcode,
            SalePrice,
            NetPrice,
            PG.Name AS GroupName,
            PT.Name AS TypeName,
            ProductUnit.Name AS UnitName,
            Product.Description,
            [Product].IsActive,
			Supplier_Id,
			Is_Rate,
            LEFT(Customer.Name, 50) As Supplier_Name,
            IIF(@typeid = 0, @typeid, TypeId) AS TypeFilter,
            IIF(@groupid = 0, @groupid, Group_Id) AS GroupFilter,
            IIF(@supplierid = 0, @supplierid, Supplier_Id) AS SupplierFilter
            FROM [Product]
            LEFT JOIN [dbo].[ProductGroup] PG ON PG.Id = Group_Id
            LEFT JOIN [dbo].[ProductType] PT ON PT.Id = TypeId
            LEFT JOIN [dbo].[Customer] ON [dbo].[Customer].Id = Supplier_Id
            LEFT JOIN [dbo].[ProductUnit] ON [dbo].[ProductUnit].Id = UnitId
    )
    SELECT
        Id,
        Number,
        Name,
        Barcode,
        SalePrice,
        NetPrice,
        GroupName,
        TypeName,
        UnitName,
        Description,
        IsActive,
		Supplier_Id,
        Supplier_Name,
		Is_Rate
    FROM Records
    WHERE
    TypeFilter = @typeid
    AND GroupFilter = @groupid
    AND SupplierFilter = @supplierid
    AND
        (
        Id LIKE '%'+@search+'%'
        OR Number LIKE '%'+@search+'%'
        OR Name LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR SalePrice LIKE '%'+@search+'%'
        OR NetPrice LIKE '%'+@search+'%'
        OR GroupName LIKE '%'+@search+'%'
        OR TypeName LIKE '%'+@search+'%'
        OR UnitName LIKE '%'+@search+'%'
        OR Description LIKE '%'+@search+'%'
        OR Supplier_Name LIKE '%'+@search+'%'
        )
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
    CASE WHEN @sortcolumn = 'saleprice' AND @order = 0 THEN SalePrice END ASC,
    CASE WHEN @sortcolumn = 'saleprice' AND @order = 1 THEN SalePrice END DESC,
    CASE WHEN @sortcolumn = 'netprice' AND @order = 0 THEN NetPrice END ASC,
    CASE WHEN @sortcolumn = 'netprice' AND @order = 1 THEN NetPrice END DESC,
    CASE WHEN @sortcolumn = 'groupname' AND @order = 0 THEN GroupName END ASC,
    CASE WHEN @sortcolumn = 'groupname' AND @order = 1 THEN GroupName END DESC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC,
    CASE WHEN @sortcolumn = 'isactive' AND @order = 0 THEN IsActive END ASC,
    CASE WHEN @sortcolumn = 'isactive' AND @order = 1 THEN IsActive END DESC,
    CASE WHEN @sortcolumn = 'supplier_name' AND @order = 0 THEN Supplier_Name END ASC,
    CASE WHEN @sortcolumn = 'supplier_name' AND @order = 1 THEN Supplier_Name END DESC,
    CASE WHEN @sortcolumn = 'unitname' AND @order = 0 THEN UnitName END ASC,
    CASE WHEN @sortcolumn = 'unitname' AND @order = 1 THEN UnitName END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
GO

USE [Urdal]
GO

/****** Object:  Table [dbo].[Offer]    Script Date: 23-03-2022 14:18:09 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Offer](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Number] [int] NULL,
	[Name] [varchar](255) NOT NULL,
	[Your_Reference] [varchar](255) NOT NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
	[Status] [int] NULL,
	[Description] [varchar](max) NULL,
	[Customer_Id] [int] NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Created_On] [datetime] NULL,
	[Created_By] [int] NULL
 
 CONSTRAINT [PK_Offer] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UC_OfferNumber] UNIQUE NONCLUSTERED 
(
	[Number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
CREATE PROCEDURE [dbo].[P_PaginateOffers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @customerid int,  
	@status varchar(MAX)  
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
        SELECT  
            [Offer].Id,  
            [Offer].Number,  
            [Offer].Name,  
            StartDate,  
   Customer_Id,  
            CP.Name AS CustomerName,  
   [Offer].Description,  
            Status,  
            IIF(@customerid = 0, @customerid, Customer_Id) AS CustomerFilter,  
   IIF(@status = '', 0, Status) AS StatusFilter  
            FROM [Offer]  
            LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
        StartDate,  
        Status,  
  Description  
    FROM Records  
    WHERE  
    CustomerFilter = @customerid  
     
    AND  
        (  
        Number LIKE '%'+@search+'%'  
        OR Name LIKE '%'+@search+'%'  
        OR CustomerName LIKE '%'+@search+'%'  
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'  
        OR Status LIKE '%'+@search+'%'  
  OR Description LIKE '%'+@search+'%'  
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
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,  
    CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,  
 CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,  
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC  
    offset @offset rows  
    FETCH NEXT @limit rows only  
END
Go
-- =============================================  
CREATE PROCEDURE [dbo].[P_GetOfferPaginationTotalCount]  
 -- Add the parameters for the stored procedure here  
 @search varchar(255),  
 @customerid int,  
 @status varchar(MAX)  
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 WITH Records AS  
 (  
  SELECT   
   [Project].Id,  
   Number,  
   [Project].Name,  
   StartDate,  
   CP.Name AS CustomerName,  
   Status,  
   [Project].Description,  
   IIF(@customerid = 0, @customerid, Customer_Id) AS CustomerFilter,  
   IIF(@status = '', 0, Status) AS StatusFilter  
   FROM [Project]  
   LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
 )  
 SELECT  
  COUNT(*) as Total  
 FROM Records  
 WHERE  
 CustomerFilter = @customerid  
 
 AND   
  (  
  Id LIKE '%'+@search+'%'  
  OR Number LIKE '%'+@search+'%'  
  OR Name LIKE '%'+@search+'%'  
  OR CustomerName LIKE '%'+@search+'%'  
  OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'  
  OR Status LIKE '%'+@search+'%'  
  OR Description LIKE '%'+@search+'%'  
  )  
  AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))   
END

Go 

CREATE TABLE [dbo].[OfferOrderOverview](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Offer_Id] [int] NOT NULL,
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
	[Tripletex_Id] [varchar](100) NULL,
	[Tripletex_Url] [varchar](1000) NULL,
 CONSTRAINT [PK_OfferOrderOverview] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[OfferProduct](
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
 CONSTRAINT [PK_OfferProduct] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

Alter table [Offer]
Add
	SharePoint_Id varchar(100),
	SharePoint_Link varchar(1000)
Go
IF EXISTS (select * from dbo.sysobjects where id = object_id(N'[dbo].[P_GetOfferOfferOrderOverview]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[P_GetOfferOfferOrderOverview]
Go

-- =============================================    
-- Author:  <Author,,Name>    
-- Create date: <Create Date,,>    
-- Description: <Description,,>    
-- =============================================    
CREATE PROCEDURE [dbo].[P_GetOfferOfferOrderOverview]    
 -- Add the parameters for the stored procedure here    
 @Offer_Id int    
AS    
BEGIN    
 -- SET NOCOUNT ON added to prevent extra result sets from    
 -- interfering with SELECT statements.    
 SET NOCOUNT ON;    
    
    -- Insert statements for procedure here    
 SELECT     
 OfferOrderOverview.Id,    
 OfferOrderOverview.Offer_Id,    
 OfferOrderOverview.Entry_Type,    
 OfferOrderOverview.Entry_Id,    
 OfferOrderOverview.Number,    
 OfferOrderOverview.Description,    
 OfferOrderOverview.Qty,    
 OfferOrderOverview.To_Invoice,    
 OfferOrderOverview.Net_Price,    
 OfferOrderOverview.Base_Price,    
 OfferOrderOverview.Unit_Id,    
 OfferOrderOverview.Discount,    
 OfferOrderOverview.Vat,    
 OfferOrderOverview.Sum_Ex_Vat,    
 OfferOrderOverview.Price,    
 OfferOrderOverview.Cost,    
 OfferOrderOverview.DB,    
 OfferOrderOverview.DG,    
 OfferOrderOverview.Invoice_Id,    
 OfferOrderOverview.Is_Excluded,    
 OfferOrderOverview.Order_Index,    
 OfferOrderOverview.Comments,    
 OfferOrderOverview.Is_Parent_Row,    
 OfferOrderOverview.Parent_Row,    
 OfferOrderOverview.Is_Akonto,    
 OfferOrderOverview.Entered_Qty,    
 OfferOrderOverview.Is_Hour_Or_UsedProduct,    
 OfferOrderOverview.Color,    
 Invoice.Number as Invoiced,    
 OfferOrderOverview.Created_By,    
 OfferOrderOverview.Created_On,    
 OfferOrderOverview.Modified_By,    
 OfferOrderOverview.Modified_On,    
 OfferOrderOverview.Invoice_Item_Id,    
 OfferOrderOverview.Product_Id,    
 OfferOrderOverview.Is_Rate,    
 OfferOrderOverview.IsTaxRow,    
 OfferOrderOverview.RelatedTaxProductRowId,    
 CreatedUser.Initial as CreatedByInitial,    
 ModifiedUser.Initial as ModifiedByInitial,    
 ProductUnit.Name UnitName    
 FROM OfferOrderOverview     
 LEFT JOIN Invoice ON OfferOrderOverview.Invoice_Id = Invoice.Id    
 LEFT JOIN [User] CreatedUser ON CreatedUser.Id = OfferOrderOverview.Created_By    
 LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = OfferOrderOverview.Modified_By    
 LEFT JOIN ProductUnit ON OfferOrderOverview.Unit_Id = ProductUnit.Id    
 where OfferOrderOverview.Offer_Id = @Offer_Id order by OfferOrderOverview.Order_Index asc    
END 
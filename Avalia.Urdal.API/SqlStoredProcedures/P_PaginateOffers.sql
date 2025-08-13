CREATE OR ALTER PROCEDURE [dbo].[P_PaginateOffers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @customerid int,  
    @leadId int,  
    @typeId int,  
	@status varchar(MAX),
	@createdOnFrom datetime,
	@projectLeadIds varchar(max),
	@ourreferenceids varchar(max),
	@createdOnTill datetime,
	@servicecontractid int
AS  
BEGIN  
    SET NOCOUNT ON;

    -- Use OfferPaginationView for optimized performance
    WITH OfferRecords AS (
        SELECT
            OfferPaginationView.OfferId as Id,
            CONCAT(OfferPaginationView.Number, ' - ', OfferPaginationView.Name) As OfferNameNumber,
            OfferPaginationView.Number,
            OfferPaginationView.Name,
            OfferPaginationView.StartDate,
            OfferPaginationView.EndDate,
            OfferPaginationView.Customer_Id,
            OfferPaginationView.CustomerName,
            OfferPaginationView.LeadId,
            OfferPaginationView.LeadName,
            OfferPaginationView.ProjectLead_Id,
            OfferPaginationView.ProjectLead_Name,
            OfferPaginationView.OurReference_Id,
            OfferPaginationView.OurReference_Name,
            OfferPaginationView.Description,
            OfferPaginationView.Status,
            OfferPaginationView.Status_Name,
            OfferPaginationView.Status_Color,
            OfferPaginationView.Type,
            OfferPaginationView.Type_Name,
            OfferPaginationView.ParentOrderId,
            OfferPaginationView.Parent_OrderNumber,
            OfferPaginationView.ChildOrderId,
            OfferPaginationView.Child_OrderNumber,
            OfferPaginationView.DeliveryTime,
            OfferPaginationView.DeliveryTerm,
            OfferPaginationView.InvoiceCurrencyId,
            OfferPaginationView.ServiceContractId,
            OfferPaginationView.Equipment_Id,
            OfferPaginationView.Equipment_Fabricate_Id,
            OfferPaginationView.Equipment_Model_Id,
            OfferPaginationView.Equipment_Serial_Number,
            OfferPaginationView.Equipment_Fabricate_Name,
            OfferPaginationView.Equipment_Model_Name,
            OfferPaginationView.Buildings,
            OfferPaginationView.Total_Ex_Vat,
            OfferPaginationView.Total_Incl_Vat,
            OfferPaginationView.Total_Cost,
            OfferPaginationView.Total_Invoiced_Cost,
            OfferPaginationView.Created_On,
            COUNT(*) OVER() as Total
        FROM OfferPaginationView
        WHERE
            (@customerid = 0 OR @customerid = OfferPaginationView.Customer_Id)
            AND (@leadId = 0 OR @leadId IS NULL OR @leadId = OfferPaginationView.LeadId)
            AND (@typeId = 0 OR @typeId IS NULL OR @typeId = OfferPaginationView.Type)
            AND (@servicecontractid = 0 OR @servicecontractid IS NULL OR @servicecontractid = OfferPaginationView.ServiceContractId)
            AND (@status = '' OR (OfferPaginationView.Status IN (SELECT value FROM OPENJSON(@status))))
            AND (@projectLeadIds = '' OR (OfferPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
            AND (@ourreferenceids = '' OR (OfferPaginationView.OurReference_Id IN (SELECT value FROM OPENJSON(@ourreferenceids))))
            AND (@createdOnFrom IS NULL OR OfferPaginationView.Created_On >= @createdOnFrom)
            AND (@createdOnTill IS NULL OR OfferPaginationView.Created_On <= @createdOnTill)
            AND (
                OfferPaginationView.Number LIKE '%'+@search+'%'
                OR OfferPaginationView.Name LIKE '%'+@search+'%'
                OR OfferPaginationView.CustomerName LIKE '%'+@search+'%'
                OR OfferPaginationView.LeadName LIKE '%'+@search+'%'
                OR OfferPaginationView.Type_Name LIKE '%'+@search+'%'
                OR OfferPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
                OR CONVERT(VARCHAR(25), OfferPaginationView.StartDate, 126) LIKE '%'+@search+'%'
                OR OfferPaginationView.Status_Name LIKE '%'+@search+'%'
                OR OfferPaginationView.Description LIKE '%'+@search+'%'
                OR OfferPaginationView.Equipment_Model_Name LIKE '%'+@search+'%'
                OR OfferPaginationView.Equipment_Fabricate_Name LIKE '%'+@search+'%'
                OR OfferPaginationView.Total_Ex_Vat LIKE '%'+@search+'%'
                OR OfferPaginationView.Total_Incl_Vat LIKE '%'+@search+'%'
                OR OfferPaginationView.Child_OrderNumber LIKE '%'+@search+'%'
                OR COALESCE(FORMAT(OfferPaginationView.StartDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
                OR COALESCE(FORMAT(OfferPaginationView.EndDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
                OR (OfferPaginationView.OfferId IN (
                    SELECT OfferEquipment.Offer_Id 
                    FROM OfferEquipment 
                    WHERE OfferEquipment.Equipment_Id IN (
                        SELECT Equipment.Id 
                        FROM Equipment 
                        WHERE Equipment.Number LIKE '%'+@search+'%' 
                        OR Equipment.Serial_Number LIKE '%'+@search+'%' 
                        OR Equipment.Barcode LIKE '%'+@search+'%'
                    )
                ))
            )
    )
    
    -- Dynamic SQL for sorting to maintain original approach
    DECLARE @SqlQuery NVARCHAR(MAX);
    
    SET @SqlQuery = 'SELECT 
        Results.*,
        offerHistory.UpdatedOn As OfferSentAt,
        offerHistory2.Type As FollowupSentType,
        offerHistory2.UpdatedOn As FollowupSent
    FROM (
        SELECT *, 
            ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum,
            count(Id) over() as Total
        FROM OfferRecords
    ) AS Results
    LEFT JOIN (
        SELECT OfferId, UpdatedOn FROM (
            SELECT OfferId, UpdatedOn, ROW_NUMBER() OVER (PARTITION BY OfferId ORDER BY UpdatedOn DESC) AS rn 
            FROM OfferHistory 
            WHERE IsFollowUp IS NULL
        ) AS RankedMail WHERE rn = 1
    ) AS offerHistory ON offerHistory.OfferId = Results.Id
    LEFT JOIN (
        SELECT OfferId, UpdatedOn, Type FROM (
            SELECT OfferId, UpdatedOn, Type, ROW_NUMBER() OVER (PARTITION BY OfferId ORDER BY UpdatedOn DESC) AS rn 
            FROM OfferHistory 
            WHERE IsFollowUp = 1 
        ) AS RankedMail WHERE rn = 1
    ) AS offerHistory2 ON offerHistory2.OfferId = Results.Id
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    ORDER BY RowNum';

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerid int, @leadId int, @typeId int, @servicecontractid int, @status varchar(MAX), @createdOnFrom datetime, @createdOnTill datetime, @projectLeadIds varchar(max), @ourreferenceids varchar(max)',
                                @offset, @limit, @search, @sortcolumn, @sortOrder, @customerid, @leadId, @typeId, @servicecontractid, @status, @createdOnFrom, @createdOnTill, @projectLeadIds, @ourreferenceids;

    EXEC sp_recompile P_PaginateOffers
END
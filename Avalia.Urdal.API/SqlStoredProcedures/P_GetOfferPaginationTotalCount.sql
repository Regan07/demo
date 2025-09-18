CREATE OR ALTER PROCEDURE [dbo].[P_GetOfferPaginationTotalCount]  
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
	@servicecontractid int,
	@showonlyhavingorder int
AS  
BEGIN  
    SET NOCOUNT ON;

    -- Use OfferPaginationView for optimized count performance
    SELECT COUNT(*) as TotalCount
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
        AND (@showonlyhavingorder = 0 OR (@showonlyhavingorder = 1 AND OfferPaginationView.ChildOrderId IS NOT NULL AND OfferPaginationView.ChildOrderId > 0))
        AND (
            OfferPaginationView.Number LIKE '%'+@search+'%'
            OR OfferPaginationView.Name LIKE '%'+@search+'%'
            OR OfferPaginationView.CustomerName LIKE '%'+@search+'%'
            OR OfferPaginationView.LeadName LIKE '%'+@search+'%'
            OR OfferPaginationView.Type_Name LIKE '%'+@search+'%'
            OR OfferPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
            OR CONVERT(VARCHAR(25), OfferPaginationView.StartDate, 126) LIKE '%'+@search+'%'
            OR OfferPaginationView.Status LIKE '%'+@search+'%'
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
        );

    EXEC sp_recompile P_GetOfferPaginationTotalCount
END

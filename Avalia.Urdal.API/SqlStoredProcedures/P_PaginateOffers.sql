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
	@servicecontractid int,
	@showonlyhavingorder int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    -- Updated to use OfferPaginationView for improved performance
	DECLARE @SqlQuery NVARCHAR(MAX);
    DECLARE @CountQuery NVARCHAR(MAX);
    DECLARE @CommonSearchQuery NVARCHAR(MAX);
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX);


	-- COMMON SEARCH QUERY using OfferPaginationView fields
	 SET @CommonSearchQuery = ' 
					WHERE  
						(  
							Number LIKE ''%''+@search+''%''
							OR Name LIKE ''%''+@search+''%''
							OR CustomerName LIKE ''%''+@search+''%''
							OR LeadName LIKE ''%''+@search+''%''
							OR Type_Name LIKE ''%''+@search+''%''
							OR ProjectLead_Name LIKE ''%''+@search+''%''
							OR CONVERT(VARCHAR(25), Results_2.StartDate, 126) LIKE ''%''+@search+''%''
							OR Status LIKE ''%''+@search+''%''
							OR Status_Name LIKE ''%''+@search+''%''
							OR Description LIKE ''%''+@search+''%''
							OR Equipment_Model_Name LIKE ''%''+@search+''%''
							OR Equipment_Fabricate_Name LIKE ''%''+@search+''%''
							OR Total_Ex_Vat LIKE ''%''+@search+''%''
							OR Total_Incl_Vat LIKE ''%''+@search+''%''
							OR Child_OrderNumber LIKE ''%''+@search+''%''
							OR COALESCE(FORMAT(StartDate, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
							OR COALESCE(FORMAT(EndDate, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
						)
							';


	-- QUERY TO RETURN RECORDS using OfferPaginationView
	SET @SqlQuery = 'select Results_3.*,
				offerHistory.UpdatedOn As OfferSentAt,
				offerHistory2.Type As FollowupSentType,
				offerHistory2.UpdatedOn As FollowupSent
			from (
			select *, 
				ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum,
				0 as Total
				from (
					(SELECT  
						CONCAT(OfferPaginationView.Number, '' - '', OfferPaginationView.Name) As OfferNameNumber,
						OfferPaginationView.OfferId as Id,  
						TRY_CAST(OfferPaginationView.Number AS INT) as Number,
						OfferPaginationView.Name,  
						OfferPaginationView.StartDate,  
						OfferPaginationView.EndDate,  
						OfferPaginationView.Customer_Id,  
						OfferPaginationView.OurReference_Name,
						OfferPaginationView.LeadId,
						OfferPaginationView.LeadName,
						OfferPaginationView.CustomerName,  
						OfferPaginationView.ProjectLead_Name,
						OfferPaginationView.Description,  
						OfferPaginationView.Status,   
						OfferPaginationView.Type,   
						OfferPaginationView.ParentOrderId, 
						OfferPaginationView.ChildOrderId,
						OfferPaginationView.DeliveryTime,
						OfferPaginationView.DeliveryTerm,
						OfferPaginationView.DeliveryTerms_Id,
						OfferPaginationView.DeliveryTerms_Name,
						OfferPaginationView.InvoiceCurrencyId,
						OfferPaginationView.Type_Name,
						OfferPaginationView.Status_Name,
						OfferPaginationView.Status_Color,
						OfferPaginationView.Parent_OrderNumber,
						OfferPaginationView.Child_OrderNumber,
						
						OfferPaginationView.Equipment_Fabricate_Id,
						OfferPaginationView.Equipment_Model_Id,
						OfferPaginationView.Equipment_Serial_Number,
						OfferPaginationView.Equipment_Fabricate_Name,
						OfferPaginationView.Equipment_Model_Name,
						OfferPaginationView.Equipment_Id,

						OfferPaginationView.Buildings,

						OfferPaginationView.Total_Ex_Vat,
						OfferPaginationView.Total_Incl_Vat,
						OfferPaginationView.Total_Cost,
						OfferPaginationView.Total_Invoiced_Cost,
						OfferPaginationView.VatChoice

						FROM OfferPaginationView
						WHERE 
						(@customerid = 0 OR @customerid = OfferPaginationView.Customer_Id) -- customer filter
						AND (@leadId = 0 OR @leadId IS NULL OR @leadId = OfferPaginationView.LeadId) -- lead filter
						AND (@typeId = 0 OR @typeId IS NULL OR @typeId = OfferPaginationView.Type) -- type filter
						AND (@servicecontractid = 0 OR @servicecontractid IS NULL OR @servicecontractid = OfferPaginationView.ServiceContractId) -- service contract filter
						AND (@status = '''' OR (OfferPaginationView.Status IN (SELECT value FROM OPENJSON(@status))))
						AND (@projectLeadIds = '''' OR (OfferPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
						AND (@ourreferenceids = '''' OR (OfferPaginationView.OurReference_Id IN (SELECT value FROM OPENJSON(@ourreferenceids))))
						AND (@createdOnFrom IS NULL OR OfferPaginationView.Created_On >= @createdOnFrom)
						AND (@createdOnTill IS NULL OR OfferPaginationView.Created_On <= @createdOnTill)
						AND (@showonlyhavingorder = 0 OR (@showonlyhavingorder = 1 AND OfferPaginationView.ChildOrderId IS NOT NULL AND OfferPaginationView.ChildOrderId > 0))
					)) as Results_2
					' + @CommonSearchQuery +') as Results_3
					LEFT JOIN (
						SELECT OfferId, UpdatedOn FROM (SELECT OfferId, UpdatedOn, ROW_NUMBER() OVER (PARTITION BY OfferId ORDER BY UpdatedOn DESC) AS rn FROM OfferHistory WHERE IsFollowUp IS NULL) AS RankedMail WHERE rn = 1
					) AS offerHistory ON offerHistory.OfferId = Results_3.Id
					LEFT JOIN (
						SELECT OfferId, UpdatedOn, Type FROM (SELECT OfferId, UpdatedOn, Type, ROW_NUMBER() OVER (PARTITION BY OfferId ORDER BY UpdatedOn DESC) AS rn FROM OfferHistory WHERE IsFollowUp = 1 ) AS RankedMail WHERE rn = 1
					) AS offerHistory2 ON offerHistory2.OfferId = Results_3.Id
					WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
					ORDER BY RowNum
					';

 EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerid int, @leadId int, @typeId int, @servicecontractid int, @status varchar(MAX), @createdOnFrom datetime, @createdOnTill datetime, @projectLeadIds varchar(max), @ourreferenceids varchar(max), @showonlyhavingorder int',
                                @offset, @limit, @search, @sortcolumn, @sortOrder, @customerid, @leadId, @typeId, @servicecontractid, @status, @createdOnFrom, @createdOnTill, @projectLeadIds, @ourreferenceids, @showonlyhavingorder

EXEC sp_recompile P_PaginateOffers

END
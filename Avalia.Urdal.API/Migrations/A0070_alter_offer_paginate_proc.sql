ALTER PROCEDURE [dbo].[P_PaginateOffers]  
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
	@createdOnTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
	DECLARE @SqlQuery NVARCHAR(MAX);
    DECLARE @CountQuery NVARCHAR(MAX);
    DECLARE @CommonSearchQuery NVARCHAR(MAX);
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX);


	-- COMMON SEARCH QUERY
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
							OR Total_Ex_Vat LIKE ''%''+@search+''%''
							OR Total_Incl_Vat LIKE ''%''+@search+''%''
							OR Child_OrderNumber LIKE ''%''+@search+''%''
							OR COALESCE(FORMAT(StartDate, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
							OR COALESCE(FORMAT(EndDate, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
						)
							';


	-- QUERY TO RETURN RECORDS
	SET @SqlQuery = 'select * from (
			select *, 
				ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum,
				count(Id) over() as Total
				from (
					(SELECT  
						CONCAT([Offer].Number, '' - '',[Offer].Name) As OfferNameNumber,
						[Offer].Id,  
						[Offer].Number,  
						[Offer].Name,  
						[Offer].StartDate,  
						[Offer].EndDate,  
						Customer_Id,  
						LeadId,
						LD.Name as LeadName,
						CP.Name AS CustomerName,  
						Emp.Name AS ProjectLead_Name,
						[Offer].Description,  
						[Offer].Status,   
						[Offer].Type,   
						[Offer].ParentOrderId, 
						[Offer].ChildOrderId,
						OfferType.Name As Type_Name,
						OfferStatusList.Name As Status_Name,
						OfferStatusList.Color As Status_Color,
						ParentOrder.Number As Parent_OrderNumber,
						ChildOrder.Number As Child_OrderNumber,
						( Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
								IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
							) AS Buildings,
						(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Ex_Vat,
						(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat
						FROM [Offer]  
						LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
						LEFT JOIN [dbo].[Lead] LD ON LD.Id = LeadId  
						LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
						LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
						LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
						LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
						LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
						WHERE 
						(@customerid = 0 OR @customerid = [Offer].Customer_Id) -- customer filter
						AND (@leadId = 0 OR @leadId = [Offer].LeadId) -- lead filter
						AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
						AND (@status = '''' OR ([Offer].Status IN (SELECT value FROM OPENJSON(@status))))
						AND (@projectLeadIds = '''' OR ([Offer].ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
						AND (@createdOnFrom IS NULL OR [Offer].Created_On >= @createdOnFrom)
						AND (@createdOnTill IS NULL OR [Offer].Created_On <= @createdOnTill)
						' +  + '
					)) as Results_2
					' + @CommonSearchQuery +') as Results_3
					WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)';

 EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerid int, @leadId int, @typeId int, @status varchar(MAX), @createdOnFrom datetime, @createdOnTill datetime, @projectLeadIds varchar(max)',
                                @offset, @limit, @search, @sortcolumn, @sortOrder, @customerid, @leadId, @typeId, @status, @createdOnFrom, @createdOnTill, @projectLeadIds

EXEC sp_recompile P_PaginateOffers

END

GO


ALTER PROCEDURE [dbo].[P_GetOfferPaginationTotalCount]  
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
	@createdOnTill datetime 
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
		Select count (*)
				from (
					(SELECT  
						CONCAT([Offer].Number, ' - ',[Offer].Name) As OfferNameNumber,
						[Offer].Id,  
						[Offer].Number,  
						[Offer].Name,  
						[Offer].StartDate,  
						[Offer].ProjectLead_Id,  
						[Offer].EndDate,  
						Customer_Id,  
						LeadId,
						LD.Name as LeadName,
						CP.Name AS CustomerName,  
						Emp.Name AS ProjectLead_Name,
						[Offer].Description,  
						[Offer].Status,   
						[Offer].Type,   
						[Offer].ParentOrderId, 
						[Offer].ChildOrderId,
						OfferType.Name As Type_Name,
						OfferStatusList.Name As Status_Name,
						OfferStatusList.Color As Status_Color,
						ParentOrder.Number As Parent_OrderNumber,
						ChildOrder.Number As Child_OrderNumber,
						( Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
								IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
							) AS Buildings,
						(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Ex_Vat,
						(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat
						FROM [Offer]  
						LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
						LEFT JOIN [dbo].[Lead] LD ON LD.Id = LeadId  
						LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
						LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
						LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
						LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
						LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
						WHERE 
						(@customerid = 0 OR @customerid = [Offer].Customer_Id) -- customer filter
						AND (@leadId = 0 OR @leadId = [Offer].LeadId) -- lead filter
						AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
						AND (@status = '' OR ([Offer].Status IN (SELECT value FROM OPENJSON(@status))))
						AND (@projectLeadIds = '' OR ([Offer].ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
						AND (@createdOnFrom IS NULL OR [Offer].Created_On >= @createdOnFrom)
						AND (@createdOnTill IS NULL OR [Offer].Created_On <= @createdOnTill)
						
					)) as Results_2
					WHERE  
						(  
							Number LIKE '%'+@search+'%'
							OR Name LIKE '%'+@search+'%'
							OR CustomerName LIKE '%'+@search+'%'
							OR LeadName LIKE '%'+@search+'%'
							OR Type_Name LIKE '%'+@search+'%'
							OR ProjectLead_Name LIKE '%'+@search+'%'
							OR CONVERT(VARCHAR(25), Results_2.StartDate, 126) LIKE '%'+@search+'%'
							OR Status LIKE '%'+@search+'%'
							OR Status_Name LIKE '%'+@search+'%'
							OR Description LIKE '%'+@search+'%'
							OR Total_Ex_Vat LIKE '%'+@search+'%'
							OR Total_Incl_Vat LIKE '%'+@search+'%'
							OR Child_OrderNumber LIKE '%'+@search+'%'
							OR COALESCE(FORMAT(StartDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
							OR COALESCE(FORMAT(EndDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
						)

EXEC sp_recompile P_GetOfferPaginationTotalCount

END

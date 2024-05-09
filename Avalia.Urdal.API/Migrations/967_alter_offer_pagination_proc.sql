ALTER PROCEDURE [dbo].[P_PaginateOffers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @customerid int,  
    @typeId int,  
	@status varchar(MAX),
	@createdOnFrom datetime,
	@createdOnTill datetime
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
		(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat,
		IIF(@status = '', 0, [Offer].Status) AS StatusFilter  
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
		AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
		AND (@createdOnFrom IS NULL OR [Offer].Created_On >= @createdOnFrom)
		AND (@createdOnTill IS NULL OR [Offer].Created_On <= @createdOnTill)
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
		ProjectLead_Name,
		LeadId,
		LeadName,
        StartDate, 
		EndDate,
        Status,
		Buildings,
		Description, 
		ParentOrderId,
		ChildOrderId,
		Type_Name,
		Status_Name,
		Status_Color,
		Parent_OrderNumber,
		Child_OrderNumber,
		Total_Ex_Vat,
		Total_Incl_Vat,
		count(Id) over() as Total
    FROM Records  
    WHERE  
    (  
        Number LIKE '%'+@search+'%'  
        OR Name LIKE '%'+@search+'%'  
        OR CustomerName LIKE '%'+@search+'%'  
		OR LeadName LIKE '%'+@search+'%'  
        OR Type_Name LIKE '%'+@search+'%'  
        OR ProjectLead_Name LIKE '%'+@search+'%'  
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
    CASE WHEN @sortcolumn = 'OfferNameNumber' AND @order = 0 THEN Number END ASC,  
    CASE WHEN @sortcolumn = 'OfferNameNumber' AND @order = 1 THEN Number END DESC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,  
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,  
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC, 
	CASE WHEN @sortcolumn = 'enddate' AND @order = 0 THEN EndDate END ASC,  
    CASE WHEN @sortcolumn = 'enddate' AND @order = 1 THEN EndDate END DESC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'type_name' AND @order = 0 THEN Type_Name END ASC,  
    CASE WHEN @sortcolumn = 'type_name' AND @order = 1 THEN Type_Name END DESC,
	CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 0 THEN Child_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 1 THEN Child_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 0 THEN Parent_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 1 THEN Parent_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 0 THEN Total_Ex_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 1 THEN Total_Ex_Vat END DESC,  
	CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 0 THEN Total_Incl_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 1 THEN Total_Incl_Vat END DESC,  
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,  
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC ,  
	CASE WHEN @sortcolumn = 'leadname' AND @order = 0 THEN LeadName END ASC,  
    CASE WHEN @sortcolumn = 'leadname' AND @order = 1 THEN LeadName END DESC 
    offset @offset rows  
    FETCH NEXT @limit rows only  

EXEC sp_recompile P_PaginateOffers

END

GO

ALTER PROCEDURE [dbo].[P_GetOffersWithFiltersForReport]  
    -- Add the parameters for the stored procedure here  
    @typeId int,  
    @projectLeadId int,  
	@status varchar(MAX),
	@customerIds varchar(MAX),
	@createdByIds varchar(MAX),
	@createdAtFrom varchar(50),
    @createdAtTill varchar(50)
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
        [Offer].StartDate,  
		Customer_Id,  
        CP.Name AS CustomerName,  
		CreatedBy.Name AS CreatedByName,
		CreatedBy.Initial AS CreatedByInitial,
		Emp.Name AS ProjectLead_Name,
		[Offer].Description,  
        [Offer].Status,   
        [Offer].Type, 
		OfferStatusList.Name As Status_Name,
		OfferStatusList.Color As Status_Color,
		OfferType.Name As TypeName,
		(SELECT ISNULL(SUM(DB), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Db,
		(SELECT ISNULL(SUM(Cost), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Cost
        FROM [Offer]  
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
		LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
		LEFT JOIN [dbo].[User] CreatedBy ON CreatedBy.Id = Created_By
		LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
		LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
		WHERE 
		(@projectLeadId = 0 OR @projectLeadId = [Offer].ProjectLead_Id) -- projectLead filter
		AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
		AND ((@createdAtFrom = '1950-01-01 00:00:00' AND @createdAtTill = '9999-01-01 00:00:00') OR ([Offer].Created_On >= CONVERT(DATETIME, @createdAtFrom, 102) AND [Offer].Created_On <= CONVERT(DATETIME, @createdAtTill, 102))) -- date filter
		AND (@createdByIds = '' OR ([Offer].Created_By IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
		AND (@status = '' OR ([Offer].Status IN (SELECT value FROM OPENJSON(@status)))) -- status filter
		AND (@customerIds = '' OR ([Offer].Customer_Id IN (SELECT value FROM OPENJSON(@customerIds)))) -- customer filter
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
		ProjectLead_Name,
		CreatedByName,
		CreatedByInitial,
        StartDate,  
        Status,
		Status_Name,
		Status_Color,
		Description, 
		TypeName,
		Total_Db,
		Total_Cost
    FROM Records 
    

EXEC sp_recompile P_GetOffersWithFiltersForReport

END
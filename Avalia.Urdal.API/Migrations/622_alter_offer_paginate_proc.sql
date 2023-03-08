ALTER PROCEDURE [dbo].[P_PaginateOffers]  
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
        [Offer].StartDate,  
		Customer_Id,  
        CP.Name AS CustomerName,  
		Emp.Name AS ProjectLead_Name,
		[Offer].Description,  
        [Offer].Status,   
        [Offer].ParentOrderId, 
		[Offer].ChildOrderId,
		ParentOrder.Number As Parent_OrderNumber,
		ChildOrder.Number As Child_OrderNumber,
		( Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
			) AS Buildings,
		(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Ex_Vat,
		(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat,
        IIF(@customerid = 0, @customerid, Customer_Id) AS CustomerFilter,  
		IIF(@status = '', 0, [Offer].Status) AS StatusFilter  
        FROM [Offer]  
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
		LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
		LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
		LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
		ProjectLead_Name,
        StartDate,  
        Status,
		Buildings,
		Description, 
		ParentOrderId,
		ChildOrderId,
		Parent_OrderNumber,
		Child_OrderNumber,
		Total_Ex_Vat,
		Total_Incl_Vat,
		count(Id) over() as Total
    FROM Records  
    WHERE  
    CustomerFilter = @customerid  
     
    AND  
        (  
        Number LIKE '%'+@search+'%'  
        OR Name LIKE '%'+@search+'%'  
        OR CustomerName LIKE '%'+@search+'%'  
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
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 0 THEN Child_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'child_ordernumber' AND @order = 1 THEN Child_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 0 THEN Parent_OrderNumber END ASC,  
    CASE WHEN @sortcolumn = 'parent_ordernumber' AND @order = 1 THEN Parent_OrderNumber END DESC,  
	CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 0 THEN Total_Ex_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 1 THEN Total_Ex_Vat END DESC,  
	CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 0 THEN Total_Incl_Vat END ASC,  
    CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 1 THEN Total_Incl_Vat END DESC,  
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,  
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC  
    offset @offset rows  
    FETCH NEXT @limit rows only  
END
ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @contacttype int,  
	@status int  
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

    SELECT  
       [Customer].*,
	   Responsible.Name AS ResponsibleName,
		count([Customer].Id) over() as Total
        FROM [Customer]  
		LEFT JOIN [User] as Responsible ON [Customer].ResponsibleId = Responsible.Id
		WHERE 
		(
			((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
			AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND (  
				[Customer].Name LIKE '%'+@search+'%'  
				OR Custom_Number LIKE '%'+@search+'%'  
				OR Phone LIKE '%'+@search+'%'  
				OR [Customer].Email LIKE '%'+@search+'%'  
				OR [Customer].City LIKE '%'+@search+'%'  
				OR [Customer].Country LIKE '%'+@search+'%'  
				OR Responsible.Name LIKE '%'+@search+'%'  
				OR [Customer].Address LIKE '%'+@search+'%'  
				OR [Customer].PostCode LIKE '%'+@search+'%')
		)
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN [Customer].Name END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN [Customer].Name END DESC,  
		CASE WHEN @sortcolumn = 'custom_number' AND @order = 0 THEN Custom_Number END ASC,  
		CASE WHEN @sortcolumn = 'custom_number' AND @order = 1 THEN Custom_Number END DESC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN [Customer].Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN [Customer].Name END DESC,  
		CASE WHEN @sortcolumn = 'phone' AND @order = 0 THEN Phone END ASC,  
		CASE WHEN @sortcolumn = 'phone' AND @order = 1 THEN Phone END DESC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN [Customer].Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN [Customer].Email END DESC,  
		CASE WHEN @sortcolumn = 'postcode' AND @order = 0 THEN PostCode END ASC,  
		CASE WHEN @sortcolumn = 'postcode' AND @order = 1 THEN PostCode END DESC,
		CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN [Customer].City END ASC,  
		CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN [Customer].City END DESC,  
		CASE WHEN @sortcolumn = 'country' AND @order = 0 THEN [Customer].Country END ASC,  
		CASE WHEN @sortcolumn = 'country' AND @order = 1 THEN [Customer].Country END DESC, 
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN Responsible.Name END ASC,  
		CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN Responsible.Name END DESC, 
		CASE WHEN @sortcolumn = 'issupplier' AND @order = 0 THEN IsSupplier END ASC,  
		CASE WHEN @sortcolumn = 'issupplier' AND @order = 1 THEN IsSupplier END DESC  
		offset @offset rows  
		FETCH NEXT @limit rows only
END
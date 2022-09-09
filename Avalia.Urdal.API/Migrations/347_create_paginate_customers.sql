CREATE OR ALTER PROCEDURE [dbo].[P_PaginateCustomers]  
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
        *,
		count(Id) over() as Total
        FROM [Customer]  
		WHERE 
		(
			((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
			AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND (  
				Name LIKE '%'+@search+'%'  
				OR Custom_Number LIKE '%'+@search+'%'  
				OR Phone LIKE '%'+@search+'%'  
				OR Email LIKE '%'+@search+'%'  
				OR City LIKE '%'+@search+'%'  
				OR Address LIKE '%'+@search+'%'  
				OR PostCode LIKE '%'+@search+'%')
		)
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,  
		CASE WHEN @sortcolumn = 'custom_number' AND @order = 0 THEN Custom_Number END ASC,  
		CASE WHEN @sortcolumn = 'custom_number' AND @order = 1 THEN Custom_Number END DESC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,  
		CASE WHEN @sortcolumn = 'phone' AND @order = 0 THEN Phone END ASC,  
		CASE WHEN @sortcolumn = 'phone' AND @order = 1 THEN Phone END DESC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,  
		CASE WHEN @sortcolumn = 'postcode' AND @order = 0 THEN PostCode END ASC,  
		CASE WHEN @sortcolumn = 'postcode' AND @order = 1 THEN PostCode END DESC,
		CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN City END ASC,  
		CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN City END DESC,  
		CASE WHEN @sortcolumn = 'issupplier' AND @order = 0 THEN IsSupplier END ASC,  
		CASE WHEN @sortcolumn = 'issupplier' AND @order = 1 THEN IsSupplier END DESC  
		offset @offset rows  
		FETCH NEXT @limit rows only
END
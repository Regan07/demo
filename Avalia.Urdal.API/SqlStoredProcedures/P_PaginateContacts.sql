CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateContacts]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@syncStatus varchar(20),
	@ids varchar(max)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        [Contact].*,
		CONCAT([Contact].FirstName, ' ', [Contact].LastName) As Contact_Full_Name,
		[Customer].Name AS Customer_Name,
		[Customer].Custom_Number AS Custom_Number,
		CASE 
			WHEN [Contact].ShopifyId IS NOT NULL AND [Contact].ShopifyCompanyContactId IS NOT NULL 
			THEN [Customer].Name 
			ELSE NULL 
		END AS ShopifyCustomerName
        FROM [Contact]  
		LEFT JOIN [Customer] On [Customer].Id = [Contact].Customer_Id)
	
	
	SELECT 
		*,
		count(Records.Id) over() as Total
		From Records WHERE
		( 
			Contact_Full_Name LIKE '%'+@search+'%'  
			OR FirstName LIKE '%'+@search+'%'  
			OR LastName LIKE '%'+@search+'%'  
			OR Title LIKE '%'+@search+'%'  
			OR Email LIKE '%'+@search+'%'  
			OR MobilePhone LIKE '%'+@search+'%'  
			OR Email LIKE '%'+@search+'%'  
			OR Customer_Name LIKE '%'+@search+'%'
			OR ShopifyCustomerName LIKE '%'+@search+'%'
		)
		AND (@ids = '' OR (Records.Id IN (SELECT value FROM OPENJSON(@ids))))
		AND (@syncStatus = '' 
				OR (@syncStatus = 'no_state' AND (Records.SyncStatus is null  or Records.SyncStatus = ''))
				OR (@syncStatus = 'approved' AND @syncStatus = Records.SyncStatus)
				OR (@syncStatus = 'denied' AND @syncStatus = Records.SyncStatus)
				OR (@syncStatus = 'failed' AND @syncStatus = Records.SyncStatus)
				)
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN FirstName END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN FirstName END DESC,  
		CASE WHEN @sortcolumn = 'firstname' AND @order = 0 THEN FirstName END ASC,  
		CASE WHEN @sortcolumn = 'firstname' AND @order = 1 THEN FirstName END DESC,
		CASE WHEN @sortcolumn = 'lastname' AND @order = 0 THEN LastName END ASC,  
		CASE WHEN @sortcolumn = 'lastname' AND @order = 1 THEN LastName END DESC, 
		CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,  
		CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC, 
		CASE WHEN @sortcolumn = 'mobilephone' AND @order = 0 THEN MobilePhone END ASC,  
		CASE WHEN @sortcolumn = 'mobilephone' AND @order = 1 THEN MobilePhone END DESC, 
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,  
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
		CASE WHEN @sortcolumn = 'shopifycustomername' AND @order = 0 THEN ShopifyCustomerName END ASC,  
		CASE WHEN @sortcolumn = 'shopifycustomername' AND @order = 1 THEN ShopifyCustomerName END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only

		EXEC sp_recompile P_PaginateContacts
END
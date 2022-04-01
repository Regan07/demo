GO
-- =============================================  
ALTER PROCEDURE [dbo].[P_GetOfferPaginationTotalCount]  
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
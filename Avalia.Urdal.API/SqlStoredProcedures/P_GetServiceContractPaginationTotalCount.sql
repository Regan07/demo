CREATE OR ALTER PROCEDURE [dbo].[P_GetServiceContractPaginationTotalCount]  
 -- Add the parameters for the stored procedure here  
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),
	@order int,
    @id int,
    @ids varchar(max),
    @customerid int,
    @facilityid int,
    @typeid int,
    @typeids varchar(max),
    @statusid int,
    @statusids varchar(max),
    @fixedpriceagreement bit
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
		Select count (*)
		from (
            SELECT
                [ServiceContract].*
                , [Customer].Name AS CustomerName
                , IIF([Building].Short_Name is not null AND [Building].Short_Name != '', CONCAT([Building].Short_Name, ', ', [Building].Address), [Building].Address) AS BuildingName
                ,[ServiceContractType].Name AS TypeName
            FROM [ServiceContract]
            LEFT JOIN [Customer] ON [Customer].Id = [ServiceContract].CustomerId
            LEFT JOIN [Building] ON [Building].Id = [ServiceContract].FacilityId
            LEFT JOIN [ServiceContractType] ON [ServiceContractType].Id =[ServiceContract].Type
            WHERE (  
			        [ServiceContract].Number LIKE '%'+@search+'%'
			        OR [ServiceContract].Name LIKE '%'+@search+'%'
			    )
                AND (@id = 0 OR @id = [ServiceContract].Id)
                AND (@ids = '' OR ([ServiceContract].Id in (SELECT value FROM OPENJSON(@ids))))
                AND (@customerid = 0 OR @customerid = [ServiceContract].CustomerId)
                AND (@facilityid = 0 OR @facilityid = [ServiceContract].FacilityId)
                AND (@typeid = 0 OR @typeid = [ServiceContract].Type)
                AND (@typeids = '' OR ([ServiceContract].Type in (SELECT value FROM OPENJSON(@typeids))))
                AND (@statusid = 0 OR @statusid = [ServiceContract].Status)
                AND (@statusids = '' OR ([ServiceContract].Status in (SELECT value FROM OPENJSON(@statusids))))
                AND (@fixedpriceagreement = 0 OR (@fixedpriceagreement = 1 AND [ServiceContract].FixedPriceAgreement = 1))
        ) AS Result

EXEC sp_recompile P_GetServiceContractPaginationTotalCount

END

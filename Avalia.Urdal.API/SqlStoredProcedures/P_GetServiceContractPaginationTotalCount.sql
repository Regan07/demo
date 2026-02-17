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
    @fixedpriceagreement bit,
    @responsibleid int,
    @responsibleids varchar(max),
    @interval int,
    @monthids varchar(max),
    @datefrom NVARCHAR(50),
    @dateto NVARCHAR(50),
    @lastorderdatecolumn int,
    @lastorderstartdatefrom NVARCHAR(50),
    @lastorderstartdateto NVARCHAR(50),
    @createdonfrom NVARCHAR(50),
    @createdonto NVARCHAR(50),
    @zipfrom int,
	@zipto int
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
                , LastOrder.LastOrderDate AS LastOrderStartDate
                , LastOrder.Responsible_Id AS LastOrderResponsible
                , FixedPriceAgreement.FixedPriceAgreementCurrentPriceTotal
                , [User].Name AS Responsible
            FROM [ServiceContract]
            LEFT JOIN [Customer] ON [Customer].Id = [ServiceContract].CustomerId
            LEFT JOIN [Building] ON [Building].Id = [ServiceContract].FacilityId
            LEFT JOIN [ServiceContractType] ON [ServiceContractType].Id =[ServiceContract].Type
            LEFT JOIN [User] ON [User].Id = [ServiceContract].ResponsibleId
            OUTER APPLY (
                SELECT TOP 1 
                    [Order].ServiceContractId,
                    CASE
                        WHEN @lastorderdatecolumn = 1 THEN [Order].Created_On
                        WHEN @lastorderdatecolumn = 2 THEN [Order].StartDate
                        WHEN @lastorderdatecolumn = 3 THEN [Order].OrderDate
                    END AS LastOrderDate,
                    [Order].Responsible_Id
                FROM [Order]
                WHERE [Order].ServiceContractId = [ServiceContract].Id
                ORDER BY CASE
                    WHEN @lastorderdatecolumn = 1 THEN [Order].Created_On
                    WHEN @lastorderdatecolumn = 2 THEN [Order].StartDate
                    WHEN @lastorderdatecolumn = 3 THEN [Order].OrderDate
                END DESC
            ) LastOrder
            LEFT JOIN (
                SELECT [ServiceContractFixedPriceAgreement].ServiceContractId, SUM([ServiceContractFixedPriceAgreement].CurrentPrice) AS FixedPriceAgreementCurrentPriceTotal
                FROM [ServiceContractFixedPriceAgreement]
                GROUP BY [ServiceContractFixedPriceAgreement].ServiceContractId
            ) FixedPriceAgreement ON [ServiceContract].Id = FixedPriceAgreement.ServiceContractId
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
                AND (@responsibleid = 0 OR @responsibleid = [ServiceContract].ResponsibleId)
                AND (@responsibleids = '' OR ([ServiceContract].ResponsibleId in (SELECT value FROM OPENJSON(@responsibleids))))
                AND (@interval = 0 OR @interval = [ServiceContract].Interval)
                AND (@monthids = '' OR (
						(SELECT COUNT(*) 
							FROM (
								SELECT value 
								FROM OPENJSON(CASE WHEN ISJSON(@monthids) = 1 THEN @monthids ELSE '[]' END)
								INTERSECT
								SELECT value 
								FROM OPENJSON(CASE WHEN ISJSON([ServiceContract].Months) = 1 
											THEN [ServiceContract].Months 
											ELSE '[]' END)
							) AS common_values) > 0
					))
                -- AND (@monthids = '' OR (SELECT COUNT(T1.value) FROM OPENJSON(@monthids) AS T1 JOIN OPENJSON([ServiceContract].Months) AS T2 ON T2.value = T1.value) > 0)
                AND ((@datefrom = '1950-01-01 00:00:00' AND @dateto = '9999-01-01 00:00:00') OR ([ServiceContract].StartDate >= CONVERT(DATETIME, @datefrom, 102) AND [ServiceContract].StartDate <= CONVERT(DATETIME, @dateto, 102)))
                AND ((@lastorderstartdatefrom = '1950-01-01 00:00:00' AND @lastorderstartdateto = '9999-01-01 00:00:00') OR (LastOrder.LastOrderDate >= CONVERT(DATETIME, @lastorderstartdatefrom, 102) AND LastOrder.LastOrderDate <= CONVERT(DATETIME, @lastorderstartdateto, 102)))
                AND ((@createdonfrom = '1950-01-01 00:00:00' AND @createdonto = '9999-01-01 00:00:00') OR ([ServiceContract].CreatedOn >= CONVERT(DATETIME, @createdonfrom, 102) AND [ServiceContract].CreatedOn <= CONVERT(DATETIME, @createdonto, 102)))
                AND ((@zipfrom = 0 AND @zipto = 0) OR 
				    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST([Building].Zip as int) >= @zipfrom AND TRY_CAST([Building].Zip as int) <= @zipto) OR
				    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST([Building].Zip as int) >= @zipfrom) OR
				    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST([Building].Zip as int) <= @zipto))
        ) AS Result

EXEC sp_recompile P_GetServiceContractPaginationTotalCount

END

CREATE OR ALTER PROCEDURE [dbo].[P_PaginateServiceContracts]  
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
    WITH Records AS  
    (  
        SELECT
            [ServiceContract].*
            , [Customer].Name AS CustomerName
            , IIF([Building].Short_Name is not null AND [Building].Short_Name != '', CONCAT([Building].Short_Name, ', ', [Building].Address), [Building].Address) AS BuildingName
            , [ServiceContractType].Name AS TypeName
            , LastOrder.LastOrderDate AS LastOrderStartDate
            , LastOrder.Responsible_Id AS LastOrderResponsible
            , FixedPriceAgreement.FixedPriceAgreementCurrentPriceTotal
            , [User].Name AS Responsible
        FROM [ServiceContract]
        LEFT JOIN [Customer] ON [Customer].Id = [ServiceContract].CustomerId
        LEFT JOIN [Building] ON [Building].Id = [ServiceContract].FacilityId
        LEFT JOIN [ServiceContractType] ON [ServiceContractType].Id = [ServiceContract].Type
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
			    OR [Customer].Name LIKE '%'+@search+'%'
			    OR [Building].Short_Name LIKE '%'+@search+'%'
			    OR [Building].Address LIKE '%'+@search+'%'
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
    )
    SELECT 
		*,
        count(Records.Id) over() as Total
    FROM Records  
	-- ADD WHERE CLAUSE IF NEEDED
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,  
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,  
    CASE WHEN @sortcolumn = 'enddate' AND @order = 0 THEN EndDate END ASC,  
    CASE WHEN @sortcolumn = 'enddate' AND @order = 1 THEN EndDate END DESC,  
    CASE WHEN @sortcolumn = 'interval' AND @order = 0 THEN Interval END ASC,  
    CASE WHEN @sortcolumn = 'interval' AND @order = 1 THEN Interval END DESC,
    CASE WHEN @sortcolumn = 'lastorderstartdate' AND @order = 0 THEN LastOrderStartDate END ASC,  
    CASE WHEN @sortcolumn = 'lastorderstartdate' AND @order = 1 THEN LastOrderStartDate END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'buildingname' AND @order = 0 THEN BuildingName END ASC,  
    CASE WHEN @sortcolumn = 'buildingname' AND @order = 1 THEN BuildingName END DESC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,  
    CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC,
    CASE WHEN @sortcolumn = 'fixedpriceagreementcurrentpricetotal' AND @order = 0 THEN FixedPriceAgreementCurrentPriceTotal END ASC,  
    CASE WHEN @sortcolumn = 'fixedpriceagreementcurrentpricetotal' AND @order = 1 THEN FixedPriceAgreementCurrentPriceTotal END DESC,
    CASE WHEN @sortcolumn = 'fixedpriceagreementtext' AND @order = 0 THEN FixedPriceAgreement END ASC,  
    CASE WHEN @sortcolumn = 'fixedpriceagreementtext' AND @order = 1 THEN FixedPriceAgreement END DESC,
    CASE WHEN @sortcolumn = 'months' AND @order = 0 THEN Months END ASC,  
    CASE WHEN @sortcolumn = 'months' AND @order = 1 THEN Months END DESC,
    CASE WHEN @sortcolumn = 'responsibleid' AND @order = 0 THEN Responsible END ASC,  
    CASE WHEN @sortcolumn = 'responsibleid' AND @order = 1 THEN Responsible END DESC,
    CASE WHEN @sortcolumn = 'comment' AND @order = 0 THEN CAST(Comment AS VARCHAR(MAX)) END ASC,
    CASE WHEN @sortcolumn = 'comment' AND @order = 1 THEN CAST(Comment AS VARCHAR(MAX)) END DESC,
    CASE WHEN @sortcolumn = 'internalcomment' AND @order = 0 THEN CAST(InternalComment AS VARCHAR(MAX)) END ASC,  
    CASE WHEN @sortcolumn = 'internalcomment' AND @order = 1 THEN CAST(InternalComment AS VARCHAR(MAX)) END DESC,
    CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,
    CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
    CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC
    offset @offset rows  
    FETCH NEXT @limit rows only  

	
EXEC sp_recompile P_PaginateServiceContracts
END
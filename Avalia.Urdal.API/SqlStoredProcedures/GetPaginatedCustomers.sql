
CREATE OR ALTER PROCEDURE [dbo].[GetPaginatedCustomers]
  @PageNumber INT,
  @PageSize INT,
  @VisibleColumns NVARCHAR(MAX),
  @SearchTerm varchar(255),
  @SortColumn NVARCHAR(255),
  @SortDirection INT
AS
BEGIN
  DECLARE @SqlQuery varchar(MAX)

  SET @SqlQuery = '
    SELECT ' + @VisibleColumns + ', U.Name AS ResponsibleName, count(CustomersWithRowNumbers.Id) over() as Total
    FROM (
        SELECT ROW_NUMBER() OVER (ORDER BY ' + @SortColumn + ' ' + @SortDirection + ') AS RowNum, C.*
        FROM [dbo].[Customer] AS C
        JOIN [dbo].[User] AS U ON C.Responsible = U.Id
        WHERE C.Name LIKE ''%'' + @SearchTerm + ''%''
           OR C.Email LIKE ''%'' + @SearchTerm + ''%''
           OR C.Phone LIKE ''%'' + @SearchTerm + ''%''
           OR C.Website LIKE ''%'' + @SearchTerm + ''%''
           OR C.OrganizationNumber LIKE ''%'' + @SearchTerm + ''%''
           OR C.Industry LIKE ''%'' + @SearchTerm + ''%''
           OR U.Name LIKE ''%'' + @SearchTerm + ''%''
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
    WHERE RowNum 0 AND 25
  '

  EXEC sp_executesql @SqlQuery, N'@SearchTerm NVARCHAR(255), @SortColumn NVARCHAR(255)', @SearchTerm, @SortColumn
END
ALTER PROCEDURE [dbo].[P_GetDashboardDataForPcKasse]
    @sale_start_date varchar(50),
    @sale_end_date varchar(50),
    @sale_by_group_startdate varchar(50),
    @sale_by_group_enddate varchar(50),
    @sale_by_product_startdate varchar(50),
    @sale_by_product_enddate varchar(50)
AS
BEGIN
     SET NOCOUNT ON;

      select SUM(Price) as Sales, [User].Name as Label from [OrderOverview]
      left join [User] ON [User].Id = Created_By
      where [OrderOverview].PcKasse_Id is not null and Created_By != 0
      AND ((@sale_start_date = '1950-01-01 00:00:00' AND @sale_end_date = '9999-01-01 00:00:00') OR ([OrderOverview].Created_On >= CONVERT(DATETIME, @sale_start_date, 102) AND [OrderOverview].Created_On <= CONVERT(DATETIME, @sale_end_date, 102)))
      group by Created_By, [User].Name;

 

      SELECT TOP(20) * FROM (select SUM(Price) as Sales, Product.Name as Label from [OrderOverview]
      left join Product ON Product.Id = Product_Id
      where [OrderOverview].PcKasse_Id is not null and Product.Name is not null
      AND ((@sale_by_product_startdate = '1950-01-01 00:00:00' AND @sale_by_product_enddate = '9999-01-01 00:00:00') OR ([OrderOverview].Created_On >= CONVERT(DATETIME, @sale_by_product_startdate, 102) AND [OrderOverview].Created_On <= CONVERT(DATETIME, @sale_by_product_enddate, 102)))
      group by Product_Id, Product.Name) AS SaleByProducts Order by Sales DESC;

      select SUM([OrderOverview].Price) as Sales, ProductGroup.Name as Label from [OrderOverview]
      left join Product ON Product.Id = Product_Id
      left join ProductGroup ON ProductGroup.Id = [OrderOverview].ProductGroupId
      where [OrderOverview].ProductGroupId is not null and [OrderOverview].PcKasse_Id is not null and ProductGroup.Name is not null
      AND ((@sale_by_group_startdate = '1950-01-01 00:00:00' AND @sale_by_group_enddate = '9999-01-01 00:00:00') OR ([OrderOverview].Created_On >= CONVERT(DATETIME, @sale_by_group_startdate, 102) AND [OrderOverview].Created_On <= CONVERT(DATETIME, @sale_by_group_enddate, 102)))
      group by [OrderOverview].ProductGroupId, ProductGroup.Name;
END
ALTER PROCEDURE [dbo].[P_GetDashboardDataForPcKasse]
AS
BEGIN
	 SET NOCOUNT ON;

	  select SUM(Price) as Sales, [User].Name as Label from [OrderOverview]
	  left join [User] ON [User].Id = Created_By
	  where [OrderOverview].PcKasse_Id is not null and Created_By != 0
	  group by Created_By, [User].Name;

	  select SUM(Price) as Sales, Product.Name as Label from [OrderOverview]
	  left join Product ON Product.Id = Product_Id
	  where [OrderOverview].PcKasse_Id is not null and Product.Name is not null
	  group by Product_Id, Product.Name;
  
	  select SUM(Price) as Sales, ProductGroup.Name as Label from [OrderOverview]
	  left join Product ON Product.Id = Product_Id
	  left join ProductGroup ON ProductGroup.Id = Product.Group_Id
	  where Group_Id is not null and [OrderOverview].PcKasse_Id is not null and ProductGroup.Name is not null
	  group by Product.Group_Id, ProductGroup.Name;
END
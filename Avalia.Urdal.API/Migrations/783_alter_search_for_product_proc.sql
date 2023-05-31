ALTER PROCEDURE [dbo].[P_SearchForProduct]
    -- Add the parameters for the stored procedure here
    @id int,
    @excludeProductId int,
    @term varchar(255)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    WITH Records AS (
    Select [Product].Id,
        [Product].Number,
        [Product].Name,
        [Product].BatchRequired,
        UnitId,
        P_Unit.Name AS UnitName,
        [Product].IsActive,
        [Product].CostPrice,
        [Product].SalesPrice,
        [Product].EarningGroupId,
        [Product].OpenStructure,
        [Product].Type,
        [Product].Operation_Type,
        [Product].Workflow_Id,
		[Product].IsPackage,
		P_Workflow.Is_Generate_WIN as ProductWorkFlow_Is_Generate_Win,
        P_Workflow.States as Workflow_States,
        [Product].Group_Id,
        [Product].Equipment,
        [Product].SetNoDiscountAndEarning,
        [Product].StockItem,
       (Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc) as ProductSupplierId
      From Product
      LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
     LEFT JOIN ProductWorkFlow AS P_Workflow ON Product.Workflow_Id = P_Workflow.Id
      WHERE Product.IsActive = 1 AND Product.Is_Rate = 0
      AND (@id = 0 OR @id = Product.Id)
      AND (@excludeProductId = 0 OR @excludeProductId != Product.Id)
    )

    Select TOP(50) 
      Records.Id,
      Number,
      Records.Name,
      Records.UnitId,
      UnitName,
      IsActive,
      BatchRequired,
      CostPrice,
      SalesPrice,
      EarningGroupId,
      OpenStructure,
      Type,
      Workflow_Id,
	  IsPackage,
	  ProductWorkFlow_Is_Generate_Win,
      Workflow_States,
      Operation_Type,
      Group_Id,
      Equipment,
      SetNoDiscountAndEarning,
      StockItem,
      AlternativeProductNumber_1,
      AlternativeProductNumber_2,
      ProductSupplier.ArticleNumber as SupplierArticleNumber,
      ProductSupplier.ArticleName as SupplierArticleName,
      ProductSupplier.IsMain
    FROM Records
    LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
    WHERE 
        (
        Number LIKE '%'+@term+'%'
        OR Records.Name LIKE '%'+@term+'%'
        OR CONCAT(Records.Number, ' ', Records.Name) LIKE '%'+@term+'%'
        OR ProductSupplier.ArticleNumber LIKE '%'+@term+'%'
        OR ProductSupplier.ArticleName LIKE '%'+@term+'%'
        OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@term+'%'
        OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@term+'%'
        )
END
CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderFinancialData]
    @margin decimal(5, 2) = 30,
    @filterdate datetime = NULL, -- filterdate is used to filter the createdon date and invoiced date.
    @orderstatus_to_exclude_ids varchar(max) = '',
    --@standard_ids varchar(max) = '',  -- andheim uses this as department. Connected directly to order. 
    @orderdepartment_ids varchar(max) = '',
	@order_numbers varchar(max) = '',
	@customerIds varchar(max) = '',
  @projectLeadIds varchar(max) = '',
  @minCreatedOn date = NULL 
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    IF @filterdate IS NULL
     SET @filterdate = GETDATE()
	SET @margin = ROUND(1 - @margin/100,2)

  -- Tenant-specific default: for NOSO databases, only include orders created on/after 2025-01-01
  DECLARE @db sysname = DB_NAME();
  IF @minCreatedOn IS NULL AND LOWER(@db) = 'digitool_nosoas_no'
    SET @minCreatedOn = '2025-01-01';

    SELECT  
      Final_raw_data.Order_Id as Id,
      Final_raw_data.Number AS Number,
      ISNULL(Department.Name, '') AS OrderDepartment, -- this one will be Department when it is available
      ISNULL(U.Name, '') AS ProjectLeader,
      C.Name AS Customer,
      ISNULL(Final_raw_data.Name, '') AS Order_Name,
      OS.Status AS OrderStatus,
      OS.Name AS OrderStatusName,
	    OT.Name AS Order_Type,
      Final_raw_data.CurrentStatus,
      Final_raw_data.Cost_Hours AS Cost_Hours,
      Final_raw_data.Cost_Materials AS Cost_Materials,
      Final_raw_data.Cost_Total AS Cost_Total,
      Final_raw_data.Invoice_reserve_w_margin AS Invoice_reserve_w_margin,
      Final_raw_data.Invoice_total_ex_vat AS Sales_total_ex_vat,
      -- Final_raw_data.Invoiced_ex_vat AS Invoiced_ex_vat,
	  ISNULL(I2.Invoiced_ex_vat, 0) AS Invoiced_ex_vat,
      Final_raw_data.Akonto_ex_vat AS Akonto_ex_vat,
      Final_raw_data.Fixed_Price AS Fixed_Price,
      --Final_raw_data.Invoice_reserve AS Invoice_reserve,
	  ISNULL(Final_raw_data.Invoice_reserve_w_margin,0) - ISNULL(I2.Invoiced_ex_vat, 0) AS Invoice_reserve,
      Invoice_reserve_w_margin - Cost_Total AS DB,
      CASE WHEN Invoice_reserve_w_margin = 0 THEN 0 ELSE ROUND((Invoice_reserve_w_margin - Cost_Total)/ Invoice_reserve_w_margin * 100 , 2 ) END AS DG,
      PODC.Name AS PODepartment
	  --@margin as margin
      --CL.Name AS Currency
    FROM (
     SELECT [Order_Id], O.Number, O.Name, O.CustomerId, O.Status, O.[Type_Id], O.CurrentStatus, O.DepartmentId, O.ProjectLead_Id, O.PowerOfficeDepartmentCodeId, --CurrencyId, 
       SUM(Cost_Hours) AS Cost_Hours, 
	   SUM(Cost_Materials) AS Cost_Materials, 
	   SUM(Cost_Total) AS Cost_Total, 
       SUM(ROUND(Cost_Total / @margin,2)) AS Invoice_reserve_w_margin, 
	   SUM(Invoice_sales_ex_vat) AS Invoice_total_ex_vat, 
	   SUM(Akonto_ex_vat) AS Akonto_ex_vat , 
       SUM(Fixed_Price) AS Fixed_Price 
     FROM (
      SELECT 
		  [Order_Id],
		  [Created_On],
		  Invoiced,
		  Is_Akonto,
		  Invoice_Date,
		  [Is_Excluded],
		  [Is_Excluded_From_Invoice]--, CurrencyId
       ,SUM(CASE WHEN [Entry_Type] = 2 THEN SUM_Cost ELSE 0 END) AS Cost_Hours
       ,SUM(CASE WHEN [Entry_Type] <> 2 AND IsPackage = 0 AND Is_Parent_Row = 0 AND IsFixedPriceRow = 0 AND Entry_Id > 0 THEN SUM_Cost ELSE 0 END) AS Cost_Materials
       ,SUM(CASE WHEN IsPackage = 0 AND Is_Parent_Row = 0 AND IsFixedPriceRow = 0 THEN SUM_Cost ELSE 0 END) AS Cost_Total
       --,ROUND(SUM(Invoice_w_margin),2) AS Invoice_w_margin 
	   ,SUM(CASE 
            WHEN Parent_Row = 0 AND PackageId = 0 AND IsFixedPriceRow = 0 AND Invoice_Date <= @filterdate THEN ROUND(Sum_Cost / @margin,2) -- removed [Is_Excluded_From_Invoice] = 0 AND [Is_Excluded] = 0 AND 
            ELSE 0 
			END) AS Invoice_w_margin --Calculated reserves based on cost with margin
       ,SUM(CASE 
			WHEN [Is_Excluded] = 0 AND [Is_Excluded_From_Invoice] = 0 AND Invoice_Date <= @filterdate AND Is_Akonto = 1 THEN  0-[Sum_Ex_Vat]
            WHEN [Is_Excluded] = 0 AND [Is_Excluded_From_Invoice] = 0 AND Invoice_Date <= @filterdate  AND Parent_Row = 0 AND PackageId = 0 THEN [Sum_Ex_Vat] 
            ELSE 0 
			END) AS Invoice_sales_ex_vat --When rows are not excluded we will add those prices to the total sales price

        ,SUM(CASE WHEN Is_Akonto >0  THEN [Sum_Ex_Vat] ELSE 0 END) AS Akonto_ex_vat -- we will include even if they are excluded for some reason
        ,SUM(CASE WHEN IsFixedPriceRow = 1 THEN [Sum_Ex_Vat] ELSE 0 END) AS Fixed_Price -- fixed price. This one is probably wrong. It contains only the values for the packages, but does not include the Fixed_price row
      FROM (
       SELECT 
         ISNULL(OO.[Order_Id], H.[Order_Id]) AS [Order_Id]
         ,ISNULL(OO.Qty, H.Working_Hours) AS Qty
         ,ISNULL(OO.Is_Akonto, 0) AS Is_Akonto
         ,ISNULL(OO.[Entry_Type], 2) AS [Entry_Type]
         ,ISNULL(OO.[Net_Price], H.CostPrice) AS Unit_Cost
         ,ISNULL(OO.[Cost], H.CostPrice* H.Working_Hours) AS Sum_Cost
         --,ROUND(ISNULL(OO.[Cost], H.CostPrice* H.Working_Hours)  / (1 - @margin/100), 2) AS Invoice_w_margin --Calculated reserves based on cost with margin
         ,ISNULL(OO.[Sum_Ex_Vat], 0) AS [Sum_Ex_Vat]
         ,ISNULL(OO.[Invoice_Id],0) AS Invoiced
         ,CONVERT(VARCHAR, ISNULL(I.Invoice_Date, DATEADD(YEAR, 10, GETDATE())), 23) AS Invoice_Date
         ,ISNULL(OO.[Is_Excluded],0) AS [Is_Excluded]
         ,ISNULL(OO.[Is_Excluded_From_Invoice],0) AS [Is_Excluded_From_Invoice]
         ,ISNULL(OO.Color,'0') AS Color
         ,ISNULL(OO.Parent_Row,0) AS Parent_Row
         --,ISNULL(I.InvoiceCurrencyId,0) AS CurrencyId
         ,CONVERT(VARCHAR, ISNULL(OO.[Created_On], H.[Start_Date]), 23) AS [Created_On]
		 ,ISNULL(OO.IsPackage,0) AS IsPackage
		 ,ISNULL(OO.Is_Parent_Row,0) AS Is_Parent_Row
		 ,ISNULL(OO.IsFixedPriceRow,0) AS IsFixedPriceRow
		 ,ISNULL(OO.PackageId,0) AS PackageId
		 ,ISNULL(OO.Entry_Id,0) AS Entry_Id

         FROM [OrderOverview] OO
       LEFT JOIN Invoice I ON I.Id = OO.Invoice_Id
       FULL OUTER JOIN 
        (SELECT H.[Id]
          ,[Type]
          ,[Order_Id]
          ,[State]
          ,[Start_Date]
          ,[Amount]
          ,[Break_Hr]
          ,[Amount]-[Break_Hr] as Working_Hours
          ,[Invoice_Id]
          -- ,[To_Invoice]
          ,[IsAddedToOverview]
          ,ISNULL(HCM.CostPrice,0) as CostPrice
         FROM [Hour] H
         LEFT JOIN [HourCostMatrix] HCM
         ON H.User_Id = HCM.UserId AND H.Work_Id = HCM.WorkTypeId
         where Type = 'working' and State IN ('delivered','approved')
         AND [Start_Date] <= @filterdate
          ) H
       ON H.Id = OO.Entry_Id AND OO.[Entry_Type] = 2 
       ) All_data
      GROUP BY [Order_Id],[Created_On],Invoiced,Is_Akonto,Invoice_Date,[Is_Excluded],[Is_Excluded_From_Invoice] --,CurrencyId
      HAVING Created_On <= @filterdate 
        -- and Is_Akonto = 1
     ) raw_data
     LEFT JOIN (
      SELECT O1.Id, O1.Number, O1.Name, O1.CustomerId, OH.Status, O1.[Type_Id], O1.Status AS CurrentStatus, O1.DepartmentId, O1.ProjectLead_Id, O1.PowerOfficeDepartmentCodeId
      FROM [Order] O1
      LEFT JOIN (
       SELECT OH1.[OrderId],OH1.[Status]
       --FROM [OrderHistory] OH
       --WHERE Oh.id IN (SELECT MAX(id) from [OrderHistory] where UpdatedOn < @filterdate GROUP By OrderId)
	   FROM 
				[OrderHistory] OH1
			INNER JOIN (
				SELECT 
					OrderId, 
					MAX(UpdatedOn) AS MaxUpdatedOn
				FROM 
					[OrderHistory]
				WHERE 
					UpdatedOn < @filterdate
				GROUP BY 
					OrderId
			) AS LatestOH
      ON OH1.OrderId = LatestOH.OrderId 
			AND OH1.UpdatedOn = LatestOH.MaxUpdatedOn
		       ) OH
  ON OH.OrderId = O1.Id
  WHERE (@minCreatedOn IS NULL OR O1.Created_On >= @minCreatedOn)
       ) O
     ON O.id = raw_data.Order_Id
     GROUP BY [Order_Id], O.Number, O.Name, O.CustomerId, O.Status, O.[Type_Id], O.CurrentStatus, O.DepartmentId, O.ProjectLead_Id, O.PowerOfficeDepartmentCodeId--, CurrencyId
     ) AS Final_raw_data

    LEFT JOIN
     (SELECT Id, [Name], [Status] FROM OrderStatusList) AS OS
     ON OS.Id = Final_raw_data.Status
	LEFT JOIN
     (SELECT Id, [Name] FROM OrderType) AS OT
     ON OT.Id = Final_raw_data.[Type_Id]
    LEFT JOIN
     (SELECT Id, [Name] FROM Customer) AS C
     ON C.Id = Final_raw_data.CustomerId
    LEFT JOIN
     (SELECT Id, [Name] FROM Department) AS Department
     ON Department.Id = Final_raw_data.DepartmentId
    LEFT JOIN
     (SELECT Id, [Name] FROM [User]) AS U
     ON U.Id = Final_raw_data.ProjectLead_Id
    --LEFT JOIN
    -- (SELECT Id, [Name] FROM CurrencyList) AS CL
    -- ON CL.Id = Final_raw_data.CurrencyId
    LEFT JOIN
     (SELECT Id, [Name] FROM PowerOfficeDepartmentCode) AS PODC
     ON PODC.Id = Final_raw_data.PowerOfficeDepartmentCodeId
	LEFT JOIN
	 ( SELECT Order_Id, SUM(Total_Sum) AS Invoiced_ex_vat 
		FROM Invoice 
		WHERE Invoice_Date  <= @filterdate 
		GROUP BY Order_Id) AS I2
	 ON I2.Order_Id = Final_raw_data.Order_Id
    WHERE Final_raw_data.Number IS NOT NULL 
      AND C.Name NOT Like '%AVALIA%'
      AND (@orderstatus_to_exclude_ids = '' OR (@orderstatus_to_exclude_ids != '' AND Final_raw_data.Status NOT IN (SELECT CAST(value AS int) FROM OPENJSON(@orderstatus_to_exclude_ids))))
      AND (@orderdepartment_ids = '' OR (@orderdepartment_ids != '' AND Final_raw_data.DepartmentId IN (SELECT CAST(value AS int) FROM OPENJSON(@orderdepartment_ids))))
	  AND (@order_numbers = '' OR (@order_numbers != '' AND Final_raw_data.Number IN (SELECT CAST(value AS int) FROM OPENJSON(@order_numbers))))
	  AND (@customerIds = '' OR (Final_raw_data.CustomerId IN (SELECT value FROM OPENJSON(@customerIds))))
	  AND (@projectLeadIds = '' OR (Final_raw_data.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
    ORDER BY Final_raw_data.Number

    EXEC sp_recompile [P_GetOrderFinancialData];
END

         -- not used at the moment
         -- ,ISNULL(OO.[To_Invoice], H.[To_Invoice]) AS [To_Invoice]
         -- ,ISNULL(OO.[Base_Price], 0) AS Unit_Price
         -- ,ISNULL(OO.[Price], 0) AS Sum_incl_VAT 
         --,ROUND(ISNULL(OO.[Cost], H.CostPrice* H.Working_Hours)  / (1 - @margin/100), 2) - ISNULL(OO.[Cost], H.CostPrice* H.Working_Hours) AS [DB]
         --,ISNULL(OO.[DG], 0) AS [DG]
  --     ,ROUND(SUM(SUM_Cost) / @margin - SUM(CASE WHEN Invoiced >0 AND Invoice_Date <= @filterdate AND Is_Akonto = 1 THEN 0-[Sum_Ex_Vat] 
		--										  WHEN Invoiced >0 AND Invoice_Date <= @filterdate THEN [Sum_Ex_Vat]
		--										  ELSE 0 END) ,2) AS Invoice_reserve
		--,ROUND(SUM(CASE WHEN Invoice_Date <= @filterdate AND Parent_Row = 0 AND PackageId = 0 AND IsFixedPriceRow = 0 -- removed [Is_Excluded] = 0 AND [Is_Excluded_From_Invoice] = 0 AND
		--				THEN Sum_Cost
		--				ELSE 0 END) / @margin - 
		--			SUM(CASE WHEN Invoiced >0 AND Invoice_Date <= @filterdate AND Is_Akonto = 1 THEN 0-[Sum_Ex_Vat] 
		--					  WHEN Invoiced >0 AND Invoice_Date <= @filterdate AND Parent_Row = 0 AND PackageId = 0 THEN [Sum_Ex_Vat]
		--					  ELSE 0 END) ,2) AS Invoice_reserve1
		        --,SUM(CASE WHEN Invoiced >0 AND Invoice_Date <= @filterdate AND Is_Akonto > 0 THEN 0-[Sum_Ex_Vat]
        --    WHEN Invoiced >0 AND Invoice_Date <= @filterdate THEN [Sum_Ex_Vat]
        --    ELSE 0 END) AS Invoiced_ex_vat -- records with invoice are summed 
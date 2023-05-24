Alter table Product
Add
	EarningGroupId int
GO

UPDATE Product
SET EarningGroupId = CASE 
    WHEN Product.EarningGroups = '[]' THEN NULL
    ELSE 
        CASE WHEN CHARINDEX(',', Product.EarningGroups) > 0
            THEN CAST(SUBSTRING(Product.EarningGroups, CHARINDEX('[', Product.EarningGroups) + 1, CHARINDEX(',', Product.EarningGroups) - CHARINDEX('[', Product.EarningGroups) - 1) AS INT)
            ELSE CAST(SUBSTRING(Product.EarningGroups, CHARINDEX('[', Product.EarningGroups) + 1, LEN(Product.EarningGroups) - CHARINDEX('[', Product.EarningGroups) - 1) AS INT)
        END
END
WHERE Product.EarningGroups IS NOT NULL AND Product.EarningGroups != ''

GO

EXEC sp_rename 'Product.EarningGroups', 'EarningGroups_Renamed', 'COLUMN';
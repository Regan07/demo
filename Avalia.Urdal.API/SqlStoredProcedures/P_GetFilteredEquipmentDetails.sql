CREATE OR ALTER   PROCEDURE [dbo].[P_GetFilteredEquipmentDetails]
    @jsonFilter NVARCHAR(MAX)
AS
BEGIN
    -- Create a temporary table to hold the filter criteria
    CREATE TABLE #TempFilter
    (
        EquipmentDetailId INT,
        EquipmentDetailText NVARCHAR(MAX),
        EquipmentDetailOptionValue NVARCHAR(MAX),
        EquipmentDetailNumericValueFrom DECIMAL(18, 2) NULL,
        EquipmentDetailNumericValueTill DECIMAL(18, 2) NULL
    );

    -- Parse the JSON and insert into the temporary table
    INSERT INTO #TempFilter (EquipmentDetailId, EquipmentDetailText, EquipmentDetailOptionValue, EquipmentDetailNumericValueFrom, EquipmentDetailNumericValueTill)
    SELECT 
        EquipmentDetailId,
        EquipmentDetailText,
        EquipmentDetailOptionValue,
        EquipmentDetailNumericValueFrom,
        EquipmentDetailNumericValueTill
    FROM 
        OPENJSON(@jsonFilter)
    WITH 
    (
        EquipmentDetailId INT,
        EquipmentDetailText NVARCHAR(MAX),
        EquipmentDetailOptionValue NVARCHAR(MAX),
        EquipmentDetailNumericValueFrom DECIMAL(18, 2),
        EquipmentDetailNumericValueTill DECIMAL(18, 2)
    );

    -- Select equipment details based on the filter criteria
    SELECT 
        epd.EquipmentId,
        epd.EquipmentDetailId,
        ed.InputType AS InputType,
        epd.Text AS EquipmentDetailText,
        epd.NumericValue AS EquipmentDetailNumericValue,
        epd.OptionValue AS EquipmentDetailOptionValue,
		IIF((EXISTS (
            SELECT 1
            FROM #TempFilter f
            WHERE 
                f.EquipmentDetailId = epd.EquipmentDetailId 
                AND ((ed.InputType = 'text' And  (epd.Text Like '%'+ f.EquipmentDetailText +'%'))
						OR (ed.InputType = 'number' And 
								((EquipmentDetailNumericValueFrom > 0 AND EquipmentDetailNumericValueTill > 0 AND (epd.NumericValue >= EquipmentDetailNumericValueFrom AND epd.NumericValue <= EquipmentDetailNumericValueTill))
									OR (EquipmentDetailNumericValueFrom >= 0 AND EquipmentDetailNumericValueTill = 0 AND (epd.NumericValue >= EquipmentDetailNumericValueFrom))
									OR (EquipmentDetailNumericValueFrom = 0 AND EquipmentDetailNumericValueTill >= 0 AND (epd.NumericValue <= EquipmentDetailNumericValueTill))
									)
								
								)
						 or (ed.InputType = 'select' And (f.EquipmentDetailOptionValue = epd.OptionValue))
						)
				))  
				, 1, 0) As IsFilterSucceed
    FROM EquipmentDetailType epd
    left JOIN  EquipmentDetail ed ON epd.EquipmentDetailId = ed.Id
    --WHERE 
    --    EXISTS (
    --        SELECT 1
    --        FROM #TempFilter f
    --        WHERE 
    --            f.EquipmentDetailId = epd.EquipmentDetailId 
    --            AND ((ed.InputType = 'text' And  (epd.Text Like '%'+ f.EquipmentDetailText +'%'))
				--		OR (ed.InputType = 'number' And (epd.NumericValue >= EquipmentDetailNumericValueFrom AND epd.NumericValue <= EquipmentDetailNumericValueTill))
				--		 or (ed.InputType = 'select' And (f.EquipmentDetailOptionValue = epd.OptionValue))
				--		)
    --    )

    -- Drop the temporary table
    DROP TABLE #TempFilter;
END;
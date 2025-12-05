UPDATE fc
SET 
    fc.DefaultValue = CASE 
        -- If end_of_year is enabled
        WHEN ISNULL(TRY_CAST(sc.setorderdateasendofyear AS BIT), 0) = 1 THEN 'end_of_year'
        -- If next_30th_day is enabled
        WHEN ISNULL(TRY_CAST(sc.setorderenddate_next30thday AS BIT), 0) = 1 THEN 'next_30th_day'
        -- Default to 'today' if neither is set
        ELSE 'on_order_start_date'
    END
FROM FieldCustomization fc
CROSS JOIN (
    SELECT TOP (1) 
        setorderdateasendofyear,
        setorderenddate_next30thday
    FROM SystemConfiguration
    ORDER BY Id
) sc
WHERE fc.Module = 'order' AND fc.FieldName = 'enddate';
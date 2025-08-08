-- Update user preferences with default columns in correct order
WITH AllColumns AS (
    SELECT column_name, ROW_NUMBER() OVER (ORDER BY (SELECT 1)) as sort_order
    FROM (VALUES 
        ('zonevalue'),
		('number'),
		('description'),
		('qty'),
		('productunit_name'),
		('cost_price'),
		('costearning_percentage'),
		('base_price'),
		('discount'),
		('earning_percentage'),
		('sum_ex_vat'),
		('saleaccountnumber'),
		('vat'),
		('price'),
		('db'),
		('dg'),
		('product_available')
    ) AS cols(column_name)
),
DefaultColumns AS (
    SELECT column_name FROM (VALUES 
        ('number'),
        ('description'),
        ('qty'),
        ('cost_price'),
        ('base_price'),
        ('price')
    ) AS defaults(column_name)
),
UserPreferences AS (
    SELECT value as column_name
    FROM ListConfiguration
    CROSS APPLY OPENJSON(VisibleColumns) AS json_values
    WHERE Module = 'offer_overview_list'
),
CombinedColumns AS (
    SELECT ac.column_name, ac.sort_order
    FROM AllColumns ac
    WHERE ac.column_name IN (
        SELECT column_name FROM DefaultColumns
        UNION
        SELECT column_name FROM UserPreferences
    )
)
UPDATE ListConfiguration 
SET VisibleColumns = (
    SELECT '[' + STRING_AGG('"' + column_name + '"', ',') WITHIN GROUP (ORDER BY sort_order) + ']'
    FROM CombinedColumns
)
WHERE Module = 'offer_overview_list'

GO

-- Update user preferences with default columns in correct order
WITH AllColumns AS (
    SELECT column_name, ROW_NUMBER() OVER (ORDER BY (SELECT 1)) as sort_order
    FROM (VALUES 
        ('zonevalue'),
        ('number'),
        ('description'),
        ('productgroupname'),
        ('supplier_invoicenumber'),
        ('supplierinvoicedate'),
        ('created_at_info'),
        ('invoiced'),
        ('fieldofexpertise_name'),
        ('qty'),
        ('to_invoice'),
        ('productunit_name'),
        ('cost_price'),
        ('costearning_percentage'),
        ('base_price'),
        ('kickback'),
        ('discount'),
        ('earning_percentage'),
        ('akontoexclvat'),
        ('akontoinclvat'),
        ('sum_ex_vat'),
        ('saleaccountnumber'),
        ('costaccountnumber'),
        ('vat'),
        ('price'),
        ('cost'),
        ('db'),
        ('dg'),
        ('supplier'),
        ('product_onstock'),
        ('product_available'),
        ('warehouseid'),
        ('locationid'),
        ('batchnumber'),
        ('packedqty'),
        ('datasheet')
    ) AS cols(column_name)
),
DefaultColumns AS (
    SELECT column_name FROM (VALUES 
        ('number'),
        ('description'),
        ('qty'),
        ('to_invoice'),
        ('cost_price'),
        ('base_price'),
        ('price')
    ) AS defaults(column_name)
),
UserPreferences AS (
    SELECT value as column_name
    FROM ListConfiguration
    CROSS APPLY OPENJSON(VisibleColumns) AS json_values
    WHERE Module = 'order_overview_list'
),
CombinedColumns AS (
    SELECT ac.column_name, ac.sort_order
    FROM AllColumns ac
    WHERE ac.column_name IN (
        SELECT column_name FROM DefaultColumns
        UNION
        SELECT column_name FROM UserPreferences
    )
)
UPDATE ListConfiguration 
SET VisibleColumns = (
    SELECT '[' + STRING_AGG('"' + column_name + '"', ',') WITHIN GROUP (ORDER BY sort_order) + ']'
    FROM CombinedColumns
)
WHERE Module = 'order_overview_list'
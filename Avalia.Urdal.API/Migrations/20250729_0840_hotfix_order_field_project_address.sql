-- Step 1: Get order fields into a table variable
DECLARE @OrderFields TABLE (FieldName NVARCHAR(100), ShowInsidePanelOnPwa BIT);
INSERT INTO @OrderFields (FieldName, ShowInsidePanelOnPwa)
SELECT FieldName, ShowInsidePanelOnPwa
FROM FieldCustomization
WHERE [Module] = 'order' AND [Type] = 'field';

-- Step 2: Get top section fields
DECLARE @TopSectionFields TABLE (FieldName NVARCHAR(100), ShowInsidePanelOnPwa BIT);
INSERT INTO @TopSectionFields
SELECT FieldName, ShowInsidePanelOnPwa
FROM @OrderFields
WHERE FieldName IN ('customerid', 'contact_id', 'contactphone', 'deliveryaddress', 'status', 'customerphone');

-- Step 3: Get detail panel fields
DECLARE @DetailPanelFields TABLE (FieldName NVARCHAR(100), ShowInsidePanelOnPwa BIT);
INSERT INTO @DetailPanelFields
SELECT FieldName, ShowInsidePanelOnPwa
FROM @OrderFields
WHERE FieldName NOT IN ('customerid', 'contact_id', 'contactphone', 'deliveryaddress', 'status', 'customerphone');

-- Step 4: Run the logic
IF NOT EXISTS (
    SELECT 1 FROM @TopSectionFields WHERE ShowInsidePanelOnPwa = 1
) AND NOT EXISTS (
    SELECT 1 FROM @DetailPanelFields WHERE ShowInsidePanelOnPwa = 0
)
BEGIN
    IF EXISTS (
        SELECT 1 FROM @OrderFields WHERE FieldName = 'projectaddressid' AND ShowInsidePanelOnPwa = 1
    )
    BEGIN
        Update FieldCustomization Set ShowInsidePanelOnPwa = 0  Where Module = 'order' and FieldName = 'projectaddressid';
    END
END
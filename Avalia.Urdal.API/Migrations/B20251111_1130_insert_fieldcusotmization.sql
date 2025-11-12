-- Check and insert only if not exists
IF NOT EXISTS (
    SELECT 1
    FROM [FieldCustomization]
    WHERE Module = 'equipment'
      AND FieldName = 'equipmentareaid'
)
BEGIN
    INSERT INTO [FieldCustomization] (
        Module,
        FieldName,
        Label,
        OrderIndex,
        IsVisible,
        IsRequired,
        IsVisibleInPwa,
        Type
    )
    VALUES (
        'equipment',
        'equipmentareaid',
        'message.equipment.equipmentarea',
        43,
        0,
        0,
        0,
        'field'
    );

    PRINT 'Inserted new FieldCustomization record for equipmentareaid.';
END
ELSE
BEGIN
    PRINT 'Record already exists. No insert performed.';
END;

-- Check and insert only if not exists
IF NOT EXISTS (
    SELECT 1
    FROM [FieldCustomization]
    WHERE Module = 'inspection'
      AND FieldName = 'worktypeid'
)
BEGIN
    INSERT INTO [FieldCustomization] (
        Module, FieldName, Label, 
        OrderIndex, IsVisible, IsRequired, IsVisibleInPwa,
        Type
    )
    VALUES (
        'inspection', 'worktypeid', 'message.inspection.workType',
        3, 1, 1, 0, 'field');
END
ELSE
BEGIN
    PRINT 'Record already exists. No insert performed.';
END;

GO

-- Mark the migration as executed

INSERT INTO InspectionWorkType ([Name], [IsActive], [IsDefault]) VALUES ('Standard', 1, 1);

GO

Update Inspection Set WorkTypeId = 1;

GO

Update [InspectionHistory] Set WorkTypeId = 1;

GO
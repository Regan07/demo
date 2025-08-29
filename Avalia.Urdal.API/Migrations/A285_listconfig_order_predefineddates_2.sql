UPDATE [ListConfiguration]
SET VisibleColumns = REPLACE(VisibleColumns, ',"predefinedPeriod"', '')
WHERE Module = 'order_filter_list'

GO

UPDATE ListConfiguration
SET VisibleColumns = STUFF(
    VisibleColumns,
    CHARINDEX('"fromDatePicker"', VisibleColumns),
    0,
    '"predefinedPeriod",'
)
WHERE Module = 'order_filter_list';
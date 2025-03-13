UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'predefinedPeriod') WHERE Module = 'order_filter_list'

GO
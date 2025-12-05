
UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'rentalinvoicetype') WHERE Module = 'order_filter_list'
GO
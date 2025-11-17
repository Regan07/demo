UPDATE ListConfiguration 
SET VisibleColumns = '["customerid","projectleadid","department_ids","responsible","type","status","zipfrom","predefinedPeriod","fromDatePicker","toDatePicker","projectaddress_id","projectids","standard","havingsupplierinvoicesonly","latestbookingstatus","bookingsentconfirmation","ourreference","invoicedStateWithUninvoicedLines","citiesfilter","customerwantservicecontract","enoughstockforpacking", "rentalinvoicetype"]' 
WHERE Module = 'order_filter_list'
GO

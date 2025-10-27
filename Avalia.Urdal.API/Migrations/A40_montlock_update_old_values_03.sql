UPDATE MonthLock
SET UntilDate = EOMONTH(DATEFROMPARTS([Year], [Month], 1));
GO
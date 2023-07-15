UPDATE DashboardWidget SET IsEnabled = 0 WHERE [ActionFor] = 'totalOfferThisMonth';
UPDATE DashboardWidget SET IsEnabled = 0 WHERE [ActionFor] = 'totalOfferThisYear';

GO

Alter table OrderOverview

Add
	Is_Locked bit default 0;
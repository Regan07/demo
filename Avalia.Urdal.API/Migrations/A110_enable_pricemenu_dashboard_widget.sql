UPDATE [WebPage] SET IsEnabled = 1 WHERE Path = '/hour_pricing';
GO

UPDATE [DashboardWidget] set IsEnabled = 1 where ActionFor = 'rentalAverage';
GO


UPDATE [DashboardWidget] set IsEnabled = 1 where ActionFor = 'rentedOutAverage';
GO
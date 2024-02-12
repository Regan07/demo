UPDATE [WebPage] SET IsEnabled = 0 WHERE Path = '/hour_pricing';
GO

UPDATE [DashboardWidget] set IsEnabled = 0 where ActionFor = 'rentalAverage';
GO


UPDATE [DashboardWidget] set IsEnabled = 0 where ActionFor = 'rentedOutAverage';
GO

INSERT INTO [dbo].[DashboardWidget]
           ([ActionFor]
           ,[BackgroundColor]
           ,[Icon]
           ,[Module]
           ,[IsEnabled]
           ,[Title], 
            [RoutePath])
     VALUES
           ('totalOfferValueThisMonth'
           ,'#578cb6'
           ,'mdi-chart-areaspline'
           ,'offer_widget'
           ,0
           ,'message.dashboardWidget.totalOfferValueCreatedThisMonth'
           , N'/offers')
GO

INSERT INTO [dbo].[DashboardWidget]
           ([ActionFor]
           ,[BackgroundColor]
           ,[Icon]
           ,[Module]
           ,[IsEnabled]
           ,[Title],
           [RoutePath])
     VALUES
           ('totalOfferValueThisYear'
           ,'#578cb6'
           ,'mdi-chart-areaspline'
           ,'offer_widget'
           ,0
           ,'message.dashboardWidget.totalOfferValueCreatedThisYear'
           , N'/offers')
GO
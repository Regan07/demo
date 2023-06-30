INSERT INTO [dbo].[DashboardWidget]
           ([ActionFor]
           ,[BackgroundColor]
           ,[Icon]
           ,[Module]
           ,[IsEnabled]
           ,[Title])
     VALUES
           ('totalOfferThisMonth'
           ,'#578cb6'
           ,'mdi-chart-areaspline'
           ,'offer_widget'
           ,1
           ,'message.dashboardWidget.totalOfferThisMonth')
GO

INSERT INTO [dbo].[DashboardWidget]
           ([ActionFor]
           ,[BackgroundColor]
           ,[Icon]
           ,[Module]
           ,[IsEnabled]
           ,[Title])
     VALUES
           ('totalOfferThisYear'
           ,'#578cb6'
           ,'mdi-chart-areaspline'
           ,'offer_widget'
           ,1
           ,'message.dashboardWidget.totalOfferThisYear')
GO
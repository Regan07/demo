INSERT INTO [dbo].[WebPage]
    ([Name_EN]
    ,[Name_NO]
    ,[Name_PO]
    ,[Name_SW]
    ,[IsEnabled]
    ,[Path]
    ,[ModuleId]
    ,[Url]
    ,[Icon]
    ,[Order_No]
    ,[Is_Mobile_Page]
    ,[Parent_Id]
    ,[Is_Setting_Page]
    ,[TranslationKey])
VALUES
    ('Invoice Reserve'
    ,'Faktura reserve'
    ,'Invoice Reserve'
    ,'Invoice Reserve'
    ,1
    ,'/invoice_reserve_report'
    ,null
    ,null
    ,'mdi-currency-eur'
    ,21
    ,0
    ,16
    ,0
    ,'layout.invoiceReport');
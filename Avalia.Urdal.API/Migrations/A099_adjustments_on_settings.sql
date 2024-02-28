UPDATE [WebPage] set IsEnabled = 0 where Path = '/invoice_settings'

GO

UPDATE [WebPage] set IsEnabled = 0 WHERE Icon = 'mdi-tape-measure' AND Path is null AND Is_Setting_Page = 1 AND Parent_Id = 0

GO

UPDATE [WebPage] SET Name_EN = 'Measures status', Name_NO = 'Status tiltak', Name_PO = 'Measures status', Name_SW = 'Measures status', Parent_Id = (SELECT TOP(1) Id FROM WebPage Where Is_Setting_Page = 1 AND TranslationKey = 'layout.evenReport')
	WHERE Path = '/measures_status'

GO

UPDATE [WebPage] set Parent_Id = (SELECT TOP(1) Id FROM WebPage where Path is null AND TranslationKey = 'layout.systemSettings') where Path = '/permissions'

GO

UPDATE [WebPage] set Parent_Id = (SELECT TOP(1) Parent_Id FROM WebPage where Path = '/product_units') where Path = '/grossmargins'

GO

DECLARE @InsertedIDs TABLE (ID INT);

INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[IsEnabled]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page]
           ,[Name_PO]
           ,[Name_SW])
    OUTPUT INSERTED.ID INTO @InsertedIDs
    VALUES
        ('Finance'
        ,'Økonomi'
        ,1
        ,'mdi-finance'
        ,24
        ,0
        ,0
        ,1
        ,'Finance'
        ,'Finance')


UPDATE [WebPage] set Parent_Id = (SELECT ID FROM @InsertedIDs) where Path = '/salesaccounts'
UPDATE [WebPage] set Parent_Id = (SELECT ID FROM @InsertedIDs) where Path = '/currencies'
UPDATE [WebPage] set Parent_Id = (SELECT ID FROM @InsertedIDs) where Path = '/expense_payment_type'
UPDATE [WebPage] set Parent_Id = (SELECT ID FROM @InsertedIDs) where Path = '/product_tax'

GO

UPDATE [WebPage] set IsEnabled = 0 WHERE Icon = 'mdi-wallet-outline' AND Path is null AND Is_Setting_Page = 1 AND Parent_Id = 0

GO
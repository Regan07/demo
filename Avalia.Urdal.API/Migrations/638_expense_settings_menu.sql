INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
                VALUES (N'Expense', N'Utlegg', 1, NULL, NULL, NULL, N'mdi-wallet-outline', 57, 0, 0, 1)
GO


INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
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
           ('Expense payment type'
           ,'Betalingstype utlegg'
           ,1
           ,'/expense_payment_type'
           ,null
           ,null
           ,'mdi-wallet-plus-outline'
           ,51
           ,0
           ,0
           ,1
           ,'layout.expensePaymentType');
Go

Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Name_NO = 'Utlegg' and Is_Setting_Page = 1 and Order_No = 57) where Path = '/expense_payment_type';
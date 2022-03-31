GO
IF OBJECT_ID('dbo.[UC_InvoiceNumber]') IS NOT NULL 
 begin
    ALTER TABLE dbo.[Invoice] DROP CONSTRAINT UC_InvoiceNumber
   end
GO
IF OBJECT_ID('dbo.[UC_ProjectNumber]') IS NOT NULL 
 begin
    ALTER TABLE dbo.[Project] DROP CONSTRAINT UC_ProjectNumber
   end
Go
  IF NOT EXISTS (select * from WebPage where Path like '%/offers')
   BEGIN
    INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
    VALUES (N'Offers', N'tilbud', 0, N'/offers', NULL, NULL, N'mdi-tag-multiple', 8, 0, 0, 0)
   END



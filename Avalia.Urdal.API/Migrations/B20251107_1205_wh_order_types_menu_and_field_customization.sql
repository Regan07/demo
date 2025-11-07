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
               ('Warehouse order types'
               ,'Warehouse order types'
               ,1
               ,'/wh_order_types'
               ,null
               ,null
               ,'mdi-view-list'
               ,51
               ,0
               ,0
               ,1
               ,'common.type');
GO

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE [Path] = '/wh_segments' and Is_Setting_Page = 1) where Path = '/wh_order_types';
GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [Type], [IsVisibleInPwa], [ShowInsidePanelOnPwa])
VALUES 
    ('supplierorder', 'warehouseordertypeid', 'message.common.type', 21, 0, 0, 'field', 0, 0);
GO

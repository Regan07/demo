IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickedMaterialCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'pickedMaterialCost', N'Picked material cost', N'Materialkostnad plukket', N'Picked material cost', N'Picked material cost')
END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = N'Materialkostnad plukket',[En_Value] = N'Picked material cost',[Po_Value] = N'Picked material cost',[Sw_Value] = N'Picked material cost' where [SectionKey] = 'order' AND [Key] = 'pickedMaterialCost'
    END;
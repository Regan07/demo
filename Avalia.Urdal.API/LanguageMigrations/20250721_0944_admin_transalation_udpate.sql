IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'productionText')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'productionText', N'Production', N'Produksjon', N'Produksjon', N'Produksjon')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Vis alle mine ordre' where [SectionKey] = 'production' AND [Key] = 'productionText'
    END;
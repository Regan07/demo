IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierOrder' AND [Key] = 'setStatusToDraftOnCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierOrder', N'setStatusToDraftOnCreation', N'Set warehouse order status to Draft when creating from sale order', N'Sett lagerordrestatus til Kladd ved opprettelse fra salgsordre', N'Ustaw status zamówienia magazynowego na Szkic podczas tworzenia z zamówienia sprzedaży', N'Ställ in lagerstatus till Utkast när du skapar från försäljningsorder')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierOrder' AND [Key] = 'setStatusToDraftHint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierOrder', N'setStatusToDraftHint', N'When enabled, warehouse orders created from sale orders will start with Draft status instead of Ordered status', N'Når aktivert vil lagerordrer opprettet fra salgsordrer starte med Kladd-status i stedet for Bestilt-status', N'Po włączeniu zamówienia magazynowe utworzone z zamówień sprzedaży rozpoczną się ze statusem Szkic zamiast statusu Zamówione', N'När aktiverat kommer lagerorder som skapas från försäljningsorder att börja med status Utkast istället för status Beställd')
END;
GO
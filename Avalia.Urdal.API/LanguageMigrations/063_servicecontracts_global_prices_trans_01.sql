IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'updatesalespricetitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'updatesalespricetitle',
        N'Update sales price for servicecontracts',
        N'Oppdater salgspriser for serviceavtaler',
        N'Update sales price for servicecontracts',
        N'Update sales price for servicecontracts'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'updatesalespricecheckbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'updatesalespricecheckbox',
        N'I accept that prices for all active service contracts will be updated',
        N'Jeg bekrefter at jeg ønsker å oppdatere priser for alle aktive avtaler',
        N'I accept that prices for all active service contracts will be updated',
        N'I accept that prices for all active service contracts will be updated'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'calculatenewprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'calculatenewprice',
        N'Calculate new price',
        N'Calculate new price',
        N'Calculate new price',
        N'Calculate new price'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'newindex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'newindex',
        N'New index',
        N'New index',
        N'New index',
        N'New index'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'roundby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'roundby',
        N'Round by',
        N'Round by',
        N'Round by',
        N'Round by'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'changeinpercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'changeinpercentage',
        N'Change in %',
        N'Change in %',
        N'Change in %',
        N'Change in %'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'priceupdatedbyindex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'priceupdatedbyindex',
        N'Prices updated to new index {indexvalue} rounded by {roundbyvalue}',
        N'Prices updated to new index {indexvalue} rounded by {roundbyvalue}',
        N'Prices updated to new index {indexvalue} rounded by {roundbyvalue}',
        N'Prices updated to new index {indexvalue} rounded by {roundbyvalue}'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'priceupdatedbypercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'priceupdatedbypercentage',
        N'Prices updated by {percentage} % rounded by {roundbyvalue}',
        N'Prices updated by {percentage} % rounded by {roundbyvalue}',
        N'Prices updated by {percentage} % rounded by {roundbyvalue}',
        N'Prices updated by {percentage} % rounded by {roundbyvalue}'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'permissionglobalupdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'permissionglobalupdate',
        N'Price adjustment (Global)',
        N'Price adjustment (Global)',
        N'Price adjustment (Global)',
        N'Price adjustment (Global)'
    )
END
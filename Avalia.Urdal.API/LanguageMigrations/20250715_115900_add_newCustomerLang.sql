IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orders' AND [Key] = 'newCustomerHasADifferent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (
        N'orders',
        N'newCustomerHasADifferent',
        N'New customer has a different',
        N'Kunde er endret. Ny kunde har andre innstillinger for',
        N'New customer has a different',
        N'New customer has a different'
    )
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'orders' AND [Key] = 'pricesWillHaveToBeRecalculated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (
        N'orders',
        N'pricesWillHaveToBeRecalculated',
        N'Prices will have to be recalculated based on new customer settings. Would you like to continue?',
        N'Priser blir beregnet på nytt. Vil du fortsette?',
        N'Prices will have to be recalculated based on new customer settings. Would you like to continue?',
        N'Prices will have to be recalculated based on new customer settings. Would you like to continue?'
    )
END;
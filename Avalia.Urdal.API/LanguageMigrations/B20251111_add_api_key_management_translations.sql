-- Add translations for API Key Management feature

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'apiKeyManagement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'apiKeyManagement', N'API Key Management', N'API-nøkkelhåndtering', N'Zarządzanie kluczami API', N'API-nyckelhantering')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'generateNewApiKey')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'generateNewApiKey', N'Generate New API Key', N'Generer ny API-nøkkel', N'Wygeneruj nowy klucz API', N'Generera ny API-nyckel')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'apiKeyGeneratedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'apiKeyGeneratedSuccess', N'API Key Generated Successfully!', N'API-nøkkel generert vellykket!', N'Klucz API wygenerowany pomyślnie!', N'API-nyckel genererad framgångsrikt!')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'clientId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'clientId', N'Client ID', N'Klient-ID', N'Identyfikator klienta', N'Klient-ID')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'clientSecret')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'clientSecret', N'Client Secret', N'Klienthemmelighet', N'Sekret klienta', N'Klienthemlighet')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'viewSecret')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'viewSecret', N'View Secret', N'Vis hemmelighet', N'Pokaż sekret', N'Visa hemlighet')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'copySecretWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'copySecretWarning', N'Please copy the Client Secret now. You won''t be able to see it again without revealing it.', N'Vennligst kopier klienthemmeligheten nå. Du vil ikke kunne se den igjen uten å vise den.', N'Skopiuj sekret klienta teraz. Nie będzie można go ponownie zobaczyć bez ujawnienia.', N'Vänligen kopiera klienthemligheten nu. Du kommer inte att kunna se den igen utan att avslöja den.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'existingApiKeys')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'existingApiKeys', N'Existing API Keys', N'Eksisterende API-nøkler', N'Istniejące klucze API', N'Befintliga API-nycklar')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'noApiKeysFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'noApiKeysFound', N'No API keys found', N'Ingen API-nøkler funnet', N'Nie znaleziono kluczy API', N'Inga API-nycklar hittades')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'apiKeyGenerated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'apiKeyGenerated', N'API key generated successfully', N'API-nøkkel generert vellykket', N'Klucz API wygenerowany pomyślnie', N'API-nyckel genererad framgångsrikt')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'secretRevealed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'secretRevealed', N'Secret revealed successfully', N'Hemmelighet avslørt vellykket', N'Sekret ujawniony pomyślnie', N'Hemlighet avslöjad framgångsrikt')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'lastUsed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'lastUsed', N'Last Used', N'Sist brukt', N'Ostatnio używany', N'Senast använd')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'usageCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'usageCount', N'Usage Count', N'Bruksteller', N'Liczba użyć', N'Användningsräknare')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'rateLimit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'admin', N'rateLimit', N'Rate Limit/Hour', N'Rategrense/time', N'Limit stawek/godzinę', N'Begränsning/timme')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'copiedToClipboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'copiedToClipboard', N'Copied to clipboard', N'Kopiert til utklippstavle', N'Skopiowano do schowka', N'Kopierat till urklipp')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'copyFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'copyFailed', N'Failed to copy to clipboard', N'Kunne ikke kopiere til utklippstavle', N'Nie udało się skopiować do schowka', N'Det gick inte att kopiera till urklipp')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'errorLoadingData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'errorLoadingData', N'Error loading data', N'Feil ved lasting av data', N'Błąd ładowania danych', N'Fel vid laddning av data')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'errorOccurred')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'errorOccurred', N'An error occurred', N'En feil oppstod', N'Wystąpił błąd', N'Ett fel uppstod')
END;

GO

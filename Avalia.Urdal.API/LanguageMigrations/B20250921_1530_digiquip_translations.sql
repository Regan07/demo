-- Migration file for Digiquip integration translation keys
-- Date: 2025-09-21 15:30
-- Description: Adding translation keys for barcode checking and integration status functionality

-- Barcode conflict warning message
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'barcodeConflictWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'barcodeConflictWarning', N'This equipment has a barcode conflict with Digiquip', N'Dette utstyret har en strekkodekonflikt med Digiquip', N'This equipment has a barcode conflict with Digiquip', N'This equipment has a barcode conflict with Digiquip')
END;

-- General integration error message
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'integrationError')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'integrationError', N'Integration error', N'Integrasjonsfeil', N'Integration error', N'Integration error')
END;

-- Yes and set values action button
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'yesAndSetValues')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'yesAndSetValues', N'Yes and set values', N'Ja og sett verdier', N'Yes and set values', N'Yes and set values')
END;

-- Additional information label
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'additionalInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'additionalInfo', N'Additional Info', N'Tilleggsinformasjon', N'Additional Info', N'Additional Info')
END;

-- Identifier exists header
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'identifierExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'identifierExists', N'Identifier Exists', N'Identifikator eksisterer', N'Identifier Exists', N'Identifier Exists')
END;

-- Identifier exists message template
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'identifierExistsMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'identifierExistsMessage', N'The identifier already exists in Digiquip with different values:', N'Identifikatoren eksisterer allerede i Digiquip med forskjellige verdier:', N'The identifier already exists in Digiquip with different values:', N'The identifier already exists in Digiquip with different values:')
END;

-- Already exists in Digiquip warning
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'alreadyExistsInDigiquip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'alreadyExistsInDigiquip', N'Already exists in Digiquip', N'Eksisterer allerede i Digiquip', N'Already exists in Digiquip', N'Already exists in Digiquip')
END;

-- Would you like to connect prompt
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'wouldYouLikeToConnect')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'digiquip', N'wouldYouLikeToConnect', N'Would you like to connect to this equipment?', N'Ønsker du å koble til dette utstyret?', N'Would you like to connect to this equipment?', N'Would you like to connect to this equipment?')
END;
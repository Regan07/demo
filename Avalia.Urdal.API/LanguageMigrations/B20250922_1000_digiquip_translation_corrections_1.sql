-- Migration file for Digiquip translation corrections
-- Date: 2025-09-22 10:00
-- Description: Updating translation values based on client feedback

-- Update identifierExists translation
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'identifierExists')
BEGIN
    UPDATE [dbo].[Translation] 
    SET [En_Value] = N'Indentifier exists',
        [No_Value] = N'Utstyr funnet'
    WHERE [SectionKey] = 'digiquip' AND [Key] = 'identifierExists'
END
ELSE
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'digiquip', N'identifierExists', N'Indentifier exists', N'Utstyr funnet', N'Indentifier exists', N'Indentifier exists')
END;

-- Update identifierExistsMessage translation
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'identifierExistsMessage')
BEGIN
    UPDATE [dbo].[Translation] 
    SET [En_Value] = N'The identifier for equipment with {0} already exists',
        [No_Value] = N'Utstyr med {0} finnes i Digiquip allerede.'
    WHERE [SectionKey] = 'digiquip' AND [Key] = 'identifierExistsMessage'
END
ELSE
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'digiquip', N'identifierExistsMessage', N'The identifier for equipment with {0} already exists', N'Utstyr med {0} finnes i Digiquip allerede.', N'The identifier for equipment with {0} already exists', N'The identifier for equipment with {0} already exists')
END;

-- Update wouldYouLikeToConnect translation
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'wouldYouLikeToConnect')
BEGIN
    UPDATE [dbo].[Translation] 
    SET [En_Value] = N'Would you like to relate to the equipment above?',
        [No_Value] = N'Vil du relatere til eksisterende utstyr?'
    WHERE [SectionKey] = 'digiquip' AND [Key] = 'wouldYouLikeToConnect'
END
ELSE
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'digiquip', N'wouldYouLikeToConnect', N'Would you like to relate to the equipment above?', N'Vil du relatere til eksisterende utstyr?', N'Would you like to relate to the equipment above?', N'Would you like to relate to the equipment above?')
END;

-- Update yesAndSetValues translation
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'yesAndSetValues')
BEGIN
    UPDATE [dbo].[Translation] 
    SET [En_Value] = N'Yes and update values in Digitool',
        [No_Value] = N'Ja og oppdater Digitool'
    WHERE [SectionKey] = 'digiquip' AND [Key] = 'yesAndSetValues'
END
ELSE
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'digiquip', N'yesAndSetValues', N'Yes and update values in Digitool', N'Ja og oppdater Digitool', N'Yes and update values in Digitool', N'Yes and update values in Digitool')
END;

-- Update yesAndSetValuesInDigiquip translation
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquip' AND [Key] = 'yesAndSetValuesInDigiquip')
BEGIN
    UPDATE [dbo].[Translation] 
    SET [En_Value] = N'Yes and update values in Digiquip',
        [No_Value] = N'Ja og oppdater Digiquip'
    WHERE [SectionKey] = 'digiquip' AND [Key] = 'yesAndSetValuesInDigiquip'
END
ELSE
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'digiquip', N'yesAndSetValuesInDigiquip', N'Yes and update values in Digiquip', N'Ja og oppdater Digiquip', N'Yes and update values in Digiquip', N'Yes and update values in Digiquip')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerDetails',
        N'eFaktura kan ikke sendes til kunde {customer_name}. {fields} er obligatorisk.',
        N'eFaktura kan ikke sendes til kunde {customer_name}. {fields} er obligatorisk.',
        N'eFaktura kan ikke sendes til kunde {customer_name}. {fields} er obligatorisk.',
        N'eFaktura kan ikke sendes til kunde {customer_name}. {fields} er obligatorisk.'
    )
END
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerAddress',
        N'EHF: Customer {customer_name} address must not be empty',
        N'EHF: Customer {customer_name} address must not be empty',
        N'EHF: Customer {customer_name} address must not be empty',
        N'EHF: Customer {customer_name} address must not be empty'
    )
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'EHF: Customer {customer_name} address must not be empty', 
        [No_Value] = 'EHF: Customer {customer_name} address must not be empty', 
        [Po_Value] = 'EHF: Customer {customer_name} address must not be empty', 
        [Sw_Value] = 'EHF: Customer {customer_name} address must not be empty'
        WHERE [SectionKey] = 'stralfors' AND [Key] = 'errCustomerAddress';   
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerCity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerCity',
        N'EHF: Customer {customer_name} city must not be empty',
        N'EHF: Customer {customer_name} city must not be empty',
        N'EHF: Customer {customer_name} city must not be empty',
        N'EHF: Customer {customer_name} city must not be empty'
    )
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'EHF: Customer {customer_name} city must not be empty', 
        [No_Value] = 'EHF: Customer {customer_name} city must not be empty', 
        [Po_Value] = 'EHF: Customer {customer_name} city must not be empty', 
        [Sw_Value] = 'EHF: Customer {customer_name} city must not be empty'
        WHERE [SectionKey] = 'stralfors' AND [Key] = 'errCustomerCity';  
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerZip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerZip',
        N'EHF: Customer {customer_name} zip must not be empty',
        N'EHF: Customer {customer_name} zip must not be empty',
        N'EHF: Customer {customer_name} zip must not be empty',
        N'EHF: Customer {customer_name} zip must not be empty'
    )
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'EHF: Customer {customer_name} zip must not be empty', 
        [No_Value] = 'EHF: Customer {customer_name} zip must not be empty', 
        [Po_Value] = 'EHF: Customer {customer_name} zip must not be empty', 
        [Sw_Value] = 'EHF: Customer {customer_name} zip must not be empty'
        WHERE [SectionKey] = 'stralfors' AND [Key] = 'errCustomerZip';  

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errCustomerPhoneInvalid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errCustomerPhoneInvalid',
        N'EHF: Invalid phone number format. Example +4712345678',
        N'EHF: Invalid phone number format. Example +4712345678',
        N'EHF: Invalid phone number format. Example +4712345678',
        N'EHF: Invalid phone number format. Example +4712345678'
    )
END
ELSE
    UPDATE [dbo].[Translation] set 
        [En_value] = 'Invalid phone number format. Example +4712345678', 
        [No_Value] = 'Invalid phone number format. Example +4712345678', 
        [Po_Value] = 'Invalid phone number format. Example +4712345678', 
        [Sw_Value] = 'Invalid phone number format. Example +4712345678'
        WHERE [SectionKey] = 'stralfors' AND [Key] = 'errCustomerPhoneInvalid';  
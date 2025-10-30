IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'TripletexCreateTwoRecordMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [PO_Value], [Sw_Value]) VALUES (N'customer', N'TripletexCreateTwoRecordMessage',
        N'The contact is marked as both customer and supplier. 2 objects will be created in Tripletex. Do you want to continue?',
        N'Kontakten er merket både som kunde og leverandør. Det vil bli opprettet 2 objekter i Tripletex. Vil du fortsette?',
        N'The contact is marked as both customer and supplier. 2 objects will be created in Tripletex. Do you want to continue?',
        N'The contact is marked as both customer and supplier. 2 objects will be created in Tripletex. Do you want to continue?')
END;
GO
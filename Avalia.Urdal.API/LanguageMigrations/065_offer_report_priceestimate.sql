IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'offerConfirmationPriceEstimate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'offerConfirmationPriceEstimate',
        N'Prisoverslag',
        N'Prisoverslag',
        N'Prisoverslag',
        N'Prisoverslag'
    )
END

GO

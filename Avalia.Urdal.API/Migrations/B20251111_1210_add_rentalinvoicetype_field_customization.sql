IF NOT EXISTS (
    SELECT 1
    FROM FieldCustomization
    WHERE Module = 'order' AND FieldName = 'rentalinvoicetype'
)
BEGIN
    INSERT INTO FieldCustomization (
        Module,
        FieldName,
        Label,
        OrderIndex,
        IsVisible,
        IsVisibleInPwa,
        ShowInsidePanelOnPwa,
        [Type],
        DefaultValue,
        FieldType
    )
    VALUES (
        'order',
        'rentalinvoicetype',
        'message.equipment.rentalInvoiceType',
        16,
        0,
        0,
        1,
        'field',
        'post_payment_invoicing',
        'listofrentalinvoicetypes'
    )
END

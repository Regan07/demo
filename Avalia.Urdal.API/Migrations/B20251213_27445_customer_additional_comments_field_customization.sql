IF NOT EXISTS (SELECT 1 FROM FieldCustomization WHERE Module = 'customer' AND FieldName = 'additionalcomments1')
BEGIN
    INSERT INTO FieldCustomization (
        Module,
        FieldName,
        Label,
        OrderIndex,
        IsVisible,
        IsVisibleInPwa,
        ShowInsidePanelOnPwa,
        [Type]
    )
    VALUES (
        'customer',
        'additionalcomments1',
        'message.customer.additionalComments1',
        (select ISNULL(MAX(OrderIndex), 0) from FieldCustomization where [Module] = 'customer') + 1,
        0,
        0,
        0,
        'field'
    )
END
GO

IF NOT EXISTS (SELECT 1 FROM FieldCustomization WHERE Module = 'customer' AND FieldName = 'additionalcomments2')
BEGIN
    INSERT INTO FieldCustomization (
        Module,
        FieldName,
        Label,
        OrderIndex,
        IsVisible,
        IsVisibleInPwa,
        ShowInsidePanelOnPwa,
        [Type]
    )
    VALUES (
        'customer',
        'additionalcomments2',
        'message.customer.additionalComments2',
        (select ISNULL(MAX(OrderIndex), 0) from FieldCustomization where [Module] = 'customer') + 2,
        0,
        0,
        0,
        'field'
    )
END
GO

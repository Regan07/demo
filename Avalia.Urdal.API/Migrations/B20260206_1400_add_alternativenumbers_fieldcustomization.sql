-- Migration: Add AlternativeNumbers field customization for Product module
-- Date: 2026-02-06 14:00
-- Description: Add field customization record for AlternativeNumbers in Product module

IF NOT EXISTS (SELECT 1 FROM FieldCustomization WHERE Module = 'product' AND FieldName = 'alternativenumbers')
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
        'product',
        'alternativenumbers',
        'message.product.alternativeNumbers',
        (SELECT ISNULL(MAX(OrderIndex), 0) FROM FieldCustomization WHERE [Module] = 'product') + 1,
        0,
        0,
        0,
        'field'
    )
END
GO

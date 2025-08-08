UPDATE FieldCustomization
	SET ShowInsidePanelOnPwa = 1
WHERE [Module] = 'order' and [Type] = 'field';


-- Migration 2: Set false (0) for specific fields by name
UPDATE FieldCustomization
SET ShowInsidePanelOnPwa = 0
WHERE [Module] = 'order'
  AND fieldname IN ('customerid', 'contact_id', 'contactphone', 'deliveryaddress', 'status', 'customerphone');

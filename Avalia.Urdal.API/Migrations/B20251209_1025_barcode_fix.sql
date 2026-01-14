UPDATE Equipment
SET Barcode = REPLACE(Barcode, 'httpseqdigitoolnoqrcode', '')
WHERE Barcode LIKE '%httpseqdigitoolnoqrcode%';
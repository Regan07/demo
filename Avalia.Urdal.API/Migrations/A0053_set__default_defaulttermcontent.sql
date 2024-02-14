UPDATE DefaultTermAndContent
SET IsActive = 1;

UPDATE DefaultTermAndContent
SET Name = '';

UPDATE TOP (1) DefaultTermAndContent
SET IsDefault = 1
WHERE LocationId = 2

UPDATE TOP (1) DefaultTermAndContent
SET IsDefault = 1
WHERE LocationId = 4
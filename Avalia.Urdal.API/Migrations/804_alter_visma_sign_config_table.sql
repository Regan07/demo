ALTER TABLE VismaSignConfiguration DROP COLUMN ClientId;

ALTER TABLE VismaSignConfiguration DROP COLUMN ClientSecret;

Alter table VismaSignConfiguration Add OrganizationId varchar(100);
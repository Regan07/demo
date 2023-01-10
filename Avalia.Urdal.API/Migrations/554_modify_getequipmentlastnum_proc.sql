ALTER PROCEDURE [dbo].[P_GetLastEquipmentNumber]
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records as (SELECT 
      TRY_PARSE([Number] as int USING 'en-US') as Number
      
  FROM [Equipment] WHERE isnumeric(Number) = 1)

  Select MAX(Records.Number) from Records
END
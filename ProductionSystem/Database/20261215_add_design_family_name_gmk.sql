/*
    Run this script in both ESH databases:
        172.16.3.10 / gemmasoftTest
        172.16.3.10 / gemmasoft

    The script is idempotent. It adds a separate ESH master for the GMK
    family name and exposes it through the Inventory Category property list.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @lookup_id bigint;

SELECT @lookup_id = lookup_id
FROM dbo.lookup_type
WHERE RTRIM(lookup_type) = 'FAMILY-NAME-GMK';

IF @lookup_id IS NULL
BEGIN
    INSERT INTO dbo.lookup_type
        (lookup_type, lookup_name, lookup_status, lookup_type_remark)
    VALUES
        (N'FAMILY-NAME-GMK', N'DESIGN FAMILY NAME GMK', N'ENABLED',
         N'ESH-only mapping to GMK Design Family Name');

    SET @lookup_id = CONVERT(bigint, SCOPE_IDENTITY());
END;

UPDATE dbo.lookup_values
SET lookup_value = N'BAND',
    lookup_value_short_code = 'BAND',
    active = 1
WHERE lookup_id = @lookup_id
  AND RTRIM(lookup_value_code) = 'BAND'
  AND RTRIM(lookup_value) = 'Band';

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.lookup_values
    WHERE lookup_id = @lookup_id
      AND RTRIM(lookup_value_code) = 'BAND'
      AND RTRIM(lookup_value) = 'BAND'
)
BEGIN
    INSERT INTO dbo.lookup_values
        (lookup_id, lookup_value_code, lookup_value, lookup_value_short_code,
         parent_lookup_value_id, active, SortOrder)
    VALUES
        (@lookup_id, N'BAND', N'BAND', 'BAND', NULL, 1, 0);
END;

COMMIT TRANSACTION;
GO

-- =============================================
-- Author        : Programmer
-- Create date   : 2026-12-15
-- Last Modified : 2026-12-15
-- Description   : Expose the separate GMK Design Family Name lookup in Inventory Category.
-- Execute1      : dbo.p_inventory_category_select_lookup_type 0, ''
-- =============================================
ALTER PROCEDURE [dbo].[p_inventory_category_select_lookup_type]
    @lookup_id bigint,
    @logempcd varchar(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [lookup_id],
           [lookup_type],
           CAST(UPPER(LEFT([lookup_name], 1)) +
                LOWER(RIGHT(RTRIM([lookup_name]), LEN(RTRIM([lookup_name])) - 1))
                AS nchar(50)) AS [lookup_name],
           [lookup_status]
    FROM [dbo].[lookup_type]
    WHERE (@lookup_id = 0 OR [lookup_id] = @lookup_id)
      AND ([lookup_id] IN (5, 6, 7, 8, 9, 10, 13, 25, 26, 27, 29, 35)
           OR RTRIM([lookup_type]) = 'FAMILY-NAME-GMK')
      AND ISNULL([lookup_status], 'ENABLED') = 'ENABLED';
END;
GO

-- =============================================
-- Author        : Programmer
-- Create date   : 2026-12-15
-- Last Modified : 2026-12-15
-- Description   : Read Inventory Category properties from the active ESH database.
-- Execute1      : dbo.p_inventory_category_select_items_properties 0, '', ''
-- =============================================
ALTER PROCEDURE [dbo].[p_inventory_category_select_items_properties]
    @items_properties_id bigint,
    @itcd char(30),
    @logempcd varchar(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [items_properties_id],
           [itcd],
           [lookup_id],
           [lookup_value_id],
           ISNULL([items_properties_enabled], 0) AS [items_properties_enabled]
    FROM [dbo].[items_properties]
    WHERE [items_properties_id] = @items_properties_id
       OR [itcd] = @itcd;
END;
GO

-- =============================================
-- Author        : Programmer
-- Create date   : 2026-12-15
-- Last Modified : 2026-12-15
-- Description   : Read Inventory Category sets from the active ESH database.
-- Execute1      : dbo.p_inventory_category_select_items_category_set 0, ''
-- =============================================
ALTER PROCEDURE [dbo].[p_inventory_category_select_items_category_set]
    @items_category_set_id int,
    @logempcd varchar(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [items_category_set_id],
           [items_category_set_code],
           [items_category_set_name]
    FROM [dbo].[items_category_set]
    WHERE [items_category_set_id] = @items_category_set_id
       OR @items_category_set_id = 0;
END;
GO

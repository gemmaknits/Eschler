/*
    Run this script in both ESH databases:
        172.16.3.10 / GemmasoftTest
        172.16.3.10 / Gemmasoft

    ESH stores the Design Master status in dbo.dm.spec_status and does not
    use the GMK-only dbo.dm.spec_status_id column.
*/
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.P_MASTER_PKG_update_dm_spec_status', N'P') IS NULL
BEGIN
    EXEC(N'CREATE PROCEDURE [dbo].[P_MASTER_PKG_update_dm_spec_status] AS BEGIN SET NOCOUNT ON; END');
END;
GO

-- =============================================
-- Author        : Programmer
-- Create date   : 2026-12-22
-- Last Modified : 2026-12-22
-- Description   : Update ESH Design Master Spec Status with database permission validation.
-- Execute1      : dbo.P_MASTER_PKG_update_dm_spec_status 1, '', 'APPROVED', '20261222', 'NEUNG'
-- =============================================
ALTER PROCEDURE [dbo].[P_MASTER_PKG_update_dm_spec_status]
    @p_item_id integer,
    @p_dr_no char(10),
    @p_spec_status varchar(30) = '',
    @p_spec_approved_date varchar(8) = '',
    @p_logempcd varchar(20) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @permission TABLE (can_change_status bit);
    INSERT INTO @permission
        EXEC dbo.P_MASTER_PKG_check_design_status_permission @p_log_empcd = @p_logempcd;

    IF NOT EXISTS (SELECT 1 FROM @permission WHERE can_change_status = 1)
        THROW 51000, 'Permission denied: Change Status permission is required.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.dm WHERE item_id = @p_item_id)
        THROW 51001, 'WARNING! Not Found This Item', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.v_poc_lookup_values
        WHERE lookup_type = 'SPEC_STATUS'
          AND RTRIM(lookup_value) = RTRIM(@p_spec_status)
    )
        THROW 51002, 'Invalid Design Master Spec Status.', 1;

    DECLARE @approved_date date;
    IF NULLIF(LTRIM(RTRIM(@p_spec_approved_date)), '') IS NULL
        SET @approved_date = CONVERT(date, GETDATE());
    ELSE
        SET @approved_date = TRY_CONVERT(date, @p_spec_approved_date, 112);

    IF @approved_date IS NULL
        THROW 51003, 'Invalid Spec Approved Date.', 1;

    UPDATE dbo.dm
    SET spec_status = @p_spec_status,
        spec_approved_by = @p_logempcd,
        spec_approved_date = @approved_date
    WHERE item_id = @p_item_id;
END;
GO

/*
    Run this script in both ESH databases:
        172.16.3.10 / GemmasoftTest
        172.16.3.10 / Gemmasoft

    Change the permitted User IDs in the IN list below without rebuilding the
    application. The application calls this Stored Procedure for the button
    state and again before opening the Change Status dialog.
*/
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.P_MASTER_PKG_check_design_status_permission', N'P') IS NULL
BEGIN
    EXEC(N'CREATE PROCEDURE [dbo].[P_MASTER_PKG_check_design_status_permission] AS BEGIN SET NOCOUNT ON; END');
END;
GO

-- =============================================
-- Author        : Programmer
-- Create date   : 2026-12-22
-- Last Modified : 2026-12-22
-- Description   : Check permission to change ESH Design Master Spec Status.
-- Execute1      : dbo.P_MASTER_PKG_check_design_status_permission 'NEUNG'
-- =============================================
ALTER PROCEDURE [dbo].[P_MASTER_PKG_check_design_status_permission]
    @p_log_empcd varchar(20)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @user_id varchar(20) = UPPER(LTRIM(RTRIM(ISNULL(@p_log_empcd, ''))));

    SELECT CAST(CASE WHEN @user_id IN ('TUK', 'WEERA', 'SB', 'NEUNG', 'MAMIE', 'MAMIEW')
                    THEN 1 ELSE 0 END AS bit) AS can_change_status;
END;
GO

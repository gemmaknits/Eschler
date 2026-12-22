Imports System.Data
Imports System.Data.SqlClient

Public Class classDesignStatusPermission
    Public Function CanChangeStatus(ByVal strUserID As String) As Boolean
        Using conn As New SqlConnection((New classConnection).connection)
            Using comm As New SqlCommand("P_MASTER_PKG_check_design_status_permission", conn)
                comm.CommandType = CommandType.StoredProcedure
                comm.Parameters.AddWithValue("@p_log_empcd", If(strUserID, String.Empty))
                conn.Open()

                Dim result As Object = comm.ExecuteScalar()
                If result Is Nothing OrElse result Is DBNull.Value Then Return False
                Return Convert.ToBoolean(result)
            End Using
        End Using
    End Function
End Class

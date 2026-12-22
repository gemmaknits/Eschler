Public Partial Class frmDesignNewChangeSpecStatus
    Private clsUser As New classUserInfo
    Private _item_id As Integer = 0
    Private _DesignNo As String = ""
    Private _ArticleName As String = ""
    Private _CurrentSpecStatus As String = ""
    Private _CurrentSpecVersion As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Property UserInfo() As classUserInfo
        Get
            Return clsUser
        End Get
        Set(ByVal value As classUserInfo)
            clsUser = value
        End Set
    End Property

    Public Property item_id As Integer
        Get
            Return _item_id
        End Get
        Set(ByVal value As Integer)
            _item_id = value
        End Set
    End Property

    Public Property DesignNo As String
        Get
            Return _DesignNo
        End Get
        Set(ByVal value As String)
            _DesignNo = value
        End Set
    End Property

    Public Property ArticleName As String
        Get
            Return _ArticleName
        End Get
        Set(ByVal value As String)
            _ArticleName = value
        End Set
    End Property

    Public Property CurrentSpecVersion As String
        Get
            Return _CurrentSpecVersion
        End Get
        Set(ByVal value As String)
            _CurrentSpecVersion = value
        End Set
    End Property

    Public Property CurrentSpecStatus As String
        Get
            Return _CurrentSpecStatus
        End Get
        Set(ByVal value As String)
            _CurrentSpecStatus = value
        End Set
    End Property

    Private clsMaster As New classMaster

    Private Sub frmDesignNewChangeSpecStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtDesignNo.Text = _DesignNo
        txtArticleName.Text = _ArticleName
        txtSpecStatus.Text = _CurrentSpecStatus
        With cboSpecStatus
            .DataSource = clsMaster.comboSpecStatus()
            .ValueMember = "spec_status"
            .DisplayMember = "spec_status"
            .SelectedValue = _CurrentSpecStatus
        End With
    End Sub

    Private Sub tsbtnExit_Click(sender As Object, e As EventArgs) Handles tsbtnExit.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub tsbtnSave_Click(sender As Object, e As EventArgs) Handles tsbtnSave.Click
        If String.Equals(cboSpecStatus.Text.Trim, _CurrentSpecStatus.Trim, StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("กรุณาเลือก Spec Status ใหม่", "Change Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("คุณยืนยันที่จะเปลี่ยนสถานะของ Design " & txtDesignNo.Text.Trim & " ใช่หรือไม่", _
                           "Change Status", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) <> DialogResult.OK Then
            Return
        End If

        If SaveData() Then
            MessageBox.Show("Changed Spec Status Completed", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

    Private Function SaveData() As Boolean
        Dim errmsg As String = ""
        Dim newStatus As String = cboSpecStatus.Text.Trim
        If Not clsMaster.updateDmSpecStatus(_item_id, "", newStatus, Format(Today, "yyyyMMdd"), clsUser.UserID, errmsg) Then
            MessageBox.Show(If(errmsg = "", "ไม่สามารถเปลี่ยน Spec Status ได้", errmsg), _
                            "Change Status", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        ' ESH does not send Change Status notification email yet.
        CurrentSpecStatus = newStatus
        Return True
    End Function
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDesignNewChangeSpecStatus
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDesignNo As TextBox
    Friend WithEvents cboSpecStatus As ComboBox
    Friend WithEvents Label109 As Label
    Friend WithEvents txtSpecStatus As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents tsbtnSave As ToolStripButton
    Friend WithEvents tsbtnExit As ToolStripButton
    Friend WithEvents txtArticleName As TextBox
    Friend WithEvents Label2 As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtDesignNo = New System.Windows.Forms.TextBox()
        Me.cboSpecStatus = New System.Windows.Forms.ComboBox()
        Me.Label109 = New System.Windows.Forms.Label()
        Me.txtSpecStatus = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsbtnSave = New System.Windows.Forms.ToolStripButton()
        Me.tsbtnExit = New System.Windows.Forms.ToolStripButton()
        Me.txtArticleName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Design No."
        Me.txtDesignNo.Location = New System.Drawing.Point(120, 28)
        Me.txtDesignNo.Name = "txtDesignNo"
        Me.txtDesignNo.ReadOnly = True
        Me.txtDesignNo.Size = New System.Drawing.Size(141, 22)
        Me.txtDesignNo.TabIndex = 1
        Me.txtArticleName.Location = New System.Drawing.Point(120, 54)
        Me.txtArticleName.Name = "txtArticleName"
        Me.txtArticleName.ReadOnly = True
        Me.txtArticleName.Size = New System.Drawing.Size(237, 22)
        Me.txtArticleName.TabIndex = 2
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(22, 57)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Article name"
        Me.GroupBox1.Controls.Add(Me.txtSpecStatus)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.cboSpecStatus)
        Me.GroupBox1.Controls.Add(Me.Label109)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 91)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(249, 90)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Spec Status Detail"
        Me.txtSpecStatus.Location = New System.Drawing.Point(112, 25)
        Me.txtSpecStatus.Name = "txtSpecStatus"
        Me.txtSpecStatus.ReadOnly = True
        Me.txtSpecStatus.Size = New System.Drawing.Size(110, 22)
        Me.txtSpecStatus.TabIndex = 5
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(25, 28)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(81, 13)
        Me.Label14.TabIndex = 6
        Me.Label14.Text = "Current Status"
        Me.cboSpecStatus.FormattingEnabled = True
        Me.cboSpecStatus.Location = New System.Drawing.Point(112, 53)
        Me.cboSpecStatus.Name = "cboSpecStatus"
        Me.cboSpecStatus.Size = New System.Drawing.Size(110, 21)
        Me.cboSpecStatus.TabIndex = 7
        Me.Label109.AutoSize = True
        Me.Label109.Location = New System.Drawing.Point(25, 58)
        Me.Label109.Name = "Label109"
        Me.Label109.Size = New System.Drawing.Size(39, 13)
        Me.Label109.TabIndex = 8
        Me.Label109.Text = "Status"
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbtnSave, Me.tsbtnExit})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(368, 25)
        Me.ToolStrip1.TabIndex = 9
        Me.tsbtnSave.Name = "tsbtnSave"
        Me.tsbtnSave.Size = New System.Drawing.Size(51, 22)
        Me.tsbtnSave.Text = "Save"
        Me.tsbtnExit.Name = "tsbtnExit"
        Me.tsbtnExit.Size = New System.Drawing.Size(45, 22)
        Me.tsbtnExit.Text = "Exit"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(368, 194)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtArticleName)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtDesignNo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDesignNewChangeSpecStatus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Design Change Spec Status"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class

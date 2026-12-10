<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabaseUser
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txtMainServer = New DevExpress.XtraEditors.TextEdit()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.txtMainDatabase = New DevExpress.XtraEditors.TextEdit()
        Me.txtPassword = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.txtLogin = New DevExpress.XtraEditors.TextEdit()
        CType(Me.txtMainServer.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtMainDatabase.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtPassword.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.txtLogin.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(62, 66)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(75, 19)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Database :"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(82, 28)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(56, 19)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Server :"
        '
        'txtMainServer
        '
        Me.txtMainServer.EnterMoveNextControl = true
        Me.txtMainServer.Location = New System.Drawing.Point(156, 23)
        Me.txtMainServer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMainServer.Name = "txtMainServer"
        Me.txtMainServer.Size = New System.Drawing.Size(240, 26)
        Me.txtMainServer.TabIndex = 0
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(156, 181)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(112, 34)
        Me.btnSave.TabIndex = 4
        Me.btnSave.Text = "&Save"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(278, 181)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(112, 34)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.Text = "&Cancel"
        '
        'txtMainDatabase
        '
        Me.txtMainDatabase.EnterMoveNextControl = true
        Me.txtMainDatabase.Location = New System.Drawing.Point(156, 61)
        Me.txtMainDatabase.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMainDatabase.Name = "txtMainDatabase"
        Me.txtMainDatabase.Size = New System.Drawing.Size(240, 26)
        Me.txtMainDatabase.TabIndex = 1
        '
        'txtPassword
        '
        Me.txtPassword.EnterMoveNextControl = true
        Me.txtPassword.Location = New System.Drawing.Point(156, 137)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(240, 26)
        Me.txtPassword.TabIndex = 3
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(62, 142)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(78, 19)
        Me.LabelControl3.TabIndex = 1
        Me.LabelControl3.Text = "Password :"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(93, 104)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(50, 19)
        Me.LabelControl4.TabIndex = 1
        Me.LabelControl4.Text = "Login :"
        '
        'txtLogin
        '
        Me.txtLogin.EnterMoveNextControl = true
        Me.txtLogin.Location = New System.Drawing.Point(156, 99)
        Me.txtLogin.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtLogin.Name = "txtLogin"
        Me.txtLogin.Size = New System.Drawing.Size(240, 26)
        Me.txtLogin.TabIndex = 2
        '
        'frmDatabaseUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9!, 19!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(458, 231)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.LabelControl4)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.LabelControl3)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.txtMainServer)
        Me.Controls.Add(Me.txtLogin)
        Me.Controls.Add(Me.txtMainDatabase)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "frmDatabaseUser"
        Me.ShowIcon = false
        Me.ShowInTaskbar = false
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Setting - Database"
        CType(Me.txtMainServer.Properties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtMainDatabase.Properties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtPassword.Properties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.txtLogin.Properties,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents txtMainServer As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtMainDatabase As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtPassword As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtLogin As DevExpress.XtraEditors.TextEdit
End Class

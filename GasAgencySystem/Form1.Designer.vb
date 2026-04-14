<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents lblPass As Label

    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox

    Friend WithEvents btnLogin As Button
    Friend WithEvents lblMsg As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.lblTitle = New Label()
        Me.lblUser = New Label()
        Me.lblPass = New Label()

        Me.txtUser = New TextBox()
        Me.txtPass = New TextBox()

        Me.btnLogin = New Button()
        Me.lblMsg = New Label()

        Me.SuspendLayout()

        ' ================= TITLE =================
        lblTitle.Text = "GAS AGENCY LOGIN"
        lblTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTitle.Location = New Point(120, 20)
        lblTitle.AutoSize = True

        ' ================= USER =================
        lblUser.Text = "Username"
        lblUser.Location = New Point(60, 80)

        txtUser.Location = New Point(60, 100)
        txtUser.Width = 200

        ' ================= PASSWORD =================
        lblPass.Text = "Password"
        lblPass.Location = New Point(60, 140)

        txtPass.Location = New Point(60, 160)
        txtPass.Width = 200
        txtPass.PasswordChar = "*"c

        ' ================= LOGIN BUTTON =================
        btnLogin.Text = "Login"
        btnLogin.Location = New Point(60, 210)
        btnLogin.Width = 200

        ' ================= MESSAGE =================
        lblMsg.Location = New Point(60, 250)
        lblMsg.AutoSize = True
        lblMsg.ForeColor = Color.Red

        ' ================= FORM =================
        ClientSize = New Size(340, 320)
        Text = "Login"
        StartPosition = FormStartPosition.CenterScreen

        Controls.Add(lblTitle)
        Controls.Add(lblUser)
        Controls.Add(txtUser)
        Controls.Add(lblPass)
        Controls.Add(txtPass)
        Controls.Add(btnLogin)
        Controls.Add(lblMsg)

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
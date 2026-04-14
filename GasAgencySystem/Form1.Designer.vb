<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits MaterialSkin.Controls.MaterialForm

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As MaterialSkin.Controls.MaterialLabel
    Friend WithEvents txtUser As MaterialSkin.Controls.MaterialTextBox
    Friend WithEvents txtPass As MaterialSkin.Controls.MaterialTextBox
    Friend WithEvents btnLogin As MaterialSkin.Controls.MaterialButton
    Friend WithEvents lblMsg As MaterialSkin.Controls.MaterialLabel

    Private loginPanel As Panel

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.lblTitle = New MaterialSkin.Controls.MaterialLabel()
        Me.txtUser = New MaterialSkin.Controls.MaterialTextBox()
        Me.txtPass = New MaterialSkin.Controls.MaterialTextBox()
        Me.btnLogin = New MaterialSkin.Controls.MaterialButton()
        Me.lblMsg = New MaterialSkin.Controls.MaterialLabel()

        Me.loginPanel = New Panel()

        Me.SuspendLayout()

        ' ================= FORM =================
        Me.Text = "Login"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(420, 520)
        Me.Sizable = False

        ' ================= LOGIN PANEL (CARD STYLE) =================
        loginPanel.Size = New Size(340, 360)
        loginPanel.Location = New Point(40, 90)
        loginPanel.BackColor = Color.White
        loginPanel.BorderStyle = BorderStyle.None

        ' ================= TITLE =================
        lblTitle.Text = "GAS AGENCY LOGIN"
        lblTitle.Font = New Font("Roboto", 20, FontStyle.Bold)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(60, 20)
        lblTitle.ForeColor = Color.FromArgb(40, 40, 40)

        ' ================= USERNAME =================
        txtUser.Hint = "Username"
        txtUser.Location = New Point(40, 90)
        txtUser.Size = New Size(260, 50)

        ' ================= PASSWORD =================
        txtPass.Hint = "Password"
        txtPass.Location = New Point(40, 160)
        txtPass.Size = New Size(260, 50)
        txtPass.Password = True

        ' ================= LOGIN BUTTON =================
        btnLogin.Text = "LOGIN"
        btnLogin.Location = New Point(40, 230)
        btnLogin.Size = New Size(260, 45)
        btnLogin.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnLogin.HighEmphasis = True

        ' ================= MESSAGE =================
        lblMsg.Text = ""
        lblMsg.ForeColor = Color.Red
        lblMsg.Location = New Point(40, 290)
        lblMsg.AutoSize = True

        ' ================= ADD CONTROLS TO PANEL =================
        loginPanel.Controls.Add(lblTitle)
        loginPanel.Controls.Add(txtUser)
        loginPanel.Controls.Add(txtPass)
        loginPanel.Controls.Add(btnLogin)
        loginPanel.Controls.Add(lblMsg)

        ' ================= ADD PANEL TO FORM =================
        Me.Controls.Add(loginPanel)

        Me.ResumeLayout(False)

    End Sub

End Class
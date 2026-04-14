Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblMsg.Text = ""
    End Sub

    ' ================= LOGIN =================
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim username As String = txtUser.Text.Trim()
        Dim password As String = txtPass.Text.Trim()

        ' ===== VALIDATION =====
        If username = "" Or password = "" Then
            lblMsg.Text = "Please enter username and password"
            Return
        End If

        ' ===== STATIC ADMIN LOGIN =====
        If username = "admin" And password = "admin" Then

            lblMsg.ForeColor = Color.Green
            lblMsg.Text = "Login successful..."

            ' OPEN DASHBOARD
            Dim d As New Dashboard()
            d.Show()

            Me.Hide()

        Else
            lblMsg.ForeColor = Color.Red
            lblMsg.Text = "Invalid username or password"
        End If

    End Sub

End Class
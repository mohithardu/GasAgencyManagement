Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckConnection()
    End Sub

    ' ===== DATABASE CONNECTION CHECK =====
    Private Sub CheckConnection()

        Dim connString As String = "server=localhost;user id=root;password=root;database=GasAgencyDB;"
        Dim conn As New MySqlConnection(connString)

        Try
            conn.Open()
            lblStatus.Text = "✅ MySQL Connected"
            lblStatus.ForeColor = Color.Green
            conn.Close()

        Catch ex As Exception
            lblStatus.Text = "❌ Not Connected"
            lblStatus.ForeColor = Color.Red
        End Try

    End Sub

    ' ===== OPEN CUSTOMER FORM =====
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Dim frm As New CustomerForm()
        frm.Show()
    End Sub

    ' ===== OPEN CYLINDER FORM =====
    Private Sub btnCylinder_Click(sender As Object, e As EventArgs) Handles btnCylinder.Click
        Dim frm As New CylinderForm()
        frm.Show()
    End Sub

End Class
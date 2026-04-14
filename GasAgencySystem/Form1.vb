Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckConnection()
    End Sub

    Private Sub CheckConnection()
        Dim connString As String = "server=localhost;user id=root;password=root;database=gasagency;"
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

End Class
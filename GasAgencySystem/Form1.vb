Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckConnection()
    End Sub

    ' ===== DATABASE CONNECTION =====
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

    ' ===== OPEN CUSTOMER =====
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Dim f As New CustomerForm()
        f.Show()
    End Sub

    ' ===== OPEN CYLINDER =====
    Private Sub btnCylinder_Click(sender As Object, e As EventArgs) Handles btnCylinder.Click
        Dim f As New CylinderForm()
        f.Show()
    End Sub

    ' ===== OPEN BOOKING =====
    Private Sub btnBooking_Click(sender As Object, e As EventArgs) Handles btnBooking.Click
        Dim f As New BookingForm()
        f.Show()
    End Sub

    ' ===== OPEN BILLING =====
    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        Dim f As New BillingForm()
        f.Show()
    End Sub

End Class
Imports MySql.Data.MySqlClient
Imports MaterialSkin
Imports MaterialSkin.Controls

Partial Public Class Dashboard
    Inherits MaterialForm

    ' ================= FORM LOAD =================
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme()
        CheckConnection()
        BindEvents()
    End Sub

    ' ================= THEME =================
    Private Sub ApplyTheme()
        Dim skinManager As MaterialSkinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
            Primary.Blue600,
            Primary.Blue700,
            Primary.Blue200,
            Accent.LightBlue200,
            TextShade.WHITE
        )
    End Sub

    ' ================= DB CONNECTION =================
    Private Sub CheckConnection()
        Dim connString As String = "server=localhost;user id=root;password=root;database=gasagencydb;"
        Dim conn As New MySqlConnection(connString)

        Try
            conn.Open()
            lblStatus.Text = "✅ MySQL Connected"
            lblStatus.ForeColor = Color.Green
            conn.Close()
        Catch ex As Exception
            lblStatus.Text = "❌ DB Error: " & ex.Message
            lblStatus.ForeColor = Color.Red
        End Try
    End Sub

    ' ================= BIND EVENTS =================
    Private Sub BindEvents()
        AddHandler btnCustomer.Click, AddressOf OpenCustomer
        AddHandler btnCylinder.Click, AddressOf OpenCylinder
        AddHandler btnBooking.Click, AddressOf OpenBooking
        AddHandler btnBilling.Click, AddressOf OpenBilling
        AddHandler btnReports.Click, AddressOf OpenReports
    End Sub

    ' ================= NAVIGATION =================
    Private Sub OpenCustomer(sender As Object, e As EventArgs)
        Dim f As New CustomerForm()
        f.Show()
    End Sub

    Private Sub OpenCylinder(sender As Object, e As EventArgs)
        Dim f As New CylinderForm()
        f.Show()
    End Sub

    Private Sub OpenBooking(sender As Object, e As EventArgs)
        Dim f As New BookingForm()
        f.Show()
    End Sub

    Private Sub OpenBilling(sender As Object, e As EventArgs)
        Dim f As New BillingForm()
        f.Show()
    End Sub

    Private Sub OpenReports(sender As Object, e As EventArgs)
        Dim f As New ReportsForm()
        f.Show()
    End Sub

    ' ================= EXIT ON CLOSE =================
    Private Sub Dashboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

End Class

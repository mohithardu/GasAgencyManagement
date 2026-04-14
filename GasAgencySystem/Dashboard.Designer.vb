Imports MaterialSkin.Controls
Imports MaterialSkin
Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits MaterialForm

    Private lblTitle As MaterialLabel
    Private lblStatus As MaterialLabel
    Private table As TableLayoutPanel

    Private btnCustomer As MaterialButton
    Private btnCylinder As MaterialButton
    Private btnBooking As MaterialButton
    Private btnBilling As MaterialButton
    Private btnReports As MaterialButton

    Private Sub InitializeComponent()

        Me.lblTitle = New MaterialLabel()
        Me.lblStatus = New MaterialLabel()
        Me.table = New TableLayoutPanel()

        Me.btnCustomer = New MaterialButton()
        Me.btnCylinder = New MaterialButton()
        Me.btnBooking = New MaterialButton()
        Me.btnBilling = New MaterialButton()
        Me.btnReports = New MaterialButton()

        ' ================= FORM =================
        Me.Text = "GAS AGENCY DASHBOARD"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(700, 500)
        Me.Sizable = False


        ' center horizontally
        lblTitle.Location = New Point((Me.Width \ 2) - 180, 70)

        ' optional: make it slightly modern grey tone
        lblTitle.ForeColor = Color.FromArgb(40, 40, 40)

        ' ================= STATUS =================
        lblStatus.Text = "System Ready"
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(300, 100)

        ' ================= TABLE GRID =================
        table.RowCount = 3
        table.ColumnCount = 2
        table.Size = New Size(560, 280)
        table.Location = New Point(70, 150)

        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))

        table.RowStyles.Add(New RowStyle(SizeType.Percent, 33))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 33))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 34))

        table.BackColor = Color.White

        ' ================= BUTTON STYLE =================
        Dim btnSize As New Size(200, 55)

        btnCustomer.Text = "CUSTOMER"
        btnCustomer.Dock = DockStyle.Fill
        btnCustomer.Margin = New Padding(10)
        btnCustomer.Type = MaterialButton.MaterialButtonType.Contained

        btnCylinder.Text = "CYLINDER"
        btnCylinder.Dock = DockStyle.Fill
        btnCylinder.Margin = New Padding(10)
        btnCylinder.Type = MaterialButton.MaterialButtonType.Contained

        btnBooking.Text = "BOOKING"
        btnBooking.Dock = DockStyle.Fill
        btnBooking.Margin = New Padding(10)
        btnBooking.Type = MaterialButton.MaterialButtonType.Contained

        btnBilling.Text = "BILLING"
        btnBilling.Dock = DockStyle.Fill
        btnBilling.Margin = New Padding(10)
        btnBilling.Type = MaterialButton.MaterialButtonType.Contained

        btnReports.Text = "REPORTS"
        btnReports.Dock = DockStyle.Fill
        btnReports.Margin = New Padding(10)
        btnReports.Type = MaterialButton.MaterialButtonType.Contained

        ' ================= GRID POSITION =================
        table.Controls.Add(btnCustomer, 0, 0)
        table.Controls.Add(btnCylinder, 1, 0)

        table.Controls.Add(btnBooking, 0, 1)
        table.Controls.Add(btnBilling, 1, 1)

        table.Controls.Add(btnReports, 0, 2)
        table.Controls.Add(New Label(), 1, 2) ' placeholder to keep grid balanced

        ' ================= ADD =================
        Me.Controls.Add(lblTitle)
        Me.Controls.Add(lblStatus)
        Me.Controls.Add(table)

    End Sub

    Private Sub Dashboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.ExitThread()
        Environment.Exit(0)
    End Sub

End Class
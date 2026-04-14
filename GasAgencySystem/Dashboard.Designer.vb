<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblStatus As Label
    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnCylinder As Button
    Friend WithEvents btnBooking As Button
    Friend WithEvents btnBilling As Button
    Friend WithEvents btnReports As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        lblStatus = New Label()
        btnCustomer = New Button()
        btnCylinder = New Button()
        btnBooking = New Button()
        btnBilling = New Button()
        btnReports = New Button()

        SuspendLayout()

        ' ================= LABEL =================
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(120, 20)
        lblStatus.Text = "Checking connection..."

        ' ================= BUTTONS =================
        btnCustomer.Text = "Customer"
        btnCustomer.Location = New Point(120, 60)
        btnCustomer.Size = New Size(160, 35)

        btnCylinder.Text = "Cylinder"
        btnCylinder.Location = New Point(120, 105)
        btnCylinder.Size = New Size(160, 35)

        btnBooking.Text = "Booking"
        btnBooking.Location = New Point(120, 150)
        btnBooking.Size = New Size(160, 35)

        btnBilling.Text = "Billing"
        btnBilling.Location = New Point(120, 195)
        btnBilling.Size = New Size(160, 35)

        btnReports.Text = "Reports"
        btnReports.Location = New Point(120, 240)
        btnReports.Size = New Size(160, 35)

        ' ================= FORM =================
        ClientSize = New Size(420, 320)
        Text = "Gas Agency Dashboard"
        StartPosition = FormStartPosition.CenterScreen

        Controls.Add(lblStatus)
        Controls.Add(btnCustomer)
        Controls.Add(btnCylinder)
        Controls.Add(btnBooking)
        Controls.Add(btnBilling)
        Controls.Add(btnReports)

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
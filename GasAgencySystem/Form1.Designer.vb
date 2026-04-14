<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblStatus As Label
    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnCylinder As Button
    Friend WithEvents btnBooking As Button
    Friend WithEvents btnBilling As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        lblStatus = New Label()
        btnCustomer = New Button()
        btnCylinder = New Button()
        btnBooking = New Button()
        btnBilling = New Button()

        SuspendLayout()

        ' ===== STATUS LABEL =====
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(100, 30)
        lblStatus.Text = "Checking connection..."

        ' ===== CUSTOMER =====
        btnCustomer.Text = "Customer Module"
        btnCustomer.Location = New Point(100, 70)
        btnCustomer.Size = New Size(200, 40)

        ' ===== CYLINDER =====
        btnCylinder.Text = "Cylinder Module"
        btnCylinder.Location = New Point(100, 120)
        btnCylinder.Size = New Size(200, 40)

        ' ===== BOOKING =====
        btnBooking.Text = "Booking Module"
        btnBooking.Location = New Point(100, 170)
        btnBooking.Size = New Size(200, 40)

        ' ===== BILLING =====
        btnBilling.Text = "Billing Module"
        btnBilling.Location = New Point(100, 220)
        btnBilling.Size = New Size(200, 40)

        ' ===== FORM =====
        ClientSize = New Size(400, 320)

        Controls.Add(lblStatus)
        Controls.Add(btnCustomer)
        Controls.Add(btnCylinder)
        Controls.Add(btnBooking)
        Controls.Add(btnBilling)

        StartPosition = FormStartPosition.CenterScreen
        Text = "Gas Agency Dashboard"

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
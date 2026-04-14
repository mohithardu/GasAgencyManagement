<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblStatus As Label
    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnCylinder As Button
    Friend WithEvents btnBooking As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        lblStatus = New Label()
        btnCustomer = New Button()
        btnCylinder = New Button()
        btnBooking = New Button()

        SuspendLayout()

        ' ===== STATUS LABEL =====
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(100, 40)
        lblStatus.Text = "Checking connection..."

        ' ===== CUSTOMER BUTTON =====
        btnCustomer.Text = "Customer Module"
        btnCustomer.Location = New Point(100, 90)
        btnCustomer.Size = New Size(200, 40)

        ' ===== CYLINDER BUTTON =====
        btnCylinder.Text = "Cylinder Module"
        btnCylinder.Location = New Point(100, 140)
        btnCylinder.Size = New Size(200, 40)

        ' ===== BOOKING BUTTON =====
        btnBooking.Text = "Booking Module"
        btnBooking.Location = New Point(100, 190)
        btnBooking.Size = New Size(200, 40)

        ' ===== FORM =====
        ClientSize = New Size(400, 300)

        Controls.Add(lblStatus)
        Controls.Add(btnCustomer)
        Controls.Add(btnCylinder)
        Controls.Add(btnBooking)

        StartPosition = FormStartPosition.CenterScreen
        Text = "Gas Agency Dashboard"

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
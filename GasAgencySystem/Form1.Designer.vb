<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblStatus As Label
    Friend WithEvents btnCustomer As Button
    Friend WithEvents btnCylinder As Button

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        lblStatus = New Label()
        btnCustomer = New Button()
        btnCylinder = New Button()

        SuspendLayout()

        ' ===== STATUS LABEL =====
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(100, 50)
        lblStatus.Text = "Checking connection..."

        ' ===== CUSTOMER BUTTON =====
        btnCustomer.Text = "Customer Module"
        btnCustomer.Location = New Point(100, 100)
        btnCustomer.Size = New Size(200, 40)

        ' ===== CYLINDER BUTTON =====
        btnCylinder.Text = "Cylinder Module"
        btnCylinder.Location = New Point(100, 160)
        btnCylinder.Size = New Size(200, 40)

        ' ===== FORM =====
        ClientSize = New Size(400, 300)
        Controls.Add(lblStatus)
        Controls.Add(btnCustomer)
        Controls.Add(btnCylinder)

        StartPosition = FormStartPosition.CenterScreen
        Text = "Gas Agency Dashboard"

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportsForm
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tabCustomer As TabPage
    Friend WithEvents tabCylinder As TabPage
    Friend WithEvents tabBooking As TabPage
    Friend WithEvents tabBilling As TabPage

    Friend WithEvents dgvCustomer As DataGridView
    Friend WithEvents dgvCylinder As DataGridView
    Friend WithEvents dgvBooking As DataGridView
    Friend WithEvents dgvBilling As DataGridView

    Friend WithEvents btnPrintCustomer As Button
    Friend WithEvents btnPrintCylinder As Button
    Friend WithEvents btnPrintBooking As Button
    Friend WithEvents btnPrintBilling As Button

    Private Sub InitializeComponent()

        TabControl1 = New TabControl()

        tabCustomer = New TabPage("Customer")
        tabCylinder = New TabPage("Cylinder")
        tabBooking = New TabPage("Booking")
        tabBilling = New TabPage("Billing")

        dgvCustomer = New DataGridView()
        dgvCylinder = New DataGridView()
        dgvBooking = New DataGridView()
        dgvBilling = New DataGridView()

        btnPrintCustomer = New Button()
        btnPrintCylinder = New Button()
        btnPrintBooking = New Button()
        btnPrintBilling = New Button()

        SuspendLayout()

        ' ================= TAB CONTROL =================
        TabControl1.Dock = DockStyle.Fill

        ' ================= GRID =================
        dgvCustomer.Dock = DockStyle.Bottom
        dgvCylinder.Dock = DockStyle.Bottom
        dgvBooking.Dock = DockStyle.Bottom
        dgvBilling.Dock = DockStyle.Bottom

        dgvCustomer.Height = 420
        dgvCylinder.Height = 420
        dgvBooking.Height = 420
        dgvBilling.Height = 420

        dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCylinder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBilling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' ================= BUTTONS =================
        btnPrintCustomer.Text = "Print"
        btnPrintCylinder.Text = "Print"
        btnPrintBooking.Text = "Print"
        btnPrintBilling.Text = "Print"

        btnPrintCustomer.Location = New Point(20, 10)
        btnPrintCylinder.Location = New Point(20, 10)
        btnPrintBooking.Location = New Point(20, 10)
        btnPrintBilling.Location = New Point(20, 10)

        ' ================= ADD CUSTOMER =================
        tabCustomer.Controls.Add(btnPrintCustomer)
        tabCustomer.Controls.Add(dgvCustomer)

        ' ================= ADD CYLINDER =================
        tabCylinder.Controls.Add(btnPrintCylinder)
        tabCylinder.Controls.Add(dgvCylinder)

        ' ================= ADD BOOKING =================
        tabBooking.Controls.Add(btnPrintBooking)
        tabBooking.Controls.Add(dgvBooking)

        ' ================= ADD BILLING =================
        tabBilling.Controls.Add(btnPrintBilling)
        tabBilling.Controls.Add(dgvBilling)

        ' ================= TABS =================
        TabControl1.TabPages.Add(tabCustomer)
        TabControl1.TabPages.Add(tabCylinder)
        TabControl1.TabPages.Add(tabBooking)
        TabControl1.TabPages.Add(tabBilling)

        Controls.Add(TabControl1)

        Text = "Reports Module"
        ClientSize = New Size(900, 550)

        ResumeLayout(False)

    End Sub

End Class
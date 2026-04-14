<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportsForm
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label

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

        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()

        Me.TabControl1 = New TabControl()

        Me.tabCustomer = New TabPage("Customer")
        Me.tabCylinder = New TabPage("Cylinder")
        Me.tabBooking = New TabPage("Booking")
        Me.tabBilling = New TabPage("Billing")

        Me.dgvCustomer = New DataGridView()
        Me.dgvCylinder = New DataGridView()
        Me.dgvBooking = New DataGridView()
        Me.dgvBilling = New DataGridView()

        Me.btnPrintCustomer = New Button()
        Me.btnPrintCylinder = New Button()
        Me.btnPrintBooking = New Button()
        Me.btnPrintBilling = New Button()

        SuspendLayout()

        ' ================= HEADER =================
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 60

        lblTitle.Text = "REPORTS MODULE"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTitle.Location = New Point(20, 15)
        lblTitle.AutoSize = True

        pnlHeader.Controls.Add(lblTitle)

        ' ================= TAB CONTROL =================
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Font = New Font("Segoe UI", 10)

        ' ================= COMMON GRID STYLE =================
        ConfigureGrid(dgvCustomer)
        ConfigureGrid(dgvCylinder)
        ConfigureGrid(dgvBooking)
        ConfigureGrid(dgvBilling)

        ' ================= BUTTON STYLE =================
        StyleButton(btnPrintCustomer)
        StyleButton(btnPrintCylinder)
        StyleButton(btnPrintBooking)
        StyleButton(btnPrintBilling)

        btnPrintCustomer.Text = "PRINT REPORT"
        btnPrintCylinder.Text = "PRINT REPORT"
        btnPrintBooking.Text = "PRINT REPORT"
        btnPrintBilling.Text = "PRINT REPORT"

        ' ================= CUSTOMER TAB =================
        tabCustomer.Controls.Add(btnPrintCustomer)
        tabCustomer.Controls.Add(dgvCustomer)

        btnPrintCustomer.Location = New Point(15, 10)
        dgvCustomer.Location = New Point(15, 50)
        dgvCustomer.Size = New Size(840, 420)

        ' ================= CYLINDER TAB =================
        tabCylinder.Controls.Add(btnPrintCylinder)
        tabCylinder.Controls.Add(dgvCylinder)

        btnPrintCylinder.Location = New Point(15, 10)
        dgvCylinder.Location = New Point(15, 50)
        dgvCylinder.Size = New Size(840, 420)

        ' ================= BOOKING TAB =================
        tabBooking.Controls.Add(btnPrintBooking)
        tabBooking.Controls.Add(dgvBooking)

        btnPrintBooking.Location = New Point(15, 10)
        dgvBooking.Location = New Point(15, 50)
        dgvBooking.Size = New Size(840, 420)

        ' ================= BILLING TAB =================
        tabBilling.Controls.Add(btnPrintBilling)
        tabBilling.Controls.Add(dgvBilling)

        btnPrintBilling.Location = New Point(15, 10)
        dgvBilling.Location = New Point(15, 50)
        dgvBilling.Size = New Size(840, 420)

        ' ================= ADD TABS =================
        TabControl1.TabPages.Add(tabCustomer)
        TabControl1.TabPages.Add(tabCylinder)
        TabControl1.TabPages.Add(tabBooking)
        TabControl1.TabPages.Add(tabBilling)

        ' ================= FORM =================
        Me.ClientSize = New Size(900, 550)
        Me.Text = "Reports Module"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(243, 244, 246)

        Me.Controls.Add(TabControl1)
        Me.Controls.Add(pnlHeader)

        ResumeLayout(False)

    End Sub

    ' ================= GRID STYLE METHOD =================
    Private Sub ConfigureGrid(dgv As DataGridView)

        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.RowHeadersVisible = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.ReadOnly = True

    End Sub

    ' ================= BUTTON STYLE METHOD =================
    Private Sub StyleButton(btn As Button)

        btn.Size = New Size(130, 30)
        btn.BackColor = Color.FromArgb(34, 197, 94)
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat

    End Sub

End Class
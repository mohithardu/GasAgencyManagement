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
        pnlHeader = New Panel()
        lblTitle = New Label()
        TabControl1 = New TabControl()
        tabCustomer = New TabPage()
        btnPrintCustomer = New Button()
        dgvCustomer = New DataGridView()
        tabCylinder = New TabPage()
        btnPrintCylinder = New Button()
        dgvCylinder = New DataGridView()
        tabBooking = New TabPage()
        btnPrintBooking = New Button()
        dgvBooking = New DataGridView()
        tabBilling = New TabPage()
        btnPrintBilling = New Button()
        dgvBilling = New DataGridView()
        pnlHeader.SuspendLayout()
        TabControl1.SuspendLayout()
        tabCustomer.SuspendLayout()
        CType(dgvCustomer, ComponentModel.ISupportInitialize).BeginInit()
        tabCylinder.SuspendLayout()
        CType(dgvCylinder, ComponentModel.ISupportInitialize).BeginInit()
        tabBooking.SuspendLayout()
        CType(dgvBooking, ComponentModel.ISupportInitialize).BeginInit()
        tabBilling.SuspendLayout()
        CType(dgvBilling, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(900, 60)
        pnlHeader.TabIndex = 1
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(20, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(227, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "REPORTS MODULE"
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(tabCustomer)
        TabControl1.Controls.Add(tabCylinder)
        TabControl1.Controls.Add(tabBooking)
        TabControl1.Controls.Add(tabBilling)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Font = New Font("Segoe UI", 10F)
        TabControl1.Location = New Point(0, 60)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(900, 490)
        TabControl1.TabIndex = 0
        ' 
        ' tabCustomer
        ' 
        tabCustomer.Controls.Add(btnPrintCustomer)
        tabCustomer.Controls.Add(dgvCustomer)
        tabCustomer.Location = New Point(4, 32)
        tabCustomer.Name = "tabCustomer"
        tabCustomer.Size = New Size(892, 454)
        tabCustomer.TabIndex = 0
        tabCustomer.Text = "Customer"
        ' 
        ' btnPrintCustomer
        ' 
        btnPrintCustomer.Location = New Point(15, 10)
        btnPrintCustomer.Name = "btnPrintCustomer"
        btnPrintCustomer.Size = New Size(75, 34)
        btnPrintCustomer.TabIndex = 0
        btnPrintCustomer.Text = "PRINT REPORT"
        ' 
        ' dgvCustomer
        ' 
        dgvCustomer.ColumnHeadersHeight = 29
        dgvCustomer.Location = New Point(15, 50)
        dgvCustomer.Name = "dgvCustomer"
        dgvCustomer.RowHeadersWidth = 51
        dgvCustomer.Size = New Size(840, 396)
        dgvCustomer.TabIndex = 1
        ' 
        ' tabCylinder
        ' 
        tabCylinder.Controls.Add(btnPrintCylinder)
        tabCylinder.Controls.Add(dgvCylinder)
        tabCylinder.Location = New Point(4, 32)
        tabCylinder.Name = "tabCylinder"
        tabCylinder.Size = New Size(892, 454)
        tabCylinder.TabIndex = 1
        tabCylinder.Text = "Cylinder"
        ' 
        ' btnPrintCylinder
        ' 
        btnPrintCylinder.Location = New Point(15, 10)
        btnPrintCylinder.Name = "btnPrintCylinder"
        btnPrintCylinder.Size = New Size(75, 34)
        btnPrintCylinder.TabIndex = 0
        btnPrintCylinder.Text = "PRINT REPORT"
        ' 
        ' dgvCylinder
        ' 
        dgvCylinder.ColumnHeadersHeight = 29
        dgvCylinder.Location = New Point(15, 50)
        dgvCylinder.Name = "dgvCylinder"
        dgvCylinder.RowHeadersWidth = 51
        dgvCylinder.Size = New Size(840, 396)
        dgvCylinder.TabIndex = 1
        ' 
        ' tabBooking
        ' 
        tabBooking.Controls.Add(btnPrintBooking)
        tabBooking.Controls.Add(dgvBooking)
        tabBooking.Location = New Point(4, 32)
        tabBooking.Name = "tabBooking"
        tabBooking.Size = New Size(892, 454)
        tabBooking.TabIndex = 2
        tabBooking.Text = "Booking"
        ' 
        ' btnPrintBooking
        ' 
        btnPrintBooking.Location = New Point(15, 10)
        btnPrintBooking.Name = "btnPrintBooking"
        btnPrintBooking.Size = New Size(75, 34)
        btnPrintBooking.TabIndex = 0
        btnPrintBooking.Text = "PRINT REPORT"
        ' 
        ' dgvBooking
        ' 
        dgvBooking.ColumnHeadersHeight = 29
        dgvBooking.Location = New Point(15, 50)
        dgvBooking.Name = "dgvBooking"
        dgvBooking.RowHeadersWidth = 51
        dgvBooking.Size = New Size(840, 396)
        dgvBooking.TabIndex = 1
        ' 
        ' tabBilling
        ' 
        tabBilling.Controls.Add(btnPrintBilling)
        tabBilling.Controls.Add(dgvBilling)
        tabBilling.Location = New Point(4, 32)
        tabBilling.Name = "tabBilling"
        tabBilling.Size = New Size(892, 454)
        tabBilling.TabIndex = 3
        tabBilling.Text = "Billing"
        ' 
        ' btnPrintBilling
        ' 
        btnPrintBilling.Location = New Point(15, 10)
        btnPrintBilling.Name = "btnPrintBilling"
        btnPrintBilling.Size = New Size(75, 34)
        btnPrintBilling.TabIndex = 0
        btnPrintBilling.Text = "PRINT REPORT"
        ' 
        ' dgvBilling
        ' 
        dgvBilling.ColumnHeadersHeight = 29
        dgvBilling.Location = New Point(15, 50)
        dgvBilling.Name = "dgvBilling"
        dgvBilling.RowHeadersWidth = 51
        dgvBilling.Size = New Size(840, 396)
        dgvBilling.TabIndex = 1
        ' 
        ' ReportsForm
        ' 
        BackColor = Color.FromArgb(CByte(243), CByte(244), CByte(246))
        ClientSize = New Size(900, 550)
        Controls.Add(TabControl1)
        Controls.Add(pnlHeader)
        Name = "ReportsForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Reports Module"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        TabControl1.ResumeLayout(False)
        tabCustomer.ResumeLayout(False)
        CType(dgvCustomer, ComponentModel.ISupportInitialize).EndInit()
        tabCylinder.ResumeLayout(False)
        CType(dgvCylinder, ComponentModel.ISupportInitialize).EndInit()
        tabBooking.ResumeLayout(False)
        CType(dgvBooking, ComponentModel.ISupportInitialize).EndInit()
        tabBilling.ResumeLayout(False)
        CType(dgvBilling, ComponentModel.ISupportInitialize).EndInit()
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
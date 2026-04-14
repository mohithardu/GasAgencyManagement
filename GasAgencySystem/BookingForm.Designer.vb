<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BookingForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label

    Friend WithEvents pnlForm As Panel

    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblName As Label
    Friend WithEvents lblCylinder As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblQty As Label

    Friend WithEvents cmbCustomer As ComboBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents cmbCylinder As ComboBox
    Friend WithEvents txtStock As TextBox
    Friend WithEvents txtQty As TextBox

    Friend WithEvents btnBook As Button
    Friend WithEvents dgvBooking As DataGridView

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()

        Me.pnlForm = New Panel()

        Me.lblCustomer = New Label()
        Me.lblName = New Label()
        Me.lblCylinder = New Label()
        Me.lblStock = New Label()
        Me.lblQty = New Label()

        Me.cmbCustomer = New ComboBox()
        Me.txtName = New TextBox()
        Me.cmbCylinder = New ComboBox()
        Me.txtStock = New TextBox()
        Me.txtQty = New TextBox()

        Me.btnBook = New Button()
        Me.dgvBooking = New DataGridView()

        CType(Me.dgvBooking, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ================= HEADER =================
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 70

        lblTitle.Text = "BOOKING MANAGEMENT"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(20, 20)

        pnlHeader.Controls.Add(lblTitle)

        ' ================= FORM PANEL =================
        pnlForm.BackColor = Color.White
        pnlForm.Location = New Point(20, 90)
        pnlForm.Size = New Size(380, 240)
        pnlForm.BorderStyle = BorderStyle.FixedSingle

        ' Labels
        lblCustomer.Text = "Customer"
        lblCustomer.Location = New Point(15, 20)

        lblName.Text = "Name"
        lblName.Location = New Point(15, 60)

        lblCylinder.Text = "Cylinder"
        lblCylinder.Location = New Point(15, 100)

        lblStock.Text = "Stock"
        lblStock.Location = New Point(15, 140)

        lblQty.Text = "Quantity"
        lblQty.Location = New Point(15, 180)

        ' Inputs
        cmbCustomer.Location = New Point(120, 15)
        cmbCustomer.Size = New Size(230, 28)
        cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList

        txtName.Location = New Point(120, 55)
        txtName.Size = New Size(230, 27)
        txtName.ReadOnly = True

        cmbCylinder.Location = New Point(120, 95)
        cmbCylinder.Size = New Size(230, 28)
        cmbCylinder.DropDownStyle = ComboBoxStyle.DropDownList

        txtStock.Location = New Point(120, 135)
        txtStock.Size = New Size(230, 27)
        txtStock.ReadOnly = True

        txtQty.Location = New Point(120, 175)
        txtQty.Size = New Size(230, 27)

        ' ================= BOOK BUTTON =================
        btnBook.Text = "CONFIRM BOOKING"
        btnBook.Location = New Point(420, 150)
        btnBook.Size = New Size(170, 45)

        btnBook.BackColor = Color.FromArgb(34, 197, 94)
        btnBook.ForeColor = Color.White
        btnBook.FlatStyle = FlatStyle.Flat

        ' ================= GRID =================
        dgvBooking.Location = New Point(20, 350)
        dgvBooking.Size = New Size(860, 260)

        dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooking.BackgroundColor = Color.White
        dgvBooking.BorderStyle = BorderStyle.None
        dgvBooking.RowHeadersVisible = False
        dgvBooking.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' ================= FORM =================
        Me.ClientSize = New Size(900, 650)
        Me.Text = "Booking Management"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(243, 244, 246)

        ' ================= ADD CONTROLS =================
        pnlForm.Controls.Add(lblCustomer)
        pnlForm.Controls.Add(lblName)
        pnlForm.Controls.Add(lblCylinder)
        pnlForm.Controls.Add(lblStock)
        pnlForm.Controls.Add(lblQty)

        pnlForm.Controls.Add(cmbCustomer)
        pnlForm.Controls.Add(txtName)
        pnlForm.Controls.Add(cmbCylinder)
        pnlForm.Controls.Add(txtStock)
        pnlForm.Controls.Add(txtQty)

        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlForm)
        Me.Controls.Add(btnBook)
        Me.Controls.Add(dgvBooking)

        CType(Me.dgvBooking, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
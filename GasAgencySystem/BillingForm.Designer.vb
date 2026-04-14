<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BillingForm
    Inherits Form

    Private components As System.ComponentModel.IContainer

    ' ===== LABELS =====
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblBooking As Label
    Friend WithEvents lblBill As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents lblCylinder As Label
    Friend WithEvents lblQty As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblGST As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblGSTAmt As Label
    Friend WithEvents lblFinal As Label

    ' ===== CONTROLS =====
    Friend WithEvents cmbBooking As ComboBox
    Friend WithEvents cmbBillID As ComboBox

    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents txtCylinder As TextBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtGST As TextBox

    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtGSTAmt As TextBox
    Friend WithEvents txtFinal As TextBox

    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnPrint As Button

    Friend WithEvents dgvBills As DataGridView

    Private Sub InitializeComponent()

        lblTitle = New Label()
        lblBooking = New Label()
        lblBill = New Label()
        lblCustomer = New Label()
        lblCylinder = New Label()
        lblQty = New Label()
        lblPrice = New Label()
        lblGST = New Label()
        lblTotal = New Label()
        lblGSTAmt = New Label()
        lblFinal = New Label()

        cmbBooking = New ComboBox()
        cmbBillID = New ComboBox()

        txtCustomer = New TextBox()
        txtCylinder = New TextBox()
        txtQty = New TextBox()
        txtPrice = New TextBox()
        txtGST = New TextBox()

        txtTotal = New TextBox()
        txtGSTAmt = New TextBox()
        txtFinal = New TextBox()

        btnGenerate = New Button()
        btnPrint = New Button()

        dgvBills = New DataGridView()

        SuspendLayout()

        ' ================= TITLE =================
        lblTitle.Text = "BILLING MODULE"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.Location = New Point(250, 10)
        lblTitle.AutoSize = True

        ' ================= LABELS LEFT =================
        lblBooking.Text = "Booking ID"
        lblBooking.Location = New Point(30, 60)
        lblBooking.AutoSize = True

        lblBill.Text = "Bill ID"
        lblBill.Location = New Point(250, 60)
        lblBill.AutoSize = True

        lblCustomer.Text = "Customer"
        lblCustomer.Location = New Point(30, 110)
        lblCustomer.AutoSize = True

        lblCylinder.Text = "Cylinder"
        lblCylinder.Location = New Point(30, 150)
        lblCylinder.AutoSize = True

        lblQty.Text = "Quantity"
        lblQty.Location = New Point(30, 190)
        lblQty.AutoSize = True

        lblPrice.Text = "Price"
        lblPrice.Location = New Point(30, 230)
        lblPrice.AutoSize = True

        lblGST.Text = "GST %"
        lblGST.Location = New Point(30, 270)
        lblGST.AutoSize = True

        ' ================= LABELS RIGHT =================
        lblTotal.Text = "Total"
        lblTotal.Location = New Point(350, 110)
        lblTotal.AutoSize = True

        lblGSTAmt.Text = "GST Amount"
        lblGSTAmt.Location = New Point(350, 150)
        lblGSTAmt.AutoSize = True

        lblFinal.Text = "Final Amount"
        lblFinal.Location = New Point(350, 190)
        lblFinal.AutoSize = True

        ' ================= INPUTS =================
        cmbBooking.Location = New Point(120, 55)
        cmbBooking.Width = 120

        cmbBillID.Location = New Point(310, 55)
        cmbBillID.Width = 120

        txtCustomer.Location = New Point(120, 105)
        txtCustomer.Width = 150
        txtCustomer.ReadOnly = True

        txtCylinder.Location = New Point(120, 145)
        txtCylinder.Width = 150
        txtCylinder.ReadOnly = True

        txtQty.Location = New Point(120, 185)
        txtQty.Width = 150
        txtQty.ReadOnly = True

        txtPrice.Location = New Point(120, 225)
        txtPrice.Width = 150
        txtPrice.ReadOnly = True

        txtGST.Location = New Point(120, 265)
        txtGST.Width = 150
        txtGST.ReadOnly = True

        txtTotal.Location = New Point(470, 105)
        txtTotal.Width = 150
        txtTotal.ReadOnly = True

        txtGSTAmt.Location = New Point(470, 145)
        txtGSTAmt.Width = 150
        txtGSTAmt.ReadOnly = True

        txtFinal.Location = New Point(470, 185)
        txtFinal.Width = 150
        txtFinal.ReadOnly = True

        ' ================= BUTTONS =================
        btnGenerate.Text = "Generate Bill"
        btnGenerate.Location = New Point(120, 310)
        btnGenerate.Width = 120

        btnPrint.Text = "Print Bill"
        btnPrint.Location = New Point(260, 310)
        btnPrint.Width = 120

        ' ================= GRID =================
        dgvBills.Location = New Point(30, 360)
        dgvBills.Size = New Size(700, 180)
        dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' ================= FORM =================
        ClientSize = New Size(800, 600)
        Text = "Billing System"

        Controls.AddRange({
            lblTitle,
            lblBooking, lblBill,
            lblCustomer, lblCylinder, lblQty, lblPrice, lblGST,
            lblTotal, lblGSTAmt, lblFinal,
            cmbBooking, cmbBillID,
            txtCustomer, txtCylinder, txtQty, txtPrice, txtGST,
            txtTotal, txtGSTAmt, txtFinal,
            btnGenerate, btnPrint,
            dgvBills
        })

        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BillingForm
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlRight As Panel
    Friend WithEvents pnlBottom As Panel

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
        pnlHeader = New Panel()
        lblTitle = New Label()
        pnlLeft = New Panel()
        lblBooking = New Label()
        cmbBooking = New ComboBox()
        lblBill = New Label()
        cmbBillID = New ComboBox()
        lblCustomer = New Label()
        txtCustomer = New TextBox()
        lblCylinder = New Label()
        txtCylinder = New TextBox()
        lblQty = New Label()
        txtQty = New TextBox()
        lblPrice = New Label()
        txtPrice = New TextBox()
        lblGST = New Label()
        txtGST = New TextBox()
        pnlRight = New Panel()
        lblTotal = New Label()
        txtTotal = New TextBox()
        lblGSTAmt = New Label()
        txtGSTAmt = New TextBox()
        lblFinal = New Label()
        txtFinal = New TextBox()
        pnlBottom = New Panel()
        btnGenerate = New Button()
        btnPrint = New Button()
        dgvBills = New DataGridView()
        pnlHeader.SuspendLayout()
        pnlLeft.SuspendLayout()
        pnlRight.SuspendLayout()
        pnlBottom.SuspendLayout()
        CType(dgvBills, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(17), CByte(24), CByte(39))
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1000, 70)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(25, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(395, 40)
        lblTitle.TabIndex = 0
        lblTitle.Text = "BILLING MODULE"
        ' 
        ' pnlLeft
        ' 
        pnlLeft.BackColor = Color.White
        pnlLeft.BorderStyle = BorderStyle.FixedSingle
        pnlLeft.Controls.Add(lblBooking)
        pnlLeft.Controls.Add(cmbBooking)
        pnlLeft.Controls.Add(lblBill)
        pnlLeft.Controls.Add(cmbBillID)
        pnlLeft.Controls.Add(lblCustomer)
        pnlLeft.Controls.Add(txtCustomer)
        pnlLeft.Controls.Add(lblCylinder)
        pnlLeft.Controls.Add(txtCylinder)
        pnlLeft.Controls.Add(lblQty)
        pnlLeft.Controls.Add(txtQty)
        pnlLeft.Controls.Add(lblPrice)
        pnlLeft.Controls.Add(txtPrice)
        pnlLeft.Controls.Add(lblGST)
        pnlLeft.Controls.Add(txtGST)
        pnlLeft.Location = New Point(20, 90)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Size = New Size(450, 350)
        pnlLeft.TabIndex = 1
        ' 
        ' lblBooking
        ' 
        lblBooking.Location = New Point(20, 20)
        lblBooking.Name = "lblBooking"
        lblBooking.Size = New Size(100, 23)
        lblBooking.TabIndex = 0
        lblBooking.Text = "Booking ID"
        ' 
        ' cmbBooking
        ' 
        cmbBooking.Location = New Point(150, 20)
        cmbBooking.Name = "cmbBooking"
        cmbBooking.Size = New Size(250, 28)
        cmbBooking.TabIndex = 1
        ' 
        ' lblBill
        ' 
        lblBill.Location = New Point(20, 65)
        lblBill.Name = "lblBill"
        lblBill.Size = New Size(100, 23)
        lblBill.TabIndex = 2
        lblBill.Text = "Bill ID"
        ' 
        ' cmbBillID
        ' 
        cmbBillID.Location = New Point(150, 65)
        cmbBillID.Name = "cmbBillID"
        cmbBillID.Size = New Size(250, 28)
        cmbBillID.TabIndex = 3
        ' 
        ' lblCustomer
        ' 
        lblCustomer.Location = New Point(20, 110)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(100, 23)
        lblCustomer.TabIndex = 4
        lblCustomer.Text = "Customer"
        ' 
        ' txtCustomer
        ' 
        txtCustomer.Location = New Point(150, 110)
        txtCustomer.Name = "txtCustomer"
        txtCustomer.Size = New Size(250, 27)
        txtCustomer.TabIndex = 5
        ' 
        ' lblCylinder
        ' 
        lblCylinder.Location = New Point(20, 155)
        lblCylinder.Name = "lblCylinder"
        lblCylinder.Size = New Size(100, 23)
        lblCylinder.TabIndex = 6
        lblCylinder.Text = "Cylinder"
        ' 
        ' txtCylinder
        ' 
        txtCylinder.Location = New Point(150, 155)
        txtCylinder.Name = "txtCylinder"
        txtCylinder.Size = New Size(250, 27)
        txtCylinder.TabIndex = 7
        ' 
        ' lblQty
        ' 
        lblQty.Location = New Point(20, 200)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(100, 23)
        lblQty.TabIndex = 8
        lblQty.Text = "Quantity"
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(150, 200)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(250, 27)
        txtQty.TabIndex = 9
        ' 
        ' lblPrice
        ' 
        lblPrice.Location = New Point(20, 245)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(100, 23)
        lblPrice.TabIndex = 10
        lblPrice.Text = "Price"
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(150, 245)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(250, 27)
        txtPrice.TabIndex = 11
        ' 
        ' lblGST
        ' 
        lblGST.Location = New Point(20, 290)
        lblGST.Name = "lblGST"
        lblGST.Size = New Size(100, 23)
        lblGST.TabIndex = 12
        lblGST.Text = "GST %"
        ' 
        ' txtGST
        ' 
        txtGST.Location = New Point(150, 290)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(250, 27)
        txtGST.TabIndex = 13
        ' 
        ' pnlRight
        ' 
        pnlRight.BackColor = Color.White
        pnlRight.BorderStyle = BorderStyle.FixedSingle
        pnlRight.Controls.Add(lblTotal)
        pnlRight.Controls.Add(txtTotal)
        pnlRight.Controls.Add(lblGSTAmt)
        pnlRight.Controls.Add(txtGSTAmt)
        pnlRight.Controls.Add(lblFinal)
        pnlRight.Controls.Add(txtFinal)
        pnlRight.Location = New Point(500, 90)
        pnlRight.Name = "pnlRight"
        pnlRight.Size = New Size(450, 350)
        pnlRight.TabIndex = 2
        ' 
        ' lblTotal
        ' 
        lblTotal.Location = New Point(20, 60)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(100, 23)
        lblTotal.TabIndex = 0
        lblTotal.Text = "Total"
        ' 
        ' txtTotal
        ' 
        txtTotal.Location = New Point(180, 60)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(220, 27)
        txtTotal.TabIndex = 1
        ' 
        ' lblGSTAmt
        ' 
        lblGSTAmt.Location = New Point(20, 130)
        lblGSTAmt.Name = "lblGSTAmt"
        lblGSTAmt.Size = New Size(100, 23)
        lblGSTAmt.TabIndex = 2
        lblGSTAmt.Text = "GST Amount"
        ' 
        ' txtGSTAmt
        ' 
        txtGSTAmt.Location = New Point(180, 130)
        txtGSTAmt.Name = "txtGSTAmt"
        txtGSTAmt.Size = New Size(220, 27)
        txtGSTAmt.TabIndex = 3
        ' 
        ' lblFinal
        ' 
        lblFinal.Location = New Point(20, 200)
        lblFinal.Name = "lblFinal"
        lblFinal.Size = New Size(100, 23)
        lblFinal.TabIndex = 4
        lblFinal.Text = "Final Amount"
        ' 
        ' txtFinal
        ' 
        txtFinal.Location = New Point(180, 200)
        txtFinal.Name = "txtFinal"
        txtFinal.Size = New Size(220, 27)
        txtFinal.TabIndex = 5
        ' 
        ' pnlBottom
        ' 
        pnlBottom.Controls.Add(btnGenerate)
        pnlBottom.Controls.Add(btnPrint)
        pnlBottom.Location = New Point(20, 460)
        pnlBottom.Name = "pnlBottom"
        pnlBottom.Size = New Size(930, 60)
        pnlBottom.TabIndex = 3
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.Green
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(200, 10)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(200, 45)
        btnGenerate.TabIndex = 0
        btnGenerate.Text = "GENERATE BILL"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.Blue
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(420, 10)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(200, 45)
        btnPrint.TabIndex = 1
        btnPrint.Text = "PRINT BILL"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' dgvBills
        ' 
        dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBills.ColumnHeadersHeight = 29
        dgvBills.Location = New Point(20, 530)
        dgvBills.Name = "dgvBills"
        dgvBills.RowHeadersWidth = 51
        dgvBills.Size = New Size(930, 208)
        dgvBills.TabIndex = 4
        ' 
        ' BillingForm
        ' 
        BackColor = Color.FromArgb(CByte(245), CByte(246), CByte(250))
        ClientSize = New Size(1000, 750)
        Controls.Add(pnlHeader)
        Controls.Add(pnlLeft)
        Controls.Add(pnlRight)
        Controls.Add(pnlBottom)
        Controls.Add(dgvBills)
        Name = "BillingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Billing System"
        pnlHeader.ResumeLayout(False)
        pnlLeft.ResumeLayout(False)
        pnlLeft.PerformLayout()
        pnlRight.ResumeLayout(False)
        pnlRight.PerformLayout()
        pnlBottom.ResumeLayout(False)
        CType(dgvBills, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

End Class
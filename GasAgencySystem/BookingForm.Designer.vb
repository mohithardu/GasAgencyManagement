<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BookingForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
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

    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblCustomer = New Label()
        lblName = New Label()
        lblCylinder = New Label()
        lblStock = New Label()
        lblQty = New Label()
        cmbCustomer = New ComboBox()
        txtName = New TextBox()
        cmbCylinder = New ComboBox()
        txtStock = New TextBox()
        txtQty = New TextBox()
        btnBook = New Button()
        dgvBooking = New DataGridView()
        CType(dgvBooking, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblTitle.Location = New Point(250, 10)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(379, 44)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Booking Management"
        ' 
        ' lblCustomer
        ' 
        lblCustomer.Location = New Point(30, 70)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(100, 23)
        lblCustomer.TabIndex = 1
        lblCustomer.Text = "Customer ID"
        ' 
        ' lblName
        ' 
        lblName.Location = New Point(30, 110)
        lblName.Name = "lblName"
        lblName.Size = New Size(100, 23)
        lblName.TabIndex = 2
        lblName.Text = "Customer Name"
        ' 
        ' lblCylinder
        ' 
        lblCylinder.Location = New Point(30, 150)
        lblCylinder.Name = "lblCylinder"
        lblCylinder.Size = New Size(100, 23)
        lblCylinder.TabIndex = 3
        lblCylinder.Text = "Cylinder Type"
        ' 
        ' lblStock
        ' 
        lblStock.Location = New Point(30, 190)
        lblStock.Name = "lblStock"
        lblStock.Size = New Size(100, 23)
        lblStock.TabIndex = 4
        lblStock.Text = "Available Stock"
        ' 
        ' lblQty
        ' 
        lblQty.Location = New Point(30, 230)
        lblQty.Name = "lblQty"
        lblQty.Size = New Size(100, 23)
        lblQty.TabIndex = 5
        lblQty.Text = "Quantity"
        ' 
        ' cmbCustomer
        ' 
        cmbCustomer.Location = New Point(180, 70)
        cmbCustomer.Name = "cmbCustomer"
        cmbCustomer.Size = New Size(200, 28)
        cmbCustomer.TabIndex = 6
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(180, 110)
        txtName.Name = "txtName"
        txtName.ReadOnly = True
        txtName.Size = New Size(200, 27)
        txtName.TabIndex = 7
        ' 
        ' cmbCylinder
        ' 
        cmbCylinder.Location = New Point(180, 150)
        cmbCylinder.Name = "cmbCylinder"
        cmbCylinder.Size = New Size(200, 28)
        cmbCylinder.TabIndex = 8
        ' 
        ' txtStock
        ' 
        txtStock.Location = New Point(180, 190)
        txtStock.Name = "txtStock"
        txtStock.ReadOnly = True
        txtStock.Size = New Size(200, 27)
        txtStock.TabIndex = 9
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(180, 230)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(200, 27)
        txtQty.TabIndex = 10
        ' 
        ' btnBook
        ' 
        btnBook.Location = New Point(420, 150)
        btnBook.Name = "btnBook"
        btnBook.Size = New Size(150, 40)
        btnBook.TabIndex = 11
        btnBook.Text = "Confirm Booking"
        ' 
        ' dgvBooking
        ' 
        dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooking.ColumnHeadersHeight = 29
        dgvBooking.Location = New Point(30, 300)
        dgvBooking.Name = "dgvBooking"
        dgvBooking.RowHeadersWidth = 51
        dgvBooking.Size = New Size(720, 200)
        dgvBooking.TabIndex = 12
        ' 
        ' BookingForm
        ' 
        ClientSize = New Size(800, 550)
        Controls.Add(lblTitle)
        Controls.Add(lblCustomer)
        Controls.Add(lblName)
        Controls.Add(lblCylinder)
        Controls.Add(lblStock)
        Controls.Add(lblQty)
        Controls.Add(cmbCustomer)
        Controls.Add(txtName)
        Controls.Add(cmbCylinder)
        Controls.Add(txtStock)
        Controls.Add(txtQty)
        Controls.Add(btnBook)
        Controls.Add(dgvBooking)
        Name = "BookingForm"
        Text = "Booking Module"
        CType(dgvBooking, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
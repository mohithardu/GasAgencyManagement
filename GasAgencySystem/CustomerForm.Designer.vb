<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CustomerForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblID = New Label()
        lblName = New Label()
        lblPhone = New Label()
        lblAddress = New Label()
        txtID = New TextBox()
        txtName = New TextBox()
        txtPhone = New TextBox()
        txtAddress = New TextBox()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        dgvCustomers = New DataGridView()
        CType(dgvCustomers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblTitle.Location = New Point(250, 10)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(319, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Customer Management"
        ' 
        ' lblID
        ' 
        lblID.Location = New Point(30, 60)
        lblID.Name = "lblID"
        lblID.Size = New Size(100, 23)
        lblID.TabIndex = 1
        lblID.Text = "Customer ID"
        ' 
        ' lblName
        ' 
        lblName.Location = New Point(30, 100)
        lblName.Name = "lblName"
        lblName.Size = New Size(100, 23)
        lblName.TabIndex = 2
        lblName.Text = "Name"
        ' 
        ' lblPhone
        ' 
        lblPhone.Location = New Point(30, 140)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(100, 23)
        lblPhone.TabIndex = 3
        lblPhone.Text = "Phone"
        ' 
        ' lblAddress
        ' 
        lblAddress.Location = New Point(30, 180)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(100, 23)
        lblAddress.TabIndex = 4
        lblAddress.Text = "Address"
        ' 
        ' txtID
        ' 
        txtID.Location = New Point(150, 60)
        txtID.Name = "txtID"
        txtID.ReadOnly = True
        txtID.Size = New Size(200, 27)
        txtID.TabIndex = 5
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(150, 100)
        txtName.Name = "txtName"
        txtName.Size = New Size(200, 27)
        txtName.TabIndex = 6
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(150, 140)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(200, 27)
        txtPhone.TabIndex = 7
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(150, 180)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(200, 60)
        txtAddress.TabIndex = 8
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(400, 60)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(100, 34)
        btnAdd.TabIndex = 9
        btnAdd.Text = "Add"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(400, 115)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(100, 31)
        btnUpdate.TabIndex = 10
        btnUpdate.Text = "Update"
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(400, 164)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(100, 39)
        btnDelete.TabIndex = 11
        btnDelete.Text = "Delete"
        ' 
        ' dgvCustomers
        ' 
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCustomers.ColumnHeadersHeight = 29
        dgvCustomers.Location = New Point(30, 270)
        dgvCustomers.Name = "dgvCustomers"
        dgvCustomers.RowHeadersWidth = 51
        dgvCustomers.Size = New Size(720, 200)
        dgvCustomers.TabIndex = 12
        ' 
        ' CustomerForm
        ' 
        ClientSize = New Size(800, 500)
        Controls.Add(lblTitle)
        Controls.Add(lblID)
        Controls.Add(lblName)
        Controls.Add(lblPhone)
        Controls.Add(lblAddress)
        Controls.Add(txtID)
        Controls.Add(txtName)
        Controls.Add(txtPhone)
        Controls.Add(txtAddress)
        Controls.Add(btnAdd)
        Controls.Add(btnUpdate)
        Controls.Add(btnDelete)
        Controls.Add(dgvCustomers)
        Name = "CustomerForm"
        Text = "Customer Form"
        CType(dgvCustomers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblID As Label
    Friend WithEvents lblName As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblAddress As Label

    Friend WithEvents txtID As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtAddress As TextBox

    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button

    Friend WithEvents dgvCustomers As DataGridView

End Class
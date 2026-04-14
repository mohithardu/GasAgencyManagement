<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CylinderForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblType As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblGST As Label

    Friend WithEvents cmbType As ComboBox
    Friend WithEvents txtStock As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtGST As TextBox

    Friend WithEvents btnSave As Button
    Friend WithEvents dgvCylinder As DataGridView

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblType = New Label()
        lblStock = New Label()
        lblPrice = New Label()
        lblGST = New Label()
        cmbType = New ComboBox()
        txtStock = New TextBox()
        txtPrice = New TextBox()
        txtGST = New TextBox()
        btnSave = New Button()
        dgvCylinder = New DataGridView()
        CType(dgvCylinder, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblTitle.Location = New Point(187, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(311, 46)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Cylinder Management"
        ' 
        ' lblType
        ' 
        lblType.Location = New Point(30, 70)
        lblType.Name = "lblType"
        lblType.Size = New Size(100, 23)
        lblType.TabIndex = 1
        lblType.Text = "Cylinder Type"
        ' 
        ' lblStock
        ' 
        lblStock.Location = New Point(30, 110)
        lblStock.Name = "lblStock"
        lblStock.Size = New Size(100, 23)
        lblStock.TabIndex = 2
        lblStock.Text = "Stock"
        ' 
        ' lblPrice
        ' 
        lblPrice.Location = New Point(30, 150)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(100, 23)
        lblPrice.TabIndex = 3
        lblPrice.Text = "Price"
        ' 
        ' lblGST
        ' 
        lblGST.Location = New Point(30, 190)
        lblGST.Name = "lblGST"
        lblGST.Size = New Size(100, 23)
        lblGST.TabIndex = 4
        lblGST.Text = "GST (%)"
        ' 
        ' cmbType
        ' 
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbType.Items.AddRange(New Object() {"Domestic Cylinders", "Commercial Cylinders", "Small / Portable Cylinders", "Industrial Cylinders", "Specialized Gas Cylinders"})
        cmbType.Location = New Point(150, 70)
        cmbType.Name = "cmbType"
        cmbType.Size = New Size(200, 28)
        cmbType.TabIndex = 5
        ' 
        ' txtStock
        ' 
        txtStock.Location = New Point(150, 110)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(100, 27)
        txtStock.TabIndex = 6
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(150, 150)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(100, 27)
        txtPrice.TabIndex = 7
        ' 
        ' txtGST
        ' 
        txtGST.Location = New Point(150, 190)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(100, 27)
        txtGST.TabIndex = 8
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(400, 110)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(150, 40)
        btnSave.TabIndex = 9
        btnSave.Text = "Update"
        ' 
        ' dgvCylinder
        ' 
        dgvCylinder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCylinder.ColumnHeadersHeight = 29
        dgvCylinder.Location = New Point(30, 260)
        dgvCylinder.Name = "dgvCylinder"
        dgvCylinder.RowHeadersWidth = 51
        dgvCylinder.Size = New Size(790, 267)
        dgvCylinder.TabIndex = 10
        ' 
        ' CylinderForm
        ' 
        ClientSize = New Size(856, 578)
        Controls.Add(lblTitle)
        Controls.Add(lblType)
        Controls.Add(lblStock)
        Controls.Add(lblPrice)
        Controls.Add(lblGST)
        Controls.Add(cmbType)
        Controls.Add(txtStock)
        Controls.Add(txtPrice)
        Controls.Add(txtGST)
        Controls.Add(btnSave)
        Controls.Add(dgvCylinder)
        Name = "CylinderForm"
        Text = "Cylinder Management"
        CType(dgvCylinder, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

End Class
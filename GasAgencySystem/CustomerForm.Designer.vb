<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CustomerForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label

    Friend WithEvents pnlForm As Panel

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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()

        Me.pnlForm = New Panel()

        Me.lblID = New Label()
        Me.lblName = New Label()
        Me.lblPhone = New Label()
        Me.lblAddress = New Label()

        Me.txtID = New TextBox()
        Me.txtName = New TextBox()
        Me.txtPhone = New TextBox()
        Me.txtAddress = New TextBox()

        Me.btnAdd = New Button()
        Me.btnUpdate = New Button()
        Me.btnDelete = New Button()

        Me.dgvCustomers = New DataGridView()

        CType(Me.dgvCustomers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ================= HEADER =================
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 70

        lblTitle.Text = "CUSTOMER MANAGEMENT"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(20, 20)

        pnlHeader.Controls.Add(lblTitle)

        ' ================= FORM PANEL =================
        pnlForm.BackColor = Color.White
        pnlForm.Location = New Point(20, 90)
        pnlForm.Size = New Size(350, 260)
        pnlForm.BorderStyle = BorderStyle.FixedSingle

        ' Labels
        lblID.Text = "Customer ID"
        lblID.Location = New Point(15, 20)

        lblName.Text = "Name"
        lblName.Location = New Point(15, 60)

        lblPhone.Text = "Phone"
        lblPhone.Location = New Point(15, 100)

        lblAddress.Text = "Address"
        lblAddress.Location = New Point(15, 140)

        ' Inputs
        txtID.Location = New Point(120, 15)
        txtID.ReadOnly = True
        txtID.Width = 200

        txtName.Location = New Point(120, 55)
        txtName.Width = 200

        txtPhone.Location = New Point(120, 95)
        txtPhone.Width = 200

        txtAddress.Location = New Point(120, 135)
        txtAddress.Width = 200
        txtAddress.Height = 60
        txtAddress.Multiline = True

        ' Buttons (Modern style)
        btnAdd.Text = "Add"
        btnAdd.Location = New Point(400, 100)
        btnAdd.Size = New Size(100, 35)
        btnAdd.BackColor = Color.FromArgb(34, 197, 94)
        btnAdd.ForeColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat

        btnUpdate.Text = "Update"
        btnUpdate.Location = New Point(400, 145)
        btnUpdate.Size = New Size(100, 35)
        btnUpdate.BackColor = Color.FromArgb(59, 130, 246)
        btnUpdate.ForeColor = Color.White
        btnUpdate.FlatStyle = FlatStyle.Flat

        btnDelete.Text = "Delete"
        btnDelete.Location = New Point(400, 190)
        btnDelete.Size = New Size(100, 35)
        btnDelete.BackColor = Color.FromArgb(239, 68, 68)
        btnDelete.ForeColor = Color.White
        btnDelete.FlatStyle = FlatStyle.Flat

        ' ================= DATAGRID =================
        dgvCustomers.Location = New Point(20, 370)
        dgvCustomers.Size = New Size(760, 250)
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCustomers.BackgroundColor = Color.White
        dgvCustomers.BorderStyle = BorderStyle.None
        dgvCustomers.RowHeadersVisible = False
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' ================= FORM =================
        Me.ClientSize = New Size(800, 650)
        Me.Text = "Customer Management"
        Me.BackColor = Color.FromArgb(243, 244, 246)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ================= ADD CONTROLS =================
        pnlForm.Controls.Add(lblID)
        pnlForm.Controls.Add(lblName)
        pnlForm.Controls.Add(lblPhone)
        pnlForm.Controls.Add(lblAddress)

        pnlForm.Controls.Add(txtID)
        pnlForm.Controls.Add(txtName)
        pnlForm.Controls.Add(txtPhone)
        pnlForm.Controls.Add(txtAddress)

        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlForm)
        Me.Controls.Add(btnAdd)
        Me.Controls.Add(btnUpdate)
        Me.Controls.Add(btnDelete)
        Me.Controls.Add(dgvCustomers)

        CType(Me.dgvCustomers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
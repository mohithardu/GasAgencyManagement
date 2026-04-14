<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CylinderForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label

    Friend WithEvents pnlForm As Panel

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

        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()

        Me.pnlForm = New Panel()

        Me.lblType = New Label()
        Me.lblStock = New Label()
        Me.lblPrice = New Label()
        Me.lblGST = New Label()

        Me.cmbType = New ComboBox()
        Me.txtStock = New TextBox()
        Me.txtPrice = New TextBox()
        Me.txtGST = New TextBox()

        Me.btnSave = New Button()
        Me.dgvCylinder = New DataGridView()

        CType(Me.dgvCylinder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ================= HEADER =================
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 70

        lblTitle.Text = "CYLINDER MANAGEMENT"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(20, 20)

        pnlHeader.Controls.Add(lblTitle)

        ' ================= FORM PANEL =================
        pnlForm.BackColor = Color.White
        pnlForm.Location = New Point(20, 90)
        pnlForm.Size = New Size(360, 220)
        pnlForm.BorderStyle = BorderStyle.FixedSingle

        ' Labels
        lblType.Text = "Type"
        lblType.Location = New Point(15, 20)

        lblStock.Text = "Stock"
        lblStock.Location = New Point(15, 60)

        lblPrice.Text = "Price"
        lblPrice.Location = New Point(15, 100)

        lblGST.Text = "GST %"
        lblGST.Location = New Point(15, 140)

        ' Inputs
        cmbType.Location = New Point(120, 15)
        cmbType.Size = New Size(200, 28)
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList

        txtStock.Location = New Point(120, 55)
        txtStock.Size = New Size(200, 27)

        txtPrice.Location = New Point(120, 95)
        txtPrice.Size = New Size(200, 27)

        txtGST.Location = New Point(120, 135)
        txtGST.Size = New Size(200, 27)

        ' ================= SAVE BUTTON =================
        btnSave.Text = "Save / Update"
        btnSave.Location = New Point(400, 120)
        btnSave.Size = New Size(140, 40)

        btnSave.BackColor = Color.FromArgb(59, 130, 246)
        btnSave.ForeColor = Color.White
        btnSave.FlatStyle = FlatStyle.Flat

        ' ================= DATAGRID =================
        dgvCylinder.Location = New Point(20, 330)
        dgvCylinder.Size = New Size(860, 280)

        dgvCylinder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCylinder.BackgroundColor = Color.White
        dgvCylinder.BorderStyle = BorderStyle.None
        dgvCylinder.RowHeadersVisible = False
        dgvCylinder.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' ================= FORM =================
        Me.ClientSize = New Size(900, 650)
        Me.Text = "Cylinder Management"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(243, 244, 246)

        ' ================= ADD CONTROLS =================
        pnlForm.Controls.Add(lblType)
        pnlForm.Controls.Add(lblStock)
        pnlForm.Controls.Add(lblPrice)
        pnlForm.Controls.Add(lblGST)

        pnlForm.Controls.Add(cmbType)
        pnlForm.Controls.Add(txtStock)
        pnlForm.Controls.Add(txtPrice)
        pnlForm.Controls.Add(txtGST)

        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlForm)
        Me.Controls.Add(btnSave)
        Me.Controls.Add(dgvCylinder)

        CType(Me.dgvCylinder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
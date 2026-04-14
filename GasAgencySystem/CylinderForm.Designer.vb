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

        Me.lblTitle = New Label()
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

        ' ================= TITLE =================
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Me.lblTitle.Location = New Point(320, 10)
        Me.lblTitle.Text = "Cylinder Management"

        ' ================= LABELS =================
        Me.lblType.Text = "Cylinder Type"
        Me.lblType.Location = New Point(30, 70)

        Me.lblStock.Text = "Stock"
        Me.lblStock.Location = New Point(30, 110)

        Me.lblPrice.Text = "Price"
        Me.lblPrice.Location = New Point(30, 150)

        Me.lblGST.Text = "GST (%)"
        Me.lblGST.Location = New Point(30, 190)

        ' ================= COMBOBOX =================
        Me.cmbType.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbType.Location = New Point(150, 70)
        Me.cmbType.Size = New Size(220, 28)

        ' ================= TEXTBOXES =================
        Me.txtStock.Location = New Point(150, 110)
        Me.txtStock.Size = New Size(120, 27)

        Me.txtPrice.Location = New Point(150, 150)
        Me.txtPrice.Size = New Size(120, 27)

        Me.txtGST.Location = New Point(150, 190)
        Me.txtGST.Size = New Size(120, 27)

        ' ================= BUTTON =================
        Me.btnSave.Text = "Save"
        Me.btnSave.Location = New Point(420, 120)
        Me.btnSave.Size = New Size(120, 45)

        ' ================= GRID =================
        Me.dgvCylinder.Location = New Point(30, 250)
        Me.dgvCylinder.Size = New Size(820, 280)
        Me.dgvCylinder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCylinder.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvCylinder.ReadOnly = True

        ' ================= FORM =================
        Me.ClientSize = New Size(900, 560)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblType)
        Me.Controls.Add(Me.lblStock)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.lblGST)

        Me.Controls.Add(Me.cmbType)
        Me.Controls.Add(Me.txtStock)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtGST)

        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.dgvCylinder)

        Me.Text = "Cylinder Management"
        Me.StartPosition = FormStartPosition.CenterScreen

        CType(Me.dgvCylinder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

End Class
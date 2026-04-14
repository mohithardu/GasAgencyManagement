Public Class CylinderForm

    Private service As New CylinderService()

    Private Sub CylinderForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        dgvCylinder.DataSource = service.GetCylinders()
    End Sub

    ' ================= SAVE (ADD OR UPDATE) =================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        ' ===== VALIDATION =====
        If cmbType.Text = "" Then
            MessageBox.Show("Select Cylinder Type")
            Return
        End If

        If txtStock.Text = "" Or Val(txtStock.Text) < 0 Then
            MessageBox.Show("Invalid Stock")
            Return
        End If

        If txtPrice.Text = "" Or Val(txtPrice.Text) <= 0 Then
            MessageBox.Show("Invalid Price")
            Return
        End If

        If txtGST.Text = "" Or Val(txtGST.Text) < 0 Or Val(txtGST.Text) > 100 Then
            MessageBox.Show("Invalid GST")
            Return
        End If

        ' ===== CHECK IF TYPE EXISTS =====
        Dim dt As DataTable = service.GetCylinders()
        Dim existingRow = dt.Select("CylinderType = '" & cmbType.Text & "'")

        Dim cyl As New Cylinder With {
            .CylinderType = cmbType.Text,
            .Stock = Val(txtStock.Text),
            .Price = Val(txtPrice.Text),
            .GST = Val(txtGST.Text)
        }

        If existingRow.Length > 0 Then
            ' ===== UPDATE =====
            cyl.CylinderID = existingRow(0)("CylinderID")
            MessageBox.Show(service.UpdateCylinder(cyl))
        Else
            ' ===== INSERT =====
            MessageBox.Show(service.AddCylinder(cyl))
        End If

        LoadData()
        ClearFields()

    End Sub

    ' ================= GRID CLICK =================
    Private Sub dgvCylinder_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCylinder.CellClick

        If e.RowIndex >= 0 Then
            Dim row = dgvCylinder.Rows(e.RowIndex)

            cmbType.Text = row.Cells("CylinderType").Value.ToString()
            txtStock.Text = row.Cells("Stock").Value.ToString()
            txtPrice.Text = row.Cells("Price").Value.ToString()
            txtGST.Text = row.Cells("GST").Value.ToString()
        End If

    End Sub

    ' ================= CLEAR =================
    Private Sub ClearFields()
        cmbType.SelectedIndex = -1
        txtStock.Clear()
        txtPrice.Clear()
        txtGST.Clear()
    End Sub

    ' ================= VALIDATION =================

    Private Sub txtStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStock.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then e.Handled = True
    End Sub

    Private Sub txtPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrice.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "."c Then e.Handled = True
    End Sub

    Private Sub txtGST_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGST.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "."c Then e.Handled = True
    End Sub

End Class
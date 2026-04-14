Imports MySql.Data.MySqlClient

Public Class CylinderForm

    Private Sub CylinderForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadCylinderTypes()
    End Sub

    ' ================= LOAD GRID =================
    Private Sub LoadData()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT CylinderID, CylinderType, Stock, Price, GST
                FROM Cylinder
                ORDER BY CylinderID DESC
            ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvCylinder.DataSource = dt
        End Using

    End Sub

    ' ================= FIXED CYLINDER TYPES =================
    Private Sub LoadCylinderTypes()

        cmbType.Items.Clear()

        cmbType.Items.AddRange(New Object() {
            "Domestic",
            "Commercial",
            "Portable",
            "Industrial",
            "Specialized"
        })

    End Sub

    ' ================= SAVE (ADD / UPDATE) =================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        ' ===== VALIDATION =====
        If cmbType.SelectedIndex = -1 Then
            MessageBox.Show("Select Cylinder Type")
            Return
        End If

        If txtStock.Text = "" OrElse Val(txtStock.Text) < 0 Then
            MessageBox.Show("Invalid Stock")
            Return
        End If

        If txtPrice.Text = "" OrElse Val(txtPrice.Text) <= 0 Then
            MessageBox.Show("Invalid Price")
            Return
        End If

        If txtGST.Text = "" OrElse Val(txtGST.Text) < 0 OrElse Val(txtGST.Text) > 100 Then
            MessageBox.Show("Invalid GST")
            Return
        End If

        Using conn = DBConnection.GetConnection()
            conn.Open()

            ' ================= CHECK EXIST =================
            Dim checkCmd As New MySqlCommand("
                SELECT COUNT(*) 
                FROM Cylinder 
                WHERE CylinderType = @type
            ", conn)

            checkCmd.Parameters.AddWithValue("@type", cmbType.Text)

            Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If exists > 0 Then

                ' ================= UPDATE =================
                Dim updateCmd As New MySqlCommand("
                    UPDATE Cylinder 
                    SET Stock = @stock,
                        Price = @price,
                        GST = @gst
                    WHERE CylinderType = @type
                ", conn)

                updateCmd.Parameters.AddWithValue("@stock", txtStock.Text)
                updateCmd.Parameters.AddWithValue("@price", txtPrice.Text)
                updateCmd.Parameters.AddWithValue("@gst", txtGST.Text)
                updateCmd.Parameters.AddWithValue("@type", cmbType.Text)

                updateCmd.ExecuteNonQuery()

                MessageBox.Show("Cylinder Updated Successfully")

            Else

                ' ================= INSERT =================
                Dim insertCmd As New MySqlCommand("
                    INSERT INTO Cylinder (CylinderType, Stock, Price, GST)
                    VALUES (@type, @stock, @price, @gst)
                ", conn)

                insertCmd.Parameters.AddWithValue("@type", cmbType.Text)
                insertCmd.Parameters.AddWithValue("@stock", txtStock.Text)
                insertCmd.Parameters.AddWithValue("@price", txtPrice.Text)
                insertCmd.Parameters.AddWithValue("@gst", txtGST.Text)

                insertCmd.ExecuteNonQuery()

                MessageBox.Show("Cylinder Added Successfully")

            End If

        End Using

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

    ' ================= VALIDATION (INPUT ONLY NUMBERS) =================
    Private Sub txtStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStock.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrice.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtGST_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGST.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub

End Class
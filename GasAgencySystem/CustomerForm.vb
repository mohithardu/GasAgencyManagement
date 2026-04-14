Imports Org.BouncyCastle.Math.EC

Public Class CustomerForm

    Private service As New CustomerService()

    Private Sub CustomerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        dgvCustomers.DataSource = service.GetCustomers()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Dim cust As New Customer With {
            .Name = txtName.Text.Trim(),
            .Phone = txtPhone.Text.Trim(),
            .Address = txtAddress.Text.Trim()
        }

        Dim result = service.AddCustomer(cust)
        MessageBox.Show(result)

        LoadData()
        ClearFields()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtID.Text = "" Then
            MessageBox.Show("Select customer first")
            Return
        End If

        Dim cust As New Customer With {
            .CustomerID = txtID.Text,
            .Name = txtName.Text.Trim(),
            .Phone = txtPhone.Text.Trim(),
            .Address = txtAddress.Text.Trim()
        }

        MessageBox.Show(service.UpdateCustomer(cust))
        LoadData()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtID.Text = "" Then
            MessageBox.Show("Select customer first")
            Return
        End If

        service.DeleteCustomer(txtID.Text)
        MessageBox.Show("Deleted Successfully")

        LoadData()
        ClearFields()
    End Sub

    Private Sub dgvCustomers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick

        If e.RowIndex >= 0 Then
            Dim row = dgvCustomers.Rows(e.RowIndex)

            txtID.Text = row.Cells("CustomerID").Value.ToString()
            txtName.Text = row.Cells("Name").Value.ToString()
            txtPhone.Text = row.Cells("Phone").Value.ToString()
            txtAddress.Text = row.Cells("Address").Value.ToString()
        End If
    End Sub

    Private Sub ClearFields()
        txtID.Clear()
        txtName.Clear()
        txtPhone.Clear()
        txtAddress.Clear()
    End Sub

    ' ===== VALIDATION AT UI LEVEL =====

    Private Sub txtPhone_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPhone.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtName.KeyPress
        If Not Char.IsLetter(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub

End Class
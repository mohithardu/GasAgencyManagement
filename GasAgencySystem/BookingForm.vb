Imports MySql.Data.MySqlClient

Public Class BookingForm

    Private service As New BookingService()

    Private Sub BookingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
        LoadCylinders()
        LoadBookings()
    End Sub

    ' ================= LOAD CUSTOMERS =================
    Private Sub LoadCustomers()
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("SELECT CustomerID, Name FROM Customer", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cmbCustomer.DataSource = dt
            cmbCustomer.DisplayMember = "CustomerID"
            cmbCustomer.ValueMember = "CustomerID"
        End Using
    End Sub

    ' ================= SHOW CUSTOMER NAME =================
    Private Sub cmbCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCustomer.SelectedIndexChanged
        If cmbCustomer.SelectedIndex >= 0 Then
            Dim row As DataRowView = CType(cmbCustomer.SelectedItem, DataRowView)
            txtName.Text = row("Name").ToString()
        End If
    End Sub

    ' ================= LOAD CYLINDERS =================
    Private Sub LoadCylinders()
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("SELECT CylinderID, CylinderType, Stock FROM Cylinder", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cmbCylinder.DataSource = dt
            cmbCylinder.DisplayMember = "CylinderType"
            cmbCylinder.ValueMember = "CylinderID"
        End Using
    End Sub

    ' ================= SHOW STOCK =================
    Private Sub cmbCylinder_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCylinder.SelectedIndexChanged
        If cmbCylinder.SelectedIndex >= 0 Then
            Dim row As DataRowView = CType(cmbCylinder.SelectedItem, DataRowView)
            txtStock.Text = row("Stock").ToString()
        End If
    End Sub

    ' ================= LOAD BOOKINGS =================
    Private Sub LoadBookings()
        dgvBooking.DataSource = service.GetAllBookings()
    End Sub

    ' ================= BOOK =================
    Private Sub btnBook_Click(sender As Object, e As EventArgs) Handles btnBook.Click

        ' VALIDATION
        If cmbCustomer.SelectedIndex < 0 Then
            MessageBox.Show("Select Customer")
            Return
        End If

        If cmbCylinder.SelectedIndex < 0 Then
            MessageBox.Show("Select Cylinder")
            Return
        End If

        If txtQty.Text = "" Or Val(txtQty.Text) <= 0 Then
            MessageBox.Show("Enter valid quantity")
            Return
        End If

        If Val(txtQty.Text) > Val(txtStock.Text) Then
            MessageBox.Show("❌ Not enough stock")
            Return
        End If

        ' OBJECT
        Dim b As New Booking With {
            .CustomerID = cmbCustomer.SelectedValue.ToString(),
            .CylinderID = cmbCylinder.SelectedValue,
            .Quantity = Val(txtQty.Text),
            .BookingDate = Date.Now.Date
        }

        MessageBox.Show(service.CreateBooking(b))

        LoadBookings()
        LoadCylinders()
        txtQty.Clear()

    End Sub

    ' ================= ONLY NUMBERS =================
    Private Sub txtQty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub
End Class
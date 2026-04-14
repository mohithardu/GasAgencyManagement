Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class BillingForm

    Private printText As String = ""

    Private Sub BillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBookings()
        LoadBills()
    End Sub

    ' ================= LOAD BOOKINGS =================
    Private Sub LoadBookings()

        Dim dt As New DataTable()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT b.BookingID, c.Name, cy.CylinderType, b.Quantity, cy.Price, cy.GST
                FROM Booking b
                JOIN Customer c ON b.CustomerID = c.CustomerID
                JOIN Cylinder cy ON b.CylinderID = cy.CylinderID
                WHERE b.BookingID NOT IN (SELECT BookingID FROM Billing)
            ", conn)

            da.Fill(dt)
        End Using

        cmbBooking.DataSource = dt
        cmbBooking.DisplayMember = "BookingID"
        cmbBooking.ValueMember = "BookingID"

    End Sub

    ' ================= LOAD BILLS =================
    Private Sub LoadBills()

        Dim dt As New DataTable()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
            SELECT b.BillID, b.BillDate,
                   c.Name AS CustomerName,
                   cy.CylinderType,
                   bk.Quantity,
                   cy.Price,
                   cy.GST,
                   b.TotalAmount,
                   b.GSTAmount,
                   b.FinalAmount
            FROM Billing b
            JOIN Booking bk ON b.BookingID = bk.BookingID
            JOIN Customer c ON bk.CustomerID = c.CustomerID
            JOIN Cylinder cy ON bk.CylinderID = cy.CylinderID
            ORDER BY b.BillID DESC
        ", conn)

            da.Fill(dt)
        End Using

        ' ===== FIX COMBOBOX BINDING =====
        cmbBillID.DataSource = Nothing
        cmbBillID.Items.Clear()

        cmbBillID.DataSource = dt
        cmbBillID.DisplayMember = "BillID"
        cmbBillID.ValueMember = "BillID"

        dgvBills.DataSource = dt

    End Sub


    ' ================= SHOW BOOKING DETAILS =================
    Private Sub cmbBooking_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbBooking.SelectedIndexChanged

        If cmbBooking.SelectedIndex < 0 Then Exit Sub

        Dim row As DataRowView = CType(cmbBooking.SelectedItem, DataRowView)

        txtCustomer.Text = row("Name").ToString()
        txtCylinder.Text = row("CylinderType").ToString()
        txtQty.Text = row("Quantity").ToString()
        txtPrice.Text = row("Price").ToString()
        txtGST.Text = row("GST").ToString()

        Calculate()

    End Sub

    ' ================= CALCULATION =================
    Private Sub Calculate()

        Dim total = Val(txtQty.Text) * Val(txtPrice.Text)
        Dim gstAmt = total * Val(txtGST.Text) / 100
        Dim finalAmt = total + gstAmt

        txtTotal.Text = total
        txtGSTAmt.Text = gstAmt
        txtFinal.Text = finalAmt

    End Sub

    ' ================= GENERATE BILL =================
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If cmbBooking.SelectedIndex < 0 Then
            MessageBox.Show("Select booking first")
            Return
        End If

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("
                INSERT INTO Billing (BookingID, TotalAmount, GSTAmount, FinalAmount, BillDate)
                VALUES (@b,@t,@g,@f,@d)", conn)

            cmd.Parameters.AddWithValue("@b", cmbBooking.SelectedValue)
            cmd.Parameters.AddWithValue("@t", txtTotal.Text)
            cmd.Parameters.AddWithValue("@g", txtGSTAmt.Text)
            cmd.Parameters.AddWithValue("@f", txtFinal.Text)
            cmd.Parameters.AddWithValue("@d", Date.Now.Date)

            cmd.ExecuteNonQuery()

        End Using

        MessageBox.Show("Bill Generated Successfully")

        LoadBookings()
        LoadBills()

    End Sub

    ' ================= PRINT BY BILL ID =================
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        If cmbBillID.SelectedIndex < 0 Then
            MessageBox.Show("Select Bill ID to print")
            Return
        End If

        Dim billID As Integer = cmbBillID.SelectedValue

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("
                SELECT b.BillID, b.BillDate,
                       c.Name, c.Phone, c.Address,
                       cy.CylinderType, cy.Price, cy.GST,
                       bk.Quantity,
                       b.TotalAmount, b.GSTAmount, b.FinalAmount
                FROM Billing b
                JOIN Booking bk ON b.BookingID = bk.BookingID
                JOIN Customer c ON bk.CustomerID = c.CustomerID
                JOIN Cylinder cy ON bk.CylinderID = cy.CylinderID
                WHERE b.BillID = @id
            ", conn)

            cmd.Parameters.AddWithValue("@id", billID)

            Dim r = cmd.ExecuteReader()

            If r.Read() Then
                printText = BuildInvoice(r)
            Else
                MessageBox.Show("Bill not found")
                Return
            End If

        End Using

        Dim pd As New PrintDocument()
        AddHandler pd.PrintPage, AddressOf PrintPage
        pd.Print()

    End Sub

    ' ================= INVOICE FORMAT =================
    Private Function BuildInvoice(r As IDataReader) As String

        Dim txt As String = ""

        txt &= "=====================================" & vbCrLf
        txt &= "        GAS AGENCY INVOICE" & vbCrLf
        txt &= "=====================================" & vbCrLf & vbCrLf

        txt &= "Bill ID      : " & r("BillID") & vbCrLf
        txt &= "Bill Date    : " & Convert.ToDateTime(r("BillDate")).ToString("yyyy-MM-dd") & vbCrLf

        txt &= vbCrLf & "-------------------------------------" & vbCrLf
        txt &= "CUSTOMER DETAILS" & vbCrLf
        txt &= "-------------------------------------" & vbCrLf

        txt &= "Name         : " & r("Name") & vbCrLf
        txt &= "Phone        : " & r("Phone") & vbCrLf
        txt &= "Address      : " & r("Address") & vbCrLf

        txt &= vbCrLf & "-------------------------------------" & vbCrLf
        txt &= "CYLINDER DETAILS" & vbCrLf
        txt &= "-------------------------------------" & vbCrLf

        txt &= "Type         : " & r("CylinderType") & vbCrLf
        txt &= "Quantity     : " & r("Quantity") & vbCrLf
        txt &= "Price        : ₹" & r("Price") & vbCrLf
        txt &= "GST          : " & r("GST") & "%" & vbCrLf

        txt &= vbCrLf & "-------------------------------------" & vbCrLf
        txt &= "BILL SUMMARY" & vbCrLf
        txt &= "-------------------------------------" & vbCrLf

        txt &= "Total Amount : ₹" & r("TotalAmount") & vbCrLf
        txt &= "GST Amount   : ₹" & r("GSTAmount") & vbCrLf
        txt &= "Final Amount : ₹" & r("FinalAmount") & vbCrLf

        txt &= vbCrLf & "=====================================" & vbCrLf
        txt &= "      THANK YOU VISIT AGAIN" & vbCrLf
        txt &= "=====================================" & vbCrLf

        Return txt

    End Function

    ' ================= PRINT =================
    Private Sub PrintPage(sender As Object, e As PrintPageEventArgs)
        e.Graphics.DrawString(printText, New Font("Arial", 11), Brushes.Black, 80, 80)
    End Sub

End Class
Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class ReportsForm

    Private Sub ReportsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAllReports()
    End Sub

    ' ================= LOAD ALL =================
    Private Sub LoadAllReports()
        LoadCustomer()
        LoadCylinder()
        LoadBooking()
        LoadBilling()
    End Sub

    ' ================= CUSTOMER =================
    Private Sub LoadCustomer()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT 
                    CustomerID, 
                    Name, 
                    Phone, 
                    Address, 
                    DATE_FORMAT(CreatedDate, '%Y-%m-%d') AS CreatedDate
                FROM Customer
            ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvCustomer.DataSource = dt
        End Using

    End Sub

    ' ================= CYLINDER =================
    Private Sub LoadCylinder()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT CylinderID, CylinderType, Stock, Price, GST
                FROM Cylinder
            ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvCylinder.DataSource = dt
        End Using

    End Sub

    ' ================= BOOKING (NO CALENDAR + DATE FIX) =================
    Private Sub LoadBooking()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
            SELECT 
                b.BookingID,
                c.Name AS CustomerName,
                cy.CylinderType,
                b.Quantity,
                DATE_FORMAT(b.BookingDate, '%Y-%m-%d') AS BookingDate,

                CASE 
                    WHEN EXISTS (
                        SELECT 1 FROM Billing bl 
                        WHERE bl.BookingID = b.BookingID
                    )
                    THEN 'Fulfilled'
                    ELSE 'Pending'
                END AS Status

            FROM Booking b
            JOIN Customer c ON b.CustomerID = c.CustomerID
            JOIN Cylinder cy ON b.CylinderID = cy.CylinderID

            ORDER BY b.BookingID ASC
        ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvBooking.DataSource = dt
        End Using

    End Sub

    ' ================= BILLING (WITH CUSTOMER NAME + DATE FIX) =================
    Private Sub LoadBilling()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT 
                    b.BillID,
                    b.BookingID,
                    c.Name AS CName,
                    cy.CylinderType,
                    cy.Price,
                    cy.GST AS 'GST%',
                    bk.Quantity,
                    b.TotalAmount,
                    b.GSTAmount,
                    b.FinalAmount,
                    DATE_FORMAT(b.BillDate, '%Y-%m-%d') AS BillDate
                FROM Billing b
                JOIN Booking bk ON b.BookingID = bk.BookingID
                JOIN Customer c ON bk.CustomerID = c.CustomerID
                JOIN Cylinder cy ON bk.CylinderID = cy.CylinderID
            ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvBilling.DataSource = dt
        End Using

    End Sub

    ' ================= PRINT (LANDSCAPE + NO OVERLAP) =================
    Private Sub PrintGrid(dgv As DataGridView, reportTitle As String)

        Dim pd As New PrintDocument()
        pd.DefaultPageSettings.Landscape = True

        AddHandler pd.PrintPage,
            Sub(sender As Object, e As PrintPageEventArgs)

                Dim fontTitle As New Font("Arial", 16, FontStyle.Bold)
                Dim fontHeader As New Font("Arial", 10, FontStyle.Bold)
                Dim fontBody As New Font("Arial", 9)

                Dim startX As Integer = 30
                Dim startY As Integer = 60

                Dim pageWidth As Integer = e.PageBounds.Width - 60
                Dim colCount As Integer = dgv.Columns.Count
                Dim colWidth As Integer = pageWidth \ colCount

                ' ================= TITLE =================
                e.Graphics.DrawString("GAS AGENCY MANAGEMENT SYSTEM", fontTitle, Brushes.Black, 200, 10)
                e.Graphics.DrawString(reportTitle & " REPORT", fontHeader, Brushes.Black, 300, 40)

                ' ================= HEADERS =================
                Dim x As Integer = startX

                For Each col As DataGridViewColumn In dgv.Columns
                    e.Graphics.DrawString(col.HeaderText, fontHeader, Brushes.Black, x, startY)
                    x += colWidth
                Next

                startY += 25

                e.Graphics.DrawLine(Pens.Black, startX, startY, pageWidth, startY)
                startY += 10

                ' ================= ROWS =================
                For Each row As DataGridViewRow In dgv.Rows

                    If row.IsNewRow Then Continue For

                    x = startX

                    For Each cell As DataGridViewCell In row.Cells

                        Dim value As String = ""

                        If cell.Value IsNot Nothing Then

                            If TypeOf cell.Value Is DateTime Then
                                value = CType(cell.Value, DateTime).ToString("yyyy-MM-dd")
                            Else
                                value = cell.Value.ToString()
                            End If

                        End If

                        ' truncate long text
                        If value.Length > 15 Then
                            value = value.Substring(0, 15)
                        End If

                        e.Graphics.DrawString(value, fontBody, Brushes.Black, x, startY)
                        x += colWidth

                    Next

                    startY += 18

                    If startY > e.PageBounds.Height - 60 Then
                        e.HasMorePages = True
                        Exit Sub
                    End If

                Next

                e.HasMorePages = False

            End Sub

        pd.Print()

    End Sub

    ' ================= BUTTONS =================
    Private Sub btnPrintCustomer_Click(sender As Object, e As EventArgs) Handles btnPrintCustomer.Click
        PrintGrid(dgvCustomer, "CUSTOMER")
    End Sub

    Private Sub btnPrintCylinder_Click(sender As Object, e As EventArgs) Handles btnPrintCylinder.Click
        PrintGrid(dgvCylinder, "CYLINDER STOCK")
    End Sub

    Private Sub btnPrintBooking_Click(sender As Object, e As EventArgs) Handles btnPrintBooking.Click
        PrintGrid(dgvBooking, "BOOKING")
    End Sub

    Private Sub btnPrintBilling_Click(sender As Object, e As EventArgs) Handles btnPrintBilling.Click
        PrintGrid(dgvBilling, "BILLING")
    End Sub

End Class
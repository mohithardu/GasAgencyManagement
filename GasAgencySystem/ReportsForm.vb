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
                SELECT CustomerID, Name, Phone, Address, CreatedDate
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

    ' ================= BOOKING (NO CALENDAR) =================
    Private Sub LoadBooking()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT 
                    b.BookingID,
                    c.Name AS CustomerName,
                    cy.CylinderType,
                    b.Quantity,
                    b.BookingDate
                FROM Booking b
                JOIN Customer c ON b.CustomerID = c.CustomerID
                JOIN Cylinder cy ON b.CylinderID = cy.CylinderID
            ", conn)

            Dim dt As New DataTable()
            da.Fill(dt)

            dgvBooking.DataSource = dt
        End Using

    End Sub

    ' ================= BILLING (WITH CUSTOMER NAME) =================
    Private Sub LoadBilling()

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("
                SELECT 
                    b.BillID,
                    b.BookingID,
                    c.Name AS CustomerName,
                    cy.CylinderType,
                    bk.Quantity,
                    b.TotalAmount,
                    b.GSTAmount,
                    b.FinalAmount,
                    b.BillDate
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

    ' ================= PRINT =================
    Private Sub PrintGrid(dgv As DataGridView)

        Dim pd As New PrintDocument()

        AddHandler pd.PrintPage,
            Sub(sender As Object, e As PrintPageEventArgs)

                Dim y As Integer = 80
                Dim font As New Font("Arial", 10)

                e.Graphics.DrawString("GAS AGENCY REPORT", New Font("Arial", 14, FontStyle.Bold), Brushes.Black, 300, 30)

                For Each row As DataGridViewRow In dgv.Rows

                    If row.IsNewRow Then Continue For

                    Dim line As String = ""

                    For Each cell As DataGridViewCell In row.Cells
                        line &= cell.Value & "   "
                    Next

                    e.Graphics.DrawString(line, font, Brushes.Black, 50, y)
                    y += 20

                Next

            End Sub

        pd.Print()

    End Sub

    ' ================= BUTTONS =================
    Private Sub btnPrintCustomer_Click(sender As Object, e As EventArgs) Handles btnPrintCustomer.Click
        PrintGrid(dgvCustomer)
    End Sub

    Private Sub btnPrintCylinder_Click(sender As Object, e As EventArgs) Handles btnPrintCylinder.Click
        PrintGrid(dgvCylinder)
    End Sub

    Private Sub btnPrintBooking_Click(sender As Object, e As EventArgs) Handles btnPrintBooking.Click
        PrintGrid(dgvBooking)
    End Sub

    Private Sub btnPrintBilling_Click(sender As Object, e As EventArgs) Handles btnPrintBilling.Click
        PrintGrid(dgvBilling)
    End Sub

End Class
Imports MySql.Data.MySqlClient

Public Class BillingDAL

    Public Sub AddBill(b As Billing)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("INSERT INTO Billing (BookingID, TotalAmount, GSTAmount, FinalAmount, BillDate) VALUES (@bid,@total,@gst,@final,@date)", conn)

            cmd.Parameters.AddWithValue("@bid", b.BookingID)
            cmd.Parameters.AddWithValue("@total", b.TotalAmount)
            cmd.Parameters.AddWithValue("@gst", b.GSTAmount)
            cmd.Parameters.AddWithValue("@final", b.FinalAmount)
            cmd.Parameters.AddWithValue("@date", b.BillDate)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Only bookings not billed
    Public Function GetUnbilledBookings() As DataTable
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "
            SELECT b.BookingID, b.CustomerID, c.Name, cy.CylinderType, 
                   b.Quantity, cy.Price, cy.GST
            FROM Booking b
            JOIN Customer c ON b.CustomerID = c.CustomerID
            JOIN Cylinder cy ON b.CylinderID = cy.CylinderID
            WHERE b.BookingID NOT IN (SELECT BookingID FROM Billing)
            "

            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            Return dt
        End Using
    End Function

End Class
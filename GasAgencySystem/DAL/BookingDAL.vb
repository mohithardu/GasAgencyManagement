Imports MySql.Data.MySqlClient

Public Class BookingDAL

    Public Sub AddBooking(b As Booking)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim trans = conn.BeginTransaction()

            Try
                ' Insert Booking
                Dim cmd As New MySqlCommand("INSERT INTO Booking (CustomerID, CylinderID, Quantity, BookingDate) VALUES (@cid,@cyid,@qty,@date)", conn, trans)

                cmd.Parameters.AddWithValue("@cid", b.CustomerID)
                cmd.Parameters.AddWithValue("@cyid", b.CylinderID)
                cmd.Parameters.AddWithValue("@qty", b.Quantity)
                cmd.Parameters.AddWithValue("@date", b.BookingDate)

                cmd.ExecuteNonQuery()

                ' Deduct Stock
                Dim stockCmd As New MySqlCommand("UPDATE Cylinder SET Stock = Stock - @qty WHERE CylinderID=@id", conn, trans)

                stockCmd.Parameters.AddWithValue("@qty", b.Quantity)
                stockCmd.Parameters.AddWithValue("@id", b.CylinderID)

                stockCmd.ExecuteNonQuery()

                trans.Commit()

            Catch ex As Exception
                trans.Rollback()
                Throw
            End Try

        End Using
    End Sub

    Public Function GetBookings() As DataTable
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "SELECT b.BookingID, b.CustomerID, c.Name, cy.CylinderType, b.Quantity, b.BookingDate 
                         FROM Booking b
                         JOIN Customer c ON b.CustomerID = c.CustomerID
                         JOIN Cylinder cy ON b.CylinderID = cy.CylinderID"

            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            Return dt
        End Using
    End Function

End Class
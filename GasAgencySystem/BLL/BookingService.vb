Imports MySql.Data.MySqlClient

Public Class BookingService

    Private dal As New BookingDAL()

    Public Function CreateBooking(b As Booking) As String

        If b.CustomerID = "" Then
            Return "Select Customer"
        End If

        If b.CylinderID = 0 Then
            Return "Select Cylinder"
        End If

        If b.Quantity <= 0 Then
            Return "Quantity must be greater than 0"
        End If

        ' ===== CHECK STOCK =====
        Dim stock As Integer = GetStock(b.CylinderID)

        If stock < b.Quantity Then
            Return "❌ Not enough stock available"
        End If

        dal.AddBooking(b)

        Return "✅ Booking Successful"
    End Function

    Private Function GetStock(cylinderID As Integer) As Integer

        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT Stock FROM Cylinder WHERE CylinderID=@id", conn)
            cmd.Parameters.AddWithValue("@id", cylinderID)

            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using

    End Function

    Public Function GetAllBookings() As DataTable
        Return dal.GetBookings()
    End Function

End Class
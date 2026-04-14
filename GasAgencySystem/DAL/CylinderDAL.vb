Imports MySql.Data.MySqlClient

Public Class CylinderDAL

    Public Function GetAllCylinders() As DataTable
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("SELECT * FROM Cylinder", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            Return dt
        End Using
    End Function

    Public Sub AddCylinder(cyl As Cylinder)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "INSERT INTO Cylinder (CylinderType, Stock, Price, GST) VALUES (@type,@stock,@price,@gst)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@type", cyl.CylinderType)
            cmd.Parameters.AddWithValue("@stock", cyl.Stock)
            cmd.Parameters.AddWithValue("@price", cyl.Price)
            cmd.Parameters.AddWithValue("@gst", cyl.GST)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub UpdateCylinder(cyl As Cylinder)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "UPDATE Cylinder SET CylinderType=@type, Stock=@stock, Price=@price, GST=@gst WHERE CylinderID=@id"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", cyl.CylinderID)
            cmd.Parameters.AddWithValue("@type", cyl.CylinderType)
            cmd.Parameters.AddWithValue("@stock", cyl.Stock)
            cmd.Parameters.AddWithValue("@price", cyl.Price)
            cmd.Parameters.AddWithValue("@gst", cyl.GST)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub DeleteCylinder(id As Integer)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("DELETE FROM Cylinder WHERE CylinderID=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

End Class
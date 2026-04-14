Imports System.Data.Common
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Math.EC

Public Class CustomerDAL

    Public Function GetNextCustomerID() As String
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT MAX(CustomerID) FROM Customer", conn)
            Dim result = cmd.ExecuteScalar()

            If result Is Nothing OrElse result Is DBNull.Value Then
                Return "CUST001"
            Else
                Dim num As Integer = Integer.Parse(result.ToString().Substring(4))
                num += 1
                Return "CUST" & num.ToString("D3")
            End If
        End Using
    End Function

    Public Sub AddCustomer(cust As Customer)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "INSERT INTO Customer VALUES(@id,@name,@phone,@address,@date)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", cust.CustomerID)
            cmd.Parameters.AddWithValue("@name", cust.Name)
            cmd.Parameters.AddWithValue("@phone", cust.Phone)
            cmd.Parameters.AddWithValue("@address", cust.Address)
            cmd.Parameters.AddWithValue("@date", cust.CreatedDate)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub UpdateCustomer(cust As Customer)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim query = "UPDATE Customer SET Name=@name, Phone=@phone, Address=@address WHERE CustomerID=@id"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", cust.CustomerID)
            cmd.Parameters.AddWithValue("@name", cust.Name)
            cmd.Parameters.AddWithValue("@phone", cust.Phone)
            cmd.Parameters.AddWithValue("@address", cust.Address)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub DeleteCustomer(id As String)
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim cmd As New MySqlCommand("DELETE FROM Customer WHERE CustomerID=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function GetAllCustomers() As DataTable
        Using conn = DBConnection.GetConnection()
            conn.Open()

            Dim da As New MySqlDataAdapter("SELECT * FROM Customer", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            Return dt
        End Using
    End Function

End Class
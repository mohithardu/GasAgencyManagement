Imports MySql.Data.MySqlClient

Public Class DBConnection
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=localhost;userid=root;password=root;database=GasAgencyDB")
    End Function
End Class
Imports Org.BouncyCastle.Math.EC

Public Class CustomerService

    Private dal As New CustomerDAL()

    Public Function ValidateCustomer(cust As Customer) As String

        If String.IsNullOrWhiteSpace(cust.Name) Or cust.Name.Length < 3 _
           Or Not cust.Name.All(Function(c) Char.IsLetter(c) Or c = " "c) Then
            Return "Name must be at least 3 characters (letters only)"
        End If

        If cust.Phone.Length <> 10 Or Not cust.Phone.All(AddressOf Char.IsDigit) Then
            Return "Phone must be exactly 10 digits"
        End If

        If String.IsNullOrWhiteSpace(cust.Address) Or cust.Address.Length < 10 Then
            Return "Address must be at least 10 characters"
        End If

        Return "OK"
    End Function

    Public Function AddCustomer(cust As Customer) As String
        Dim valid = ValidateCustomer(cust)
        If valid <> "OK" Then Return valid

        cust.CustomerID = dal.GetNextCustomerID()
        cust.CreatedDate = Date.Now.Date

        dal.AddCustomer(cust)
        Return "Customer Added Successfully"
    End Function

    Public Function UpdateCustomer(cust As Customer) As String
        Dim valid = ValidateCustomer(cust)
        If valid <> "OK" Then Return valid

        dal.UpdateCustomer(cust)
        Return "Customer Updated Successfully"
    End Function

    Public Sub DeleteCustomer(id As String)
        dal.DeleteCustomer(id)
    End Sub

    Public Function GetCustomers() As DataTable
        Return dal.GetAllCustomers()
    End Function

End Class
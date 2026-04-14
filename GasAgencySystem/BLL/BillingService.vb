Public Class BillingService

    Private dal As New BillingDAL()

    Public Function GenerateBill(b As Billing) As String

        If b.BookingID = 0 Then
            Return "Select booking"
        End If

        dal.AddBill(b)

        Return "✅ Bill Generated Successfully"
    End Function

    Public Function GetBookings() As DataTable
        Return dal.GetUnbilledBookings()
    End Function

End Class
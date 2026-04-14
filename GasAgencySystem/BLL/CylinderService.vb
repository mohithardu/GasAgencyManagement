Public Class CylinderService

    Private dal As New CylinderDAL()

    Private validTypes As String() = {
        "Domestic Cylinders",
        "Commercial Cylinders",
        "Small / Portable Cylinders",
        "Industrial Cylinders",
        "Specialized Gas Cylinders"
    }

    Public Function ValidateCylinder(cyl As Cylinder) As String

        If Not validTypes.Contains(cyl.CylinderType) Then
            Return "Invalid Cylinder Type"
        End If

        If cyl.Stock < 0 Then
            Return "Stock cannot be negative"
        End If

        If cyl.Price <= 0 Then
            Return "Price must be greater than 0"
        End If

        If cyl.GST < 0 Or cyl.GST > 100 Then
            Return "GST must be between 0 and 100"
        End If

        Return "OK"
    End Function

    Public Function AddCylinder(cyl As Cylinder) As String
        Dim valid = ValidateCylinder(cyl)
        If valid <> "OK" Then Return valid

        dal.AddCylinder(cyl)
        Return "Cylinder Added Successfully"
    End Function

    Public Function UpdateCylinder(cyl As Cylinder) As String
        Dim valid = ValidateCylinder(cyl)
        If valid <> "OK" Then Return valid

        dal.UpdateCylinder(cyl)
        Return "Cylinder Updated Successfully"
    End Function

    Public Sub DeleteCylinder(id As Integer)
        dal.DeleteCylinder(id)
    End Sub

    Public Function GetCylinders() As DataTable
        Return dal.GetAllCylinders()
    End Function

End Class
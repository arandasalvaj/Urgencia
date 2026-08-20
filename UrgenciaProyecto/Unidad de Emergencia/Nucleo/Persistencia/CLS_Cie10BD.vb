Public Class CLS_Cie10BD
    Private codigoBD As String
    Private descripcionBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        codigoBD = registro("Cie_Codigo")
        descripcionBD = registro("Cie_Descripcion")
    End Sub

    Public Property obtCodigoCieBD() As String
        Get
            Return codigoBD
        End Get
        Set(value As String)
            codigoBD = value
        End Set
    End Property

    Public Property obtDescripcionCieBD() As String
        Get
            Return descripcionBD
        End Get
        Set(value As String)
            descripcionBD = value
        End Set
    End Property
End Class

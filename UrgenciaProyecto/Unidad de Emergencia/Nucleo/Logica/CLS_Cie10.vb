Public Class CLS_Cie10
    Private codigo As String
    Private descripcion As String
    Sub New(registro As SqlClient.SqlDataReader)
        Try
            codigo = registro("CODIGO")
            descripcion = registro("NOMBRE")
        Catch ex As Exception
        End Try
    End Sub
    Sub New(_codigo As String, _descripcion As String)
        codigo = _codigo
        descripcion = _descripcion
    End Sub

    Sub New(cie10 As CLS_Cie10BD)
        codigo = cie10.obtCodigoCieBD
        descripcion = cie10.obtDescripcionCieBD
    End Sub

    Public Property obtCodigoCie() As String
        Get
            Return codigo
        End Get
        Set(value As String)
            codigo = value
        End Set
    End Property

    Public Property obtDescripcionCie() As String
        Get
            Return descripcion
        End Get
        Set(value As String)
            descripcion = value
        End Set
    End Property
End Class

Public Class CLS_CodigoUserBD
    Private codigoBD As String
    Private tipoProfBD As String
    Private rutProfBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        codigoBD = registro("Fld_CodUsuario")
        tipoProfBD = registro("Tipo")
        rutProfBD = registro("Rut")
    End Sub

    Public Property obtCodigoBD() As String
        Get
            Return codigoBD
        End Get
        Set(value As String)
            codigoBD = value
        End Set
    End Property

    Public Property obtTipoProfBD() As String
        Get
            Return tipoProfBD
        End Get
        Set(value As String)
            tipoProfBD = value
        End Set
    End Property
    Public Property obtRutProfBD() As String
        Get
            Return rutProfBD
        End Get
        Set(value As String)
            rutProfBD = value
        End Set
    End Property
End Class

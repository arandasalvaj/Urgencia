Public Class CLS_Diagnostico
    Private _Descripcion As String
    Private _Codigo As String

    Sub New(registro As SqlClient.SqlDataReader)
        Try
            _Descripcion = registro("NOMBRE")
            _Codigo = registro("CODIGO")
        Catch ex As Exception
        End Try
    End Sub
    Sub New(pacienteBD As CLS_PacienteBD)
        _Descripcion = pacienteBD.obtNumPacienteBD
        _Codigo = pacienteBD.obtRutBD
       
    End Sub
    Public Property obt_Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property obt_Codigo() As String
        Get
            Return _Codigo
        End Get
        Set(value As String)
            _Codigo = value
        End Set
    End Property
End Class

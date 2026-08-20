Public Class CLS_DiagnosticoNew
    Private _Descripcion As String
    Private _Codigo As String
    Private _Id As Integer


    Sub New(registro As SqlClient.SqlDataReader)
        Try
            _Id = registro("ID")
            _Descripcion = registro("NOMBRE")
            _Codigo = registro("CODIGO")
        Catch ex As Exception
        End Try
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
    Public Property obt_Id() As String
        Get
            Return _Id
        End Get
        Set(value As String)
            _Id = value
        End Set
    End Property
End Class

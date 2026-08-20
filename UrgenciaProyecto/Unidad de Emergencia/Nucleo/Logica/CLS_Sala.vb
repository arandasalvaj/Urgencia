Public Class CLS_Sala
    Private _descripcion As String
    Private _codigo As String
    Private _codBox As String
    Private _desBox As String
    Private _codCama As String


    Sub New(registro As SqlClient.SqlDataReader)
        Try
            _descripcion = registro("SER_OBJ_NumPieza")
            _codigo = registro("SER_OBJ_NumPieza")
            _desBox = registro("DES_Box")
            _codBox = registro("SER_SER_Codigo")
            _codCama = registro("SER_OBJ_Codigo")
        Catch ex As Exception

        End Try
    End Sub
    Property get_codCama()
        Get
            Return _codCama
        End Get
        Set(value)
            _codCama = value
        End Set
    End Property
    Property get_codBox()
        Get
            Return _codBox
        End Get
        Set(value)
            _codBox = value
        End Set
    End Property
    Property get_desBox()
        Get
            Return _desBox
        End Get
        Set(value)
            _desBox = value
        End Set
    End Property
    Property get_codigo()
        Get
            Return _codigo
        End Get
        Set(value)
            _codigo = value
        End Set
    End Property
    Property get_descripcion()
        Get
            Return _descripcion
        End Get
        Set(value)
            _descripcion = value
        End Set
    End Property
End Class

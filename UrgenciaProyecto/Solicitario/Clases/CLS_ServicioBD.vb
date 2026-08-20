Public Class CLS_ServicioBD
    Private _codigoServicio As String
    Private _descripcionServicio As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _codigoServicio = registro("SER_SER_Codigo")
        _descripcionServicio = registro("SER_SER_Descripcio")
    End Sub
    ReadOnly Property getCodigoServicioBD() As String
        Get
            Return _codigoServicio
        End Get
    End Property
    ReadOnly Property getDescripcionServicioBD() As String
        Get
            Return _descripcionServicio
        End Get
    End Property
End Class

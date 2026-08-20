Public Class CLS_TipoGesBD
    Private _codGes As Integer
    Private _descripcionGes As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _codGes = registro("HCE_CodGes")
        _descripcionGes = registro("HCE_DescripcionGes")
    End Sub
    ReadOnly Property getCodGesBD() As Integer
        Get
            Return _codGes
        End Get
    End Property
    ReadOnly Property getDescripcionGesBD() As String
        Get
            Return _descripcionGes
        End Get
    End Property
End Class

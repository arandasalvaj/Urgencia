Public Class CLS_TipoGes
    Private _codGes As Integer
    Private _descripcionGes As String
    Private _ordenGes As Integer
    Public Sub New(ByVal _clsTipoGes As CLS_TipoGesBD)
        _codGes = _clsTipoGes.getCodGesBD
        _descripcionGes = _clsTipoGes.getDescripcionGesBD
    End Sub
    Public Sub New(ByVal cod As Integer, ByVal descripcion As String, ByVal orden As Integer)
        _codGes = cod
        _descripcionGes = descripcion
        _ordenGes = orden
    End Sub

    ReadOnly Property getCodGes() As String
        Get
            Return Trim(_codGes)
        End Get
    End Property
    ReadOnly Property getDescripcionGes() As String
        Get
            Return Trim(_descripcionGes)
        End Get
    End Property
    ReadOnly Property getOrdenGes() As Integer
        Get
            Return _ordenGes
        End Get
    End Property
End Class

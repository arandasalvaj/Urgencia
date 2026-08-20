Public Class CLS_Servicio
    Private _codigoServicio As String
    Private _descripcionServicio As String
    Public Sub New(ByVal _servicioBD As CLS_ServicioBD)
        _codigoServicio = _servicioBD.getCodigoServicioBD
        _descripcionServicio = _servicioBD.getDescripcionServicioBD
    End Sub
    ReadOnly Property getCodigoServicio() As String
        Get
            Return _codigoServicio
        End Get
    End Property
    ReadOnly Property getDescripcionServicio() As String
        Get
            Return _descripcionServicio
        End Get
    End Property
End Class

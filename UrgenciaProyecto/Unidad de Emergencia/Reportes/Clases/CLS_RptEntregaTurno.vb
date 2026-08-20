Public Class CLS_RptEntregaTurno
    Inherits CLS_Reporte
    Private _tipoUser As String
    Private _tipoBox As String

    Public Sub New(var_nombre As String, tipoUser As String, tipoBox As String)
        MyBase.New(var_nombre)
        _tipoUser = tipoUser
        _tipoBox = tipoBox
    End Sub
    ReadOnly Property getTipoUser() As String
        Get
            Return _tipoUser
        End Get
    End Property
    ReadOnly Property getTipoBox() As String
        Get
            Return _tipoBox
        End Get
    End Property
End Class

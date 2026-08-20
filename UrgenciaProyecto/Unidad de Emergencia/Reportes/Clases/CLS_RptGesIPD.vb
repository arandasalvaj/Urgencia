Public Class CLS_RptGesIPD
    Inherits CLS_Reporte
    Private _banner As Integer
    Private _correlativo As String

    Public Sub New(var_nombre As String, banner As Integer, correlativo As String)
        MyBase.New(var_nombre)
        _banner = banner
        _correlativo = correlativo
    End Sub

    ReadOnly Property getBanner() As Integer
        Get
            Return _banner
        End Get
    End Property
    ReadOnly Property getCorrelativo() As String
        Get
            Return _correlativo
        End Get
    End Property
End Class

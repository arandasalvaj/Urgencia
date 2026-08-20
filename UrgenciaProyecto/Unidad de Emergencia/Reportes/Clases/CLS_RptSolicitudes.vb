Public Class CLS_RptSolicitudes
    Inherits CLS_Reporte
    Private _nroDau As String
    Private _tipo As String
    Private _tipoFuente As String

    Public Sub New(var_nombre As String, nroDau As String, tipoSol As String, tipoFuente As String)
        MyBase.New(var_nombre)
        _nroDau = nroDau
        _tipo = tipoSol
        _tipoFuente = tipoFuente
    End Sub

    ReadOnly Property getNroDau() As String
        Get
            Return _nroDau
        End Get
    End Property
    ReadOnly Property getTipo() As String
        Get
            Return _tipo
        End Get
    End Property
    ReadOnly Property getTipoFuente() As String
        Get
            Return _tipoFuente
        End Get
    End Property
End Class

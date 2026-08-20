Public Class CLS_RptGes
    Inherits CLS_Reporte
    Private _nroDau As String
    Private _tipo As String

    Public Sub New(var_nombre As String, nroDau As String, tipoSol As String)
        MyBase.New(var_nombre)
        _nroDau = nroDau
        _tipo = tipoSol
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
End Class

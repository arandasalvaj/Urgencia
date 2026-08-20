Public Class CLS_RptBrazalete
    Inherits CLS_Reporte
    Private _nroDau As String

    Public Sub New(var_nombre As String, nroDau As String)
        MyBase.New(var_nombre)
        _nroDau = nroDau
    End Sub

    ReadOnly Property getNroDau() As String
        Get
            Return _nroDau
        End Get
    End Property
End Class

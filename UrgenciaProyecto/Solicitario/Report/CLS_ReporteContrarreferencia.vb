Public Class CLS_ReporteContrarreferencia
    Inherits CLS_Reporte
    Private nombreReporte As String
    Private detalleContrarreferencia As CLS_ContrarreferenciaDetalle

    Public Sub New(ByVal nombreReporte As String, ByVal detalleContrarreferencia As CLS_ContrarreferenciaDetalle)
        MyBase.New(nombreReporte, String.Empty, String.Empty, String.Empty)
        Me.detalleContrarreferencia = detalleContrarreferencia
    End Sub

#Region "Propiedades"
    Public Property Property_detalleContrarreferencia() As CLS_ContrarreferenciaDetalle
        Get
            Return Me.detalleContrarreferencia
        End Get
        Set(ByVal value As CLS_ContrarreferenciaDetalle)
            Me.detalleContrarreferencia = value
        End Set
    End Property
#End Region
End Class

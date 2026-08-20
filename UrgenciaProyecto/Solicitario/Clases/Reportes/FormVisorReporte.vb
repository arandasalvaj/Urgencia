Public Class FRM_VisorReporte

    Dim mReporte As Object

    Public Property Reporte() As Object
        Get
            Return mReporte
        End Get
        Set(ByVal Value As Object)
            mReporte = Value
            Me.CrystalReportViewer1.ReportSource = Nothing

            Me.CrystalReportViewer1.ReportSource = mReporte
        End Set
    End Property

End Class
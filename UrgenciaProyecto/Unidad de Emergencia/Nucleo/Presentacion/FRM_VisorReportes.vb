Public Class FRM_VisorReportes

    Dim mReporte As Object

    Public Property Reporte() As Object
        Get
            Return mReporte
        End Get
        Set(Value As Object)
            mReporte = Value
            Me.CrystalReportViewer1.ReportSource = Nothing
            Me.CrystalReportViewer1.ReportSource = mReporte

        End Set
    End Property

    Private Sub FRM_VisorReportes_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Me.CrystalReportViewer1.ReportSource.Close()
        Me.CrystalReportViewer1.ReportSource.Dispose()
    End Sub
End Class
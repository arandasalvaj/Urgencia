Public Class CLS_RptMesyAnio
    Inherits CLS_Reporte
    Private _mes As Integer
    Private _anio As String

    Public Sub New(var_nombre As String, mes As Integer, anio As String)
        MyBase.New(var_nombre)
        _mes = mes
        _anio = anio
    End Sub
    ReadOnly Property getMes() As Integer
        Get
            Return _mes
        End Get
    End Property
    ReadOnly Property getAnio() As String
        Get
            Return _anio
        End Get
    End Property
End Class

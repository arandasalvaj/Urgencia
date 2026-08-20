Public Class ObservacionReceta
    Property NumeroReceta() As Double
    Property NumeroPaciente() As Double
    Property TipoReceta() As Integer
    Property Reposo() As String
    Property Regimen() As String
    Property Ventilacion() As String

    Public Sub New(numeroReceta As Double, numeroPaciente As Double, tipoReceta As Integer, reposo As String, regimen As String, ventilacion As String)
        Me.NumeroReceta = numeroReceta
        Me.NumeroPaciente = numeroPaciente
        Me.TipoReceta = tipoReceta
        Me.Reposo = reposo
        Me.Regimen = regimen
        Me.Ventilacion = ventilacion
    End Sub

    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        NumeroReceta = registro("Fld_NroReceta")
        NumeroPaciente = registro("Fld_Pac_Numero")
        TipoReceta = registro("Fld_TipoReceta")
        Reposo = registro("Fld_Reposo")
        Regimen = registro("Fld_Regimen")
        Ventilacion = registro("Fld_Ventilacion")
    End Sub
End Class

Public Class Tiempo
    Property Fecha() As Date
    Property Hora() As Date

    Public Sub New(reader As SqlClient.SqlDataReader)
        Fecha = reader("Fld_FechaHoy")
        Hora = reader("Fld_HoraHoy")
    End Sub
End Class

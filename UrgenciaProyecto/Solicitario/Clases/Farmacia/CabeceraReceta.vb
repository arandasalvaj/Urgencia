Namespace Clases.Farmacia
    Public Class CabeceraReceta
        Property NombreProfesional() As String
        Property EstadoReceta() As Integer
        Property EstadoExistencia() As String
        Property TipoReceta() As Integer
        Property RutProfesional() As String
        Property Correlativo() As String
        Property FechaDigitacion() As String

        Public Sub New(reader As SqlClient.SqlDataReader)
            NombreProfesional = reader("Profesional")
            EstadoReceta = reader("Estado")
            EstadoExistencia = reader("existe")
            TipoReceta = reader("Fld_TipoRecet")
            RutProfesional = reader("SER_PRO_Rut_Aux")
            Correlativo = reader("Fld_Correlativo")
            FechaDigitacion = reader("Fld_FechaDigit")
        End Sub
    End Class
End NameSpace
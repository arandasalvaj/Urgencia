Namespace Clases.Compartido
    Public Class DatosHospitalizacion
        Property NumeroPaciente As Double
        Property NumeroEstadia As Double
        Property Servicio as String
        Property Unidad as String
        Property Cama As String
        Property RutProfesional() As String
        Property TipoProfesional() As String
        Property Usuario() As String
        Property Sala() As String

        Public Sub New(numeroPaciente As Double, numeroEstadia As Double, servicio As String, unidad As String, cama As String, rutProfesional As String, usuario As String, sala As String)
            Me.NumeroPaciente = numeroPaciente
            Me.NumeroEstadia = numeroEstadia
            Me.Servicio = servicio
            Me.Unidad = unidad
            Me.Cama = cama
            Me.RutProfesional = rutProfesional
            Me.Usuario = usuario
            Me.Sala = sala
        End Sub
    End Class
End NameSpace
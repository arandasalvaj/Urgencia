Namespace Logica
    Public Class DireccionFtp
        Property Direccion() As String
        Property Usuario() As String
        Property Contrasenia() As String

        Public Sub New(direccion As String, usuario As String, contrasenia As String)
            Me.Direccion = direccion
            Me.Usuario = usuario
            Me.Contrasenia = contrasenia
        End Sub
    End Class
End Namespace


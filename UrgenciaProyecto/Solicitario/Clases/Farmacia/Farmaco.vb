Namespace Clases.Farmacia
    Public Class Farmaco
        Property Codigo() As String
        Property Nombre() As String
        Property Unidad() As String

        Public Sub New(codigo As String, nombre As String, unidad As String)
            Me.Codigo = codigo
            Me.Nombre = nombre
            Me.Unidad = unidad
        End Sub
    End Class
End NameSpace
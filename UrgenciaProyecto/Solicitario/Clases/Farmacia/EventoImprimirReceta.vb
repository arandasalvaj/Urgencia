Imports Solicitario.Clases.Compartido

Namespace Clases.Farmacia
    Public Class EventoImprimirReceta
        Inherits EventArgs
        Property DatosHospitalizacion() As DatosHospitalizacion
        Property Cabecera() As CabeceraReceta
        Property TipoReceta() As String
        Property DosisUnitaria() As String

        Public Sub New(datosHospitalizacion As DatosHospitalizacion, cabecera As CabeceraReceta, tipoReceta As String, dosisUnitaria As String)
            Me.DatosHospitalizacion = datosHospitalizacion
            Me.Cabecera = cabecera
            Me.TipoReceta = tipoReceta
            Me.DosisUnitaria = dosisUnitaria
        End Sub
    End Class
End NameSpace
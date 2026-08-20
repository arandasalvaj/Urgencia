Imports System.IO
Imports Unidad_de_Emergencia.CLS_Controlador

Public Class CLS_Interface

    Private Logica As CLS_Controlador = New CLS_Controlador
    Private Shared _instancia As CLS_Interface

    Private Sub New()
        ' para la creacion de esta clase usaremos
        ' patron Singleton

    End Sub
    Public Shared ReadOnly Property Instancia() As CLS_Interface
        Get
            If _instancia Is Nothing Then
                _instancia = New CLS_Interface
            End If
            Return _instancia
        End Get
    End Property
    Public Function getNow() As DateTime
        Return Logica.getNow()
    End Function

    Public Sub grabarImagenSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                   ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String,
                                   ByVal numeroFormulario As String, ByVal fechaAdmision As String, ByVal fechaEgreso As String)
        Logica.grabarArchivoSiclope(numPac, servicio, rutProfesional, nombreArchivo, tipo, nombre, numeroFormulario, fechaAdmision, fechaEgreso)
    End Sub
    Public Sub grabarIdentidadPaciente(ByVal numPac As Double, ByVal servicio As String, ByVal nombreArchivo As String, ByVal nombre As String)
        Logica.grabarIdentidadPaciente(numPac, servicio, nombreArchivo, nombre)
    End Sub
End Class

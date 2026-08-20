Imports Solicitario.Clases_Generales

Public Class CLS_VariablesGlobales
    Public Shared idEvolucion As Integer = 0
    Public Shared numPaciente As Double = 0
    Public Shared numEstadia As Double = 0
    'Public Shared paciente As CLS_Paciente
    Public Shared esGes As String = ""
    Public Shared camaPaciente As String = ""
    Public Shared unidadPaciente As String = ""
    Public Shared listaActividades As List(Of ClsCombo)
    Public Shared idSolicitud As String = ""
    Public Shared adulOped As String = ""
    Public Shared nuevoId As String = ""
    Public Shared InterconsultaAntigua As Boolean
    Public Shared firstEnter As String = "0"
    Public Shared diagPaciente As String
    Public Shared tipoAmbito As String
    Friend Shared listaIndicacionesMedicas As Object
    Public Shared borrado As Boolean
End Class

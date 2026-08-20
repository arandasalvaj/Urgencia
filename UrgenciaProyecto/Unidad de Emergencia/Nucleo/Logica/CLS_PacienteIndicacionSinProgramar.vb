Public Class CLS_PacienteIndicacionSinProgramar
    Private numerForDau As String
    Private nombrePaciente As String
    Private nombreBox As String
    Private nombreSala As String
    Private numeroCamilla As String

    Sub New(pacienteIndicacionSinProgramar As CLS_PacienteIndicacionSinProgramarBD)
        numerForDau = pacienteIndicacionSinProgramar.obtNumerFormu
        nombrePaciente = pacienteIndicacionSinProgramar.obtNombrePaciente
        nombreBox = pacienteIndicacionSinProgramar.obtNombreBox
        nombreSala = pacienteIndicacionSinProgramar.obtNombreSala
        numeroCamilla = pacienteIndicacionSinProgramar.obtNumeroCamilla
    End Sub

    Public Property obtNumForDau As String
        Get
            Return numerForDau
        End Get
        Set(value As String)
            numerForDau = value
        End Set
    End Property

    Public Property obtNombrePaciente As String
        Get
            Return nombrePaciente
        End Get
        Set(value As String)
            nombrePaciente = value
        End Set
    End Property

    Public Property obtNombreBox As String
        Get
            Return nombreBox
        End Get
        Set(value As String)
            nombreBox = value
        End Set
    End Property

    Public Property obtNombreSala As String
        Get
            Return nombreSala
        End Get
        Set(value As String)
            nombreSala = value
        End Set
    End Property

    Public Property obtNumeroCamilla As String
        Get
            Return numeroCamilla
        End Get
        Set(value As String)
            numeroCamilla = value
        End Set
    End Property
End Class

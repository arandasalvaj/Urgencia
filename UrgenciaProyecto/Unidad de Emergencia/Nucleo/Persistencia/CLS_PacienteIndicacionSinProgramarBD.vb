Public Class CLS_PacienteIndicacionSinProgramarBD
    Private numerFormuBD As String
    Private nombrePacienteBD As String
    Private nombreBoxBD As String
    Private nombreSalaBD As String
    Private numeroCamillaBD As String

    Sub New(registro As SqlClient.SqlDataReader)
        numerFormuBD = registro("numerFormu")
        nombrePacienteBD = registro("nombrePaciente")
        nombreBoxBD = registro("nombreBox")
        nombreSalaBD = registro("nombreSala")
        numeroCamillaBD = registro("numeroCamilla")
    End Sub

    Public Property obtNumerFormu As String
        Get
            Return numerFormuBD
        End Get
        Set(value As String)
            numerFormuBD = value
        End Set
    End Property

    Public Property obtNombrePaciente As String
        Get
            Return nombrePacienteBD
        End Get
        Set(value As String)
            nombrePacienteBD = value
        End Set
    End Property

    Public Property obtNombreBox As String
        Get
            Return nombreBoxBD
        End Get
        Set(value As String)
            nombreBoxBD = value
        End Set
    End Property

    Public Property obtNombreSala As String
        Get
            Return nombreSalaBD
        End Get
        Set(value As String)
            nombreSalaBD = value
        End Set
    End Property

    Public Property obtNumeroCamilla As String
        Get
            Return numeroCamillaBD
        End Get
        Set(value As String)
            numeroCamillaBD = value
        End Set
    End Property
End Class

Public Class CLS_DatosPacienteEsiBD
    Private numFormBD As String
    Private numFichaBD As Integer
    Private nombreCompletoBD As String
    Private rutBD As String
    Private numPacienteBD As Integer
    Private categorizacionBD As String
    Private boxAtencionBD As String
    Private edadBD As Integer
    Private unidadEdadBD As String


    Sub New(registro As SqlClient.SqlDataReader)
        numFormBD = registro("FORMULARIO")
        numFichaBD = registro("NUMFICHA")
        nombreCompletoBD = registro("NOMPACIENTE")
        rutBD = registro("RUT")
        numPacienteBD = registro("PACNUMERO")
        categorizacionBD = registro("CATEGORIZACION")
        boxAtencionBD = registro("BOXATENCION")
        edadBD = registro("EDAD")
        unidadEdadBD = registro("UNIDAD")
    End Sub
    Public Property obtNumFormBD() As String
        Get
            Return numFormBD
        End Get
        Set(value As String)
            numFormBD = value
        End Set
    End Property
    Public Property obtNumFichaBD As Integer
        Get
            Return numFichaBD
        End Get
        Set(value As Integer)
            numFichaBD = value
        End Set
    End Property
    Public Property obtNombreCompletoBD() As String
        Get
            Return nombreCompletoBD
        End Get
        Set(value As String)
            nombreCompletoBD = value
        End Set
    End Property
    Public Property obtRutBD() As String
        Get
            Return rutBD
        End Get
        Set(value As String)
            rutBD = value
        End Set
    End Property
    Public Property obtNumPacienteBD As Integer
        Get
            Return numPacienteBD
        End Get
        Set(value As Integer)
            numPacienteBD = value
        End Set
    End Property
    Public Property obtCategorizacionBD() As String
        Get
            Return categorizacionBD
        End Get
        Set(value As String)
            categorizacionBD = value
        End Set
    End Property
    Public Property obtBoxAtencionBD() As String
        Get
            Return boxAtencionBD
        End Get
        Set(value As String)
            boxAtencionBD = value
        End Set
    End Property
    Public Property obtEdadBD As Integer
        Get
            Return edadBD
        End Get
        Set(value As Integer)
            edadBD = value
        End Set
    End Property
    Public Property obtUnidadEdadBD() As String
        Get
            Return unidadEdadBD
        End Get
        Set(value As String)
            unidadEdadBD = value
        End Set
    End Property
End Class

Public Class CLS_DatosPacienteEsi
    Private numForm As String
    Private numFicha As Integer
    Private nombreCompleto As String
    Private rut As String
    Private numPaciente As Integer
    Private categorizacion As String
    Private boxAtencion As String
    Private edad As Integer
    Private unidadEdad As String


    Sub New(pacEsi As CLS_DatosPacienteEsiBD)
        numForm = pacEsi.obtNumFormBD
        numFicha = pacEsi.obtNumFichaBD
        nombreCompleto = pacEsi.obtNombreCompletoBD
        rut = pacEsi.obtRutBD
        numPaciente = pacEsi.obtNumPacienteBD
        categorizacion = pacEsi.obtCategorizacionBD
        boxAtencion = pacEsi.obtBoxAtencionBD
        edad = pacEsi.obtEdadBD
        unidadEdad = pacEsi.obtUnidadEdadBD
    End Sub
    Public Property obtNumForm() As String
        Get
            Return numForm
        End Get
        Set(value As String)
            numForm = value
        End Set
    End Property
    Public Property obtNumFicha As Integer
        Get
            Return numFicha
        End Get
        Set(value As Integer)
            numFicha = value
        End Set
    End Property
    Public Property obtNombreCompleto() As String
        Get
            Return nombreCompleto
        End Get
        Set(value As String)
            nombreCompleto = value
        End Set
    End Property
    Public Property obtRut() As String
        Get
            Return rut
        End Get
        Set(value As String)
            rut = value
        End Set
    End Property
    Public Property obtNumPaciente As Integer
        Get
            Return numPaciente
        End Get
        Set(value As Integer)
            numPaciente = value
        End Set
    End Property
    Public Property obtCategorizacion() As String
        Get
            Return categorizacion
        End Get
        Set(value As String)
            categorizacion = value
        End Set
    End Property
    Public Property obtBoxAtencion() As String
        Get
            Return boxAtencion
        End Get
        Set(value As String)
            boxAtencion = value
        End Set
    End Property
    Public Property obtEdad As Integer
        Get
            Return edad
        End Get
        Set(value As Integer)
            edad = value
        End Set
    End Property
    Public Property obtUnidadEdad() As String
        Get
            Return unidadEdad
        End Get
        Set(value As String)
            unidadEdad = value
        End Set
    End Property
End Class

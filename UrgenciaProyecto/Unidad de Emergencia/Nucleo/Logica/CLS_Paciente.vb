Public Class CLS_Paciente
    Private numPaciente As Integer
    Private rut As String
    Private nombre As String
    Private apPaterno As String
    Private apMaterno As String
    Private nombreCompleto As String
    Private numFicha As Integer
    Private edad As Integer
    Private unidadEdad As String
    Private sexo As String
    Private prevision As String
    Private previsionCodigo As String
    Private tipoPrevision As String
    Private tipoPrevisionCodigo As String

    Sub New(pacienteBD As CLS_PacienteBD)
        If (pacienteBD Is Nothing) Then
            Exit Sub
        End If
        numPaciente = pacienteBD.obtNumPacienteBD
        rut = pacienteBD.obtRutBD
        nombre = pacienteBD.obtNombreBD
        apPaterno = pacienteBD.obtApPaternoBD
        apMaterno = pacienteBD.obtApMaternoBD
        nombreCompleto = pacienteBD.obtNombreCompletoBD
        numFicha = pacienteBD.obtNumFichaBD
        edad = pacienteBD.obtEdadBD
        unidadEdad = pacienteBD.obtUnidadEdadBD
        sexo = pacienteBD.obtSexoBD
        prevision = pacienteBD.obtPrevisionBD
        previsionCodigo = pacienteBD.obtPrevisionCodigoBD
        tipoPrevision = pacienteBD.obtTipoPrevisionBD
        tipoPrevisionCodigo = pacienteBD.obtTipoPrevisionCodigoBD
    End Sub

    Public Property obtNumPaciente() As Integer
        Get
            Return numPaciente
        End Get
        Set(value As Integer)
            numPaciente = value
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

    Public Property obtNombre() As String
        Get
            Return nombre
        End Get
        Set(value As String)
            nombre = value
        End Set
    End Property

    Public Property obtApPaterno() As String
        Get
            Return apPaterno
        End Get
        Set(value As String)
            apPaterno = value
        End Set
    End Property

    Public Property obtApMaterno() As String
        Get
            Return apMaterno
        End Get
        Set(value As String)
            apMaterno = value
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

    Public Property obtNumFicha() As Integer
        Get
            Return numFicha
        End Get
        Set(value As Integer)
            numFicha = value
        End Set
    End Property

    Public Property obtEdad() As Integer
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

    Public Property obtSexo() As String
        Get
            Return sexo
        End Get
        Set(value As String)
            sexo = value
        End Set
    End Property

    Public Property obtPrevisionCodigo() As String
        Get
            Return previsionCodigo
        End Get
        Set(value As String)
            previsionCodigo = value
        End Set
    End Property

    Public Property obtPrevision() As String
        Get
            Return prevision
        End Get
        Set(value As String)
            prevision = value
        End Set
    End Property

    Public Property obtTipoPrevision() As String
        Get
            Return tipoPrevision
        End Get
        Set(value As String)
            tipoPrevision = value
        End Set
    End Property

    Public Property obtTipoPrevisionCodigo() As String
        Get
            Return tipoPrevisionCodigo
        End Get
        Set(value As String)
            tipoPrevisionCodigo = value
        End Set
    End Property

End Class

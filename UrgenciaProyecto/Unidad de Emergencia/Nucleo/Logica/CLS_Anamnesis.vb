Public Class CLS_Anamnesis
    Private _numeroFormulario As String
    Public Property numeroFormulario() As String
        Get
            Return _numeroFormulario
        End Get
        Set(value As String)
            _numeroFormulario = value
        End Set
    End Property

    Private _tipoFormulario As String
    Public Property tipoFormulario() As String
        Get
            Return _tipoFormulario
        End Get
        Set(value As String)
            _tipoFormulario = value
        End Set
    End Property

    Private _correlativo As Integer
    Public Property correlativo() As Integer
        Get
            Return _correlativo
        End Get
        Set(value As Integer)
            _correlativo = value
        End Set
    End Property

    Private _fechaDigitacion As DateTime
    Public Property fechaDigitacion() As DateTime
        Get
            Return _fechaDigitacion
        End Get
        Set(value As DateTime)
            _fechaDigitacion = value
        End Set
    End Property

    Private _usuario As String
    Public Property usuario() As String
        Get
            Return _usuario
        End Get
        Set(value As String)
            _usuario = value
        End Set
    End Property
    Private _anamnesiscorto As String
    Public Property anamnesiscorto() As String
        Get
            Return _anamnesiscorto
        End Get
        Set(value As String)
            _anamnesiscorto = value
        End Set
    End Property
    Private _anamnesis As String
    Public Property anamnesis() As String
        Get
            Return _anamnesis
        End Get
        Set(value As String)
            _anamnesis = value
        End Set
    End Property
    Private _nomMedico As String
    Public Property nomMedico() As String
        Get
            Return _nomMedico
        End Get
        Set(value As String)
            _nomMedico = value
        End Set
    End Property

    Private _editable As Boolean
    Public Property editable() As Boolean
        Get
            Return _editable
        End Get
        Set(value As Boolean)
            _editable = value
        End Set
    End Property
    Public Sub New(
                  numeroFormulario As String,
                  tipoFormulario As String,
                  correlativo As Integer,
                  fechaDigitacion As DateTime,
                  usuario As String,
                  anamnesiscorto As String,
                  anamnesis As String,
                  nomMedico As String,
                  editable As Boolean)
        Me.numeroFormulario = numeroFormulario
        Me.tipoFormulario = tipoFormulario
        Me.correlativo = correlativo
        Me.fechaDigitacion = fechaDigitacion
        Me.usuario = usuario
        Me.anamnesiscorto = anamnesiscorto
        Me.anamnesis = anamnesis
        Me.nomMedico = nomMedico
        Me.editable = editable
    End Sub
End Class

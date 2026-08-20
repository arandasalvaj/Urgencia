Public Class CLS_ConsentimientoInformado
    Private _rutMedico As String
    Public Property rutMedico() As String
        Get
            Return _rutMedico
        End Get
        Set(value As String)
            _rutMedico = value
        End Set
    End Property

    Private _fechaSolicitud As DateTime
    Public Property fechaSolicitud() As DateTime
        Get
            Return _fechaSolicitud
        End Get
        Set(value As DateTime)
            _fechaSolicitud = value
        End Set
    End Property

    Private _prestacion As String
    Public Property prestacion() As String
        Get
            Return _prestacion
        End Get
        Set(value As String)
            _prestacion = value
        End Set
    End Property

    Private _procedimiento As String
    Public Property procedimiento() As String
        Get
            Return _procedimiento
        End Get
        Set(value As String)
            _procedimiento = value
        End Set
    End Property

    Private _diagnostico As String
    Public Property diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(value As String)
            _diagnostico = value
        End Set
    End Property

    Private _urgenciaVital As Boolean
    Public Property urgenciaVital() As Boolean
        Get
            Return _urgenciaVital
        End Get
        Set(value As Boolean)
            _urgenciaVital = value
        End Set
    End Property

    Private _NombreTestigoUrgenciaVital As String
    Public Property nombreTestigoUrgenciaVital() As String
        Get
            Return _NombreTestigoUrgenciaVital
        End Get
        Set(value As String)
            _NombreTestigoUrgenciaVital = value
        End Set
    End Property

    Private _rutTestigoUrgenciaVital As String
    Public Property rutTestigoUrgenciaVital() As String
        Get
            Return _rutTestigoUrgenciaVital
        End Get
        Set(value As String)
            _rutTestigoUrgenciaVital = value
        End Set
    End Property

    Private _aceptaProcedimiento As String
    Public Property aceptaProcedimiento() As String
        Get
            Return _aceptaProcedimiento
        End Get
        Set(value As String)
            _aceptaProcedimiento = value
        End Set
    End Property

    Private _rechazaProcedimiento As String
    Public Property rechazaProcedimiento() As String
        Get
            Return _rechazaProcedimiento
        End Get
        Set(value As String)
            _rechazaProcedimiento = value
        End Set
    End Property

    Private _firmaPaciente As Boolean
    Public Property firmaPaciente() As Boolean
        Get
            Return _firmaPaciente
        End Get
        Set(value As Boolean)
            _firmaPaciente = value
        End Set
    End Property

    Private _nombreRepresentante As String
    Public Property nombreRepresentante() As String
        Get
            Return _nombreRepresentante
        End Get
        Set(value As String)
            _nombreRepresentante = value
        End Set
    End Property

    Private _apellido1Representante As String
    Public Property apellido1Representante() As String
        Get
            Return _apellido1Representante
        End Get
        Set(value As String)
            _apellido1Representante = value
        End Set
    End Property

    Private _apellido2Representante As String
    Public Property apellido2Representante() As String
        Get
            Return _apellido2Representante
        End Get
        Set(value As String)
            _apellido2Representante = value
        End Set
    End Property

    Private _rutRepresentante As String
    Public Property rutRepresentante() As String
        Get
            Return _rutRepresentante
        End Get
        Set(value As String)
            _rutRepresentante = value
        End Set
    End Property

    Private _causaRequiereRepresentante As Integer
    Public Property causaRequiereRepresentante() As Integer
        Get
            Return _causaRequiereRepresentante
        End Get
        Set(value As Integer)
            _causaRequiereRepresentante = value
        End Set
    End Property

    Private _relacionRepresentantePaciente As String
    Public Property relacionRepresentantePaciente() As String
        Get
            Return _relacionRepresentantePaciente
        End Get
        Set(value As String)
            _relacionRepresentantePaciente = value
        End Set
    End Property

    Private _numeroFormulario As String
    Public ReadOnly Property numeroFormulario() As String
        Get
            Return _numeroFormulario
        End Get
    End Property

    Private _tipoFormulario As String
    Public ReadOnly Property tipoFormulario() As String
        Get
            Return _tipoFormulario
        End Get
    End Property

    Private _registraSangre As Boolean
    Public Property registraSangre() As Boolean
        Get
            Return _registraSangre
        End Get
        Set(value As Boolean)
            _registraSangre = value
        End Set
    End Property

    Private _grupoSanguineo As String
    Public Property grupoSanguineo() As String
        Get
            Return _grupoSanguineo
        End Get
        Set(value As String)
            _grupoSanguineo = value
        End Set
    End Property

    Private _cargaSangre As String
    Public Property cargaSangre() As String
        Get
            Return _cargaSangre
        End Get
        Set(value As String)
            _cargaSangre = value
        End Set
    End Property

    Private _anestesia As String
    Public Property anestesia() As String
        Get
            Return _anestesia
        End Get
        Set(value As String)
            _anestesia = value
        End Set
    End Property

    Private _rutCirujano As String
    Public Property rutCirujano() As String
        Get
            Return _rutCirujano
        End Get
        Set(value As String)
            _rutCirujano = value
        End Set
    End Property

    Private _rutAyudanteCirujano As String
    Public Property rutAyudanteCirujano() As String
        Get
            Return _rutAyudanteCirujano
        End Get
        Set(value As String)
            _rutAyudanteCirujano = value
        End Set
    End Property

    Private _domicilioRepresentante As String
    Public Property domicilioRepresentante() As String
        Get
            Return _domicilioRepresentante
        End Get
        Set(value As String)
            _domicilioRepresentante = value
        End Set
    End Property

    Public Sub New(rutMedico As String, fechaSolicitud As DateTime, prestacion As String, _
                   procedimiento As String, diagnostico As String, urgenciaVital As Boolean, _
                   nombreTestigoUrgenciaVital As String, rutTestigoUrgenciaVital As String, aceptaProcedimiento As String,
                   rechazaProcedimiento As String, firmaPaciente As Boolean, nombreRepresentante As String,
                   apellido1Representante As String, apellido2Representante As String, rutRepresentante As String,
                   causaRequiereRepresentante As Integer, relacionRepresentantePaciente As String, numeroFormulario As String, _
                   tipoFormulario As String, registraSangre As Boolean, grupoSanguineo As String, _
                   cargaSangre As String, anestesia As String, rutCirujano As String, _
                   rutAyudanteCirujano As String, domicilioRepresentante As String)
        Me.rutMedico = rutMedico
        Me.fechaSolicitud = fechaSolicitud
        Me.prestacion = prestacion
        Me.procedimiento = procedimiento
        Me.diagnostico = diagnostico
        Me.urgenciaVital = urgenciaVital
        Me.nombreTestigoUrgenciaVital = nombreTestigoUrgenciaVital
        Me.rutTestigoUrgenciaVital = rutTestigoUrgenciaVital
        Me.aceptaProcedimiento = aceptaProcedimiento
        Me.rechazaProcedimiento = rechazaProcedimiento
        Me.firmaPaciente = firmaPaciente
        Me.nombreRepresentante = nombreRepresentante
        Me.apellido1Representante = apellido1Representante
        Me.apellido2Representante = apellido2Representante
        Me.rutRepresentante = rutRepresentante
        Me.causaRequiereRepresentante = causaRequiereRepresentante
        Me.relacionRepresentantePaciente = relacionRepresentantePaciente
        Me._numeroFormulario = numeroFormulario
        Me._tipoFormulario = tipoFormulario
        Me.registraSangre = registraSangre
        Me.grupoSanguineo = grupoSanguineo
        Me.cargaSangre = cargaSangre
        Me.anestesia = anestesia
        Me.rutCirujano = rutCirujano
        Me.rutAyudanteCirujano = rutAyudanteCirujano
        Me.domicilioRepresentante = domicilioRepresentante
    End Sub
End Class

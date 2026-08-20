Public Class CLS_GesExcepcion

    Private _correlativoSolicitud As String
    Public Property correlativoSolicitud() As String
        Get
            Return _correlativoSolicitud
        End Get
        Set(ByVal value As String)
            _correlativoSolicitud = value
        End Set
    End Property

    Private _gesCodigo As Integer
    Public Property gesCodigo() As Integer
        Get
            Return _gesCodigo
        End Get
        Set(ByVal value As Integer)
            _gesCodigo = value
        End Set
    End Property

    Private _subproblemaGes As String
    Public Property subproblemaGes() As String
        Get
            Return _subproblemaGes
        End Get
        Set(ByVal value As String)
            _subproblemaGes = value
        End Set
    End Property

    Private _diagnostico As String
    Public Property diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(ByVal value As String)
            _diagnostico = value
        End Set
    End Property

    Private _causaExcepcion As Integer
    Public Property causaExcepcion() As Integer
        Get
            Return _causaExcepcion
        End Get
        Set(ByVal value As Integer)
            _causaExcepcion = value
        End Set
    End Property

    Private _diasInasistencia As Integer
    Public Property diasInasistencia() As Integer
        Get
            Return _diasInasistencia
        End Get
        Set(ByVal value As Integer)
            _diasInasistencia = value
        End Set
    End Property

    Private _fechaInasistencia As DateTime
    Public Property fechaInasistencia() As DateTime
        Get
            Return _fechaInasistencia
        End Get
        Set(ByVal value As DateTime)
            _fechaInasistencia = value
        End Set
    End Property

    Private _otraCausa As String
    Public Property otraCausa() As String
        Get
            Return _otraCausa
        End Get
        Set(ByVal value As String)
            _otraCausa = value
        End Set
    End Property

    Private _codPrestacion As String
    Public Property codPrestacion() As String
        Get
            Return _codPrestacion
        End Get
        Set(ByVal value As String)
            _codPrestacion = value
        End Set
    End Property

    Private _glosaPrestacion As String
    Public Property glosaPrestacion() As String
        Get
            Return _glosaPrestacion
        End Get
        Set(ByVal value As String)
            _glosaPrestacion = value
        End Set
    End Property

    Private _observaciones As String
    Public Property observaciones() As String
        Get
            Return _observaciones
        End Get
        Set(ByVal value As String)
            _observaciones = value
        End Set
    End Property

    Private _firmaOtro As Boolean
    Public Property firmaOtro() As Boolean
        Get
            Return _firmaOtro
        End Get
        Set(ByVal value As Boolean)
            _firmaOtro = value
        End Set
    End Property

    Private _nombreResponsable As String
    Public Property nombreResponsable() As String
        Get
            Return _nombreResponsable
        End Get
        Set(ByVal value As String)
            _nombreResponsable = value
        End Set
    End Property

    Private _apellPatResponsable As String
    Public Property apellPatResponsable() As String
        Get
            Return _apellPatResponsable
        End Get
        Set(ByVal value As String)
            _apellPatResponsable = value
        End Set
    End Property

    Private _apellMatResponsable As String
    Public Property apellMatResponsable() As String
        Get
            Return _apellMatResponsable
        End Get
        Set(ByVal value As String)
            _apellMatResponsable = value
        End Set
    End Property

    Private _rutResponsable As String
    Public Property rutResponsable() As String
        Get
            Return _rutResponsable
        End Get
        Set(ByVal value As String)
            _rutResponsable = value
        End Set
    End Property

    Public Sub New(ByVal correlativoSolicitud As String, _
        ByVal gesCodigo As Integer, _
        ByVal subproblemaGes As String, _
        ByVal diagnostico As String, _
        ByVal causaExcepcion As String, _
        ByVal diasInasistencia As Integer, _
        ByVal fechaInasistencia As DateTime, _
        ByVal otraCausa As String, _
        ByVal codPrestacion As String, _
        ByVal glosaPrestacion As String, _
        ByVal observaciones As String, _
        ByVal firmaOtro As Boolean, _
        ByVal nombreResponsable As String, _
        ByVal apellPatResponsable As String, _
        ByVal apellMatResponsable As String, _
        ByVal rutResponsable As String)
        Me.correlativoSolicitud = correlativoSolicitud
        Me.gesCodigo = gesCodigo
        Me.subproblemaGes = subproblemaGes
        Me.diagnostico = diagnostico
        Me.causaExcepcion = causaExcepcion
        Me.diasInasistencia = diasInasistencia
        Me.fechaInasistencia = fechaInasistencia
        Me.otraCausa = otraCausa
        Me.codPrestacion = codPrestacion
        Me.glosaPrestacion = glosaPrestacion
        Me.observaciones = observaciones
        Me.firmaOtro = firmaOtro
        Me.nombreResponsable = nombreResponsable
        Me.apellPatResponsable = apellPatResponsable
        Me.apellMatResponsable = apellMatResponsable
        Me.rutResponsable = rutResponsable
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.gesCodigo = reader("gesCodigo")
        Me.subproblemaGes = reader("subproblemaGes")
        Me.diagnostico = reader("diagnostico")
        Me.causaExcepcion = reader("causaExcepcion")
        Me.diasInasistencia = reader("diasInasistencia")
        Me.fechaInasistencia = reader("fechaInasistencia")
        Me.otraCausa = reader("otraCausa")
        Me.codPrestacion = reader("codPrestacion")
        Me.glosaPrestacion = reader("glosaPrestacion")
        Me.observaciones = reader("observaciones")
        Me.firmaOtro = reader("firmaOtro")
        Me.nombreResponsable = reader("nombreResponsable")
        Me.apellPatResponsable = reader("apellPatResponsable")
        Me.apellMatResponsable = reader("apellMatResponsable")
        Me.rutResponsable = reader("rutResponsable")
    End Sub
End Class

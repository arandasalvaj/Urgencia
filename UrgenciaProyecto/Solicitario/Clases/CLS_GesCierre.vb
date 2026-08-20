Public Class CLS_CierreGes

    Private _correlativoSolicitud As String
    Public Property correlativoSolicitud() As String
        Get
            Return _correlativoSolicitud
        End Get
        Set(ByVal value As String)
            _correlativoSolicitud = value
        End Set
    End Property

    Private _rutPadre As String
    Public Property rutPadre() As String
        Get
            Return _rutPadre
        End Get
        Set(ByVal value As String)
            _rutPadre = value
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

    Private _causaCierre As Integer
    Public Property causaCierre() As Integer
        Get
            Return _causaCierre
        End Get
        Set(ByVal value As Integer)
            _causaCierre = value
        End Set
    End Property

    Private _fechaCausa As DateTime
    Public Property fechaCausa() As DateTime
        Get
            Return _fechaCausa
        End Get
        Set(ByVal value As DateTime)
            _fechaCausa = value
        End Set
    End Property

    Private _semanasGestacion As Integer
    Public Property semanasGestacion() As Integer
        Get
            Return _semanasGestacion
        End Get
        Set(ByVal value As Integer)
            _semanasGestacion = value
        End Set
    End Property

    Private _causaAcompañaDoc As Boolean
    Public Property causaAcompañaDoc() As Boolean
        Get
            Return _causaAcompañaDoc
        End Get
        Set(ByVal value As Boolean)
            _causaAcompañaDoc = value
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

    Private _rutResponsable As String
    Public Property rutResponsable() As String
        Get
            Return _rutResponsable
        End Get
        Set(ByVal value As String)
            _rutResponsable = value
        End Set
    End Property


    Public Sub New( _
        ByVal correlativoSolicitud As String, _
        ByVal rutPadre As String, _
        ByVal gesCodigo As Integer, _
        ByVal subproblemaGes As String, _
        ByVal diagnostico As String, _
        ByVal causaCierre As Integer, _
        ByVal fechaCausa As DateTime, _
        ByVal semanasGestacion As Integer, _
        ByVal causaAcompañaDoc As Boolean, _
        ByVal observaciones As String)

        Me.correlativoSolicitud = correlativoSolicitud
        Me.rutPadre = rutPadre
        Me.gesCodigo = gesCodigo
        Me.subproblemaGes = subproblemaGes
        Me.diagnostico = diagnostico
        Me.causaCierre = causaCierre
        Me.fechaCausa = fechaCausa
        Me.semanasGestacion = semanasGestacion
        Me.causaAcompañaDoc = causaAcompañaDoc
        Me.observaciones = observaciones


    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.rutPadre = reader("rutPadre")
        Me.gesCodigo = reader("gesCodigo")
        Me.subproblemaGes = reader("subproblemaGes")
        Me.diagnostico = reader("diagnostico")
        Me.causaCierre = reader("causaCierre")
        Me.fechaCausa = reader("fechaCausa")
        Me.semanasGestacion = reader("semanasGestacion")
        Me.causaAcompañaDoc = reader("causaAcompañaDoc")
        Me.observaciones = reader("observaciones")
        Me.rutResponsable = reader("rut responsable")
    End Sub
End Class

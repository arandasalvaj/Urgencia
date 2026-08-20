Public Class CLS_IPD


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

    Private _fundamento As String
    Public Property fundamento() As String
        Get
            Return _fundamento
        End Get
        Set(ByVal value As String)
            _fundamento = value
        End Set
    End Property

    Private _tratamiento As String
    Public Property tratamiento() As String
        Get
            Return _tratamiento
        End Get
        Set(ByVal value As String)
            _tratamiento = value
        End Set
    End Property

    Private _fechaInicioTrat As DateTime
    Public Property fechaInicioTrat() As DateTime
        Get
            Return _fechaInicioTrat
        End Get
        Set(ByVal value As DateTime)
            _fechaInicioTrat = value
        End Set
    End Property

    Private _esGes As Boolean
    Public Property esGes() As Boolean
        Get
            Return _esGes
        End Get
        Set(ByVal value As Boolean)
            _esGes = value
        End Set
    End Property

    Public Sub New(ByVal correlativoSolicitud As Integer, _
        ByVal rutPadre As String, _
        ByVal gesCodigo As String, _
        ByVal subproblemaGes As String, _
        ByVal diagnostico As String, _
        ByVal fundamento As String, _
        ByVal tratamiento As String, _
        ByVal fechaInicioTrat As DateTime, _
        ByVal esGes As Boolean)
        Me.correlativoSolicitud = correlativoSolicitud
        Me.rutPadre = rutPadre
        Me.gesCodigo = gesCodigo
        Me.subproblemaGes = subproblemaGes
        Me.diagnostico = diagnostico
        Me.fundamento = fundamento
        Me.tratamiento = tratamiento
        Me.fechaInicioTrat = fechaInicioTrat
        Me.esGes = esGes
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.rutPadre = reader("rutPadre")
        Me.gesCodigo = reader("gesCodigo")
        Me.subproblemaGes = reader("subproblemaGes")
        Me.diagnostico = reader("diagnostico")
        Me.fundamento = reader("fundamento")
        Me.tratamiento = reader("tratamiento")
        Me.fechaInicioTrat = reader("fechaInicioTrat")
        Me.esGes = reader("esGes")
    End Sub
End Class

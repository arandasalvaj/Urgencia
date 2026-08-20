Public Class CLS_GesConstancia

    Private _correlativoSolicitud As String
    Public Property correlativoSolicitud() As String
        Get
            Return _correlativoSolicitud
        End Get
        Set(ByVal value As String)
            _correlativoSolicitud = value
        End Set
    End Property

    Private _codigoGes As Integer
    Public Property codigoGes() As Integer
        Get
            Return _codigoGes
        End Get
        Set(ByVal value As Integer)
            _codigoGes = value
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

    Private _nombreResponsable As String
    Public Property nombreResponsable() As String
        Get
            Return _nombreResponsable
        End Get
        Set(ByVal value As String)
            _nombreResponsable = value
        End Set
    End Property

    Private _celResponsable As String
    Public Property celResponsable() As String
        Get
            Return _celResponsable
        End Get
        Set(ByVal value As String)
            _celResponsable = value
        End Set
    End Property

    Private _fonoResponsable As String
    Public Property fonoResponsable() As String
        Get
            Return _fonoResponsable
        End Get
        Set(ByVal value As String)
            _fonoResponsable = value
        End Set
    End Property

    Private _mailResponsable As String
    Public Property mailResponsable() As String
        Get
            Return _mailResponsable
        End Get
        Set(ByVal value As String)
            _mailResponsable = value
        End Set
    End Property

    Public Sub New( _
        ByVal correlativoSolicitud As String, _
        ByVal codigoGes As Integer, _
        ByVal rutResponsable As String, _
        ByVal nombreResponsable As String, _
        ByVal celResponsable As String, _
        ByVal fonoResponsable As String, _
        ByVal mailResponsable As String)
        Me.correlativoSolicitud = correlativoSolicitud
        Me.codigoGes = codigoGes
        Me.rutResponsable = rutResponsable
        Me.nombreResponsable = nombreResponsable
        Me.celResponsable = celResponsable
        Me.fonoResponsable = fonoResponsable
        Me.mailResponsable = mailResponsable
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.codigoGes = reader("codigoGes")
        Me.rutResponsable = reader("rutResponsable")
        Me.nombreResponsable = reader("nombreResponsable")
        Me.celResponsable = reader("celResponsable")
        Me.fonoResponsable = reader("fonoResponsable")
        Me.mailResponsable = reader("mailResponsable")
    End Sub
End Class

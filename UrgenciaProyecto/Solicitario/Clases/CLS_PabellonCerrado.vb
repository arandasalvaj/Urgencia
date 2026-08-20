Public Class CLS_PabellonCerrado
    Private _codigoFonasa1 As String
    Public Property codigoFonasa1() As String
        Get
            Return _codigoFonasa1
        End Get
        Set(ByVal value As String)
            _codigoFonasa1 = value
        End Set
    End Property

    Private _nombreFonasa1 As String
    Public Property nombreFonasa1() As String
        Get
            Return _nombreFonasa1
        End Get
        Set(ByVal value As String)
            _nombreFonasa1 = value
        End Set
    End Property

    Private _codigoFonasa2 As String
    Public Property codigoFonasa2() As String
        Get
            Return _codigoFonasa2
        End Get
        Set(ByVal value As String)
            _codigoFonasa2 = value
        End Set
    End Property

    Private _nombreFonasa2 As String
    Public Property nombreFonasa2() As String
        Get
            Return _nombreFonasa2
        End Get
        Set(ByVal value As String)
            _nombreFonasa2 = value
        End Set
    End Property

    Private _codigoFonasa3 As String
    Public Property codigoFonasa3() As String
        Get
            Return _codigoFonasa3
        End Get
        Set(ByVal value As String)
            _codigoFonasa3 = value
        End Set
    End Property

    Private _nombreFonasa3 As String
    Public Property nombreFonasa3() As String
        Get
            Return _nombreFonasa3
        End Get
        Set(ByVal value As String)
            _nombreFonasa3 = value
        End Set
    End Property

    Private _observacion As String
    Public Property observacion() As String
        Get
            Return _observacion
        End Get
        Set(ByVal value As String)
            _observacion = value
        End Set
    End Property

    Private _anestesia As String
    Public Property anestesia() As String
        Get
            Return _anestesia
        End Get
        Set(ByVal value As String)
            _anestesia = value
        End Set
    End Property

    Private _cirujano As String
    Public Property cirujano() As String
        Get
            Return _cirujano
        End Get
        Set(ByVal value As String)
            _cirujano = value
        End Set
    End Property

    Private _ayudante As String
    Public Property ayudante() As String
        Get
            Return _ayudante
        End Get
        Set(ByVal value As String)
            _ayudante = value
        End Set
    End Property

    Private _fechaSolicitud As Date
    Public Property fechaSolicitud() As Date
        Get
            Return _fechaSolicitud
        End Get
        Set(ByVal value As Date)
            _fechaSolicitud = value
        End Set
    End Property

    Private _horaSolicitud As String
    Public Property horaSolicitud() As String
        Get
            Return _horaSolicitud
        End Get
        Set(ByVal value As String)
            _horaSolicitud = value
        End Set
    End Property

    Public Sub New(ByVal codigoFonasa1 As String, ByVal nombreFonasa1 As String, ByVal codigoFonasa2 As String, ByVal nombreFonasa2 As String, _
                   ByVal codigoFonasa3 As String, ByVal nombreFonasa3 As String, ByVal observacion As String, ByVal anestesia As String, _
                   ByVal cirujano As String, ByVal ayudante As String, ByVal fechaSolicitud As Date, ByVal horaSolicitud As String)
        Me.codigoFonasa1 = codigoFonasa1
        Me.nombreFonasa1 = nombreFonasa1
        Me.codigoFonasa2 = codigoFonasa2
        Me.nombreFonasa2 = nombreFonasa2
        Me.codigoFonasa3 = codigoFonasa3
        Me.nombreFonasa3 = nombreFonasa3
        Me.observacion = observacion
        Me.anestesia = anestesia
        Me.cirujano = cirujano
        Me.ayudante = ayudante
        Me.fechaSolicitud = fechaSolicitud
        Me.horaSolicitud = horaSolicitud
    End Sub
End Class

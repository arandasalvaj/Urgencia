Public Class CLS_Traslado
    Private _correlativoSolicitud As String
    Public Property correlativoSolicitud() As String
        Get
            Return _correlativoSolicitud
        End Get
        Set(ByVal value As String)
            _correlativoSolicitud = value
        End Set
    End Property


    Private _hospital As Integer
    Public Property hospital() As Integer
        Get
            Return _hospital
        End Get
        Set(ByVal value As Integer)
            _hospital = value
        End Set
    End Property

    Private _servicioDestino As String
    Public Property servicioDestino() As String
        Get
            Return _servicioDestino
        End Get
        Set(ByVal value As String)
            _servicioDestino = value
        End Set
    End Property

    Private _urgente As Boolean
    Public Property urgente() As Boolean
        Get
            Return _urgente
        End Get
        Set(ByVal value As Boolean)
            _urgente = value
        End Set
    End Property

    Private _acompaniante As Boolean
    Public Property acompaniante() As Boolean
        Get
            Return _acompaniante
        End Get
        Set(ByVal value As Boolean)
            _acompaniante = value
        End Set
    End Property

    Private _rutAcompaniante As String
    Public Property rutAcompaniante() As String
        Get
            Return _rutAcompaniante
        End Get
        Set(ByVal value As String)
            _rutAcompaniante = value
        End Set
    End Property

    Private _motivoAcompaniante As String
    Public Property motivoAcompaniante() As String
        Get
            Return _motivoAcompaniante
        End Get
        Set(ByVal value As String)
            _motivoAcompaniante = value
        End Set
    End Property

    Private _fechaIda As DateTime
    Public Property fechaIda() As DateTime
        Get
            Return _fechaIda
        End Get
        Set(ByVal value As DateTime)
            _fechaIda = value
        End Set
    End Property

    Private _fechaVuelta As DateTime
    Public Property fechaVuelta() As DateTime
        Get
            Return _fechaVuelta
        End Get
        Set(ByVal value As DateTime)
            _fechaVuelta = value
        End Set
    End Property

    Private _horarioIda As Integer
    Public Property horarioIda() As Integer
        Get
            Return _horarioIda
        End Get
        Set(ByVal value As Integer)
            _horarioIda = value
        End Set
    End Property

    Private _horarioVuelta As Integer
    Public Property horarioVuelta() As Integer
        Get
            Return _horarioVuelta
        End Get
        Set(ByVal value As Integer)
            _horarioVuelta = value
        End Set
    End Property

    Private _tipoMovil As String
    Public Property tipoMovil() As String
        Get
            Return _tipoMovil
        End Get
        Set(ByVal value As String)
            _tipoMovil = value
        End Set
    End Property

    Private _motivoTipoMovil As String
    Public Property motivoTipoMovil() As String
        Get
            Return _motivoTipoMovil
        End Get
        Set(ByVal value As String)
            _motivoTipoMovil = value
        End Set
    End Property

    Private _ambitoDerivacion As String
    Public Property ambitoDerivacion() As String
        Get
            Return _ambitoDerivacion
        End Get
        Set(ByVal value As String)
            _ambitoDerivacion = value
        End Set
    End Property

    Private _centroAcogida As String
    Public Property centroAcogida() As String
        Get
            Return _centroAcogida
        End Get
        Set(ByVal value As String)
            _centroAcogida = value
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

    Private _rutFirma As String
    Public Property rutFirma() As String
        Get
            Return _rutFirma
        End Get
        Set(ByVal value As String)
            _rutFirma = value
        End Set
    End Property

    Private _nombreFirma As String
    Public Property nombreFirma() As String
        Get
            Return _nombreFirma
        End Get
        Set(ByVal value As String)
            _nombreFirma = value
        End Set
    End Property


    Private _aLaRed As CLS_TrasladoALaRed
    Public Property aLaRed() As CLS_TrasladoALaRed
        Get
            Return _aLaRed
        End Get
        Set(ByVal value As CLS_TrasladoALaRed)
            _aLaRed = value
        End Set
    End Property

    Private _aControl As CLS_TrasladoControl
    Public Property aControl() As CLS_TrasladoControl
        Get
            Return _aControl
        End Get
        Set(ByVal value As CLS_TrasladoControl)
            _aControl = value
        End Set
    End Property

    Public Sub New(ByVal correlativoSolicitud As String, _
        ByVal hospital As Integer, _
        ByVal servicioDestino As String, _
        ByVal urgente As Boolean, _
        ByVal acompaniante As Boolean, _
        ByVal rutAcompaniante As String, _
        ByVal motivoAcompaniante As String, _
        ByVal fechaIda As DateTime, _
        ByVal fechaVuelta As DateTime, _
        ByVal horarioIda As Integer, _
        ByVal horarioVuelta As Integer, _
        ByVal tipoMovil As Integer, _
        ByVal motivoTipoMovil As String, _
        ByVal ambitoDerivacion As String, _
        ByVal centroAcogida As String, _
        ByVal diagnostico As String, _
        ByVal rutFirma As String, _
        ByVal nombreFirma As String, _
        ByVal aLaRed As CLS_TrasladoALaRed, _
        ByVal aControl As CLS_TrasladoControl)
        Me.correlativoSolicitud = correlativoSolicitud
        Me.hospital = hospital
        Me.servicioDestino = servicioDestino
        Me.urgente = urgente
        Me.acompaniante = acompaniante
        Me.rutAcompaniante = rutAcompaniante
        Me.motivoAcompaniante = motivoAcompaniante
        Me.fechaIda = fechaIda
        Me.fechaVuelta = fechaVuelta
        Me.horarioIda = horarioIda
        Me.horarioVuelta = horarioVuelta
        Me.tipoMovil = tipoMovil
        Me.motivoTipoMovil = motivoTipoMovil
        Me.ambitoDerivacion = ambitoDerivacion
        Me.centroAcogida = centroAcogida
        Me.diagnostico = diagnostico
        Me.rutFirma = rutFirma
        Me.nombreFirma = nombreFirma
        Me.aLaRed = aLaRed
        Me.aControl = aControl
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.hospital = reader("hospital")
        Me.servicioDestino = reader("servicioDestino")
        Me.urgente = reader("urgente")
        Me.acompaniante = reader("acompaniante")
        Me.rutAcompaniante = reader("rutAcompaniante")
        Me.motivoAcompaniante = reader("motivoAcompaniante")
        Me.fechaIda = reader("fechaIda")
        Me.fechaVuelta = reader("fechaVuelta")
        Me.horarioIda = reader("horarioIda")
        Me.horarioVuelta = reader("horarioVuelta")
        Me.tipoMovil = reader("tipoMovil")
        Me.motivoTipoMovil = reader("motivoTipoMovil")
        Me.ambitoDerivacion = reader("ambitoDerivacion")
        Me.centroAcogida = reader("centroAcogida")
        Me.diagnostico = reader("diagnostico")
        Me.rutFirma = reader("rutFirma")
        Me.nombreFirma = reader("nombreFirma")
        Me.aLaRed = Nothing
        Me.aControl = Nothing
    End Sub
End Class

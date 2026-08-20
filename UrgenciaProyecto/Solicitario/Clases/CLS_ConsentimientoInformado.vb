Public Class CLS_ConsentimientoInformado

    Private _correlativoSolicitud As String
    Public Property correlativoSolicitud() As String
        Get
            Return _correlativoSolicitud
        End Get
        Set(ByVal value As String)
            _correlativoSolicitud = value
        End Set
    End Property

    Private _idCausa As Int64
    Public Property idCausa() As Int64
        Get
            Return _idCausa
        End Get
        Set(ByVal value As Int64)
            _idCausa = value
        End Set
    End Property

    Private _intervencionProced As String
    Public Property intervencionProced() As String
        Get
            Return _intervencionProced
        End Get
        Set(ByVal value As String)
            _intervencionProced = value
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

    Private _quienFirma As String
    Public Property quienFirma() As String
        Get
            Return _quienFirma
        End Get
        Set(ByVal value As String)
            _quienFirma = value
        End Set
    End Property

    Private _causaReqRepresent As Integer
    Public Property causaReqRepresent() As Integer
        Get
            Return _causaReqRepresent
        End Get
        Set(ByVal value As Integer)
            _causaReqRepresent = value
        End Set
    End Property

    Private _nombreRep As String
    Public Property nombreRep() As String
        Get
            Return _nombreRep
        End Get
        Set(ByVal value As String)
            _nombreRep = value
        End Set
    End Property

    Private _apellPaternoRep As String
    Public Property apellPaternoRep() As String
        Get
            Return _apellPaternoRep
        End Get
        Set(ByVal value As String)
            _apellPaternoRep = value
        End Set
    End Property

    Private _apellMaternoRep As String
    Public Property apellMaternoRep() As String
        Get
            Return _apellMaternoRep
        End Get
        Set(ByVal value As String)
            _apellMaternoRep = value
        End Set
    End Property

    Private _rutRep As String
    Public Property rutRep() As String
        Get
            Return _rutRep
        End Get
        Set(ByVal value As String)
            _rutRep = value
        End Set
    End Property

    Private _relacionPacRep As String
    Public Property relacionPacRep() As String
        Get
            Return _relacionPacRep
        End Get
        Set(ByVal value As String)
            _relacionPacRep = value
        End Set
    End Property

    Private _urgenciaVital As Boolean
    Public Property urgenciaVital() As Boolean
        Get
            Return _urgenciaVital
        End Get
        Set(ByVal value As Boolean)
            _urgenciaVital = value
        End Set
    End Property

    Private _rutTestigoUrgVit As String
    Public Property rutTestigoUrgVit() As String
        Get
            Return _rutTestigoUrgVit
        End Get
        Set(ByVal value As String)
            _rutTestigoUrgVit = value
        End Set
    End Property

    Private _nombreTestigoUrgVit As String
    Public Property nombreTestigoUrgVit() As String
        Get
            Return _nombreTestigoUrgVit
        End Get
        Set(ByVal value As String)
            _nombreTestigoUrgVit = value
        End Set
    End Property

    Private _aceptaProc As Boolean
    Public Property aceptaProc() As Boolean
        Get
            Return _aceptaProc
        End Get
        Set(ByVal value As Boolean)
            _aceptaProc = value
        End Set
    End Property

    Private _rechazaProc As Boolean
    Public Property rechazaProc() As Boolean
        Get
            Return _rechazaProc
        End Get
        Set(ByVal value As Boolean)
            _rechazaProc = value
        End Set
    End Property

    Private _revocacionAcepta As Boolean
    Public Property revocacionAcepta() As Boolean
        Get
            Return _revocacionAcepta
        End Get
        Set(ByVal value As Boolean)
            _revocacionAcepta = value
        End Set
    End Property

    Private _revocacionRechaza As Boolean
    Public Property revocacionRechaza() As Boolean
        Get
            Return _revocacionRechaza
        End Get
        Set(ByVal value As Boolean)
            _revocacionRechaza = value
        End Set
    End Property
    Public Sub New( _
    ByVal correlativoSolicitud As String, _
        ByVal idCausa As String, _
        ByVal intervencionProced As String, _
        ByVal diagnostico As String, _
        ByVal quienFirma As String, _
        ByVal causaReqRepresent As String, _
        ByVal nombreRep As String, _
        ByVal apellPaternoRep As String, _
        ByVal apellMaternoRep As String, _
        ByVal rutRep As String, _
        ByVal relacionPacRep As String, _
        ByVal urgenciaVital As String, _
        ByVal rutTestigoUrgVit As String, _
        ByVal nombreTestigoUrgVit As String, _
        ByVal aceptaProc As String, _
        ByVal rechazaProc As String, _
        ByVal revocacionAcepta As String, _
        ByVal revocacionRechaza As String _
    )
        Me.correlativoSolicitud = correlativoSolicitud
        Me.idCausa = idCausa
        Me.intervencionProced = intervencionProced
        Me.diagnostico = diagnostico
        Me.quienFirma = quienFirma
        Me.causaReqRepresent = causaReqRepresent
        Me.nombreRep = nombreRep
        Me.apellPaternoRep = apellPaternoRep
        Me.apellMaternoRep = apellMaternoRep
        Me.rutRep = rutRep
        Me.relacionPacRep = relacionPacRep
        Me.urgenciaVital = urgenciaVital
        Me.rutTestigoUrgVit = rutTestigoUrgVit
        Me.nombreTestigoUrgVit = nombreTestigoUrgVit
        Me.aceptaProc = aceptaProc
        Me.rechazaProc = rechazaProc
        Me.revocacionAcepta = revocacionAcepta
        Me.revocacionRechaza = revocacionRechaza
    End Sub

    Public Sub New(ByVal reader As SqlClient.SqlDataReader)
        Me.correlativoSolicitud = 0
        Me.idCausa = reader("idCausa")
        Me.intervencionProced = reader("intervencionProced")
        Me.diagnostico = reader("diagnostico")
        Me.quienFirma = reader("quienFirma")
        Me.causaReqRepresent = reader("causaReqRepresent")
        Me.nombreRep = reader("nombreRep")
        Me.apellPaternoRep = reader("apellPaternoRep")
        Me.apellMaternoRep = reader("apellMaternoRep")
        Me.rutRep = reader("rutRep")
        Me.relacionPacRep = reader("relacionPacRep")
        Me.urgenciaVital = reader("urgenciaVital")
        Me.rutTestigoUrgVit = reader("rutTestigoUrgVit")
        Me.nombreTestigoUrgVit = reader("nombreTestigoUrgVit")
        Me.aceptaProc = reader("aceptaProc")
        Me.rechazaProc = reader("rechazaProc")
        Me.revocacionAcepta = reader("revocacionAcepta")
        Me.revocacionRechaza = reader("revocacionRechaza")
    End Sub
End Class

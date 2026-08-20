Public Class CLS_Pabellon
    Private _fechaSolicitud As Date
    Private _tipoIntervencion As String
    Private _intervencion As String
    Private _servicioDerivador As String
    Private _numeroSolicitud As String
    Private _codigoIntervencion As String
    Public Sub New(ByVal _clsPabellonBD As CLS_PabellonBD)
        _fechaSolicitud = _clsPabellonBD.getFechaSolicitudBD
        _tipoIntervencion = _clsPabellonBD.getTipoIntervencionBD
        _intervencion = _clsPabellonBD.getIntervencionBD
        _servicioDerivador = _clsPabellonBD.getServicioDerivadorBD
        _numeroSolicitud = _clsPabellonBD.getNumeroSolicitudBD
        _codigoIntervencion = _clsPabellonBD.getCodigoIntervencionBD
    End Sub
    ReadOnly Property getFechaSolicitud() As Date
        Get
            Return _fechaSolicitud
        End Get
    End Property
    ReadOnly Property getTipoIntervencion() As String
        Get
            Return _tipoIntervencion
        End Get
    End Property
    ReadOnly Property getIntervencion() As String
        Get
            Return _intervencion
        End Get
    End Property
    ReadOnly Property getServicioDerivador() As String
        Get
            Return _servicioDerivador
        End Get
    End Property
    ReadOnly Property getNumeroSolicitud() As String
        Get
            Return _numeroSolicitud
        End Get
    End Property
    ReadOnly Property getCodigoIntervencion() As String
        Get
            Return _codigoIntervencion
        End Get
    End Property

End Class

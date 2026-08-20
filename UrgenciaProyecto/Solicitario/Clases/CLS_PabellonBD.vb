Public Class CLS_PabellonBD
    Private _fechaSolicitud As Date
    Private _tipoIntervencion As String
    Private _intervencion As String
    Private _servicioDerivador As String
    Private _numeroSolicitud As String
    Private _codigoIntervencion As String
    Public Sub New(ByVal registro As SqlClient.SqlDataReader)
        _fechaSolicitud = registro("PAB_SOL_FechaSolicit")
        _tipoIntervencion = registro("PRE_TIP_Descripcio")
        _intervencion = registro("PRE_PRE_Descripcio")
        _servicioDerivador = registro("SER_SER_Descripcio")
        _numeroSolicitud = registro("PAB_SOL_Numero")
        _codigoIntervencion = registro("PRE_PRE_Codigo")
    End Sub
    ReadOnly Property getFechaSolicitudBD() As Date
        Get
            Return _fechaSolicitud
        End Get
    End Property
    ReadOnly Property getTipoIntervencionBD() As String
        Get
            Return _tipoIntervencion
        End Get
    End Property
    ReadOnly Property getIntervencionBD() As String
        Get
            Return _intervencion
        End Get
    End Property
    ReadOnly Property getServicioDerivadorBD() As String
        Get
            Return _servicioDerivador
        End Get
    End Property
    ReadOnly Property getNumeroSolicitudBD() As String
        Get
            Return _numeroSolicitud
        End Get
    End Property
    ReadOnly Property getCodigoIntervencionBD() As String
        Get
            Return _codigoIntervencion
        End Get
    End Property

End Class

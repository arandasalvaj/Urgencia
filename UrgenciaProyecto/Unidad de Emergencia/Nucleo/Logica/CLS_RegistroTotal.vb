Public Class CLS_RegistroTotal
    Private tiporeg As String
    Private correlativo As Integer
    Private fecha As String
    Private hora As String
    Private registro As String
    Private profesional As String
    Private solicitud As String
    Private noRealizado As String

    Public Sub New(registroBD As CLS_RegistroTotalBD)
        tiporeg = registroBD.obtTipoRegBD
        correlativo = registroBD.obtCorrelativoBD
        fecha = registroBD.obtFechaBD
        hora = registroBD.obtHoraBD
        registro = registroBD.obtRegistroBD
        profesional = registroBD.obtProfesionalBD
        solicitud = registroBD.obtSolicitudBD
        noRealizado = registroBD.obtNoRealizadoBD
    End Sub
    Public Property obtTipoReg() As String
        Get
            Return tiporeg
        End Get
        Set(value As String)
            tiporeg = value
        End Set
    End Property
    Public Property obtCorrelativo() As Integer
        Get
            Return correlativo
        End Get
        Set(value As Integer)
            correlativo = value
        End Set
    End Property

    Public Property obtFecha() As String
        Get
            Return fecha
        End Get
        Set(value As String)
            fecha = value
        End Set
    End Property

    Public Property obtHora() As String
        Get
            Return hora
        End Get
        Set(value As String)
            hora = value
        End Set
    End Property

    Public Property obtRegistro() As String
        Get
            Return registro
        End Get
        Set(value As String)
            registro = value
        End Set
    End Property

    Public Property obtProfesional() As String
        Get
            Return profesional
        End Get
        Set(value As String)
            profesional = value
        End Set
    End Property

    Public Property obtSolicitud() As String
        Get
            Return solicitud
        End Get
        Set(value As String)
            solicitud = value
        End Set
    End Property

    Public Property obtNoRealizado() As String
        Get
            Return noRealizado
        End Get
        Set(value As String)
            noRealizado = value
        End Set
    End Property
End Class

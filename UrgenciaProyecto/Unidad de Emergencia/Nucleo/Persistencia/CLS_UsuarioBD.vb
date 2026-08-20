Public Class CLS_UsuarioBD
    Private usuarioBD As String
    Private contraseñaBD As String
    Private rutBD As String
    Private nombreBD As String
    Private tipoBD As String
    Private privilegioBD As String
    Private centroCostoBD As String
    Private ipServidorBD As String
    Private servidorBD As String
    Private estaVigenteBD As String
    Private tipoProfesional As String

    Public Sub New(_usuario As String, _contraseña As String, _rut As String, _nombre As String, _tipo As String, _privilegio As String, _
                   _centroCosto As String, _ipServidor As String, _servidor As String, _estaVigente As String)
        usuarioBD = _usuario
        contraseñaBD = _contraseña
        rutBD = _rut
        nombreBD = _nombre
        tipoBD = _tipo
        privilegioBD = _privilegio
        centroCostoBD = _centroCosto
        ipServidorBD = _ipServidor
        servidorBD = _servidor
        estaVigenteBD = _estaVigente

    End Sub
    Public Property obttipoProfesionalBD() As String
        Get
            Return tipoProfesional
        End Get
        Set(value As String)
            tipoProfesional = value
        End Set
    End Property
    Public Property obtUsuarioBD() As String
        Get
            Return usuarioBD
        End Get
        Set(value As String)
            usuarioBD = value
        End Set
    End Property

    Public Property obtContraseñaBD() As String
        Get
            Return contraseñaBD
        End Get
        Set(value As String)
            contraseñaBD = value
        End Set
    End Property

    Public Property obtRutBD() As String
        Get
            Return rutBD
        End Get
        Set(value As String)
            rutBD = value
        End Set
    End Property

    Public Property obtNombreBD() As String
        Get
            Return nombreBD
        End Get
        Set(value As String)
            nombreBD = value
        End Set
    End Property

    Public Property obtTipoBD() As String
        Get
            Return tipoBD
        End Get
        Set(value As String)
            tipoBD = value
        End Set
    End Property

    Public Property obtPrivilegioBD() As String
        Get
            Return privilegioBD
        End Get
        Set(value As String)
            privilegioBD = value
        End Set
    End Property

    Public Property obtCentroCostoBD() As String
        Get
            Return centroCostoBD
        End Get
        Set(value As String)
            centroCostoBD = value
        End Set
    End Property

    Public Property obtIpServidorBD() As String
        Get
            Return ipServidorBD
        End Get
        Set(value As String)
            ipServidorBD = value
        End Set
    End Property

    Public Property obtServidorBD() As String
        Get
            Return servidorBD
        End Get
        Set(value As String)
            servidorBD = value
        End Set
    End Property

    Public Property obtEstaVigenteBD() As String
        Get
            Return estaVigenteBD
        End Get
        Set(value As String)
            estaVigenteBD = value
        End Set
    End Property
End Class

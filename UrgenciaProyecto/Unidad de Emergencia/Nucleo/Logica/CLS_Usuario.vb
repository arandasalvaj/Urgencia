Public Class CLS_Usuario
    Private usuario As String
    Private contraseña As String
    Private rut As String
    Private nombre As String
    Private tipo As String
    Private privilegio As String
    Private centroCosto As String
    Private ipServidor As String
    Private servidor As String
    Private estaVigente As String
    Private tipoProfesional As String

    Public Sub New(usuarioBD As CLS_UsuarioBD)
        usuario = usuarioBD.obtUsuarioBD
        contraseña = usuarioBD.obtContraseñaBD
        rut = usuarioBD.obtRutBD
        nombre = usuarioBD.obtNombreBD
        tipo = usuarioBD.obtTipoBD
        privilegio = usuarioBD.obtPrivilegioBD
        centroCosto = usuarioBD.obtCentroCostoBD
        ipServidor = usuarioBD.obtIpServidorBD
        servidor = usuarioBD.obtServidorBD
        estaVigente = usuarioBD.obtEstaVigenteBD
        tipoProfesional = usuarioBD.obttipoProfesionalBD


    End Sub


    Public Property obttipoProfesional() As String
        Get
            Return tipoProfesional
        End Get
        Set(value As String)
            tipoProfesional = value
        End Set
    End Property
    Public Property obtUsuario() As String
        Get
            Return usuario
        End Get
        Set(value As String)
            usuario = value
        End Set
    End Property

    Public Property obtContraseña() As String
        Get
            Return contraseña
        End Get
        Set(value As String)
            contraseña = value
        End Set
    End Property

    Public Property obtRut() As String
        Get
            Return rut
        End Get
        Set(value As String)
            rut = value
        End Set
    End Property

    Public Property obtNombre() As String
        Get
            Return nombre
        End Get
        Set(value As String)
            nombre = value
        End Set
    End Property

    Public Property obtTipo() As String
        Get
            Return tipo
        End Get
        Set(value As String)
            tipo = value
        End Set
    End Property

    Public Property obtPrivilegio() As String
        Get
            Return privilegio
        End Get
        Set(value As String)
            privilegio = value
        End Set
    End Property

    Public Property obtCentroCosto() As String
        Get
            Return centroCosto
        End Get
        Set(value As String)
            centroCosto = value
        End Set
    End Property

    Public Property obtIpServidor() As String
        Get
            Return ipServidor
        End Get
        Set(value As String)
            ipServidor = value
        End Set
    End Property

    Public Property obtServidor() As String
        Get
            Return servidor
        End Get
        Set(value As String)
            servidor = value
        End Set
    End Property

    Public Property obtEstaVigente() As String
        Get
            Return estaVigente
        End Get
        Set(value As String)
            estaVigente = value
        End Set
    End Property
End Class

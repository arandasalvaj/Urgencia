Public Class CLS_UsuarioBD
    Private usuario_bd As String
    Private contraseña_bd As String
    Private servidor_bd As String
    Private baseDatos_bd As String
    Private _odbcConexion As String

    Public Sub New(ByVal Var_Usuario As String, ByVal Var_Contraseña As String, ByVal Var_Servidor As String, ByVal Var_BaseDatos As String, ByVal odbcConexion As String)
        usuario_bd = Var_Usuario
        contraseña_bd = Var_Contraseña
        servidor_bd = Var_Servidor
        baseDatos_bd = Var_BaseDatos
        _odbcConexion = odbcConexion
    End Sub

    Public Property baseDatosBD() As String
        Get
            baseDatosBD = baseDatos_bd
        End Get
        Set(ByVal Var_BaseDatos As String)
            baseDatos_bd = Var_BaseDatos
        End Set
    End Property

    Public Property usuarioBD() As String
        Get
            usuarioBD = usuario_bd
        End Get
        Set(ByVal Var_Usuario As String)
            usuario_bd = Var_Usuario
        End Set
    End Property

    Public Property contraseñaBD() As String
        Get
            contraseñaBD = contraseña_bd
        End Get
        Set(ByVal Var_Contraseña As String)
            contraseña_bd = Var_Contraseña
        End Set
    End Property
    Public Property servidorBD() As String
        Get
            servidorBD = servidor_bd
        End Get
        Set(ByVal Var_Servidor As String)
            servidor_bd = Var_Servidor
        End Set
    End Property
    Public Property odbcConexionBD() As String
        Get
            Return _odbcConexion
        End Get
        Set(ByVal value As String)
            _odbcConexion = value
        End Set
    End Property
End Class


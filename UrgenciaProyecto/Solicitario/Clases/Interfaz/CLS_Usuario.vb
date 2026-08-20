Public Class CLS_Usuario
    Property Permiso As String
#Region "variables" ' Se trabaja y comentan los property
    Private varUsuario As String
    Private varContraseña As String
    Private varServidor As String
    Private BaseDatos As String
    Private _odbcDeConexion As String
    Private _privilegio As String
    Private _rutUsuario As String
    Private _nombreServidor As String
    Private _esOnco As String
    Private _tipoProf As String
    Public odbc As String
    Public _letraGrande As Boolean
#End Region
#Region "Constructores"
    ''' <summary>
    ''' Nueva instancia de la clase
    ''' </summary>
    ''' <param name="Var_Usuario">Login de usuario</param>
    ''' <param name="Var_Contraseña">Contraseña del usuario</param>
    ''' <param name="Var_Servidor">Ip del Servidor</param>
    ''' <param name="Var_BaseDatos">Base de datos a conectar</param>
    ''' <param name="odbcDeConexion">Nombre del Servidor</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal Var_Usuario As String, ByVal Var_Contraseña As String, ByVal Var_Servidor As String, ByVal Var_BaseDatos As String, ByVal odbcDeConexion As String)
        varUsuario = Var_Usuario
        varContraseña = Var_Contraseña
        servidor = Var_Servidor
        BaseDatos = Var_BaseDatos
        _odbcDeConexion = odbcDeConexion
        'seleccionaNombreServidor()
        Me._nombreServidor = varServidor
    End Sub
    ''' <summary>
    ''' Instancia copia de la clase
    ''' </summary>
    ''' <param name="copia">Instancia a copiar</param>
    ''' <remarks></remarks>
    'Public Sub New(ByVal copia As CLS_Usuario)
    '    Me.varUsuario = copia.varUsuario
    '    Me.varContraseña = copia.varContraseña
    '    Me.varServidor = copia.varServidor
    '    Me.BaseDatos = copia.BaseDatos
    '    Me._odbcDeConexion = copia._odbcDeConexion
    '    Me._privilegio = copia._privilegio
    '    Me._rutUsuario = copia._rutUsuario
    '    Me._nombreServidor = copia._nombreServidor
    '    Me._esOnco = copia._esOnco
    '    Me._tipoProf = copia._tipoProf
    '    Me.odbc = copia.odbc
    '    Me._letraGrande = copia._letraGrande
    'End Sub
#End Region
    ReadOnly Property getnombreServidor() As String
        Get
            Return _nombreServidor
        End Get
    End Property

    Public Property Base_Datos() As String
        Get
            Base_Datos = BaseDatos
        End Get
        Set(ByVal Var_BaseDatos As String)
            BaseDatos = Var_BaseDatos
        End Set
    End Property
    Public Property usuario() As String
        Get
            usuario = varUsuario
        End Get
        Set(ByVal value As String)
            varUsuario = value
        End Set
    End Property
    Public Property contraseña() As String
        Get
            contraseña = varContraseña
        End Get
        Set(ByVal value As String)
            varContraseña = value
        End Set
    End Property

    Public Property servidor() As String
        Get
            servidor = varServidor
        End Get
        Set(ByVal value As String)
            varServidor = value
        End Set
    End Property
    Public Property odbcConexion() As String
        Get
            Return _odbcDeConexion
        End Get
        Set(ByVal value As String)
            _odbcDeConexion = value
        End Set
    End Property
    Public Property privilegio() As String
        Get
            Return _privilegio
        End Get
        Set(ByVal value As String)
            _privilegio = value
        End Set
    End Property
    Public Property rutUsuario() As String
        Get
            Return _rutUsuario
        End Get
        Set(ByVal value As String)
            _rutUsuario = value
        End Set
    End Property
    ''' <summary>
    ''' Instancia copia de la clase
    ''' </summary>
    ''' <param name="copia">Instancia a copiar</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal copia As CLS_Usuario)
        Me.varUsuario = copia.varUsuario
        Me.varContraseña = copia.varContraseña
        Me.varServidor = copia.varServidor
        Me.BaseDatos = copia.BaseDatos
        Me._odbcDeConexion = copia._odbcDeConexion
        Me._privilegio = copia._privilegio
        Me._rutUsuario = copia._rutUsuario
        Me._nombreServidor = copia._nombreServidor
        Me._esOnco = copia._esOnco
        Me._tipoProf = copia._tipoProf
        Me.odbc = copia.odbc
        Me._letraGrande = copia._letraGrande
    End Sub
    Public Sub seleccionaNombreServidor()
        Select Case varServidor
            Case "10.67.84.200"
                Me._nombreServidor = "SOCOMPA"
            Case "10.6.29.54"
                Me._nombreServidor = "DESARROLLO"
            Case "10.5.148.95"
                Me._nombreServidor = "10.5.148.95"
            Case "10.4.73.14"
                Me._nombreServidor = "10.4.73.14"

        End Select
    End Sub
End Class

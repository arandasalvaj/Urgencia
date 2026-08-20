Imports System.Data.SqlCLient

Public Class CLS_ConexionBD
    Private Usuario As String
    Private Password As String
    Private Servidor As String
    Private Conexion As SqlClient.SqlConnection
    Private DataReader As SqlClient.SqlDataReader
    Private Comando As SqlClient.SqlCommand
    Private Parametro As SqlClient.SqlParameter
    Private BaseDatos As String
    Private StringConexion As String
    Public Sub New()
        Conexion = New SqlClient.SqlConnection()
    End Sub
    Public Function Get_DataReader() As SqlClient.SqlDataReader
        Get_DataReader = DataReader
    End Function
    Public Function Get_Conexion() As SqlClient.SqlConnection
        Get_Conexion = Conexion
    End Function
    Public Sub Abrir_Conexion()
        Conectar_Sin_Datos()
    End Sub
    Public Sub Cerrar_Conexion()
        Conexion.Close()
    End Sub
    Public Sub Conectar_Sin_Datos()
        Try
            If Me.Conexion Is Nothing Then
                Conexion.ConnectionString = (StringConexion)
            End If

            Conexion.Open()

        Catch excepcion As Exception
            MessageBox.Show("Error de Conexion" + " " + excepcion.Message)
        End Try

    End Sub
    Public Function Conectar(ByVal Var_Usuario As String, ByVal VAR_Contraseña As String, ByVal Var_Servidor As String, ByVal VAR_BaseDatos As String) As Boolean
        Dim sDSN As String
        Dim sConnectU As String
        Dim sConnectP As String
        Dim sADOConnect As String

        Usuario = Var_Usuario
        Password = VAR_Contraseña
        Servidor = Var_Servidor
        BaseDatos = VAR_BaseDatos
        sDSN = "Server=tcp:" & Servidor & ";" '& Servidor & ";"
        'sDSN = "DSN=DESARROLLO" & ";"
        sConnectU = "UID=" & Usuario & ";"
        sConnectP = "PWD=" & Password & ";"
        sADOConnect = "Database=" & BaseDatos
        StringConexion = sDSN & sConnectU & sConnectP & sADOConnect
        Try
            'Conexion = New SqlClient.SqlConnection(sConnString)
            Me.Conexion.ConnectionString = (StringConexion)
            Me.Conexion.Open()
            Conectar = True
        Catch excepcion As Exception
            MessageBox.Show("Error de Conexion" + " " + excepcion.Message)
            Conectar = False
        End Try
    End Function
    Public Function CrearComando(ByVal Procedimiento As String) As SqlClient.SqlCommand

        Comando = New SqlClient.SqlCommand(Procedimiento, Conexion)
        Comando.CommandType = System.Data.CommandType.StoredProcedure
        CrearComando = Comando
    End Function

    Public Sub CrearParametro(ByVal Name As String, ByVal Value As Object, ByVal DataType As String, ByVal Size As String, ByVal Direction As String)
        Parametro = New SqlParameter()
        If DataType <> 19 And DataType <> 31 And DataType <> 32 Then
            Parametro.DbType = DataType
        End If

        Parametro.ParameterName = Name
        If DataType <> 19 And DataType <> 31 And DataType <> 32 Then
            Parametro.Size = Int(Size)
        End If
        Parametro.Direction = Direction
        Parametro.Value = RTrim(Value)

        Comando.Parameters.Add(Parametro)

    End Sub


End Class

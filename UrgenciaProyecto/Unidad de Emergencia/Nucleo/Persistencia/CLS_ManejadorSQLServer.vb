' Manejador de la conexión a una BD SQL Server. 
' @author Patricio Marín Tapia

Imports System.Data.SqlClient
Imports VB = Microsoft.VisualBasic
Public Class CLS_ManejadorSQLServer
    Private Usuario As String
    Private Password As String
    Private Servidor As String
    Private Conexion As SqlClient.SqlConnection
    Private DataReader As SqlClient.SqlDataReader
    Private Comando As SqlClient.SqlCommand
    Private Parametro As SqlClient.SqlParameter
    Private BaseDatos As String
    Private StringConexion As String
    Private ComboServidores As CLS_Combo

    'Constructor que inicializa los parametros de la configuracion de la conexion a la bd.
    Public Sub New(Var_Usuario As String, VAR_Contraseña As String, Var_Servidor As String)
        Usuario = Var_Usuario
        Password = VAR_Contraseña
        Servidor = Var_Servidor
        BaseDatos = "BD_ENTI_CORPORATIVA"
    End Sub
    ' Agrega esto dentro de CLS_ManejadorSQLServer
    Public Function Get_StringConexionCompleta() As String
        ' Usamos las variables privadas que ya existen en la clase
        Dim sDSN As String = "Server=tcp:" & Servidor & ";"
        Dim sConnectU As String = "UID=" & Usuario & ";"
        Dim sConnectP As String = "PWD=" & Password & ";" ' Aquí usamos la variable privada
        Dim sADOConnect As String = "Database=" & BaseDatos & ";"
        Dim sAplicationName As String = "Application Name=[Unidad de Emergencia - LOGS];"

        Return sDSN & sConnectU & sConnectP & sADOConnect & sAplicationName
    End Function
    Public Function Get_DataReader() As SqlClient.SqlDataReader
        Get_DataReader = DataReader
    End Function
    Public Function Get_Conexion() As SqlClient.SqlConnection
        Get_Conexion = Conexion
    End Function

    'Genera la conexion a la bd, saca por consola los datos de la conexion cuando esto se realice.
    '@return verdadero si la conexion es exitosa, falso en otro caso.
    Public Function Conectar(Var_Usuario As String, VAR_Contraseña As String, Var_Servidor As String) As Boolean

        Dim sDSN As String
        Dim sConnectU As String
        Dim sConnectP As String
        Dim sADOConnect As String
        Dim sAplicationName As String

        sDSN = "Server=tcp:" & Var_Servidor & ";"
        sConnectU = "UID=" & Usuario & ";"
        sConnectP = "PWD=" & Password & ";"
        sADOConnect = "Database=" & BaseDatos & ";"
        sAplicationName = "Application Name= [Unidad de Emergencia]"
        StringConexion = sDSN & sConnectU & sConnectP & sADOConnect & sAplicationName

        Try

            If Me.Conexion Is Nothing Then
                Me.Conexion = New SqlClient.SqlConnection
                Me.Conexion.ConnectionString = (StringConexion)
            End If

            Me.Conexion.Open()
            Conectar = True
        Catch excepcion As Exception
            MessageBox.Show("Error de Conexión : Revise su usuario y password")
            Conectar = False

        End Try
    End Function

    Public Sub Conectar_Sin_Datos()
        Try
            If Me.Conexion Is Nothing Then
                Me.Conexion = New SqlClient.SqlConnection
                Me.Conexion.ConnectionString = (StringConexion)
            End If

            Conexion.Open()

        Catch excepcion As Exception
            MessageBox.Show("Error de Conexión" + " " + excepcion.Message)
        End Try

    End Sub

    Public Function CrearComando(Procedimiento As String) As SqlClient.SqlCommand

        Comando = New SqlClient.SqlCommand(Procedimiento, Conexion)
        Comando.CommandType = System.Data.CommandType.StoredProcedure
        CrearComando = Comando
    End Function

    Public Sub CrearParametro(Name As String, Value As Object, DataType As String, Size As String, Direction As String)
        Parametro = New SqlParameter()
        If DataType <> 19 And DataType <> 31 Then
            Parametro.DbType = DataType
        End If

        Parametro.ParameterName = Name
        If DataType <> 19 And DataType <> 31 Then
            Parametro.Size = Int(Size)
        End If
        Parametro.Direction = Direction
        Parametro.Value = RTrim(Value)

        Comando.Parameters.Add(Parametro)
    End Sub

    Public Sub Abrir_Conexion()
        Conectar_Sin_Datos()
    End Sub

    'Cierra la conexion a la bd.
    Public Sub Cerrar_Conexion()
        Conexion.Close()
    End Sub
End Class

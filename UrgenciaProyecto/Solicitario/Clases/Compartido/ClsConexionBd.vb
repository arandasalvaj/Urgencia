Imports System.Data.SqlClient

Namespace Clases.Compartido
    Public Class ClsConexionBd
        Private _transaction As SqlTransaction
        Public Conectado as Boolean = False
        Public Property Usuario As String
        Public Property Password As String
        Public Property Servidor As String

        Private ReadOnly _conexion As SqlConnection
        Private _comando As SqlCommand
        Private _parametro As SqlParameter
        Private _baseDatos As String
        Private _stringConexion As String

        Public ReadOnly Property Transaccion()
            Get
                Return _transaction
            End Get
        End Property

        Public Sub New()
            _conexion = New SqlConnection()
        End Sub

        Public Sub New (ByVal bd As ClsConexionBd)
            _conexion = New SqlConnection()
            Conectar(bd.Usuario, bd.Password, bd.Servidor, "BD_ENTI_CORPORATIVA")
            _conexion.Close()
        End Sub

        Public Function Get_Conexion() As SqlConnection
            Get_Conexion = _conexion
        End Function
        Public Sub Abrir_Conexion()
            Conectar_Sin_Datos()
        End Sub

        Public Sub ComenzarTransaccion()
            _transaction = _conexion.BeginTransaction("trans")
        End Sub

        Public Sub Commit()
            _transaction.Commit()
        End Sub

        Public Sub Rollback()
            _transaction.Rollback()
        End Sub

        Public Sub Cerrar_Conexion()
            _conexion.Close()
        End Sub
        Public Sub Conectar_Sin_Datos()
            Try
                If _conexion Is Nothing Then
                    _conexion.ConnectionString = (_stringConexion)
                End If

                _conexion.Open()

            Catch excepcion As Exception
                MessageBox.Show("Error de Conexion" + " " + excepcion.Message)
            End Try

        End Sub
        Public Function Conectar(ByVal iUsuario As String, ByVal contrasenia As String, ByVal iServidor As String, ByVal baseDatos As String) As Boolean
            Dim sDsn As String
            Dim sConnectU As String
            Dim sConnectP As String
            Dim sAdoConnect As String

            Usuario = iUsuario
            Password = contrasenia

            If iServidor = "DESARROLLO\COLOSO" Then
                iServidor = "10.6.29.64\COLOSO"
            End If
            Servidor = iServidor
            _baseDatos = baseDatos
            sDsn = "Server=tcp:" & Servidor & ";" '& Servidor & ";"

            'sDSN = "DSN=DESARROLLO" & ";"
            sConnectU = "UID=" & Usuario & ";"
            sConnectP = "PWD=" & Password & ";"
            sAdoConnect = "Database=" & _baseDatos
            _stringConexion = sDsn & sConnectU & sConnectP & sAdoConnect
            Try
                'Conexion = New SqlClient.SqlConnection(sConnString)
                _conexion.ConnectionString = (_stringConexion)
                _conexion.Open()
                Conectado = True
                Conectar = True
            Catch excepcion As Exception
                'MessageBox.Show("Error de Conexion" + " " + excepcion.Message)
                Conectado = False
                Conectar = False
            End Try
        End Function
        Public Function CrearComando(ByVal procedimiento As String) As SqlCommand

            _comando = New SqlCommand(procedimiento, _conexion)
            _comando.CommandType = CommandType.StoredProcedure
            _comando.CommandTimeout = 0
            CrearComando = _comando
        End Function

        Public Sub CrearParametro(ByVal name As String, ByVal value As Object, ByVal dataType As String, ByVal size As String, ByVal direction As String)
            _parametro = New SqlParameter()
            If dataType <> 19 And dataType <> 31 And dataType <> 32 Then
                _parametro.DbType = dataType
            End If

            _parametro.ParameterName = name
            If dataType <> 19 And dataType <> 31 And dataType <> 32 Then
                _parametro.Size = Int(size)
            End If
            _parametro.Direction = direction
            _parametro.Value = RTrim(value)

            _comando.Parameters.Add(_parametro)

        End Sub
    End Class
End Namespace


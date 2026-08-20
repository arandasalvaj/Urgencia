Imports VB = Microsoft.VisualBasic
Imports System.Runtime.Serialization
Imports System.Net
Imports System.IO
Imports System.Object
Imports System.Web
Imports System.Web.HttpResponse
Imports System.Web.Script.Serialization
Imports System.Data
Imports System.Text
Imports System.Collections.Generic
'Imports Newtonsoft.Json


'**********************************************************************************************************
'*** AUTOR:     Rossana Gonzalez R.
'*** FECHA:     Martes 18 de Julio 2017                 
'*** PROPOSITO: Crear las conexiones necearias para consumir las API's disponibles proyecto NAISS MINSNAL
'*** REGRESA:   Json
'*** PARAMETROS: String que contiene el nombre del archivo a utilizar 
'*** CONSIDERACIONES: Framework 4.0
'*** REFERENCIAS : Se debe agregar System.Web.Extensions, System.Web.Services
'**********************************************************************************************************
'**********************************************************************************************************
'*** CODIGO DE EJEMPLO DE UTILIZACION DEL CLIENTE
'*** Dim usuario As CLS_Usuario = controlador.get_Usuario
'*** Dim miApli As CLS_Api = New CLS_Api("URG", usuario)
'*** miApli = New CLS_Api("URG", usuario)
'*** miApli.BasicoPorRut("15159954", "0")
'**********************************************************************************************************

Public Class CLS_Api
    '*** para la conexion
    Public conec As CLS_ManejadorSQLServer
    Private comando As SqlClient.SqlCommand
    Private reader As SqlClient.SqlDataReader
    Private _usuarioConexion As CLS_Usuario
    '*** propios de la clase
    Private _clienteID As String
    Private _clienteSecret As String
    Private _urlConexion As String
    Private _tokenAcceso As String
    Private _sistema As String
    Private _client_credentials As String


    Sub New(var_sistema As String, obj_usuarioConexion As CLS_Usuario)
        _sistema = var_sistema
        _usuarioConexion = obj_usuarioConexion

        '*** de inmediato obtenemos el token para las consultas
        obtTokenConexion()
    End Sub

    Public Function obtTokenConexion_ant() As String
        '*** metodo que retorna un token para realizar consultas a las API's 
        Try
            obtAccesosConexionBD(_sistema)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3
            Dim myReq As HttpWebRequest = WebRequest.Create(_urlConexion)
            Dim str_base64 As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(_clienteID + ":" + _clienteSecret))
            Dim grant_Type As String = "client_credentials"
            Dim postData As String = "grant_type=" & grant_Type & "&client_secret=" & _clienteSecret
            Dim data() As Byte = Encoding.ASCII.GetBytes(postData)

            myReq.Method = "POST"
            myReq.ContentType = "application/x-www-form-urlencoded"
            myReq.Headers.Add(HttpRequestHeader.Authorization, "Basic " & str_base64)
            myReq.ContentLength = data.Length
            Dim newStream As Stream = myReq.GetRequestStream()
            newStream.Write(data, 0, data.Length)
            newStream.Close()
            Dim myWebResponse As HttpWebResponse = myReq.GetResponse()
            Dim responseString = New StreamReader(myWebResponse.GetResponseStream()).ReadToEnd()
            Try
                Dim dict As Object = New JavaScriptSerializer().Deserialize(Of Object)(responseString)
                _tokenAcceso = dict("accessToken")
            Catch ex As Exception
            End Try


        Catch ex As Exception
            MsgBox(ex)
        End Try
        Return _tokenAcceso
    End Function
    Public Function obtTokenConexion() As String
        '*** metodo que retorna un token para realizar consultas a las API's 
        Try
            obtAccesosConexionBD(_sistema)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3
            Dim myReq As HttpWebRequest = WebRequest.Create(_urlConexion)
            Dim str_base64 As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(_clienteID + ":" + _clienteSecret))
            Dim grant_Type As String = "client_credentials"
            Dim postData As String = "grant_type=" & grant_Type & "&client_secret=" & _clienteSecret
            Dim data() As Byte = Encoding.ASCII.GetBytes(postData)

            myReq.Method = "POST"
            myReq.ContentType = "application/x-www-form-urlencoded"
            myReq.Headers.Add(HttpRequestHeader.Authorization, "Basic " & str_base64)
            myReq.ContentLength = data.Length
            Dim newStream As Stream = myReq.GetRequestStream()
            newStream.Write(data, 0, data.Length)
            newStream.Close()
            Dim myWebResponse As HttpWebResponse = myReq.GetResponse()
            Dim responseString = New StreamReader(myWebResponse.GetResponseStream()).ReadToEnd()
            Try
                Dim dict As Object = New JavaScriptSerializer().Deserialize(Of Object)(responseString)
                _tokenAcceso = dict("accessToken")
            Catch ex As Exception
            End Try


        Catch ex As Exception

        End Try
        Return _tokenAcceso
    End Function

    Public Sub BasicoPorRut(_varRut, _varDigito)
        '*** metodo que informacion del Paciente , busca por RUT 

        Try
            Dim url As String = obtAPIDisponibeBD(1)
            Dim nombre As String = ""
            Dim mySegundoReq As HttpWebRequest = WebRequest.Create(url & _varRut & "&dvPersona=" & _varDigito & "")
            mySegundoReq.Method = "GET"
            mySegundoReq.ContentType = "application/json"
            mySegundoReq.Headers.Add("Authorization", "Bearer " + _tokenAcceso)
            mySegundoReq.ContentLength = 0
            Dim SegmyWebResponse As WebResponse = mySegundoReq.GetResponse()
            Dim segresponseString = New StreamReader(SegmyWebResponse.GetResponseStream()).ReadToEnd()
            Try
                Dim misegdict As Object = New JavaScriptSerializer().Deserialize(Of Object)(segresponseString)
                Call insPersonaBD(misegdict)
            Catch ex As Exception
            End Try
        Catch ex As Exception

        End Try

    End Sub
    Private Sub insPersonaBD(persona As Object)
        '*** metodo que deserealiza un objeto para obtener la informacion que se guardara del paciente
        Dim idPersona, runPersona, dvPersona, validado, nombresPersona, primerApellidoPersona, segundoApellidoPersona, fechaNacimiento _
        , fechaDefuncion, codSexo, glosaSexo, codPaisOrigen, glosaPaisOrigen As String

        Try
            idPersona = persona("idPersona")
            runPersona = persona("runPersona")
            dvPersona = persona("dvPersona")
            validado = persona("validado")
            nombresPersona = persona("nombresPersona")
            primerApellidoPersona = persona("primerApellidoPersona")
            segundoApellidoPersona = persona("segundoApellidoPersona")
            fechaNacimiento = persona("fechaNacimiento")
            fechaDefuncion = persona("fechaDefuncion")
            codSexo = persona("codSexo")
            glosaSexo = persona("glosaSexo")
            codPaisOrigen = persona("codPaisOrigen")
            glosaPaisOrigen = persona("glosaPaisOrigen")




            If conectarUsuario() Then
                conec.Conectar_Sin_Datos()
                comando = conec.CrearComando("BD_APIMINSAL..APIM_insPacientePrueba")
                conec.CrearParametro("idPersona", idPersona, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("runPersona", runPersona, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("dvPersona", dvPersona, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("validado", validado, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("nombresPersona", nombresPersona, SqlDbType.VarChar, 50, ParameterDirection.Input)
                conec.CrearParametro("primerApellidoPersona", primerApellidoPersona, SqlDbType.VarChar, 50, ParameterDirection.Input)
                conec.CrearParametro("segundoApellidoPersona", segundoApellidoPersona, SqlDbType.VarChar, 50, ParameterDirection.Input)
                conec.CrearParametro("fechaNacimiento", fechaNacimiento, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("fechaDefuncion", fechaDefuncion, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("codSexo", codSexo, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("glosaSexo", glosaSexo, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("codPaisOrigen", codPaisOrigen, SqlDbType.VarChar, 10, ParameterDirection.Input)
                conec.CrearParametro("glosaPaisOrigen", glosaPaisOrigen, SqlDbType.VarChar, 50, ParameterDirection.Input)
                Try
                    reader = comando.ExecuteReader
                    While reader.Read
                        _clienteID = reader("APIM_ClienteId")
                        _clienteSecret = reader("APIM_ClienteSecret")
                        _urlConexion = reader("APIM_Url")
                    End While
                    conec.Cerrar_Conexion()
                Catch ex As Exception
                    conec.Cerrar_Conexion()
                    MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End Try
            End If
        Catch ex As Exception

        End Try


    End Sub
    Private Sub obtAccesosConexionBD(_sistema As String)
        '*** metodo que obtiene lac credenciales accedo guardadas a nivel de Base de Datos para el consumo de las API's

        Try
            If conectarUsuario() Then
                conec.Conectar_Sin_Datos()
                comando = conec.CrearComando("BD_APIMINSAL..APIM_obtCredencialesAcceso")
                conec.CrearParametro("APIM_Sistema", _sistema, SqlDbType.VarChar, 10, ParameterDirection.Input)
                Try
                    reader = comando.ExecuteReader
                    While reader.Read
                        _clienteID = reader("APIM_ClienteId")
                        _clienteSecret = reader("APIM_ClienteSecret")
                        _urlConexion = reader("APIM_Url")
                        _client_credentials = reader("API_ClienteNombreMinsal")
                    End While
                    conec.Cerrar_Conexion()
                Catch ex As Exception
                    conec.Cerrar_Conexion()
                    MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End Try
            End If
        Catch ex As Exception

        End Try


    End Sub
    Private Function obtAPIDisponibeBD(_codigo As String) As String
        '*** metodo que obtiene la url de la Api a consumir con el codigo que la identifica en la Base de datos
        Dim URl As String = ""
        Try
            If conectarUsuario() Then
                conec.Conectar_Sin_Datos()
                comando = conec.CrearComando("BD_APIMINSAL..APIM_obtApiDisponiblePorCodigo")
                conec.CrearParametro("APIM_IdApi", _codigo, SqlDbType.VarChar, 10, ParameterDirection.Input)
                Try
                    reader = comando.ExecuteReader
                    While reader.Read
                        URl = reader("APIM_Url")
                    End While
                    conec.Cerrar_Conexion()
                Catch ex As Exception
                    conec.Cerrar_Conexion()
                    MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End Try
            End If

        Catch ex As Exception

        End Try
        Return URl
    End Function
    Public Property tokenAcceso() As String
        Get
            Return _tokenAcceso
        End Get
        Set(value As String)
            _tokenAcceso = value
        End Set
    End Property

    Public Property clienteID() As String
        Get
            Return _clienteID
        End Get
        Set(value As String)
            _clienteID = value
        End Set
    End Property

    Public Property clienteSecret() As String
        Get
            Return _clienteSecret
        End Get
        Set(value As String)
            _clienteSecret = value
        End Set
    End Property
    Public Function conectarUsuario() As Boolean

        Dim valida As Boolean
        conec = New CLS_ManejadorSQLServer(_usuarioConexion.obtUsuario, _usuarioConexion.obtContraseña, _usuarioConexion.obtIpServidor)
        valida = conec.Conectar(_usuarioConexion.obtUsuario, _usuarioConexion.obtContraseña, _usuarioConexion.obtIpServidor)
        If valida = True Then
            conectarUsuario = True
        Else
            conectarUsuario = False
        End If
        conec.Cerrar_Conexion()
    End Function
End Class

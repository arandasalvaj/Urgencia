Option Strict Off
Option Explicit On

Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports Solicitario.Clases_Generales
Imports Solicitario.Clases.Farmacia
Imports Solicitario.Clases
Public Class CLS_Persistencia
#Region "login" ' Utilizado para la conexión con base de datos
    ''' <summary>
    ''' Servidores disponibles para conexión de Siclope
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _servidores As New Dictionary(Of String, String)
    ''' <summary>
    ''' Devuelve el listado de _servidores, K: Nombre del Servidor; V: Ip Servidor
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetListadoServidores() As Dictionary(Of String, String)
        Return Me._servidores
    End Function
#End Region


    Public conec As CLS_ConexionBD
    Public UsuarioBD As CLS_UsuarioBD
    Protected comando As SqlClient.SqlCommand
    Protected reader As SqlClient.SqlDataReader
    Private paciente_bd As CLS_PacienteBD
    Private pabellon_bd As CLS_PabellonBD
    Private antecedentesClinicos_bd As CLS_AntecedenteClinicosBD
    Private servicios_bd As CLS_ServicioBD
    Private tiempo_bd As CLS_TiempoBD
    Private tipoServ_bd As CLS_ServicioBD
    Private profesionalHCE_bd As CLS_ProfesionalBD
    Private profesionaHCE As CLS_Profesional
    Private combo As ClsCombo
    Private _codDiagnostico As CLS_ClasificaDiagnostico
    Private _codDiagnosticoBD As CLS_ClasificaDiagnosticoBD
    Private _diagnosticoBD As CLS_DiagnosticoBD
    Private _combo_BD As ClsCombo
    Private _solicitudPabellonBD As CLS_SolicitudPabellonBD


    Public Sub New()
        _servidores = New Dictionary(Of String, String)

        _servidores.Add("HRA", "10.67.84.200")
        _servidores.Add("HRA_NEW", "10.6.29.54")
        _servidores.Add("CALAMA", "10.5.148.95")
        _servidores.Add("CAN", "10.4.73.14")
        _servidores.Add("PRAIS_CAL", "10.8.87.243")
        _servidores.Add("PRAIS_ANT", "10.8.87.242")
        _servidores.Add("TOCOPILLA", "10.5.52.202")
        _servidores.Add("RESPALDO BD", "10.6.51.56")
        _servidores.Add("DESARROLLO", "10.6.29.54")
        _servidores.Add("DES CALAMA", "10.8.87.246")
        _servidores.Add("DESARROLLOCAN", "10.4.73.12")
        _servidores.Add("INFORMATICA", "10.67.84.214")

        conec = New CLS_ConexionBD
    End Sub

    Public Sub Crear_Usuario_Conectado(ByVal Var_Usuario As String, ByVal Var_Contraseña As String, ByVal Var_Servidor As String, ByVal Var_BaseDatos As String, ByVal Var_Odbc As String)
        UsuarioBD = New CLS_UsuarioBD(Var_Usuario, Var_Contraseña, Var_Servidor, Var_BaseDatos, Var_Odbc)
    End Sub
    Public Function Obtener_Usuario(ByVal Usuario As CLS_Usuario) As CLS_UsuarioBD
        Dim preguntaConexion As Boolean
        Crear_Usuario_Conectado(Usuario.usuario, Usuario.contraseña, Usuario.servidor, Usuario.Base_Datos, Usuario.odbcConexion)
        preguntaConexion = conec.Conectar(UsuarioBD.usuarioBD, UsuarioBD.contraseñaBD, UsuarioBD.servidorBD, UsuarioBD.baseDatosBD)
        conec.Cerrar_Conexion()
        If preguntaConexion = True Then
            Obtener_Usuario = UsuarioBD
        Else
            Obtener_Usuario = Nothing
        End If
    End Function
    'verifica rut y retorna el numero de paciente
    Public Function Verificar_Rut(ByVal rutPaciente As String) As Double
        If Validar_Rut(rutPaciente) Then
            Verificar_Rut = obtNumeroPaciente(rutPaciente)
        Else
            Verificar_Rut = 0
        End If
    End Function
    Public Function Validar_Rut(ByVal rut As String) As Boolean
        On Error GoTo fin

        Dim p, pos, X, dig, suma, digito As Integer
        Dim Id, valor, digi As String
        Dim xxx As Boolean

        xxx = False

        suma = 0
        p = 2
        pos = 0
        Id = " "
        dig = 0
        pos = InStr(1, rut, "-", 1) + 1
        X = Len(rut) - 2
        Id = Mid(rut, pos, 1)

        If (Id = "K") Or (Id = "k") Then
            dig = 10
        Else
            If (Id = "0") Then
                dig = 11
            Else
                dig = Val(Id)
            End If
        End If

        Do While (X <> 0)
            digi = Mid(rut, X, 1)     'conteo de los números de la parte entera del rut
            X = X - 1

            If digi <> "." Then
                suma = suma + (Val(digi) * p)

                If p = 7 Then
                    p = 2
                Else
                    p = p + 1
                End If
            End If
        Loop

        digito = 11 - (suma Mod 11)

        If (digito = dig) Then
            Validar_Rut = True
            xxx = True
        Else
            Validar_Rut = False
            xxx = True
        End If

fin:
        If (Not xxx) Then Validar_Rut = False

    End Function

    Public Function ContarSobrecupo(rutProfesional As String, servicio As String, fecha As String) As String
        Dim retorno As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..HCE_CuentaSobreCupos")
        conec.CrearParametro("rutProfesional", rutProfesional, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("servicio", servicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("fecha", fecha, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then retorno = CInt(reader("Contador")).ToString()
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Public Function llenarCombo(ByVal Var_Tipo As ClsCombo.Tipocombo) As List(Of ClsCombo)
        Dim Procedimiento As String = ClsCombo.IntepretarTipo(Var_Tipo)
        llenarCombo = New List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(Procedimiento)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                _combo_BD = New ClsCombo(CStr(reader("TAB_Codigo")), reader("TAB_Descripcion"), Var_Tipo)
                llenarCombo.Add(_combo_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarCombo
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function getEspec_Derivador(ByVal codDerivador) As List(Of ClsCombo)

        Dim datos = New List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_GetServicio")
        'comando = conec.CrearComando("BD_ENTI_CORPORATIVA..SIC_GetEspecialidadesForaneas")
        comando.Parameters.Add(New SqlParameter("SER_DER_Codigo", codDerivador))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                _combo_BD = New ClsCombo(CStr(reader("TAB_Codigo")), reader("TAB_Descripcion"))
                datos.Add(_combo_BD)
            End While
            conec.Cerrar_Conexion()
            Return datos
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function

    'metodo que entrega el numero del paciente dado su rut
    Public Function obtNumeroPaciente(ByRef rutPaciente As String) As Double
        Dim retorno As Double
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarRut")
        conec.CrearParametro("PAC_PAC_Rut", rutPaciente, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then retorno = CDbl(reader("PAC_PAC_Numero"))
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Friend Function GetMaximoCantDias(servicio As String) As Integer
        Dim retorno As Integer = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_FAR_GetMaximoDias")
        comando.Parameters.Add(New SqlParameter("@codigoServicio", servicio))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function verificarIngcomite_Rut(ByRef rutPaciente As String) As Double
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_BuscarPacienteComite")
        conec.CrearParametro("PAC_PAC_Rut", rutPaciente, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then verificarIngcomite_Rut = CDbl(reader("PAC_PAC_Numero"))
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function



    Public Function verificarIngcomite_Ficha(ByRef ficha As String) As Double
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_BuscarPacienteComiteFicha")
        conec.CrearParametro("PAC_CAR_NumerFicha", ficha, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then verificarIngcomite_Ficha = CDbl(reader("PAC_PAC_Numero"))
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function
    Public Function BuscarDescripcion(ByVal Var_Tipo As ClsCombo.Tipocombo, ByVal Var_Clave As String) As String
        Dim Procedimiento As String = ClsCombo.ObtenerDescripcion(Var_Tipo)
        BuscarDescripcion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(Procedimiento)
        conec.CrearParametro("Clave", Trim(Var_Clave), SqlDbType.VarChar, 12, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                BuscarDescripcion = reader("Descripcion")
            End While
            conec.Cerrar_Conexion()
            Return BuscarDescripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function getNumeroPacientexFicha(ByVal numeroFicha As Double) As Double
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarFicha")
        conec.CrearParametro("PAC_CAR_NumerFicha", numeroFicha, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                getNumeroPacientexFicha = CDbl(reader("PAC_PAC_Numero"))
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Public Function buscarDatosPaciente(ByVal numPaciente As Double) As CLS_PacienteBD
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarDPaciente_V2")
        conec.CrearParametro("PAC_Numero", numPaciente, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                paciente_bd = New CLS_PacienteBD(reader)
            Else
                paciente_bd = Nothing
            End If
            conec.Cerrar_Conexion()
            Return paciente_bd
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Sub buscarDatosAnexosPaciente(ByVal numPaciente As Double, ByVal _CLS_PacienteBD As CLS_PacienteBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarDPaciente4")
        conec.CrearParametro("PAC_Numero", numPaciente, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                _CLS_PacienteBD.getNombreRegionBD = reader("GlsRegion")
                _CLS_PacienteBD.getNombreComunaBD = reader("GlsComuna")
                _CLS_PacienteBD.getNombreCiudadBD = reader("GlsCiudad")
                Try
                    _CLS_PacienteBD.muerto = reader("muerto")
                Catch ex As Exception
                    _CLS_PacienteBD.muerto = 0
                End Try
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getFotoPaciente(ByVal numPaciente As Double) As Image
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarImagenB")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numPaciente))

        Try
            Dim result As Object = comando.ExecuteScalar
            Dim bm As Bitmap = Nothing
            Dim ms As New MemoryStream(CType(result, Byte()))
            conec.Cerrar_Conexion()
            Return New Bitmap(ms)

        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Sub grabarFotoPaciente(ByVal numPaciente As Double, ByVal BytesOriginal() As Byte)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_GuardarImagen")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numPaciente))
        comando.Parameters.Add(New SqlParameter("Imagen", BytesOriginal))
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Function getTiempo() As CLS_TiempoBD
        tiempo_bd = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..FechaActual")
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                tiempo_bd = New CLS_TiempoBD(reader)
            End If
            conec.Cerrar_Conexion()
            Return tiempo_bd
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getPrivilegionUsuario(ByVal _sistema As String, ByVal _usuarioInterface As CLS_Usuario) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_PrivilegioUsuario")
        comando.Parameters.Add(New SqlParameter("Sistema", _sistema))

        comando.Parameters.Add(New SqlParameter("Usuario", _usuarioInterface.usuario))
        Dim privilegio As String = "00"
        Dim _rutProfesional As String = ""
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                privilegio = reader("TAB_ID_Privilegio")
                _rutProfesional = reader("Segu_Usr_RUT")
            End If
            conec.Cerrar_Conexion()
            _usuarioInterface.rutUsuario = _rutProfesional '"13217903-4" 
            _usuarioInterface.privilegio = privilegio
            conec.Cerrar_Conexion()
            Return privilegio
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "00"
        End Try
    End Function

    Friend Function GetDetalleSolicitudPabellon(ide As Integer) As Dictionary(Of Integer, String)
        Dim retorno As New Dictionary(Of Integer, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetDetallePabellonSolicitado")
        comando.Parameters.Add(New SqlParameter("@pabSolId", ide))

        Try
            reader = comando.ExecuteReader
            Dim i As Integer = 0
            While reader.Read
                Try
                    While True
                        retorno.Add(i, If(IsDBNull(reader(i)), "", reader(i)))
                        i = i + 1
                    End While
                Catch ex As IndexOutOfRangeException

                End Try
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getNombreEstablecimiento() As String
        Dim NombreEstablecimiento As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_GetNombreHospitalSiclope")
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                NombreEstablecimiento = reader("NombreHospital")
            End If
            conec.Cerrar_Conexion()
            Return NombreEstablecimiento
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function getUsuarioEsOnco(ByVal rutUsuario As String) As Boolean
        Dim result As String = "NO"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_EsProfesionalCoa")
        comando.Parameters.Add(New SqlParameter("rutProfesional", rutUsuario))
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                result = reader("result")
            End If
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        Return result = "SI"

    End Function

    Public Function getTipoProfUsuario(ByVal rutUsuario As String) As String
        Dim result As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetTipoProfesional")
        comando.Parameters.Add(New SqlParameter("rutProfesional", rutUsuario))
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                result = reader("SER_PRO_Tipo")
            End If
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        Return result
    End Function



    Public Function getSolicitudPabellonDelPaciente(ByVal _numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellonBD
        _solicitudPabellonBD = Nothing

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Pabellon_Sel")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", var_codigoEspecialidad))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", var_rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_fechaCitacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                _solicitudPabellonBD = New CLS_SolicitudPabellonBD(reader)

            End While
            conec.Cerrar_Conexion()
            Return _solicitudPabellonBD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getSolicitudPabellonDelPacienteAmbulatoria(
            ByVal _numeroPaciente As Double,
            ByVal var_codigoEspecialidad As String,
            ByVal var_rutProfesional As String,
            ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellonBD
        _solicitudPabellonBD = Nothing

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Pabellon_Sel")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", var_codigoEspecialidad))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", var_rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_fechaCitacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                _solicitudPabellonBD = New CLS_SolicitudPabellonBD(reader)

            End While
            conec.Cerrar_Conexion()
            Return _solicitudPabellonBD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getSolicitudPabellonDelPacienteCerrada(
            ByVal _numeroPaciente As Double,
            ByVal estadia As Double) As List(Of CLS_SolicitudPabellonBD)
        Dim retorno As New List(Of CLS_SolicitudPabellonBD)

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetSolicitudPabellonHospitalizado")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_Estadia", estadia))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New CLS_SolicitudPabellonBD(reader))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function



    Public Function getPabellonDelPaciente(ByVal _tipoAmbiente As String, ByVal _numFicha As Double, ByVal numPaciente As Double) As List(Of CLS_PabellonBD)
        conec.Conectar_Sin_Datos()
        pabellon_bd = Nothing
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..MM_PAB_IntxPac")
        comando.Parameters.Add(New SqlParameter("tipo_ambiente", _tipoAmbiente))
        comando.Parameters.Add(New SqlParameter("PAC_CAR_NumerFicha", _numFicha))
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numPaciente))

        Dim lista As New List(Of CLS_PabellonBD)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                pabellon_bd = New CLS_PabellonBD(reader)
                lista.Add(pabellon_bd)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function getAntecedenteClinicosDelPaciente(ByVal numPaciente As Double) As CLS_AntecedenteClinicosBD
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarAntClin")
        comando.Parameters.Add(New SqlParameter("NoPac", numPaciente))
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                antecedentesClinicos_bd = New CLS_AntecedenteClinicosBD(reader)
            Else
                antecedentesClinicos_bd = Nothing
            End If
            conec.Cerrar_Conexion()
            Return antecedentesClinicos_bd
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Sub setAntecedentesClinicos(ByVal _numeroPaciente As Double, ByVal _grupoSanguineo As String, ByVal _factorRH As String, ByVal _factorDU As String, ByVal _esAlergico As String, ByVal _observacion As String, ByVal _esHIV As String,
                                       ByVal _esEmbarazada As String, ByVal _esDiabetico As String, ByVal _esHipertenso As String, ByVal _esEpileptico As String, ByVal _esEsquizofrenico As String, ByVal _esDialisis As String,
                                       ByVal _esHemofilico As String, ByVal _esOncoInf As String, ByVal _fiebre As String, ByVal _anticoagulante As String, ByVal _identifica As String, ByVal _descAlergia As String,
                                       ByVal _MedicRegular As String, ByVal _descMedRegular As String, ByVal _histCirugia As String, ByVal esPacienteMedioambiental As Boolean?)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_ActualizarAntecedentesClinicos")
        comando.Parameters.Add(New SqlParameter("NoPac", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("GSang", _grupoSanguineo))
        comando.Parameters.Add(New SqlParameter("FactRH", _factorRH))
        comando.Parameters.Add(New SqlParameter("FactDU", _factorDU))
        comando.Parameters.Add(New SqlParameter("Alerg", _esAlergico))
        comando.Parameters.Add(New SqlParameter("Observacion", _observacion))
        comando.Parameters.Add(New SqlParameter("HIV", _esHIV))
        comando.Parameters.Add(New SqlParameter("Embarazada", _esEmbarazada))
        comando.Parameters.Add(New SqlParameter("Diabetico", _esDiabetico))
        comando.Parameters.Add(New SqlParameter("Hipertenso", _esHipertenso))
        comando.Parameters.Add(New SqlParameter("Epileptico", _esEpileptico))
        comando.Parameters.Add(New SqlParameter("Dialisis", _esDialisis))
        comando.Parameters.Add(New SqlParameter("Hemofilico", _esHemofilico))
        comando.Parameters.Add(New SqlParameter("OncoInfantil", _esOncoInf))
        comando.Parameters.Add(New SqlParameter("Esquizofrenico", _esEsquizofrenico))
        comando.Parameters.Add(New SqlParameter("Fiebre", _fiebre))
        comando.Parameters.Add(New SqlParameter("Anticoagulante", _anticoagulante))
        comando.Parameters.Add(New SqlParameter("Identifica", _identifica))
        If esPacienteMedioambiental IsNot Nothing Then
            comando.Parameters.Add(New SqlParameter("pacienteMedioambiental", esPacienteMedioambiental))
        Else
            comando.Parameters.Add(New SqlParameter("pacienteMedioambiental", 0))
        End If
        comando.Parameters.Add(New SqlParameter("DesAlergia", _descAlergia))
        comando.Parameters.Add(New SqlParameter("MedicRegular", _MedicRegular))
        comando.Parameters.Add(New SqlParameter("DesMedicRegular", _descMedRegular))
        comando.Parameters.Add(New SqlParameter("HistCirugia", _histCirugia))


        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getNombreProcedimiento(ByVal _numeroFormulario As String, ByVal _tipoFormulario As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_TraeProcedimientos")
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", _numeroFormulario))
        comando.Parameters.Add(New SqlParameter("TAB_TipoFormuCodigo", _tipoFormulario))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                getNombreProcedimiento = reader("Procedimientos")
            Else
                getNombreProcedimiento = ""
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Public Function getAlergia(ByVal _numPaciente As Double) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..RECAUD_BuscaAlergia")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", _numPaciente))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                getAlergia = reader("Definicion")
            Else
                getAlergia = ""
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

            Return Nothing
        End Try
    End Function
    Public Function getFuncionarioRecaudacion(ByVal _loginUsuarioRecaudacion As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..RECAUD_TraeUsuar")
        comando.Parameters.Add(New SqlParameter("RCA_CodigUsuar", _loginUsuarioRecaudacion))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                getFuncionarioRecaudacion = reader("NombreUsuario")
            Else
                getFuncionarioRecaudacion = ""
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function getServicioDelProfesional(ByVal _ambito As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String) As List(Of CLS_ServicioBD)
        servicios_bd = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_ServxProf")
        comando.Parameters.Add(New SqlParameter("AUX_Ambito", _ambito))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("NOM_Fecha", _fechaCitac))


        Dim lista As New List(Of CLS_ServicioBD)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                servicios_bd = New CLS_ServicioBD(reader)
                lista.Add(servicios_bd)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function getServicioDelProfesional(ByVal _rutProfesional As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_CargaEspPorPro")
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("SER_Codigo")), reader("SER_Descripcio"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function getServicios() As List(Of CLS_ServicioBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..HCE_CargaEspecialidades")
        Dim lista As New List(Of CLS_ServicioBD)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                tipoServ_bd = New CLS_ServicioBD(reader)
                lista.Add(tipoServ_bd)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function GetTipoProfComite() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CoaGetTipoIntegrante")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("HCE_IdTipo")), reader("HCE_DescripcionTipo"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function getDiagnosticoAsociado(ByVal numPaciente As Double, ByVal rutProfesional As String, ByVal codEspecialidad As String) As CLS_DiagnosticoBD
        conec.Conectar_Sin_Datos()
        _diagnosticoBD = Nothing
        comando = conec.CrearComando("BD_HCE..PRO_HCE_BuscarDiagnosticoAsociado")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numPaciente))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", rutProfesional))
        comando.Parameters.Add(New SqlParameter("SER_SER_Codigo", codEspecialidad))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                _diagnosticoBD = New CLS_DiagnosticoBD(reader)
                _diagnosticoBD.getDes_diagnos = reader("HCE_Descrip")
            End If
            conec.Cerrar_Conexion()
            Return _diagnosticoBD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    ''' <summary>
    ''' graba los datos de HCE
    ''' </summary>
    ''' <param name="_idHce">correlativo</param>
    ''' <param name="_periodo">año</param>
    ''' <param name="_anamnesis"></param>
    ''' <param name="_examenFisico"></param>
    ''' <param name="_diagnostico"></param>
    ''' <param name="_tratamiento"></param>
    ''' <remarks></remarks>
    Public Sub setHistorialFicha(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _anamnesis As String, ByVal _examenFisico As String,
    ByVal _diagnostico As String, ByVal _tratamiento As String, ByVal _tipoHce As String, ByVal _tpoEstimadoNSecuandario As String, ByVal _fechaControlInd As String,
    ByVal _obsAps As String, ByVal _DetalleRayo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_HistorialFicha_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_IdHce", _idHce))
        comando.Parameters.Add(New SqlParameter("HCE_Periodo", _periodo))
        comando.Parameters.Add(New SqlParameter("HCE_Anamnesis", _anamnesis))
        comando.Parameters.Add(New SqlParameter("HCE_ExamenFisico", _examenFisico))
        comando.Parameters.Add(New SqlParameter("HCE_Diagnostico", _diagnostico))
        comando.Parameters.Add(New SqlParameter("HCE_Tratamiento", _tratamiento))
        comando.Parameters.Add(New SqlParameter("HCE_TipoHce", _tipoHce))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Control_Indicado", _fechaControlInd))
        comando.Parameters.Add(New SqlParameter("HCE_Tiempo_Nivel_Secundario", _tpoEstimadoNSecuandario))
        comando.Parameters.Add(New SqlParameter("HCE_Observacion_APS", _obsAps))
        comando.Parameters.Add(New SqlParameter("HCE_DetalleRayo", _DetalleRayo))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ''' <summary>
    ''' graba los datos de la Evolucion Clinica
    ''' </summary>
    ''' <param name="_idHce">id</param>
    ''' <param name="_periodo">periodo</param>
    ''' <param name="_tipoHce">tipo H o E</param>
    ''' <param name="_evolucion">descripcion</param>
    ''' <param name="_fechaEvolucion">fecha</param>
    ''' <remarks></remarks>
    Public Sub setEvolucionClinica(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _tipoHce As String, ByVal _evolucion As String, ByVal _fechaEvolucion As Date)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Evolucion_Clinica_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_IdHce", _idHce))
        comando.Parameters.Add(New SqlParameter("HCE_Periodo", _periodo))
        comando.Parameters.Add(New SqlParameter("HCE_TipoHce", _tipoHce))
        comando.Parameters.Add(New SqlParameter("HCE_Evolucion", _evolucion))
        comando.Parameters.Add(New SqlParameter("HCE_FechaEvolucion", _fechaEvolucion))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ''' <summary>
    ''' graba los datos de la evolucion
    ''' </summary>
    ''' <param name="_idHce"></param>
    ''' <param name="_periodo"></param>
    ''' <param name="_tipoHce"></param>
    ''' <param name="_numPaciente"></param>
    ''' <param name="_numeroEstadia"></param>
    ''' <param name="_codigoCamaActual"></param>
    ''' <param name="_codigoServicioActual"></param>
    ''' <remarks></remarks>
    Public Sub setEvolucion(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _tipoHce As String, ByVal _numPaciente As Double, ByVal _numeroEstadia As Double,
                            ByVal _codigoCamaActual As String, ByVal _codigoServicioActual As String, ByVal _rutProfesional As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Evolucion_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_IdHce", _idHce))
        comando.Parameters.Add(New SqlParameter("HCE_Periodo", _periodo))
        comando.Parameters.Add(New SqlParameter("HCE_TipoHce", _tipoHce))
        comando.Parameters.Add(New SqlParameter("HCE_NumerPacie", _numPaciente))
        comando.Parameters.Add(New SqlParameter("ATC_EST_Numero", _numeroEstadia))
        comando.Parameters.Add(New SqlParameter("ATC_EST_CamaActua", _codigoCamaActual))
        comando.Parameters.Add(New SqlParameter("ATC_EST_ServiActua", _codigoServicioActual))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Se Actualiza la pertinencia del paciente, el alta, y si es auge en tabla AFC_DetNomina
    ''' </summary>
    ''' <param name="_codigoServicio">Codigo Del Servicio</param>
    ''' <param name="_rutProfesional">Rut del Profesional</param>
    ''' <param name="_fechaCitac">Fecha De Citacion</param>
    ''' <param name="_numeroPaciente">Numero Interno del Paciente</param>
    ''' <param name="_pertinente">Pertinencia de la Consulta</param>
    ''' <param name="_alta">Alta medica de la consulta</param>
    ''' <param name="_auge">caso Auge</param>
    ''' <remarks></remarks>
    Public Sub setPertinenciaAltaAugePaciente(ByVal _codigoServicio As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String,
                                              ByVal _numeroPaciente As Double, ByVal _pertinente As String, ByVal _pertinenteTiempo As String, ByVal _alta As String, ByVal _auge As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_AFC_DetNomina_Estados_Upd")
        comando.Parameters.Add(New SqlParameter("NOM_Fecha_Nomina", _fechaCitac))
        comando.Parameters.Add(New SqlParameter("NOM_CodigProfe", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("NOM_CodigServi", _codigoServicio))
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("NOM_Pertinente", _pertinente))
        comando.Parameters.Add(New SqlParameter("NOM_PertinenteTiempo", _pertinenteTiempo))
        comando.Parameters.Add(New SqlParameter("NOM_Alta", _alta))
        comando.Parameters.Add(New SqlParameter("NOM_Auge", _auge))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Obtiene si el paciente tiene registro de pertinencia
    ''' </summary>
    ''' <param name="_codigoServicio">codigo de Servicio</param>
    ''' <param name="_rutProfesional">rut del profesional</param>
    ''' <param name="_fechaCitac">fecha de citacion</param>
    ''' <param name="_numeroPaciente">Numero Interno del Paciente</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getPertinencia(ByVal _codigoServicio As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String,
                                              ByVal _numeroPaciente As Double) As List(Of String)
        Dim _pertinente As String = ""
        Dim _pertinenteTiempo As String = ""
        Dim Lista As New List(Of String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_AFC_DetNomina_Pertinencia_Sel")
        comando.Parameters.Add(New SqlParameter("NOM_Fecha_Nomina", _fechaCitac))
        comando.Parameters.Add(New SqlParameter("NOM_CodigProfe", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("NOM_CodigServi", _codigoServicio))
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", _numeroPaciente))
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                _pertinente = Trim(reader("NOM_Pertinente")).ToString
                _pertinenteTiempo = Trim(reader("NOM_PertinenteTiempo")).ToString
                Lista.Insert(0, _pertinente)
                Lista.Insert(1, _pertinenteTiempo)

            End If
            conec.Cerrar_Conexion()
            If Lista.Count > 0 Then
                Return Lista
            Else
                Lista = Nothing
                Return Lista
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Actualiza los datos de HCE
    ''' </summary>
    ''' <param name="_idHce">correlativo</param>
    ''' <param name="_periodo">año</param>
    ''' <param name="_anamnesis"></param>
    ''' <param name="_examenFisico"></param>
    ''' <param name="_diagnostico"></param>
    ''' <param name="_tratamiento"></param>
    ''' <remarks></remarks>
    Public Sub updHistorialFicha(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _anamnesis As String, ByVal _examenFisico As String,
    ByVal _diagnostico As String, ByVal _tratamiento As String, ByVal _tipoHce As String, ByVal _tpoEstimadoNSecuandario As String, ByVal _fechaControlInd As String,
    ByVal _obsAPS As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_HistorialFicha_Upd") ' AGREGAR A PROCEDURE HCE_Observacion_APS
        comando.Parameters.Add(New SqlParameter("HCE_IdHce", _idHce))
        comando.Parameters.Add(New SqlParameter("HCE_Periodo", _periodo))
        comando.Parameters.Add(New SqlParameter("HCE_Anamnesis", _anamnesis))
        comando.Parameters.Add(New SqlParameter("HCE_ExamenFisico", _examenFisico))
        comando.Parameters.Add(New SqlParameter("HCE_Diagnostico", _diagnostico))
        comando.Parameters.Add(New SqlParameter("HCE_Tratamiento", _tratamiento))
        comando.Parameters.Add(New SqlParameter("HCE_TipoHce", _tipoHce))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Control_Indicado", CStr(_fechaControlInd)))
        comando.Parameters.Add(New SqlParameter("HCE_Tiempo_Nivel_Secundario", _tpoEstimadoNSecuandario))
        comando.Parameters.Add(New SqlParameter("HCE_Observacion_APS", _obsAPS))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' ingreso de paciente a la nomina
    ''' </summary>
    ''' <param name="var_numeroFolio">numero de nomina</param>
    ''' <param name="var_nFicha">numero de ficha</param>
    ''' <param name="var_nominaHora">hora de la nomina</param>
    ''' <param name="var_nuevoControl">tipo de paciente nuevo control</param>
    ''' <remarks></remarks>
    Public Sub setInsPacienteEnNomina(ByVal var_numeroFolio As Double, ByVal var_nFicha As Double, ByVal var_nominaHora As String, ByVal var_nuevoControl As String, ByVal sobrecupo As Boolean?, ByVal numPac As Integer?)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..AFC_GrabarDetNomina")
        comando.Parameters.Add(New SqlParameter("esSiclope", 1))
        comando.Parameters.Add(New SqlParameter("NOM_Folio", var_numeroFolio))
        comando.Parameters.Add(New SqlParameter("PAC_CAR_NumerFicha", var_nFicha))
        comando.Parameters.Add(New SqlParameter("Hora", var_nominaHora))
        comando.Parameters.Add(New SqlParameter("PCA_AGE_PacNueCont", var_nuevoControl))
        If sobrecupo IsNot Nothing Then
            If sobrecupo Then
                comando.Parameters.Add(New SqlParameter("PCA_AGE_EsSobreCupo", "S"))
            Else
                comando.Parameters.Add(New SqlParameter("PCA_AGE_EsSobreCupo", "N"))
            End If
        End If
        If numPac IsNot Nothing Then
            comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numPac))
        End If
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    ''' <summary>
    ''' obtiene el numero de la nomina
    ''' </summary>
    ''' <param name="var_codigoServicio"></param>
    ''' <param name="var_codigoEspecialidad"></param>
    ''' <param name="var_rutProfesional"></param>
    ''' <param name="_fechaCitac"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getNumeroNomina(ByVal var_codigoServicio As String, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal _fechaCitac As String) As Double
        Dim _numeroFolio As String = Nothing
        Dim existe As Integer = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..AFC_BuscarNroNomina")
        comando.Parameters.Add(New SqlParameter("SER_SER_Codigo", var_codigoServicio))
        comando.Parameters.Add(New SqlParameter("SER_ESP_Codigo", var_codigoEspecialidad))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", var_rutProfesional))
        comando.Parameters.Add(New SqlParameter("Fecha", _fechaCitac))
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                existe = reader("existe")
                _numeroFolio = Trim(reader("Folio"))
                conec.Cerrar_Conexion()

                If existe = 1 And _numeroFolio <> "" Then
                    If Not EsComite(var_codigoEspecialidad) Then
                        _numeroFolio = Nothing
                    End If
                End If

                If _numeroFolio = "" Then
                    _numeroFolio = Nothing
                End If
            End If

            Return _numeroFolio
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' obtiene el codigo de la especialidad
    ''' </summary>
    ''' <param name="var_codigoServicio">codigo del servicio</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getCodigoEspecialidad(ByVal var_codigoServicio As String) As String
        Dim _codigoEspecialidad As String = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAAGE_BuscarEsp3")
        comando.Parameters.Add(New SqlParameter("PCA_AGE_CodigServi", var_codigoServicio))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                _codigoEspecialidad = Trim(reader("SER_ESP_Codigo"))
                If _codigoEspecialidad = "" Then
                    _codigoEspecialidad = Nothing
                End If
            End If
            conec.Cerrar_Conexion()
            Return _codigoEspecialidad
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' establece si el paciente se presentó, no se presentó, rechazado
    ''' </summary>
    ''' <param name="var_numeroFolio"></param>
    ''' <param name="var_numeroPaciente"></param>
    ''' <param name="var_estado"></param>
    ''' <remarks></remarks>
    Public Sub setCambioDeEstadoPaciente(ByVal var_numeroFolio As Double, ByVal var_numeroPaciente As Double, ByVal var_estado As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..AFC_ModificarEstadoNomina")
        comando.Parameters.Add(New SqlParameter("NOM_Folio", var_numeroFolio))
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", var_numeroPaciente))
        comando.Parameters.Add(New SqlParameter("Estado", var_estado))

        Try
            comando.ExecuteScalar()

            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Function getServiciosAll() As Dictionary(Of String, String)
        Dim dic As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetServicios")

        '--Dim lista As New List(Of CLS_PatologiaInformeBD)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                dic.Add(reader("SER_SER_Codigo"), reader("SER_SER_Descripcio"))
            End While
            conec.Cerrar_Conexion()
            Return dic
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' actualiza la la descripcion de la evolucion y la fecha
    ''' </summary>
    ''' <param name="_idHce"></param>
    ''' <param name="_periodo"></param>
    ''' <param name="_tipoHce"></param>
    ''' <param name="_evolucion"></param>
    ''' <param name="_fechaEvolucion"></param>
    ''' <remarks></remarks>
    Public Sub updEvolucionClinica(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _tipoHce As String, ByVal _evolucion As String, ByVal _fechaEvolucion As Date)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Evolucion_Clinica_Upd")
        comando.Parameters.Add(New SqlParameter("HCE_IdHce", _idHce))
        comando.Parameters.Add(New SqlParameter("HCE_Periodo", _periodo))
        comando.Parameters.Add(New SqlParameter("HCE_TipoHce", _tipoHce))
        comando.Parameters.Add(New SqlParameter("HCE_Evolucion", _evolucion))
        comando.Parameters.Add(New SqlParameter("HCE_FechaEvolucion", _fechaEvolucion))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ''' <summary>
    ''' pregunta si el paciente se encuentra hospitalizado actualmente
    ''' </summary>
    ''' <param name="var_numeroPaciente">id del paciente</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function estaPacienteHospitalizado(ByVal var_numeroPaciente As Double) As Boolean
        Dim _criterio As Boolean = False
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ExisteHospitalizacion")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", var_numeroPaciente))

        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                _criterio = Trim(reader("ATC_EST_Numero"))
            End If
            conec.Cerrar_Conexion()
            Return _criterio
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function




    Public Function GetRegistroUrgencia(numeroPaciente As Double, numeroEstadia As String) As Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetDauHospitalizacion")
        comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numeroPaciente))
        comando.Parameters.Add(New SqlParameter("@ATC_EST_Numero", numeroEstadia))
        Try
            reader = comando.ExecuteReader
            Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
            While reader.Read
                diccionario.Add("TieneDau", reader("TieneDau"))
                diccionario.Add("RPA_FOR_NumerFormu", reader("RPA_FOR_NumerFormu"))
            End While
            conec.Cerrar_Conexion()
            Return diccionario
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function





    Public Function CargarComboDiagnostico(ByVal _codigoServicio As String) As List(Of CLS_ClasificaDiagnostico)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_TAB_Diagnosticos_SelXServicio")
        comando.Parameters.Add(New SqlParameter("HCE_CodigServi", _codigoServicio))

        Dim lista As New List(Of CLS_ClasificaDiagnostico)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                _codDiagnosticoBD = New CLS_ClasificaDiagnosticoBD(reader)
                _codDiagnostico = New CLS_ClasificaDiagnostico(_codDiagnosticoBD)
                lista.Add(_codDiagnostico)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function EliminarClasDiagnostico(ByVal _desDiagnos As String, ByVal _codigoServicio As String) As String
        Dim Valida As String
        Valida = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_TAB_Diagnosticos_Del")
        comando.Parameters.Add(New SqlParameter("HCE_Descrip", _desDiagnos))
        comando.Parameters.Add(New SqlParameter("HCE_CodigServi", _codigoServicio))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return Valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try

    End Function



    Public Function AgregarClasDiagnostico(ByVal _desDiagnos As String, ByVal _codigoServicio As String) As String
        Dim Valida As String
        Valida = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_TAB_Diagnosticos_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_Descrip", _desDiagnos))
        comando.Parameters.Add(New SqlParameter("HCE_CodigServi", _codigoServicio))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return Valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try

    End Function

    Public Sub GuardarDiagnosEspecialidad(ByVal _numeroPac As Double, ByVal _fechaAten As String, ByVal _fechaAlt As String, ByVal diagnostic As String, ByVal _profesion As String, ByVal _espe As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_GuardarDiagnostico")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", _numeroPac))
        comando.Parameters.Add(New SqlParameter("fecha_aten", _fechaAten))
        comando.Parameters.Add(New SqlParameter("fecha_al", _fechaAlt))
        comando.Parameters.Add(New SqlParameter("Diagnostico", diagnostic))
        comando.Parameters.Add(New SqlParameter("Profesional", _profesion))
        comando.Parameters.Add(New SqlParameter("Especialidad", _espe))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
            'MessageBox.Show("Diagnostico Agregado")
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub


    Friend Function ApareceIcaro(servicio As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_Icaro_DebeSalirBtn")
        comando.Parameters.Add(New SqlParameter("@idServicio", servicio))
        Dim retorno As Boolean = False

        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub GuardarTextoEpi(ByVal texto As String, ByVal numeropac As Double, ByVal estadia As Double, ByVal usuario As String, ByVal codTipoTexto As String, ByVal FechaAlta As DateTime, ByVal HoraAlta As String, ByVal Infeccion As Char)

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_EPIGuardar")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numeropac))
        comando.Parameters.Add(New SqlParameter("ATC_EST_Numero", estadia))
        comando.Parameters.Add(New SqlParameter("UserName", usuario))
        comando.Parameters.Add(New SqlParameter("TAB_Codigo ", codTipoTexto))
        comando.Parameters.Add(New SqlParameter("Linea1 ", texto))
        comando.Parameters.Add(New SqlParameter("ATC_FechaAlta ", FechaAlta))
        comando.Parameters.Add(New SqlParameter("ATC_HoraAlta ", HoraAlta))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_Infeccion ", Infeccion))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Function GetMedicoTratante(ByVal numeroPac As Double, ByVal estadia As Double) As CLS_Profesional

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_GetMedico")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", numeroPac))
        comando.Parameters.Add(New SqlParameter("ATC_EST_Numero", estadia))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                profesionalHCE_bd = New CLS_ProfesionalBD(reader)
                profesionaHCE = New CLS_Profesional(profesionalHCE_bd)
            End While
            conec.Cerrar_Conexion()
            Return profesionaHCE
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function getMovimientosXNPaciente_AgrupadosPorEspecialidad(ByVal var_numeroPaciente As Double) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Busca_Especialidad_MovimientoInicialXNPaciente")
        comando.Parameters.Add(New SqlParameter("HCE_NumerPacie", var_numeroPaciente))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            combo = New ClsCombo("0", "TODOS")
            lista.Add(combo)
            While reader.Read
                combo = New ClsCombo(CStr(reader("SER_ESP_Codigo")), reader("SER_ESP_Descripcio"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function getMovimientosXNPaciente_AgrupadosPorServicio(ByVal var_numeroPaciente As Double) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Busca_Servicio_MovimientoInicialXNPaciente")
        comando.Parameters.Add(New SqlParameter("HCE_NumerPacie", var_numeroPaciente))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("SER_SER_Codigo")), reader("SER_SER_Descripcio"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' Obtiene todas las procedencia de donde puede ser referenciado al usuario
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getProcedencia() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAAGE_LlenarProcedencia")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                If Trim(reader("PCA_AGE_Procedencia")) <> "11" Then
                    combo = New ClsCombo(CStr(reader("PCA_AGE_Procedencia")), reader("TAB_ProcedenciaGlosa"))
                    lista.Add(combo)
                End If
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' retorna los derivadores
    ''' </summary>
    ''' <param name="var_codigoProcedencia"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getDerivador(ByVal var_codigoProcedencia As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAAGE_LoadDetProc")
        comando.Parameters.Add(New SqlParameter("PCA_AGE_Procedencia", var_codigoProcedencia))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("PCA_AGE_DetProc")), reader("TAB_DetalleProcedencia"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' recupera el lugar de atencion del servicio
    ''' </summary>
    ''' <param name="var_codigoServicio">codigo del servicio</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getLugarDeAtencion(ByVal var_codigoServicio As String) As ClsCombo
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..SERLUG_Obtener")
        comando.Parameters.Add(New SqlParameter("SER_SER_Codigo", var_codigoServicio))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("SER_LUG_Codigo")), reader("SER_LUG_Descripcio"))
            End While
            conec.Cerrar_Conexion()
            Return combo
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' recupera plantilla con examenes de laboratorio
    ''' </summary>
    ''' <param name="var_codigoEspecialidad"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getPlantillaExamenLaboratorio(ByVal var_codigoEspecialidad As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Plantilla_Examen_Laboratorio_Sel")
        comando.Parameters.Add(New SqlParameter("HCE_CodigServi", var_codigoEspecialidad))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("HCE_PRE_Codigo")), reader("PRE_PRE_Descripcio"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' obtiene el nombre del profesional por su rut
    ''' </summary>
    ''' <param name="var_rutProfesional"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getProfesionalPorRut(ByVal var_rutProfesional As String) As CLS_ProfesionalBD
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..SERPRO_Obtener3")
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", var_rutProfesional))
        Dim obj_profesionalBD As CLS_ProfesionalBD
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                obj_profesionalBD = New CLS_ProfesionalBD(reader("SER_PRO_Nombres"), reader("SER_PRO_ApellPater"), reader("SER_PRO_ApellMater"))
            Else
                obj_profesionalBD = Nothing
            End If
            conec.Cerrar_Conexion()
            Return obj_profesionalBD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Actualiza diferentes estados en la nomina del usuario
    ''' </summary>
    ''' <param name="var_numeroFolio">numero de Nomina</param>
    ''' <param name="var_numeroPaciente">id de paciente</param>
    ''' <param name="var_pertinente">pertinencia</param>
    ''' <param name="var_alta">alta</param>
    ''' <param name="var_tipoConsulta">tipo de consulta</param>
    ''' <param name="var_tipoEnfermedadCronica">tipo de enfermedad cronica</param>
    ''' <remarks></remarks>
    Public Sub updEstadoPacienteEnNomina(ByVal var_numeroFolio As Double, ByVal var_numeroPaciente As Double, ByVal var_pertinente As String, ByVal var_alta As String,
                                         ByVal var_tipoConsulta As String, ByVal var_tipoEnfermedadCronica As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..AFC_GrabarPacienteNomina")
        comando.Parameters.Add(New SqlParameter("NOM_Folio", var_numeroFolio))
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", var_numeroPaciente))
        comando.Parameters.Add(New SqlParameter("NOM_Pertinente", var_pertinente))
        comando.Parameters.Add(New SqlParameter("NOM_Alta", var_alta))
        comando.Parameters.Add(New SqlParameter("NOM_TipoConsulta", var_tipoConsulta))
        comando.Parameters.Add(New SqlParameter("NOM_TipoEnfCro", var_tipoEnfermedadCronica))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Function guardarSolicitudInterconsulta(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal _FechaCitacion As String, ByVal _establecimiento As String, ByVal _especialidad As String, ByVal _tipoEnvioConsulta As String, ByVal _otro As String, ByVal _fundamentoDiagno As String, ByVal _ExamenReali As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String = "N"

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_InterConsulta_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", _FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Establecimiento_Dest", _establecimiento))
        comando.Parameters.Add(New SqlParameter("HCE_Especialidad_Dest", _especialidad))
        comando.Parameters.Add(New SqlParameter("HCE_Tipo_Consulta", _tipoEnvioConsulta))
        comando.Parameters.Add(New SqlParameter("HCE_Descrip_TipoConsulta", _otro))
        comando.Parameters.Add(New SqlParameter("HCE_Fundamento_Diagn", _fundamentoDiagno))
        comando.Parameters.Add(New SqlParameter("HCE_Examenes_Real", _ExamenReali))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try
    End Function
    Public Function guardarSolHospi(ByVal _numeroPaciente, ByVal _codigoEspecialidadaRegistrar, ByVal _rutProfesional, ByVal _FechaCitacion,
       ByVal _motHospi, ByVal _prioHospi, ByVal _otroDia, ByVal _hemograma, ByVal _vhs, ByVal _glicemia, ByVal _orina, ByVal _baciloscopia,
       ByVal _ureico, ByVal _coagulacion, ByVal _diagnostico, ByVal _eeg, ByVal _endoscopia, ByVal _biopsia, ByVal _otroEco, ByVal _causalUrgencia,
       ByVal _examenRealizar, ByVal _tratamientos, ByVal requiereDonantes, ByVal cantDonantes)

        conec.Conectar_Sin_Datos()
        Dim _valida As String = "N"

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Hospitalizacion_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", _FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Motivo", _motHospi))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Urgencia", _prioHospi))
        comando.Parameters.Add(New SqlParameter("HCE_Causal_Urgencia", _causalUrgencia))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Hemograma", _hemograma))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Orina", _orina))
        comando.Parameters.Add(New SqlParameter("HCE_EX_PCoagulacion", _coagulacion))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Endoscopia", _endoscopia))
        comando.Parameters.Add(New SqlParameter("HCE_EX_VHS", _vhs))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Baciloscopia", _baciloscopia))
        comando.Parameters.Add(New SqlParameter("HCE_EX_PDiagnostico", _diagnostico))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Biopsia", _biopsia))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Glicemia", _glicemia))
        comando.Parameters.Add(New SqlParameter("HCE_EX_NUremia", _ureico))
        comando.Parameters.Add(New SqlParameter("HCE_EX_EEG", _eeg))
        comando.Parameters.Add(New SqlParameter("HCE_EX_Otros", _otroEco))
        comando.Parameters.Add(New SqlParameter("HCE_Examenes_Realizar", _examenRealizar))
        comando.Parameters.Add(New SqlParameter("HCE_Tratamiento", _tratamientos))
        comando.Parameters.Add(New SqlParameter("HCE_Dias", _otroDia))
        comando.Parameters.Add(New SqlParameter("HCE_DadoresSangre", requiereDonantes))
        comando.Parameters.Add(New SqlParameter("HCE_CantDadores", cantDonantes))


        Try
            reader = comando.ExecuteReader
            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try


    End Function
    Public Function guardarConsentimientoInformado(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal _FechaCitacion As String,
                                                   ByVal _PRE_Codigo As String, ByVal _Proced_Interv As String, ByVal _Diagnostico As String, ByVal _UrgenciaVital As Boolean, ByVal _NombreTestigo_UV As String,
                                                   ByVal _RutTestigo_UV As String, ByVal _AceptaProc As Boolean, ByVal _RechazaProc As Boolean, ByVal _CausaReqRepresent As Integer,
                                                   ByVal _FechaRevocacion As String, ByVal _RevocacionAcepta As Boolean, ByVal _RevocacionRechaza As Boolean, ByVal _quienFirma As String,
                                                   ByVal _nombreRep As String, ByVal _apellPatRep As String, ByVal _apellMatRep As String, ByVal _rutRep As String, ByVal _relacionPac As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String = "N"

        comando = conec.CrearComando("BD_HCE..PRO_HCE_ConsentimientoInformado_Guarda")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", _FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_PRE_Codigo", _PRE_Codigo))
        comando.Parameters.Add(New SqlParameter("HCE_Proced_Interv", _Proced_Interv))
        comando.Parameters.Add(New SqlParameter("HCE_Diagnostico", _Diagnostico))
        comando.Parameters.Add(New SqlParameter("HCE_UrgenciaVital", _UrgenciaVital))
        comando.Parameters.Add(New SqlParameter("HCE_NombreTestigo_UV", _NombreTestigo_UV))
        comando.Parameters.Add(New SqlParameter("HCE_RutTestigo_UV", _RutTestigo_UV))
        comando.Parameters.Add(New SqlParameter("HCE_AceptaProc", _AceptaProc))
        comando.Parameters.Add(New SqlParameter("HCE_RechazaProc", _RechazaProc))
        comando.Parameters.Add(New SqlParameter("HCE_QuienFirma", _quienFirma))
        comando.Parameters.Add(New SqlParameter("HCE_NOM_Representante", _nombreRep))
        comando.Parameters.Add(New SqlParameter("HCE_APPAT_Representante", _apellPatRep))
        comando.Parameters.Add(New SqlParameter("HCE_APMAT_Representante", _apellMatRep))
        comando.Parameters.Add(New SqlParameter("HCE_RUT_Representante", _rutRep))
        comando.Parameters.Add(New SqlParameter("HCE_CausaReqRepresent", _CausaReqRepresent))
        comando.Parameters.Add(New SqlParameter("HCE_FechaRevocacion", _FechaRevocacion))
        comando.Parameters.Add(New SqlParameter("HCE_RevocacionAcepta", _RevocacionAcepta))
        comando.Parameters.Add(New SqlParameter("HCE_RevocacionRechaza", _RevocacionRechaza))
        comando.Parameters.Add(New SqlParameter("HCE_RelacionRep_Pac", _relacionPac))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try
    End Function
    Public Function guardarSolicitudPabellon(ByVal idListaEspera As Int64?, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal FechaCitacion As DateTime, ByVal _CodigoFonasa As String, ByVal _Detalle As String, ByVal _Anestesia As String, ByVal _Cirujano As String, ByVal _Ayudante As String, ByVal _FechaSol As String, ByVal _Hora As String, ByVal _CodigoFonasa_2 As String, ByVal _CodigoFonasa_3 As String, ByVal plano1 As String, ByVal plano2 As String, ByVal plano3 As String, ByVal extremidad1 As String, ByVal extremidad2 As String, ByVal extremidad3 As String, ByVal estadia1 As Double, ByVal estadia2 As Double, ByVal estadia3 As Double, ByVal diagnostico As String, ByVal esOncologico As String, ByVal necesidadEspecial As String, ByVal ambito As String, Optional ByVal nEstad As Integer = 0, Optional ByVal ide As Double = 0, Optional ByVal esGes As Boolean = False) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String = "N"

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Pabellon_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Interv", _CodigoFonasa))
        comando.Parameters.Add(New SqlParameter("HCE_Detalle_Interv", _Detalle))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Anest", _Anestesia))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Cirujano", _Cirujano))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_PrimAyudante", _Ayudante))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Pabellon", _FechaSol))
        comando.Parameters.Add(New SqlParameter("HCE_Hora_Pabellon", _Hora))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Interv2", _CodigoFonasa_2))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Interv3", _CodigoFonasa_3))
        comando.Parameters.Add(New SqlParameter("@Plano1", plano1))
        comando.Parameters.Add(New SqlParameter("@Plano2", plano2))
        comando.Parameters.Add(New SqlParameter("@Plano3", plano3))
        comando.Parameters.Add(New SqlParameter("@Extremidad1", extremidad1))
        comando.Parameters.Add(New SqlParameter("@Extremidad2", extremidad2))
        comando.Parameters.Add(New SqlParameter("@Extremidad3", extremidad3))
        comando.Parameters.Add(New SqlParameter("@esOnco", esOncologico))
        comando.Parameters.Add(New SqlParameter("@necesidadEspecial", necesidadEspecial))
        comando.Parameters.Add(New SqlParameter("@ambito", ambito))
        comando.Parameters.Add(New SqlParameter("@nEstadia", nEstad))
        comando.Parameters.Add(New SqlParameter("@correlativo", ide))
        comando.Parameters.Add(New SqlParameter("@esGes", esGes))
        If idListaEspera IsNot Nothing Then
            comando.Parameters.Add(New SqlParameter("@idListaEspera", idListaEspera))
        End If
        If Not diagnostico.Trim.Equals("") Then
            comando.Parameters.Add(New SqlParameter("@diagnostico", diagnostico))
        End If
        If estadia1 <> -1 Then
            comando.Parameters.Add(New SqlParameter("@NumeroEstadia1", estadia1))
        End If
        If estadia2 <> -1 Then
            comando.Parameters.Add(New SqlParameter("@NumeroEstadia2", estadia2))
        End If
        If estadia3 <> -1 Then
            comando.Parameters.Add(New SqlParameter("@NumeroEstadia3", estadia3))
        End If
        Try
            reader = comando.ExecuteReader
            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try
    End Function

    Public Function mostrarBotonListaEspera(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal FechaCitacion As String) As Boolean
        conec.Conectar_Sin_Datos()
        Dim _valida As Boolean = False

        comando = conec.CrearComando("BD_HCE..PRO_HCE_ValidaListaEspera")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", FechaCitacion))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                _valida = reader("valido")
            End While
            conec.Cerrar_Conexion()
            Return _valida

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Public Sub guardarSolicitudExamenRayo(ByVal var_CodExamenRayo As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_ExamenRayo_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_ExamenRayo", var_CodExamenRayo))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Sub guardarSolicitudProced(ByVal var_CodProced As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Procedimiento_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Procedimiento", var_CodProced))


        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Sub guardarSolicitudExamenLaboratorio(ByVal var_CodExamen As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Examen_Laboratorio_Ins")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Examen", var_CodExamen))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    Public Sub eliminarSolicitudExamenRayo(ByVal var_CodExamenRayo As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_ExamenRayo_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_ExamenRayo", Trim(var_CodExamenRayo)))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Function eliminarSolicitudInterConsulta(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String
        _valida = "N"
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_InterConsulta_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))


        Try
            reader = comando.ExecuteReader


            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try
    End Function

    Public Function eliminarConsentimientoInformado(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String
        _valida = "N"
        comando = conec.CrearComando("BD_HCE..PRO_HCE_ConsentimientoInformado_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))


        Try
            reader = comando.ExecuteReader


            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try

    End Function


    Public Function eliminarSolicitudHospitalizacion(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String
        _valida = "N"
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Hospitalizacion_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))


        Try
            reader = comando.ExecuteReader


            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try

    End Function

    Public Function eliminarSolicitudPabellon(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        conec.Conectar_Sin_Datos()
        Dim _valida As String
        _valida = "N"
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Pabellon_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))


        Try
            reader = comando.ExecuteReader


            While reader.Read
                _valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return _valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try

    End Function
    Public Sub eliminarSolicitudProcedimiento(ByVal var_Codproc As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Procedimiento_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Procedimiento", Trim(var_Codproc)))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Sub eliminarSolicitudExamenLaboratorio(ByVal var_CodExamen As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_Solicitud_Examen_Laboratorio_Del")
        comando.Parameters.Add(New SqlParameter("HCE_PAC_Numero", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("HCE_SER_Codigo", _codigoEspecialidadaRegistrar))
        comando.Parameters.Add(New SqlParameter("SER_PRO_Rut", _rutProfesional))
        comando.Parameters.Add(New SqlParameter("HCE_Fecha_Solicitud", var_FechaCitacion))
        comando.Parameters.Add(New SqlParameter("HCE_Codigo_Examen", Trim(var_CodExamen)))

        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Function generarNomina(ByVal var_servicio As String, ByVal var_medico As String, ByVal var_fecha As String) As String

        Dim numero As String
        Dim var_especialidad As String
        numero = ""
        var_especialidad = getCodigoEspecialidad(var_servicio)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..AFC_CrearNominaSinAgenda")
        conec.CrearParametro("@SER_SER_Codigo", var_especialidad, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@SER_ESP_Codigo", var_servicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@SER_PRO_Rut", var_medico, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@Fecha", var_fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                numero = reader("Folio")

            End While
            conec.Cerrar_Conexion()
            Return numero
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function


    Public Function EliminarDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal NumeroCorrelativo As String) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ElimDiag")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("PAC_HOJ_Correlativo", NumeroCorrelativo, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function EliminarRegistroDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal IdDiagnostico As String) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_EliminarDiagEPI")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_ID_Diagnostico", IdDiagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function ObtenerDetallesEpicrisis(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTipoTexto As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_OBTENEREPI_R")
        conec.CrearParametro("PAC_PAC_Numero ", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, 10, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("TAB_Codigo", CodigoTipoTexto, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            reader = comando.ExecuteReader
            While reader.Read
                descripcion = reader("Descripcion")
            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return Nothing
        End Try
    End Function
    Public Function LlenarListaDindoClavien() As Hashtable
        conec.Cerrar_Conexion()
        Dim dindoclavien As Hashtable = New Hashtable()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_Get_DindoClavien")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                dindoclavien.Add(reader("ATC_DC_Id"), reader("ATC_DC_Detalle"))
            End While
            conec.Cerrar_Conexion()
            Return dindoclavien
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return Nothing
        End Try
    End Function
    Public Function ObtieneMedicos() As DataSet
        'conec.Cerrar_Conexion()
        Dim adapter As New SqlDataAdapter()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ObtieneMedicos")
        Dim ListaMedicos As New List(Of CLS_Medico)
        Dim data As New DataSet
        Try
            adapter.SelectCommand = comando
            comando.ExecuteNonQuery()
            adapter.Fill(data)

            'reader = comando.ExecuteReader
            'While reader.Read
            '    Dim Medicos As New CLS_Medico
            '    Medicos.RutMedicoProperty = reader("RutMedico")
            '    Medicos.MedResponsGlosaProperty = reader("MedResponsGlosa")
            '    Medicos.SerProApellPater = reader("SER_PRO_ApellPater")
            '    ListaMedicos.Add(Medicos)
            'End While
            conec.Cerrar_Conexion()
            Return data
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return Nothing
        End Try
    End Function
    Public Function ObtieneMedicoTratante(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As CLS_Medico
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_GetMedico")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, 10, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, 10, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Dim Medico As New CLS_Medico
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Medico.RutMedicoProperty = reader("ATC_EST_MedRespons")
                Medico.MedResponsGlosaProperty = reader("Nombre")
            End While
            conec.Cerrar_Conexion()
            Return Medico
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return Nothing
        End Try
    End Function
    Public Function ObtenerTipoDiagnostico() As DataSet
        conec.Cerrar_Conexion()
        Dim adapter As New SqlDataAdapter()
        Dim Lista As New List(Of CLS_TipoDiagnostico)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ObtieneTipoDiagnostico")
        Dim data As New DataSet
        Try
            adapter.SelectCommand = comando
            comando.ExecuteNonQuery()
            adapter.Fill(data)
            'reader = comando.ExecuteReader
            'While reader.Read
            '    Dim TipoDiagnostico As New CLS_TipoDiagnostico
            '    TipoDiagnostico.TabCodigo = reader("TAB_Codigo")
            '    TipoDiagnostico.TabDescripcion = reader("TAB_Text")
            '    Lista.Add(TipoDiagnostico)
            'End While
            conec.Cerrar_Conexion()
            Return data
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function ObtenerDiagnostico() As DataSet
        conec.Cerrar_Conexion()
        Dim adapter As New SqlDataAdapter()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ObtenerDiagnosticos")
        Dim data As New DataSet
        Try
            adapter.SelectCommand = comando
            comando.ExecuteNonQuery()
            adapter.Fill(data)
            'reader = comando.ExecuteReader
            'While reader.Read
            '    Dim TipoDiagnostico As New CLS_TipoDiagnostico
            '    TipoDiagnostico.TabCodigo = reader("TAB_Codigo")
            '    TipoDiagnostico.TabDescripcion = reader("TAB_Text")
            '    Lista.Add(TipoDiagnostico)
            'End While
            conec.Cerrar_Conexion()
            Return data
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function ObtenerDiagnosticoPorCodigo() As DataSet
        conec.Cerrar_Conexion()
        Dim adapter As New SqlDataAdapter()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ObtieneDiagnosticoPorCodigo")
        Dim data As New DataSet
        Try
            adapter.SelectCommand = comando
            comando.ExecuteNonQuery()
            adapter.Fill(data)
            'reader = comando.ExecuteReader
            'While reader.Read
            '    Dim TipoDiagnostico As New CLS_TipoDiagnostico
            '    TipoDiagnostico.TabCodigo = reader("TAB_Codigo")
            '    TipoDiagnostico.TabDescripcion = reader("TAB_Text")
            '    Lista.Add(TipoDiagnostico)
            'End While
            conec.Cerrar_Conexion()
            Return data
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function ObtenerDiagnosticoPaciente(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As IList(Of CLS_DiagnosticoPaciente)
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_BuscaDiagPac")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        Dim Lista As New List(Of CLS_DiagnosticoPaciente)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim DiagnosticoPaciente As New CLS_DiagnosticoPaciente
                DiagnosticoPaciente.TabText = reader("TAB_Text")
                DiagnosticoPaciente.PacHojCodigDiagnC10 = reader("PAC_HOJ_CodigDiagnC10")
                DiagnosticoPaciente.NombreProperty = reader("Nombre")
                DiagnosticoPaciente.PacHojFecha = reader("PAC_HOJ_Fecha")
                DiagnosticoPaciente.PacHojTipoDiagn = reader("PAC_HOJ_TipoDiagn")
                DiagnosticoPaciente.PacHojCorrelativo = reader("PAC_HOJ_Correlativo")
                DiagnosticoPaciente.pacHojObservaciones = reader("PAC_HOJ_ObservacionesDiag")
                Lista.Add(DiagnosticoPaciente)
            End While
            conec.Cerrar_Conexion()
            Return Lista
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function ObtenerFechaHospitalizacion() As CLS_Fechas
        conec.Cerrar_Conexion()
        Dim Fechas As New CLS_Fechas
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ObtenerFecha")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Fechas.FechaEgresoProperty = reader("FechaHoy")
                'Fechas.HoraEgresosProperty = TimeString(reader("FechaHoy")) ', "hh:mm:ss")
            End While
            conec.Cerrar_Conexion()
            Return Fechas
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function BuscarDiagnosticosSC(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As IList(Of CLS_DiagnosticoPacienteSinCodigo)
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_BuscarDiagEPI")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        Dim Lista As New List(Of CLS_DiagnosticoPacienteSinCodigo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim DiagnosticoPacienteSC As New CLS_DiagnosticoPacienteSinCodigo
                DiagnosticoPacienteSC.AtcEstFechaReg = reader("ATC_EST_FechaReg")
                DiagnosticoPacienteSC.AtcEstUsuario = reader("ATC_EST_Usuario")
                DiagnosticoPacienteSC.AtcEstTipoDiagnostico = reader("ATC_EST_TipoDiagnostico")
                DiagnosticoPacienteSC.AtcEstDiagnostico = reader("ATC_EST_Diagnostico")
                DiagnosticoPacienteSC.AtcEstIdDiagnostico = reader("ATC_EST_ID_Diagnostico")
                DiagnosticoPacienteSC.AtcEstFechaDiag = reader("ATC_EST_FechaDiag")
                DiagnosticoPacienteSC.TabText = reader("TAB_Text")
                Lista.Add(DiagnosticoPacienteSC)
            End While
            conec.Cerrar_Conexion()
            Return Lista
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function Actualizar_Medico(ByVal PAC_PAC_Numero As String, ByVal ATC_EST_Numero As String, ByVal RutMedico As String) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ActualizaMedico")
        conec.CrearParametro("PAC_PAC_Numero", PAC_PAC_Numero, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", ATC_EST_Numero, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("@ATC_EST_MedRespons", RutMedico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            comando.ExecuteReader()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function GuardarEpicrisis(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTipoTexto As String, ByVal Descripcion As String, ByVal Fecha As String, ByVal Hora As String, ByVal Infeccion As String) As Boolean ', Linea2 As String, Linea3 As String, Linea4 As String, Linea5 As String)
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_EPIGuardar")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("UserName", UsuarioBD.usuarioBD, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("TAB_Codigo", CodigoTipoTexto, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("Linea1", Descripcion, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_FechaAlta", Fecha, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_HoraAlta", Hora, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("PAC_EPI_Infeccion", Infeccion, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            comando.ExecuteReader()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function IngresarRegistroDiagnostico(ByVal Correlativo As String, ByVal FechaDiagnostico As String, ByVal CodigoTipodiagnostico As String, ByVal CodigoDiagnostico As String, ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal ObservacionesDiagn As String) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        Dim fecha As DateTime = Convert.ToDateTime(FechaDiagnostico)
        Dim Fecha_ As String = fecha.Month.ToString + "-" + fecha.Day.ToString + "-" + fecha.Year.ToString

        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_IngresarRegistroDiagnostico")
        conec.CrearParametro("Correlativo", Correlativo, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("CodigDiagn", CodigoDiagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("Fecha", Fecha_, SqlDbType.VarChar, 12, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("TipoDiagn", CodigoTipodiagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("NumeroPaciente", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("NumeroEstadia", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("UserName", UsuarioBD.usuarioBD, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("@ATC_EST_ObservacionesDiagn", ObservacionesDiagn, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            comando.ExecuteReader()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Function ObtenerCorrelativoDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As String
        conec.Cerrar_Conexion()
        Dim Correlativo As String = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_CorrelaHojDiag")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Correlativo = reader("ATC_Correlativo")
            End While
            conec.Cerrar_Conexion()
            Return Correlativo
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Function IngresarRegistroDiagnosticoSinCodigo(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTipodiagnostico As String, ByVal Diagnostico As String, ByVal FechaDiag As String, ByVal ID_Diagnostico As String, ByVal ObservacionesDiagn As String) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_GuardaDiagEPI2")
        conec.CrearParametro("PAC_PAC_Numero", NumeroPaciente, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Numero", NumeroEstadia, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_TipoDiagnostico", CodigoTipodiagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_Diagnostico", Diagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_FechaDiag", FechaDiag, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_ID_Diagnostico", ID_Diagnostico, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE
        conec.CrearParametro("ATC_EST_ObservacionesDiagn", ObservacionesDiagn, SqlDbType.VarChar, -1, ParameterDirection.Input) 'VER DE DONDE SALE LA VARIABLE NUMEROPACIENTE

        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Function getMiembrosComite(ByVal codEspecialidad As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_GetMiembrosComite")
        comando.Parameters.Add(New SqlParameter("NOM_CodigServi", codEspecialidad))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("SER_PRO_RUT")), reader("SER_PRO_ApellPater") + " " + reader("SER_PRO_ApellMater") + " " + reader("SER_PRO_Nombres"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Sub EliminarIntegrantes(ByVal Id As Integer, ByVal _integrantesEliminar As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CoaDelInformeIntegrante")
        comando.Parameters.Add(New SqlParameter("rutList", _integrantesEliminar))
        comando.Parameters.Add(New SqlParameter("idIngreso", Id))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Sub eliminarFarmaco(ByVal id As Integer)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_DelFichaOncoFarmaco")
        comando.Parameters.Add(New SqlParameter("idIngreso", id))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Public Sub EliminarEspecProxCita(ByVal Id As Integer, ByVal _CitacEliminar As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CoaDelIngresoProxCitac")
        comando.Parameters.Add(New SqlParameter("codEspecList", _CitacEliminar))
        comando.Parameters.Add(New SqlParameter("idIngreso", Id))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Public Function getProblemasGes() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CargarProblemasGES")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("GES_Codigo")), reader("GES_Problema"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getEtapasGes() As List(Of CLS_TipoGes)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_TipoGes_Sel")

        Dim lista As New List(Of CLS_TipoGes)
        Try
            reader = comando.ExecuteReader
            While reader.Read

                lista.Add(New CLS_TipoGes(CStr(reader("HCE_CodGes")), reader("HCE_DescripcionGes"), reader("HCE_Orden")))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getCausasExcep(ByVal tipo As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_GesGetCausaExcepCiere")
        comando.Parameters.Add(New SqlParameter("Tipo", tipo))
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("HCE_CodCausa")), reader("HCE_DescripcionCausa"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function ValidaPassword(ByVal login As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..REG_REG_BuscarLogin")
        comando.Parameters.Add(New SqlParameter("Tipo", login))
        Try
            reader = comando.ExecuteReader
            While reader.Read


            End While
            conec.Cerrar_Conexion()
            Return ValidaPassword
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function EsComite(ByVal codEspecialidad As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_ServicioEsComite")
        comando.Parameters.Add(New SqlParameter("SER_SER_Codigo", codEspecialidad))
        Dim result As Boolean
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                result = reader("EsComite")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        conec.Cerrar_Conexion()
        Return result

    End Function
    Public Function EsPacienteOncologico(ByVal numeroPac) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_EsPacienteOncologico")
        comando.Parameters.Add(New SqlParameter("Pac_Numero", numeroPac))
        Dim result As Boolean
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                result = reader("EsOncologico")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        conec.Cerrar_Conexion()
        Return result
    End Function
    Public Function GrabarTipoIntegrante(ByVal tipo As String) As Integer
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CoaGuardaTipoIntegrante")
        comando.Parameters.Add(New SqlParameter("Descripcion", tipo))

        Dim result As Integer
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                result = reader("id")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        conec.Cerrar_Conexion()
        Return result
    End Function

    Public Function GetProxCitacionesComite(ByVal idIngComite As Integer) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_CoaGetProxCitacion")
        comando.Parameters.Add(New SqlParameter("idIngreso", idIngComite))
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(New ClsCombo(reader("SER_SER_Codigo"), reader("SER_SER_Descripcio")))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function GrabaObservaciones(ByVal Receta As Double, ByVal NumeroPaciente As Double, ByVal TipoReceta As Integer, ByVal Reposo As String, ByVal Regimen As String, ByVal Ventilacion As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..HCE_GrabaObservacionReceta")
        comando.Parameters.Add(New SqlParameter("Fld_NroReceta", Receta))
        comando.Parameters.Add(New SqlParameter("Fld_Pac_Numero", NumeroPaciente))
        comando.Parameters.Add(New SqlParameter("Fld_TipoReceta", TipoReceta))
        comando.Parameters.Add(New SqlParameter("Fld_Reposo", Reposo))
        comando.Parameters.Add(New SqlParameter("Fld_Regimen", Regimen))
        comando.Parameters.Add(New SqlParameter("Fld_Ventilacion", Ventilacion))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return False
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function


    Public Function BuscarInformePDF(ByVal _tipoFormulario As String, ByVal _numeroFormulario As String, ByVal CodPrestacion As String) As Byte()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_RAYO..IMA_Buscar_IMA_InformeDigital")
        comando.Parameters.Add(New SqlParameter("IMA_TipoFormu", _tipoFormulario))
        comando.Parameters.Add(New SqlParameter("IMA_NumerFormu", _numeroFormulario))
        comando.Parameters.Add(New SqlParameter("IMA_PRE_Codigo", CodPrestacion))
        Dim ms As Byte()
        Try
            Dim result As Object = comando.ExecuteScalar
            ms = (CType(result, Byte()))
            conec.Cerrar_Conexion()
            Return ms
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function

    Public Function getNombresFarmacos(ByVal tipoProf As String, ByVal bodega As String) As List(Of String)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("BD_ABASTECIMIENTO..ABA_GetNombresProducto")
        comando = conec.CrearComando("BD_HCE..HCE_GetNombresProducto")
        comando.Parameters.Add(New SqlParameter("TipoProf", tipoProf))
        comando.Parameters.Add(New SqlParameter("Bodega", bodega))
        Dim lista As New List(Of String)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(reader(0).ToString())
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getDatosFarmOfNombre(ByVal nombre As String) As String()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ABASTECIMIENTO..ABA_GetDatosProductoSeleccionadoFarV2")
        comando.Parameters.Add(New SqlParameter("@nombre", nombre))
        Dim retorno(2) As String
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                retorno(0) = reader(0).ToString()
                retorno(1) = reader(1).ToString()
                retorno(2) = reader(2).ToString()
            Else
                retorno = Nothing
            End If
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getCategoriasFichaOncologica() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_getAllCategoriasOncologicas")
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            lista.Add(New ClsCombo("-1", "-----------"))
            While reader.Read
                lista.Add(New ClsCombo(reader("ide"), reader("nombre")))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getFichasOncologicas(ByVal key As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetDocumentosOncologicos")
        comando.Parameters.Add(New SqlParameter("@ide", key))
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            lista.Add(New ClsCombo("-1", "-----------"))
            While reader.Read
                lista.Add(New ClsCombo(reader("ide"), reader("nombre")))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getDocumentoOncologico(ByVal key As String) As List(Of Dictionary(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetDocumentoOncologico")
        comando.Parameters.Add(New SqlParameter("@ide", key))
        Dim lista As New List(Of Dictionary(Of String, String))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
                diccionario.Add("ide", reader("ide"))
                diccionario.Add("nom", reader("nombre"))
                diccionario.Add("val", reader("valor"))
                lista.Add(diccionario)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function grabaOrdenQuimio(ByVal comite As String, ByVal orden As String, ByVal peso As String, ByVal talla As String, ByVal sc As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_add_or_update_orden_qt")
        Dim _comite As SqlParameter = New SqlParameter("@comite", SqlDbType.BigInt)
        Dim _orden As SqlParameter = New SqlParameter("@orden", SqlDbType.Int)
        Dim _peso As SqlParameter = New SqlParameter("@peso", SqlDbType.Float)
        Dim _talla As SqlParameter = New SqlParameter("@talla", SqlDbType.Float)
        Dim _sc As SqlParameter = New SqlParameter("@sc", SqlDbType.Float)
        _comite.Value = comite
        _orden.Value = orden
        _peso.Value = peso.Replace(".", ",")
        _talla.Value = talla.Replace(".", ",")
        _sc.Value = sc.Replace(".", ",")
        comando.Parameters.Add(_comite)
        comando.Parameters.Add(_orden)
        comando.Parameters.Add(_peso)
        comando.Parameters.Add(_talla)
        comando.Parameters.Add(_sc)

        Try
            reader = comando.ExecuteReader
            Dim ret As String = ""
            While reader.Read
                ret = reader(0)
            End While

            conec.Cerrar_Conexion()
            Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return ""
    End Function
    Public Function grabaOrdenQuimio(ByVal ide As String, ByVal comite As String, ByVal orden As String, ByVal peso As String, ByVal talla As String, ByVal sc As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_add_or_update_orden_qt")
        Dim _ide As SqlParameter = New SqlParameter("@ide", SqlDbType.Int)
        Dim _comite As SqlParameter = New SqlParameter("@comite", SqlDbType.BigInt)
        Dim _orden As SqlParameter = New SqlParameter("@orden", SqlDbType.Int)
        Dim _peso As SqlParameter = New SqlParameter("@peso", SqlDbType.Float)
        Dim _talla As SqlParameter = New SqlParameter("@talla", SqlDbType.Float)
        Dim _sc As SqlParameter = New SqlParameter("@sc", SqlDbType.Float)
        _ide.Value = ide
        _comite.Value = comite
        _orden.Value = orden
        _peso.Value = peso.Replace(".", ",")
        _talla.Value = talla.Replace(".", ",")
        _sc.Value = sc.Replace(".", ",")
        comando.Parameters.Add(_ide)
        comando.Parameters.Add(_comite)
        comando.Parameters.Add(_orden)
        comando.Parameters.Add(_peso)
        comando.Parameters.Add(_talla)
        comando.Parameters.Add(_sc)

        Try
            reader = comando.ExecuteReader
            Dim ret As String = ""
            While reader.Read
                ret = reader(0)
            End While

            conec.Cerrar_Conexion()
            Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return ""
    End Function

    Public Function grabarDetalleOrdenQuimico(ByVal ide_sec As String, ByVal ide_exa As String, ByVal val As String, ByVal pos As Integer) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_AddSeccion")
        comando.Parameters.Add(New SqlParameter("@id_sec", ide_sec))
        comando.Parameters.Add(New SqlParameter("@id_exa", ide_exa))
        comando.Parameters.Add(New SqlParameter("@valor", val))
        comando.Parameters.Add(New SqlParameter("@pos", pos))
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return True
    End Function


    Public Function getCabeceraPacienteOnco(ByVal numPac As Integer) As Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetCabeceraPacienteOnco")
        comando.Parameters.Add(New SqlParameter("@numeroPac", numPac))
        Try
            reader = comando.ExecuteReader
            Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
            While reader.Read
                diccionario.Add("nom", reader("Nombre"))
                diccionario.Add("rut", reader("Rut"))
                diccionario.Add("edad", reader("Edad"))
                diccionario.Add("ficha", reader("Numero ficha"))
            End While
            conec.Cerrar_Conexion()
            Return diccionario
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function


    Public Function getIdFichasOncologicas(ByVal numPac As Integer) As List(Of Int64)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetIdesFichaOncoPac")
        comando.Parameters.Add(New SqlParameter("@numPac", numPac))
        Dim lista As New List(Of Int64)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(reader("ide"))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function getIdIngresosRT(ByVal numPac As Integer) As List(Of Int64)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetIdIngresosRTPac")
        comando.Parameters.Add(New SqlParameter("@numPac", numPac))
        Dim lista As New List(Of Int64)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(reader("ide"))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function borrarFicha(ByVal _numFicha As Int64) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_BorrarFicha")
        comando.Parameters.Add(New SqlParameter("@HCE_IdFichaOnc", _numFicha))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Public Function getDatosComiteForFicha(ByVal ide As Int64) As List(Of String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetDatosComiteForFicha")
        comando.Parameters.Add(New SqlParameter("@ide", ide))
        Dim lista As New List(Of String)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(reader("historia"))
                lista.Add(reader("et"))
                lista.Add(reader("decision"))
                Dim temp As String = reader("ecog") & "/" & reader("karnofsky")
                lista.Add(temp)
                lista.Add(reader("fecha"))
                lista.Add(reader("DiagGenerico"))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getHeaderOrdenOnco(ByVal ideOrden As Int64) As Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetOrdenQuimioHeader")
        comando.Parameters.Add(New SqlParameter("@ide", ideOrden))
        Dim retorno As New Dictionary(Of String, String)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add("ide", reader("ide").ToString)
                retorno.Add("fecha", reader("fecha digitacion").ToString)
                retorno.Add("orden", reader("orden quimioterapia").ToString)
                retorno.Add("ingreso", reader("ingreso a comite").ToString)
                retorno.Add("peso", reader("peso").ToString)
                retorno.Add("talla", reader("talla").ToString)
                retorno.Add("sc", reader("sc").ToString)
                retorno.Add("clas", reader("clasificacion").ToString)
                retorno.Add("noeditableigual0", reader("dias desde creacion").ToString)
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getDetalleOrdenOnco(ByVal ideOrden As Int64) As Dictionary(Of Int64, String())
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetDetalleOrdenQuimio")
        comando.Parameters.Add(New SqlParameter("@id", ideOrden))
        Dim retorno As New Dictionary(Of Int64, String())
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim array(2) As String
                array(0) = reader("val")
                array(1) = reader("nom")
                array(2) = Convert.ToString(reader("dinamica"))
                retorno.Add(reader("key"), array)
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    'editar 
    Public Function getMedicamentosOrdenOnco(ByVal ideOrden As Int64) As List(Of Dictionary(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_GetMedicamentosIngresoOnco")
        comando.Parameters.Add(New SqlParameter("@ide", ideOrden))
        Dim retorno As New List(Of Dictionary(Of String, String))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim temp As New Dictionary(Of String, String)
                temp.Add("ide", reader("ide").ToString)
                temp.Add("sugerida", reader("sugerida").ToString)
                temp.Add("admin", reader("administracion").ToString)
                temp.Add("dis", reader("disolucion").ToString)
                temp.Add("dos", reader("dosis").ToString)
                temp.Add("ini", reader("inicio").ToString)
                temp.Add("ter", reader("termino").ToString)
                temp.Add("tiem", reader("tiempo").ToString)
                temp.Add("desc", reader("descripcion").ToString)
                retorno.Add(temp)
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function borrarIngresoOnco(ByVal _numIngreso As Int64) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_BorrarIngresoOnco")
        comando.Parameters.Add(New SqlParameter("@ide", _numIngreso))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function getTodasSecciones() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetSeccionesDocumentos")
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                lista.Add(New ClsCombo(reader("ide"), reader("nombre")))
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function generarNuevaPlantilla(ByVal idPadre As String, ByVal valor As String) As Int32
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_AgergarPlantilla")
        comando.Parameters.Add(New SqlParameter("@nombreSeccion", valor))
        comando.Parameters.Add(New SqlParameter("@idPadre", idPadre))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            Dim retorno As Integer = Convert.ToInt32(reader("nueva ide"))
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return -1
        End Try
    End Function

    Public Function borrarDetallePlantilla(ByVal id As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_BorrarDetallePlantilla")
        comando.Parameters.Add(New SqlParameter("@ide", id))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Public Function grabarDetallePlantilla(ByVal idPlantilla As String, ByVal ideSeccion As String, ByVal valor As String, ByVal contador As Integer) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_AgregarDetallePlantilla")
        comando.Parameters.Add(New SqlParameter("@ide", idPlantilla))
        comando.Parameters.Add(New SqlParameter("@seccion", ideSeccion))
        comando.Parameters.Add(New SqlParameter("@valor", valor))
        comando.Parameters.Add(New SqlParameter("@pos", contador))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function grabarMedicamentoPlantilla(ByVal nombre As String,
                                               ByVal idPadre As String,
                                               ByVal dosisSugerida As String,
                                               ByVal diasAdministracion As String,
                                               ByVal dilucionVolumen As String,
                                               ByVal dosisAdministrado As String,
                                               ByVal tiempoAdministrado As String,
                                               ByVal cantidadDias As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SIC_AgregarMedicamentoPlantilla")
        comando.Parameters.Add(New SqlParameter("@nombre", nombre))
        comando.Parameters.Add(New SqlParameter("@idPadre", idPadre))

        If dosisSugerida = Nothing Then
            dosisSugerida = ""
        End If

        If diasAdministracion = Nothing Then
            diasAdministracion = ""
        End If

        If dilucionVolumen = Nothing Then
            dilucionVolumen = ""
        End If

        If dosisAdministrado = Nothing Then
            dosisAdministrado = ""
        End If

        If tiempoAdministrado = Nothing Then
            tiempoAdministrado = ""
        End If

        comando.Parameters.Add(New SqlParameter("@dosisSugerida", dosisSugerida))
        comando.Parameters.Add(New SqlParameter("@diasAdministracion", diasAdministracion))
        comando.Parameters.Add(New SqlParameter("@dilucionVolumen", dilucionVolumen))
        comando.Parameters.Add(New SqlParameter("@dosisAdministrado", dosisAdministrado))
        comando.Parameters.Add(New SqlParameter("@tiempoAdministrado", tiempoAdministrado))
        comando.Parameters.Add(New SqlParameter("@cantidadDias", cantidadDias))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Public Function Cargarprofesionales(ByVal rutUsuario As String, ByVal login As String) As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..GetProfesionalesSupervisa")
        comando.Parameters.Add(New SqlParameter("rutUsuario", rutUsuario))
        comando.Parameters.Add(New SqlParameter("login", login))

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("RutProf")), reader("NombreProf"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function GetInformeEstaFinalizado(ByVal _NroInicial As String, ByVal _anio As String, ByVal _bandera As String, ByVal _pac_numero As Double) As String
        Dim estado As String = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PATOLOGIA..PAT_GetEstadoFinalInforme")
        comando.Parameters.Add(New SqlParameter("@NroInicial", _NroInicial))
        comando.Parameters.Add(New SqlParameter("@anio", _anio))
        comando.Parameters.Add(New SqlParameter("@bandera", _bandera))
        comando.Parameters.Add(New SqlParameter("@pac_numero", _pac_numero))
        Try
            reader = comando.ExecuteReader
            reader.Read()
            estado = reader("PAT_RES_Finalizado")
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Return estado
    End Function

    Public Function siclopePodraGrabar(ByVal fecha As DateTime) As Boolean
        Dim retorno As Boolean = False
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..siclopePuedeGrabar")
        comando.Parameters.Add(New SqlParameter("@fecha", fecha))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("retorno")
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getPisoXBloques(ByVal codBloque As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..IND_CAM_Ubicaciones")
        comando.Parameters.Add(New SqlParameter("@Codigo", codBloque))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("TAB_CodigoPiso"), reader("TAB_DescripcionPiso"))
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function



    Public Function getCantidadCamasSalasBloque(ByVal codBloque As String, ByVal codPiso As String) _
        As Integer

        Dim retorno As Integer
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..IND_CAM_GetCantSalaBloque")
        comando.Parameters.Add(New SqlParameter("@Bloque", codBloque))
        comando.Parameters.Add(New SqlParameter("@Piso", codPiso))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("cantidad")
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getEnfermedadesCronicasPaciente(ByVal numeroFicha As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..FAR_CMBusEnfCronico_M")
        comando.Parameters.Add(New SqlParameter("@PAC_PAC_NumerFicha", numeroFicha))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("PAC_CRO_CodigoPatologia"), reader("TAB_FAR_Desc"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub guardarEnfermedadesCronicaPaciente(ByVal numeroFicha As String, ByVal codEnfermedad As String, ByVal usuario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..FAR_CMGrabaEnfCronico_M")
        comando.Parameters.Add(New SqlParameter("@PAC_CAR_NumerFicha", numeroFicha))
        comando.Parameters.Add(New SqlParameter("@PAC_CRO_CodigoPatologia_Aux", codEnfermedad))
        comando.Parameters.Add(New SqlParameter("@Fld_CodUsuario", usuario))

        Try
            reader = comando.ExecuteReader
            While reader.Read
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub eliminarEnfermedadesCronicaPaciente(ByVal numeroPaciente As String, ByVal codEnfermedad As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..FAR_CMEliminaEnfCronico_M")
        comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numeroPaciente))
        comando.Parameters.Add(New SqlParameter("@PAC_CRO_CodigoPatologia", codEnfermedad))

        Try
            reader = comando.ExecuteReader
            While reader.Read
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub getEnfermedadesCronicasPacienteKV(ByVal numeroPaciente As String)

    End Sub

    Public Function getNow() As DateTime
        Dim retorno As DateTime
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..getNow")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim temp As String = reader(0)
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function



    Public Function getDataReporteContraReferenciasSolicitadas(ByVal fechaInicio As String,
                                                               ByVal fechaTermino As String) As DataTable
        Dim retorno As DataTable = New DataTable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PRO_HCE_ContraReferenciasSolicitadas")
        comando.Parameters.Add(New SqlParameter("@FechaInicio", fechaInicio))
        comando.Parameters.Add(New SqlParameter("@FechaTermino", fechaTermino))
        Try
            reader = comando.ExecuteReader
            retorno.Load(reader)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getPlanillaExamenesLaboratorio() As DataTable
        Dim retorno As DataTable = New DataTable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetPlanillaExamenesLaboratorio")
        Try
            reader = comando.ExecuteReader
            retorno.Load(reader)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getHospitalesV2(ByVal codRegion As String) As Dictionary(Of Integer, String)
        Dim retorno As New Dictionary(Of Integer, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetAllHospitales")
        If codRegion IsNot Nothing Then
            comando.Parameters.Add(New SqlParameter("@region", codRegion))
        End If
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader(0), reader(1))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getServiciosV2() As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetServiciosV2")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader(0), reader(1))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function



    Public Function getCausaConsentimientoInformado(ByVal rutProfesional As String) As List(Of String)
        Dim retorno As New List(Of String)
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_HCE..HCE_GetCausasConsentimientoInformado")
            comando.Parameters.Add(New SqlParameter("@rutProfesional", rutProfesional))
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader(0))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getNumeroEstadiaPrehospitalizacion(ByVal numeroPaciente As Double, ByVal servicio As String,
                                                       ByVal especialidad As String, ByVal fechaPosible As DateTime) _
                                                As Integer
        Dim retorno As Integer = -1
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..LPA_GetNumeroEstadiaListaEspera")
            comando.Parameters.Add(New SqlParameter("@numeroPaciente", numeroPaciente))
            comando.Parameters.Add(New SqlParameter("@servicioHospital", servicio))
            comando.Parameters.Add(New SqlParameter("@especialidad", especialidad))
            comando.Parameters.Add(New SqlParameter("@probableHospitalizacion", fechaPosible))
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getRegiones() As Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAAGE_LeerRegiones")
        Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                diccionario.Add(reader("DVP_REG_Codigo"), reader("DVP_REG_Glosa"))
            End While
            conec.Cerrar_Conexion()
            Return diccionario
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getAbreviaturas() As Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetAbreviaturas")
        Dim diccionario As Dictionary(Of String, String) = New Dictionary(Of String, String)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                diccionario.Add(reader("HCE_Abreviatura"), reader("HCE_TEXT"))
            End While
            conec.Cerrar_Conexion()
            Return diccionario
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Sub grabarAbreviatura(ByVal id As String, ByVal texto As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GrabarAbreviaturas")
        comando.Parameters.Add(New SqlParameter("@abreviatura", id))
        comando.Parameters.Add(New SqlParameter("@texto", texto))
        Dim retorno As Boolean
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        If retorno = 0 Then
            Throw New Exception("Abreviatura ya ha sido ingresada anteriormente. Imposible agregar.")
        End If
    End Sub

    Public Sub grabarOpcionesUsuario(ByVal rut As String, ByVal textoGrande As Boolean)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..SetOpcionesUsuario")
        comando.Parameters.Add(New SqlParameter("@rutUsuario", rut))
        comando.Parameters.Add(New SqlParameter("@letraGrande", textoGrande))
        Dim retorno As Boolean
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
    End Sub

    Public Function getOpcionesUsuario(ByVal rut As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..getOpcionesUsuario")
        comando.Parameters.Add(New SqlParameter("@rutUsuario", rut))
        Dim retorno As Boolean = False
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
        End Try
        Return retorno
    End Function



    Public Function getPdfPorProcedimiento(ByVal idProcedimiento As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..getPdfPorProcedimiento")
        comando.Parameters.Add(New SqlParameter("@proNumero", idProcedimiento))
        Dim retorno As String = Nothing
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
        End Try
        Return retorno
    End Function


#Region "SSP:Contrareferencia"
    ''' <summary>
    ''' SSP 2015.06.25
    ''' Se obtiene un listado de contrarreferencias del paciente por recinto
    ''' </summary>
    ''' <param name="_RutPaciente">Identificador del Paciente</param>
    ''' <param name="_FechaInicio">Fecha de inicio que se requiere la información</param>
    ''' <param name="_FechaTermino">Fecha de termino que se requiere la información</param>
    ''' <returns>Historial del Paciente</returns>
    ''' <remarks></remarks>
    Public Function getContrarreferenciaListado(ByVal _RutPaciente As String,
                                                ByVal _FechaInicio As String,
                                                ByVal _FechaTermino As String) As DataTable
        conec.Conectar_Sin_Datos()
        Dim dataRetorno As DataTable = New DataTable

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Contrareferencia_Historial")
        comando.Parameters.Add(New SqlParameter("RutPaciente", _RutPaciente))
        comando.Parameters.Add(New SqlParameter("FechaInicio", _FechaInicio))
        comando.Parameters.Add(New SqlParameter("FechaTermino", _FechaTermino))
        Try

            reader = comando.ExecuteReader
            dataRetorno.Load(reader)
            conec.Cerrar_Conexion()

            Return dataRetorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' SSP 2015.06.30
    ''' Se obtiene un listado de contrarreferencias del paciente por profesional
    ''' </summary>
    ''' <param name="_RutPaciente">Identificador del Paciente</param>
    ''' <param name="_ProRut">Identificador del Paciente</param>
    ''' <returns>Historial del Paciente</returns>
    ''' <remarks></remarks>
    Public Function getContrarreferenciaLast(ByVal _RutPaciente As String) As DataTable
        conec.Conectar_Sin_Datos()
        Dim dataRetorno As DataTable = New DataTable

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Contrareferencia_Last")
        comando.Parameters.Add(New SqlParameter("RutPaciente", _RutPaciente))
        Try
            reader = comando.ExecuteReader
            dataRetorno.Load(reader)
            conec.Cerrar_Conexion()

            Return dataRetorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' SSP 2015.06.25
    ''' Se obtiene el detalle de contrarreferencia del Paciente
    ''' </summary>
    ''' <param name="_IdHce">identificador de HCE</param>
    ''' <param name="_Periodo">Año de la información</param>
    ''' <param name="_TipoHce"></param>
    ''' <param name="_Origen">Establecimiento de procedencia del paciente</param>
    ''' <returns>Detalle de Contrarreferencia</returns>
    ''' <remarks></remarks>
    Public Function getContrarreferenciaDetalle(ByVal _IdHce As String,
                                                ByVal _Periodo As String,
                                                ByVal _TipoHce As String,
                                                ByVal _Origen As String) As DataTable
        conec.Conectar_Sin_Datos()
        Dim dataRetorno As DataTable = New DataTable

        comando = conec.CrearComando("BD_HCE..PRO_HCE_Contrareferencia_Detalle")
        comando.Parameters.Add(New SqlParameter("IdHce", _IdHce))
        comando.Parameters.Add(New SqlParameter("Periodo", _Periodo))
        comando.Parameters.Add(New SqlParameter("TipoHce", _TipoHce))
        comando.Parameters.Add(New SqlParameter("Origen", _Origen))

        Try
            reader = comando.ExecuteReader
            dataRetorno.Load(reader)
            conec.Cerrar_Conexion()

            Return dataRetorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
            Return Nothing
        End Try
    End Function
#End Region

    Public Function getMensajeUltimoGes(ByVal numeroPaciente As Double, ByVal idServicio As String) As String
        conec.Conectar_Sin_Datos()
        Dim dataRetorno As DataTable = New DataTable

        comando = conec.CrearComando("BD_HCE..HCE_GetUltimoRegistroGes")
        comando.Parameters.Add(New SqlParameter("numPac", numeroPaciente))
        comando.Parameters.Add(New SqlParameter("servicio", idServicio))

        Try
            reader = comando.ExecuteReader
            Dim retorno As String = ""
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()

            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
            Return Nothing
        End Try
    End Function

    Public Sub grabarArchivoSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                   ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String)
        conec.Conectar_Sin_Datos()
        Dim dataRetorno As DataTable = New DataTable

        comando = conec.CrearComando("BD_HCE..HCE_GrabarArchivo")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPac))
        comando.Parameters.Add(New SqlParameter("@servicio", servicio))
        comando.Parameters.Add(New SqlParameter("@rutMedico", rutProfesional))
        comando.Parameters.Add(New SqlParameter("@archivo", nombreArchivo))
        comando.Parameters.Add(New SqlParameter("@tipo", tipo))
        comando.Parameters.Add(New SqlParameter("@nombre", nombre))

        Try
            reader = comando.ExecuteReader
            Dim retorno As String = ""
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
    End Sub

    Public Function getArchivoSiclope(ByVal numPac As Double, ByVal tipo As Integer) As List(Of CLS_Imagen)
        Dim retorno As New List(Of CLS_Imagen)
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("BD_HCE..HCE_GetArchivos")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPac))
        comando.Parameters.Add(New SqlParameter("@tipo", tipo))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New CLS_Imagen(reader))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function


    Public Function test() As String
        Dim retorno As String = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..SIST_GetLogin")
        comando.Parameters.Add(New SqlParameter("@login", "olara"))
        comando.Parameters.Add(New SqlParameter("@pass", "olara"))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("detalle")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getMereceTimbre(ByVal numeroPaciente As Double, ByVal ahora As DateTime) As Boolean
        Dim seudoRetorno As String = ""
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_BuscarPrevisionDelVerificador")
            comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numeroPaciente))
            comando.Parameters.Add(New SqlParameter("@FechaCitacion", ahora.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)))
            comando.Parameters.Add(New SqlParameter("@SER_ESP_Codigo", ""))
            reader = comando.ExecuteReader
            While reader.Read
                seudoRetorno = reader(1)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return (seudoRetorno = "S")
    End Function

    Public Function getUnidadMedida(ByVal codigoMaterial As String) As String
        Dim retorno As String = ""
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ABASTECIMIENTO..TB_GetUnidadMedida")
            comando.Parameters.Add(New SqlParameter("@matCodigo", codigoMaterial))
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function getSala(ByVal cama As String)
        Dim retorno As String = ""
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_HCE..HCE_GetSala")
            comando.Parameters.Add(New SqlParameter("@idCama", cama))
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '    MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function



    Private Function GenerarXML(idFormulario As String, ByVal tipo As String, Optional subTipo As String = Nothing, Optional diagnostico As String = "", Optional datosClinicos As String = "")
        Dim addString As New System.Text.StringBuilder
        addString.Append("<param>")
        addString.Append("<nombre>")
        addString.Append("idFormulario")
        addString.Append("</nombre>")
        addString.Append("<valor>")
        addString.Append(idFormulario)
        addString.Append("</valor>")
        addString.Append("</param>")
        addString.Append("<param>")
        addString.Append("<nombre>")
        addString.Append("tipoFormulario")
        addString.Append("</nombre>")
        addString.Append("<valor>")
        addString.Append(tipo)
        addString.Append("</valor>")
        addString.Append("</param>")

        addString.Append("<param>")
        addString.Append("<nombre>")
        addString.Append("Diagnostico")
        addString.Append("</nombre>")
        addString.Append("<valor>")
        addString.Append(diagnostico)
        addString.Append("</valor>")
        addString.Append("</param>")

        addString.Append("<param>")
        addString.Append("<nombre>")
        addString.Append("Datos Clinicos")
        addString.Append("</nombre>")
        addString.Append("<valor>")
        addString.Append(datosClinicos)
        addString.Append("</valor>")
        addString.Append("</param>")

        If subTipo IsNot Nothing Then
            addString.Append("<param>")
            addString.Append("<nombre>")
            addString.Append("subTipoFormulario")
            addString.Append("</nombre>")
            addString.Append("<valor>")
            addString.Append(subTipo)
            addString.Append("</valor>")
            addString.Append("</param>")
        End If

        Return addString.ToString
    End Function

    Public Function validarPrescripcionMedico(ByVal codFarmaco As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..FAR_ValidarPrescripcionMedico")
        comando.Parameters.Add(New SqlParameter("@codFarmaco", codFarmaco))

        Try
            Dim ret As Boolean = comando.ExecuteScalar
            conec.Cerrar_Conexion()
            Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function validarPrescripcionPatologia(ByVal codFarmaco As String, ByVal codPatologia As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_FARMACIA..FAR_ValidarPrescripcionPorPatologia")
        comando.Parameters.Add(New SqlParameter("@codFarmaco", codFarmaco))
        comando.Parameters.Add(New SqlParameter("@codPat", codPatologia))

        Try
            Dim ret As Boolean = comando.ExecuteScalar
            conec.Cerrar_Conexion()
            Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function episodioEsContrareferencia(ByVal id As Integer, ByVal periodo As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_IsContrareferencia")
        comando.Parameters.Add(New SqlParameter("@id", id))
        comando.Parameters.Add(New SqlParameter("@periodo", periodo))

        Try
            Dim ret As Boolean = comando.ExecuteScalar
            conec.Cerrar_Conexion()
            Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub episodioEliminarContrareferencia(ByVal id As Integer, ByVal periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_EliminarContrareferencia")
        comando.Parameters.Add(New SqlParameter("@id", id))
        comando.Parameters.Add(New SqlParameter("@periodo", periodo))

        Try
            'Dim ret As Boolean = comando.ExecuteScalar
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
            'Return ret
        Catch ex As Exception
            conec.Cerrar_Conexion()
            'MessageBox.Show(ex.Message, "Información del sistema", _
            '            MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Return False
        End Try
    End Sub


    Public Function getFarmacoNoProgramado(ByVal id As String) As CLS_FarmacoNoProgramado
        Dim retorno As CLS_FarmacoNoProgramado = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetFarmacoOcasional")
        comando.Parameters.Add(New SqlParameter("@correlativo", id))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = New CLS_FarmacoNoProgramado(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getSiEsHospitalNuevo() As Boolean
        Dim retorno As Boolean = False
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..INTGR_GetSiEsNuevoHospital")
        Try
            retorno = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    'PERSISTENCIA PARA PROGRAMACIÓN --- RBC 12/07/17 12:25:00
    Public Function getActividades() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_ObtPrestacionesEnfermeria")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("CodigoPrestacion")), reader("Descripcion"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getBloquesHorarios() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_ObtIntervaloHorarios")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("CantidadMinutos")), reader("Descripcion"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function insertarProgramacionActividad(ByVal numEstadia As Integer,
                                             ByVal numPaciente As Integer,
                                             ByVal codPrestacion As String,
                                             ByVal usuario As String,
                                             ByVal fechaProg As DateTime)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_InsProgramacion")
        comando.Parameters.Add(New SqlParameter("@EST_Numero", numEstadia))
        comando.Parameters.Add(New SqlParameter("@PAC_Numero", numPaciente))
        comando.Parameters.Add(New SqlParameter("@PRE_Codigo", codPrestacion))
        comando.Parameters.Add(New SqlParameter("@Usuario", usuario))
        comando.Parameters.Add(New SqlParameter("@FechaProgramacion", fechaProg))

        Dim retorno As Integer
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("idResultado")
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
            Return Nothing
        End Try
    End Function

    Public Function GetProgramacionEnfermeria(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        conec.Conectar_Sin_Datos()
        Dim fechaAux As String = fecha.Split("-")(1) + "/" + fecha.Split("-")(0) + "/" + fecha.Split("-")(2)
        comando = conec.CrearComando("BD_HCC..HCC_ObtProgramacionDiaPacienteMedico")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPaciente))
        comando.Parameters.Add(New SqlParameter("@numeroEstadia", numEstadia))
        comando.Parameters.Add(New SqlParameter("@fecha", fechaAux))

        Dim retorno As New DataTable
        Try
            reader = comando.ExecuteReader
            retorno.Load(reader)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub insertarEjecucionActividad(ByVal idProgramacion As Integer,
                                          ByVal horaProgramada As DateTime)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_InsEjecucionActividad")
        comando.Parameters.Add(New SqlParameter("@PROG_IdProgramacion", idProgramacion))
        comando.Parameters.Add(New SqlParameter("@HoraProgramada", horaProgramada))

        Dim retorno As Boolean
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
    End Sub
    '************************** END PERSISTENCIA PROGRAMACIÓN


    Public Function modificarFechaAlta(ByVal nuevaFechaAlta As DateTime) As Boolean
        conec.Cerrar_Conexion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_ActualizaFechaSoloParaRptEpicrisis")
        conec.CrearParametro("NuevaFechaAlta", nuevaFechaAlta, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            comando.ExecuteReader()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GuardarEpicrisisBase(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String,
                                         ByVal usuario As String,
                                         ByVal FechaHoraAlta As DateTime,
                                         ByVal DescripcionInfeccion As String,
                                         ByVal CodigoClavien As Int32, ByVal SufijoClavien As String, ByVal HayVentilacionMecanica As String,
                                         ByVal HayTransfusiones As String, ByVal HayNutricionParental As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_EPIGuardar2")
        comando.Parameters.Add(New SqlParameter("PAC_PAC_Numero", NumeroPaciente))
        comando.Parameters.Add(New SqlParameter("ATC_EST_Numero", NumeroEstadia))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_Infeccion", DescripcionInfeccion))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_CodClavien", CodigoClavien))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_SufClavien", SufijoClavien))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_VentMec", HayVentilacionMecanica))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_Transfusiones", HayTransfusiones))
        comando.Parameters.Add(New SqlParameter("PAC_EPI_NutParental", HayNutricionParental))

        Try
            comando.ExecuteReader()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Return False
        End Try
    End Function



    Public Function ObtenerCIE10Tabulares() As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        retorno.Add("", "Seleccione Categoría")
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..ObtenerCIETabulares")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("CIE_TAB_INI").ToString.Trim + "-" + reader("CIE_TAB_TER").ToString.Trim, reader("TEXT").ToString.Trim)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function ObtenerCIE10Grupos(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        retorno.Add("", "Seleccione Grupo")
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..ObtenerCIEGrupo")
        comando.Parameters.Add(New SqlParameter("@CIE_GRP_INI", inicial))
        comando.Parameters.Add(New SqlParameter("@CIE_GRP_TER", final))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Try
                    retorno.Add(reader("CIE_GRP_INI").ToString.Trim + "-" + reader("CIE_GRP_TER").ToString.Trim, reader("TEXT").ToString.Trim)
                Catch ex As Exception

                End Try
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
        End Try
        Return retorno
    End Function

    Public Function ObtenerCIE10Categorias(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        retorno.Add("", "Seleccione Categoría")
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..ObtenerCIECategoria")
        comando.Parameters.Add(New SqlParameter("@CIE_SUBCAT_CODIGO_INI", inicial))
        comando.Parameters.Add(New SqlParameter("@CIE_SUBCAT_CODIGO_TER", final))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Try
                    retorno.Add(reader("CIE_SUBCAT_CODIGO").ToString.Trim, reader("TEXT").ToString.Trim)
                Catch ex As Exception

                End Try
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
        End Try
        Return retorno
    End Function

    Public Function ObtenerCIE10SubCategorias(ByVal categoria As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        retorno.Add("", "Seleccione SubCategoría")
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..ObtenerCIESubcategoria")
        comando.Parameters.Add(New SqlParameter("@CIE_SUBCAT_CODIGO", categoria))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Try
                    retorno.Add(reader("CIE_SUBCAT_CODIGO").ToString.Trim, reader("TEXT").ToString.Trim)
                Catch ex As Exception

                End Try
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
        End Try
        Return retorno
    End Function

    Public Function ObtenerCIE10SubCategoriasBusquedaLibre(ByVal patron As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        retorno.Add("", "Seleccione SubCategoría")
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..ObtenerCIESubcategoriaBusquedaLibre")
        comando.Parameters.Add(New SqlParameter("@patron", patron))

        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("CIE_SUBCAT_CODIGO"), reader("TEXT"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub GrabarIndicacionEnfermeria(numPac As Double, numEst As Double, actividad As String, observacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCE_DejarIndicacionEnfermeria")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPac))
        comando.Parameters.Add(New SqlParameter("@numeroEstadia", numEst))
        comando.Parameters.Add(New SqlParameter("@codigoPrestacion", actividad))
        comando.Parameters.Add(New SqlParameter("@obs", observacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Public Function tienePermisoRegistroHospitalizacion(opcion As Integer) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetPermisoSiclope")
        comando.Parameters.Add(New SqlParameter("@opcion", opcion))
        Dim retorno As Boolean = False
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub eliminarActividad(id As Integer)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_EliminarActividad")
        comando.Parameters.Add(New SqlParameter("@idActividad", id))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getIndicacionesMedicas() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetIndicacionesMedicas")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("CodigoPrestacion")), reader("Descripcion"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Sub GrabarIndicacionMedicaNF(numPac As Double, numEst As Double, actividad As String, observacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_InsertarIndicacionMNF")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPac))
        comando.Parameters.Add(New SqlParameter("@numeroEstadia", numEst))
        comando.Parameters.Add(New SqlParameter("@codigoPrestacion", actividad))
        comando.Parameters.Add(New SqlParameter("@obs", observacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getProgrIndicMNF(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        conec.Conectar_Sin_Datos()
        Dim fechaAux As String = fecha.Split("-")(1) + "/" + fecha.Split("-")(0) + "/" + fecha.Split("-")(2)
        comando = conec.CrearComando("BD_HCE..HCE_GetProgrIndicMNF")
        comando.Parameters.Add(New SqlParameter("@fecha", fechaAux))
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numPaciente))
        comando.Parameters.Add(New SqlParameter("@numeroEstadia", numEstadia))

        Dim retorno As New DataTable
        Try
            reader = comando.ExecuteReader
            retorno.Load(reader)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Sub GrabarIndicacionMedicaNF(glosa As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_InsertarNuevaIndicacionMNF")
        comando.Parameters.Add(New SqlParameter("@glosa", glosa))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub suspenderActividad(idIndicacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_SuspenderIMNF")
        comando.Parameters.Add(New SqlParameter("@idIndicacion", idIndicacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub reactivarActividad(idIndicacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCC..HCC_ReactivarIMNF")
        comando.Parameters.Add(New SqlParameter("@idIndicacion", idIndicacion))

        Try
            reader = comando.ExecuteReader
            While reader.Read

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getNombreUsuario(user As String) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..USR_GetNombreUsuario")
        comando.Parameters.Add(New SqlParameter("@user", user))

        Dim retorno As String = ""
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("Nombre")
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Public Function PersonaPerteneceServicio(servicio As String, rutProfesional As String) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..HCE_PersonaParteServicio")
        comando.Parameters.Add(New SqlParameter("@servicio", servicio))
        comando.Parameters.Add(New SqlParameter("@rut", rutProfesional))

        Dim retorno As Boolean = False
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function



    Public Function SetToken() As KeyValuePair(Of String, String)
        Dim key As String = UsuarioBD.usuarioBD
        Dim retorno As New KeyValuePair(Of String, String)("", "")
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..InsertarTokenImpresion")
        comando.Parameters.Add(New SqlParameter("@key", key))
        conec.Conectar_Sin_Datos()
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            While reader.Read
                retorno = New KeyValuePair(Of String, String)(key, reader(0))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function
    Public Sub eliminarListaEsperaPabellon(ByVal _numeroPaciente As Double, ByVal solicitud As CLS_SolicitudPabellon)
        If Not solicitud.numeroEstadia1.Equals("") Then
            Me.eliminarListaEsperaPabellon(_numeroPaciente, solicitud.numeroEstadia1)
        End If
    End Sub

    Private Sub eliminarListaEsperaPabellon(ByVal _numeroPaciente As Double, ByVal solicitud As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..PAB_EliminarListaEspera")
        comando.Parameters.Add(New SqlParameter("@numPac", _numeroPaciente))
        comando.Parameters.Add(New SqlParameter("@numEstad", solicitud))

        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Function GetUrlReportabilidadWeb() As String
        Dim retorno As String = ""
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_GetServidorImpresion")
        conec.Conectar_Sin_Datos()
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            While reader.Read
                retorno = reader(0)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function EsProfAutorizadoParaInvalidarSolicitudGes(ByVal usuario As String) As Boolean
        Dim habilitado As Int32 = 0
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..HCE_EsProfAutorizadoParaInvalidarSolicitudGes")
        comando.Parameters.Add(New SqlParameter("@usuario", usuario))
        conec.Conectar_Sin_Datos()
        Try
            reader = comando.ExecuteReader
            reader.Read()
            habilitado = Convert.ToInt32(reader(0))
            conec.Cerrar_Conexion()
            Return habilitado
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
    End Function

    Public Function EsGesInvalido(ByVal IDHce As Int32) As Boolean
        Dim invalido As Int32 = 0
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_GesEsInvalido")
        comando.Parameters.Add(New SqlParameter("@Id_Hce", IDHce))
        conec.Conectar_Sin_Datos()
        Try
            reader = comando.ExecuteReader
            reader.Read()
            invalido = Convert.ToInt32(reader(0))
            conec.Cerrar_Conexion()
            Return invalido
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
    End Function

    Public Function InvalidaGes(ByVal IDHce As Int32, ByVal codMotivo As String, ByVal explicacionMotivo As String, ByVal tipo As Integer, ByVal periodoHce As Integer) As Boolean
        Dim confirma As Int32 = 0
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_InsertarGesInvalido")
        comando.Parameters.Add(New SqlParameter("@IdHce", IDHce))
        comando.Parameters.Add(New SqlParameter("@periodo", periodoHce))
        comando.Parameters.Add(New SqlParameter("@tipo", tipo))
        comando.Parameters.Add(New SqlParameter("@codMotivo", codMotivo))
        comando.Parameters.Add(New SqlParameter("@fecha", DateTime.Now()))
        comando.Parameters.Add(New SqlParameter("@textoMotivo", explicacionMotivo))
        conec.Conectar_Sin_Datos()
        Try
            confirma = Convert.ToInt32(comando.ExecuteScalar())
            conec.Cerrar_Conexion()
            Return confirma
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return confirma
        End Try
    End Function

    Public Function InvalidaGesPorDesfaseFecha(ByVal IDHce As Int32, ByVal nuevaFecha As DateTime, ByVal tipo As Integer, ByVal periodoHce As Integer) As Int32
        Dim nuevoIdHce As Int32 = 0
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_InsertarGesInvalido")
        comando.Parameters.Add(New SqlParameter("@IdHce", IDHce))
        comando.Parameters.Add(New SqlParameter("@periodo", periodoHce))
        comando.Parameters.Add(New SqlParameter("@tipo", tipo))
        comando.Parameters.Add(New SqlParameter("@codMotivo", "90"))
        comando.Parameters.Add(New SqlParameter("@fecha", nuevaFecha))
        comando.Parameters.Add(New SqlParameter("@textoMotivo", Nothing))
        conec.Conectar_Sin_Datos()
        Try
            nuevoIdHce = Convert.ToInt32(comando.ExecuteScalar())
            conec.Cerrar_Conexion()
            Return nuevoIdHce
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return nuevoIdHce
        End Try
    End Function

    Public Function getListaMotivosInvalidacionGes() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_getListaMotivosInvalidacionGes")
        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("HCE_IdMotivo")), reader("HCE_Motivo"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getMotivosGES() As List(Of ClsCombo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_getListaMotivosInvalidacionGes")

        Dim lista As New List(Of ClsCombo)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                combo = New ClsCombo(CStr(reader("HCE_IdMotivo")), reader("HCE_Motivo"))
                lista.Add(combo)
            End While
            conec.Cerrar_Conexion()
            Return lista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function ValidaExtremidad(ByVal _prestacion As String) As String
        Dim Valida As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_ValidaExtremidad")
        conec.CrearParametro("PRE_PRE_COdigo", Trim(_prestacion), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return Valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Valida = ""
        End Try
    End Function

    Public Function getPrestacionesSmart(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Dim retorno As New List(Of KeyValuePair(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_BusquedaPrestacionesSmart")
        comando.Parameters.Add(New SqlParameter("@string", texto))
        comando.Parameters.Add(New SqlParameter("@delimiter", " "))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New KeyValuePair(Of String, String)(reader("CODIGO"), reader("NOMBRE")))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function
    Public Function getPrestaciones() As List(Of KeyValuePair(Of String, String))
        Dim retorno As New List(Of KeyValuePair(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetPrestaciones")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New KeyValuePair(Of String, String)(reader("codigo").ToString().Trim(), reader("nombre").ToString().Trim()))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function

    Public Function ValidaLateralidad(ByVal _prestacion As String) As String
        Dim Valida As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_ValidaLateralidad")
        conec.CrearParametro("PRE_PRE_COdigo", Trim(_prestacion), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Valida = reader("Valida")
            End While
            conec.Cerrar_Conexion()
            Return Valida
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Valida = ""
        End Try
    End Function
    Public Function getPlanoPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_GetPlanoPresta")
        comando.Parameters.Add(New SqlParameter("@Clave", prestacion))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("TAB_Codigo").ToString().Trim(), reader("TAB_Descripcion").ToString().Trim)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function
    Public Function getExtremidadPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_GetExtremPresta")
        comando.Parameters.Add(New SqlParameter("@Clave", prestacion))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("TAB_Codigo").ToString().Trim(), reader("TAB_Descripcion").ToString().Trim)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function
    Public Function getAllCie10() As List(Of KeyValuePair(Of String, String))
        Dim retorno As New List(Of KeyValuePair(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_getDiagnosticosCie10")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New KeyValuePair(Of String, String)(reader("CODIGO"), reader("NOMBRE")))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getLock(ByVal fechaSolicitud As DateTime) As Boolean
        Dim retorno As Boolean = True
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetLockOfSol")
        comando.Parameters.Add(New SqlParameter("@fechaSolicitud", fechaSolicitud))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("valido")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function

    Public Function getSearchCie10(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Dim retorno As New List(Of KeyValuePair(Of String, String))
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_BusquedaCie10Smart")
        comando.Parameters.Add(New SqlParameter("@string", texto))
        comando.Parameters.Add(New SqlParameter("@delimiter", " "))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(New KeyValuePair(Of String, String)(reader("CODIGO"), reader("NOMBRE")))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        Return retorno
    End Function
    Public Function pabellonDebeRegistrarListaEspera(ByVal prestacion As String, ByVal pac As Double) As String
        Dim retorno As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_PabellonDebeRegistrarListaEspera")
        comando.Parameters.Add(New SqlParameter("@codigo", prestacion))
        comando.Parameters.Add(New SqlParameter("@numPac", pac))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("debeRegistrarListaEspera")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return retorno
    End Function
    Public Sub AsociaDiagnosticoLE(ByVal _numero, ByVal lb_codigo, ByVal _estadia)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_Ingresar_Diag_ListaEspera_C10")
        conec.CrearParametro("PAC_Numero", Trim(_numero), SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("Diagnostico", Trim(lb_codigo), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("NumeroEstadia", Trim(_estadia), SqlDbType.VarChar, 5, ParameterDirection.Input)



        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Sub asociaPrestacionLE(ByVal _numero, ByVal lb_codPrestacion, ByVal _estadia, ByVal ges, ByVal onco, ByVal idListaEspera)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_Ingresar_Interv_ListaEspera")
        conec.CrearParametro("PAC_Numero", Trim(_numero), SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("Intervencion", Trim(lb_codPrestacion), SqlDbType.VarChar, 10, ParameterDirection.Input)
        'conec.CrearParametro("NumeroEstadia", Trim(_estadia), SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("idListaEspera", Trim(idListaEspera), SqlDbType.VarChar, 10, ParameterDirection.Input)
        If CType(ges, Boolean) Then
            conec.CrearParametro("esGes", "S", SqlDbType.VarChar, 1, ParameterDirection.Input)
        End If
        If onco Then
            conec.CrearParametro("esOnco", "S", SqlDbType.VarChar, 1, ParameterDirection.Input)
        End If


        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Sub grabarDiagnosticoLE(ByVal _codigo, ByVal _Fecha, ByVal _tipo, ByVal _numero, ByVal _estadia, ByVal _usuario)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_IngresarRegistroDiagnostico")
        conec.CrearParametro("CodigDiagn", Trim(_codigo), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("FechaIni", Trim(_Fecha), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TipoDiagn", Trim(_tipo), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("NumeroPaciente", Trim(_numero), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("NumeroEstadia", Trim(_estadia), SqlDbType.VarChar, 5, ParameterDirection.Input)
        conec.CrearParametro("UserName", Trim(_usuario), SqlDbType.VarChar, 8, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Function GrabarLE(ByVal numero, ByVal fecha, ByVal estadia, ByVal extremidad, ByVal plano, ByVal esGes, ByVal diagnostico, ByVal especialidad) As Int64?
        Dim retorno As Int64? = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_PABELLON..MM_PAB_Grabar_PAB_ListaEspera_C10")
        conec.CrearParametro("PAC_Numero", Trim(numero), SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("Fecha", Trim(fecha), SqlDbType.VarChar, 10, ParameterDirection.Input)
        'conec.CrearParametro("NumeroEstadia", Trim(estadia), SqlDbType.VarChar, 7, ParameterDirection.Input)
        conec.CrearParametro("diagnostico", Trim(diagnostico), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("PRE_Extremidad", Trim(extremidad), SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("PRE_Plano", Trim(plano), SqlDbType.VarChar, 2, ParameterDirection.Input)
        ' If (esGes IsNot Nothing) Then
        conec.CrearParametro("PAB_Ges", Trim(esGes), SqlDbType.VarChar, 2, ParameterDirection.Input)
        ' End If
        conec.CrearParametro("especialidad", Trim(especialidad), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ubicacion", 1, SqlDbType.Int, 1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno = reader("ID_ListaEspera")
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Return retorno
    End Function


End Class



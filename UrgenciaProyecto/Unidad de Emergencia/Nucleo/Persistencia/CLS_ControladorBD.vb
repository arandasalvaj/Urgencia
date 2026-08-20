' Controlador de la base datos. 
' @author Patricio Marín Tapia

Imports VB = Microsoft.VisualBasic
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Data
Imports System.Data.SqlClient
Imports Unidad_de_Emergencia
Imports Unidad_de_Emergencia.Logica.DireccionFtp
Imports System.Threading.Tasks

Public Class CLS_ControladorBD

    Private Shared _instancia As CLS_ControladorBD
    Dim tiempo_bd As CLS_Tiempo
    Private Declare Function SQLDataSources Lib "ODBC32.DLL" (henv As Integer, fDirection As Short, szDSN As String, cbDSNMax As Short, ByRef pcbDSN As Short, szDescription As String, cbDescriptionMax As Short, ByRef pcbDescription As Short) As Short
    Private Declare Function SQLAllocEnv Lib "ODBC32.DLL" (ByRef env As Integer) As Short

    Const SQL_SUCCESS As Integer = 0
    Const SQL_FETCH_NEXT As Integer = 1
    Public conec As CLS_ManejadorSQLServer
    Private comando As SqlClient.SqlCommand
    Private reader As SqlClient.SqlDataReader
    Public Usuario_BD As CLS_UsuarioBD
    Private Combo_BD As CLS_Combo
    Private dau_BD As CLS_DauBD
    Private Diagnostico_BD As CLS_Diagnostico
    Private DiagnosticoNew_BD As CLS_DiagnosticoNew
    Private DiagnosticoCie10_BD As CLS_Cie10
    Private Cama_BD As CLS_Cama
    Private Sala_BD As CLS_Sala



    Private Sub New()
        ' para la creacion de esta clase usaremos
        ' patron Singleton

    End Sub

    ' se crea una instancia del controlador de la BD
    Public Shared ReadOnly Property Instancia() As CLS_ControladorBD
        Get
            If _instancia Is Nothing Then
                _instancia = New CLS_ControladorBD
            End If
            Return _instancia
        End Get
    End Property



    Public Function Llenar_ComboServidores() As List(Of CLS_Combo)
        'Dim i As Short
        'Dim sDSNItem As String
        'Dim sDRVItem As String
        'Dim sDRV As String
        'Dim iDSNLen As Short
        'Dim iDRVLen As Short
        'Dim lHenv As Integer
        'Dim sDSN As String

        'Llenar_ComboServidores = New List(Of CLS_Combo)
        'If SQLAllocEnv(lHenv) <> -1 Then
        '    Do Until i <> SQL_SUCCESS
        '        sDSNItem = Space(1024)
        '        sDRVItem = Space(1024)
        '        i = SQLDataSources(lHenv, SQL_FETCH_NEXT, sDSNItem, 1024, iDSNLen, sDRVItem, 1024, iDRVLen)
        '        sDSN = VB.Left(sDSNItem, iDSNLen)
        '        sDRV = VB.Left(sDRVItem, iDRVLen)
        '        If sDRV = "SQL Server" And sDSN <> "MQIS" And sDSN <> "LocalServer" Then
        '            Dim objCombo As CLS_Combo
        '            objCombo = New CLS_Combo("", sDSN)
        '            Llenar_ComboServidores.Add(objCombo)
        '        End If
        '    Loop
        'End If
        'Return Llenar_ComboServidores
        Return Nothing
    End Function

    Public Function SaveFavorito(newFavorito As Favorito) As Boolean
        Dim idfav As Integer
        Dim respuesta As String
        respuesta = ""
        If newFavorito.id = "" Then
            idfav = 0
        Else
            idfav = CInt(newFavorito.id)
        End If
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Savefavorito")
        conec.CrearParametro("titulo", newFavorito.titulo, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("descripcion", newFavorito.descripcion, SqlDbType.VarChar, 3000, ParameterDirection.Input)
        conec.CrearParametro("area", newFavorito.area, SqlDbType.VarChar, 15, ParameterDirection.Input)
        conec.CrearParametro("codUsuario", newFavorito.codUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("idFavorito", idfav, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                respuesta = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
            If respuesta.Equals("SI") Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Public Function DeleteFavorito(idfav As Integer) As Boolean
        Dim respuesta As String
        respuesta = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Deletefavorito")
        conec.CrearParametro("idFavorito", idfav, SqlDbType.Int, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                respuesta = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
            If respuesta.Equals("SI") Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function



    Public Function SeleccionaServidor(Var_Servidor) As String
        Select Case Var_Servidor
            'Case "SOCOMPA"
            '-------------------Estaba Comentado Jean -------------------------
            'Try
            '    If (System.Net.Dns.GetHostAddresses("bd.hantofagasta.com").Length) > 0 Then
            '        SeleccionaServidor = "bd.hantofagasta.com"
            '    Else
            '        SeleccionaServidor = "bd.hospitalantofagasta.gob.cl"
            '    End If
            'Catch ex As Exception
            '    SeleccionaServidor = "bd.hospitalantofagasta.gob.cl"
            'End Try
            '-------------------Estaba Comentado Jean -------------------------
            'SeleccionaServidor = "10.67.84.215"
            'Case "CALAMA_TEST"
            'SeleccionaServidor = "10.5.148.95"
            'Case "MEJILLONES"
            'SeleccionaServidor = "10.8.87.250"
            'Case "TALTAL"
            'SeleccionaServidor = "10.8.87.233"
            'Case "TOCOPILLA"
            'SeleccionaServidor = "10.5.52.202"
            Case "CALAMA"
                SeleccionaServidor = "10.5.148.95"
            Case "DESARROLLO"
                SeleccionaServidor = "10.67.14.136"
                'Case Else
                'SeleccionaServidor = "SDFN3-PC\DESARROLLO"
        End Select
    End Function

    Public Sub guardarCie10(codCie10 As Object, userfav As String)
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("URG_AgregarCie10Fav")
        conec.CrearParametro("@Codigo", codCie10, SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("@UserFav", RTrim(userfav), SqlDbType.VarChar, 12, ParameterDirection.Input)
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Function obtenerCie10Fav(userfav As String) As List(Of CLS_Cie10)
        Dim llenarListaCie10 As List(Of CLS_Cie10) = New List(Of CLS_Cie10)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerCie10Fav")
        conec.CrearParametro("@UserFav", RTrim(userfav), SqlDbType.VarChar, 12, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim diagCie10 As New CLS_Cie10(
                    reader("CodCie10"),
                    reader("DescCie10")
                )

                llenarListaCie10.Add(diagCie10)
            End While
            conec.Cerrar_Conexion()
            Return llenarListaCie10
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function buscarConexionFonasa() As Boolean
        buscarConexionFonasa = False
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ExisteConexionFonasa")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarConexionFonasa = reader("CerExiste")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function
    Public Function obtnerUrgenciasActivas() As Integer
        obtnerUrgenciasActivas = 1
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GetNumerodeUrgencias")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtnerUrgenciasActivas = reader("activos")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function grabarDatos(indicadorUser As CLS_IndicadorStatistics) As String
        grabarDatos = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_grabarDatosIndicador")
        conec.CrearParametro("IND_timeInterval", indicadorUser.obtTimeInterval, SqlDbType.Int, 10, ParameterDirection.Input)
        conec.CrearParametro("IND_Usuario", indicadorUser.obtUsuario, SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("IND_tipoProfesional", indicadorUser.obtTipoProfesional, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("IND_Saturacion", indicadorUser.obtUserSaturacion, SqlDbType.Int, 10, ParameterDirection.Input)
        conec.CrearParametro("IND_UserMood", indicadorUser.obtUserMood, SqlDbType.Int, 10, ParameterDirection.Input)
        conec.CrearParametro("ID_Calculo", indicadorUser.obtId_Calculo, SqlDbType.BigInt, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabarDatos = reader("Mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function obtenerNombreProfesional(rutProf As String) As String
        obtenerNombreProfesional = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarNombreProfesional")
        conec.CrearParametro("RPA_Rut", rutProf, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerNombreProfesional = reader("Nombre")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function


    Public Function buscarAbandono(numForm As String) As String
        buscarAbandono = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarABANDONO")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarAbandono = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function conectarUsuario(usuario As String, password As String, ipServidor As String) As Boolean

        Dim prueba As Boolean
        conec = New CLS_ManejadorSQLServer(usuario, password, ipServidor)
        prueba = conec.Conectar(usuario, password, ipServidor)
        If prueba = True Then
            conectarUsuario = True
        Else
            conectarUsuario = False
        End If
        conec.Cerrar_Conexion()
    End Function

    Public Function autentificarUsuario(usuario As String, contraseña As String, servidor As String) As CLS_UsuarioBD
        autentificarUsuario = Nothing
        Dim rut As String
        Dim ipServidor As String = ""
        ipServidor = CLS_ControladorBD.Instancia.SeleccionaServidor(servidor)
        If conectarUsuario(usuario, contraseña, ipServidor) Then
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_AutentificarUsuario")
            conec.CrearParametro("Sistema", "24", SqlDbType.VarChar, 10, ParameterDirection.Input)
            conec.CrearParametro("Usuario", Trim(usuario), SqlDbType.VarChar, 10, ParameterDirection.Input)

            Try
                reader = comando.ExecuteReader
                While reader.Read
                    autentificarUsuario = New CLS_UsuarioBD(usuario, contraseña, reader("Segu_Usr_RUT"), reader("Segu_Usr_Nombre"), reader("SER_PRO_Tipo"),
                                                            reader("TAB_ID_Privilegio"), reader("Segu_FLD_CCCODIGO"), ipServidor, servidor, reader("Segu_Vigente"))

                    rut = reader("Segu_Usr_RUT")


                    Usuario_BD = autentificarUsuario

                End While
                conec.Cerrar_Conexion()
            Catch ex As Exception
                conec.Cerrar_Conexion()
                MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
        'Usuario_BD.obttipoProfesionalBD() = BuscarTipoFuncionario(rut)
    End Function


    Public Function obtenerDatosCI(obtNumPaciente As Integer) As CLS_CarnetBD
        obtenerDatosCI = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ObtenerCI")
        conec.CrearParametro("PAC_Num", obtNumPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerDatosCI = New CLS_CarnetBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try


    End Function

    Public Function BuscarTipoFuncionario(rut As String) As String

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaTipoProf_net")
        conec.CrearParametro("PAC_PAC_Rut", UCase(rut), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read

                BuscarTipoFuncionario = reader("Tipo")


            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function BuscarFecha() As String
        Dim fecha As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_BOLETAS..FechaActual")

        Try
            reader = comando.ExecuteReader
            While reader.Read
                fecha = reader("FECHA")
            End While
            conec.Cerrar_Conexion()
            Return fecha
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Function getTiempo() As CLS_Tiempo
        tiempo_bd = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..FechaActual")
        Try
            reader = comando.ExecuteReader
            If reader.Read Then
                tiempo_bd = New CLS_Tiempo(reader)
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
    Public Function llenarComboClave(Var_tipo As CLS_Combo.tipoCombo, Var_Clave As String, Edificio As String) As List(Of CLS_Combo)
        Dim Procedimiento As String = CLS_Combo.obtProcedimiento(Var_tipo)
        llenarComboClave = New List(Of CLS_Combo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(Procedimiento)
        conec.CrearParametro("Clave", Trim(Var_Clave), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Edificio", Edificio, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Combo_BD = New CLS_Combo(CStr(reader("TAB_Codigo")), reader("TAB_Descripcion"))
                llenarComboClave.Add(Combo_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarComboClave
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function

    Public Function llenarCombo(Var_Tipo As CLS_Combo.tipoCombo, parametros As List(Of String)) As List(Of CLS_Combo)
        Dim Procedimiento As String = CLS_Combo.obtProcedimiento(Var_Tipo)
        Dim Codigo As String = CLS_Combo.obtNomCodigo(Var_Tipo)
        Dim Descripcion As String = CLS_Combo.obtNomDescripcion(Var_Tipo)
        llenarCombo = New List(Of CLS_Combo)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(Procedimiento)
        If parametros IsNot Nothing Then
            Dim nomParametros As List(Of String) = CLS_Combo.obtNomParametros(Var_Tipo)
            For i = 0 To parametros.Count - 1
                conec.CrearParametro(RTrim(nomParametros.Item(i)), RTrim(parametros.Item(i)), SqlDbType.VarChar, 10, ParameterDirection.Input)
            Next
        End If
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Combo_BD = New CLS_Combo(CStr(RTrim(reader(Codigo))), RTrim(reader(Descripcion)))
                llenarCombo.Add(Combo_BD)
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

    Public Function generarIndSaturacion(userType As String) As CLS_NedocsCedocsBD
        generarIndSaturacion = Nothing
        Dim existe As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarIndicadorNedocs")
        conec.CrearParametro("IND_UserType", userType, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existe = reader("Mensaje")
                If existe = "S" Then
                    generarIndSaturacion = New CLS_NedocsCedocsBD(reader)
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    '******** Admisión de Urgencia
    '*****************************

    Public Function buscaPacientePorRut(rut As String) As CLS_PacienteBD
        buscaPacientePorRut = Nothing
        Dim existeRut As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaPacientePorRut_net")
        conec.CrearParametro("PAC_PAC_Rut", UCase(rut), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeRut = reader("Existe")
                If existeRut = "2" Then
                    buscaPacientePorRut = New CLS_PacienteBD(reader)

                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function buscaPacientePorNumPac(numPaciente As Integer) As CLS_PacienteBD
        buscaPacientePorNumPac = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaPacientePorNumPac_net")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscaPacientePorNumPac = New CLS_PacienteBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function buscaPacientePorNumFicha(nFicha As Integer) As CLS_PacienteBD
        buscaPacientePorNumFicha = Nothing
        Dim numPaciente As Integer = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_BuscarFicha")
        conec.CrearParametro("PAC_CAR_NumerFicha", nFicha, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                numPaciente = reader("PAC_PAC_Numero")
            End While
            conec.Cerrar_Conexion()
            buscaPacientePorNumFicha = buscaPacientePorNumPac(numPaciente)
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function ingreDatosTraslado(numForm As String, detalle As String, motivo As String, cambioEdificio As String) As String
        Dim _edificio As Integer = CInt(cambioEdificio)
        ingreDatosTraslado = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RegistroTraslado")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Detalle", detalle, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("Motivo", motivo, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Edificio", cambioEdificio, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingreDatosTraslado = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargarFotografia(numPac As Integer) As Byte()
        cargarFotografia = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_Carga_Fotografia")
        conec.CrearParametro("PAC_PAC_Numero", numPac, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                If reader("PAC_PAC_Foto") IsNot DBNull.Value Then
                    cargarFotografia = reader("PAC_PAC_Foto")
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_VB_URG_TraeFecha_Exec() As String
        VBG_SC_VB_URG_TraeFecha_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraeFecha")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_VB_URG_TraeFecha_Exec = reader("Fecha")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_URG_ValidaExisteDAU_Exec(numform As String) As String
        VBG_SC_URG_ValidaExisteDAU_Exec = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ValidaExisteDAU")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATA_Estado", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_ValidaExisteDAU_Exec = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function


    Public Function existeArchivoCI(obtNumPaciente As Integer) As String
        existeArchivoCI = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ExisteRegistroCI")
        conec.CrearParametro("PAC_Num", obtNumPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeArchivoCI = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_URG_GeneraCorrelaSemi_Exec() As String
        VBG_SC_URG_GeneraCorrelaSemi_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GeneraCorrelaSemi")
        conec.CrearParametro("RPA_FOR_NumerFormu", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_GeneraCorrelaSemi_Exec = reader("RPA_FOR_NumerFormu")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_URG_GeneraCorrelaDia_Exec() As String
        VBG_SC_URG_GeneraCorrelaDia_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GeneraCorrelaDia")
        conec.CrearParametro("RPA_FOR_NumerFormu", "1234567891", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_GeneraCorrelaDia_Exec = reader("RPA_FOR_NumerFormu")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function obtenerCorrelaYearMesDia() As String
        obtenerCorrelaYearMesDia = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerCorrelaYearMesDia")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerCorrelaYearMesDia = reader("RPA_FOR_NumerFormu")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function VBG_SC_URG_GrabaForm_Exec(numFormu As String, fechaSolic As String, codProcedencia As String, codDerivador As String,
                                              estadoCancelacion As String, codTipoPrevision As String, codPrevision As String, tipoUrgenciaCodigo As String,
                                              motivConsulta As String, codClaseAccidente As String, textoEnfermedad As String, codMedioTransporte As String,
                                              numAmbulancia As String, codMotivoConsulta As String, codMotivoUbicacionCons As String, nomAcomp As String,
                                              rutAcomp As String, telAcomp As String, modalidad As String, numPaciente As Integer, edad As Integer,
                                              salaEspera As String, qtc As Integer, edificio As Integer, admision As Integer, pacDiscapacidad As String,
                                              lugaracc As String) As String

        Dim institucional As String = ""
        Dim libreEleccion As String = ""
        VBG_SC_URG_GrabaForm_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaForm_net")
        If codPrevision = "F" Then ' FORMA PAGO SELECT
            institucional = codTipoPrevision ' TIPO BENEFICIO SELECT (FONASA)
        Else
            libreEleccion = codTipoPrevision ' TIPO BENEFICIO SELECT (OTRA PREVISION)
        End If
        conec.CrearParametro("CON_CON_Codigo", RTrim(libreEleccion), SqlDbType.VarChar, 8, ParameterDirection.Input) ' TIPO BENEFICIO SELECT (OTRA PREVISION) 
        conec.CrearParametro("TAB_TipoBenefCodigo", RTrim(institucional), SqlDbType.VarChar, 4, ParameterDirection.Input) ' TIPO BENEFICIO SELECT (FONASA)
        conec.CrearParametro("RPA_FOR_NumerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input) 'NUMERO FORMULARIO
        conec.CrearParametro("RPA_FOR_FechaSolic", RTrim(fechaSolic), SqlDbType.VarChar, 10, ParameterDirection.Input) 'FECHA DE SOLICITUD
        conec.CrearParametro("SER_PRO_Codigo", RTrim(codProcedencia), SqlDbType.VarChar, 8, ParameterDirection.Input) 'CODGIO PROCEDENCIA SELECT
        conec.CrearParametro("SER_DER_Codigo", RTrim(codDerivador), SqlDbType.VarChar, 8, ParameterDirection.Input) 'CODIGO DERIVADOR SELECT
        conec.CrearParametro("RPA_FOR_CodigRecep", Mid(Usuario_BD.obtUsuarioBD, 1, 10), SqlDbType.VarChar, 10, ParameterDirection.Input) 'USUARIO CREA
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input) 'NUMERO DE PACIENTE
        conec.CrearParametro("TAB_FormaPagoCodigo", RTrim(Trim(codPrevision)), SqlDbType.VarChar, 4, ParameterDirection.Input) ' FORMA PAGO SELECT
        conec.CrearParametro("RPA_FDA_MotivConsu", motivConsulta, SqlDbType.Int, 0, ParameterDirection.Input) 'FORMA PAGO SELECT
        conec.CrearParametro("ACC_ClaseAccCodigo", RTrim(codClaseAccidente), SqlDbType.VarChar, 4, ParameterDirection.Input) 'SELECCIONAR ACCIDENTE SELECT
        conec.CrearParametro("TAB_CodigoLug", lugaracc, SqlDbType.VarChar, 200, ParameterDirection.Input) 'LUGAR ACCIDENTE (TEXTAREA)
        conec.CrearParametro("RPA_FDA_EnferText", textoEnfermedad, SqlDbType.VarChar, 100, ParameterDirection.Input) 'OBSERVACION (TEXTAREA)
        conec.CrearParametro("RPA_FDA_MedioTrans", RTrim(codMedioTransporte), SqlDbType.VarChar, 15, ParameterDirection.Input) 'CODIGO MEDIO TRANSPORTE SELECT
        conec.CrearParametro("RPA_FDA_NumerAmbu", numAmbulancia, SqlDbType.VarChar, 10, ParameterDirection.Input) 'NUMERO AMBULANCIA
        conec.CrearParametro("TAB_TipoUrgenciaCodigo", RTrim(tipoUrgenciaCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO ATENCION SELECT
        conec.CrearParametro("RPA_FDA_TipoAtenc", RTrim(tipoUrgenciaCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO ATENCION SELECT
        conec.CrearParametro("URG_TipoCodigo", RTrim(tipoUrgenciaCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO ATENCION SELECT
        conec.CrearParametro("TAB_MotConCodigo", RTrim(codMotivoConsulta), SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO MOTIVO ATENCION SELECT
        conec.CrearParametro("TAB_MotUbicacionCodigo", RTrim(codMotivoUbicacionCons), SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO DE SELECT HABILITADO POR MOTIVO (11) MEDICO-LEGAL
        conec.CrearParametro("RPA_FDA_NombAcomp", nomAcomp, SqlDbType.VarChar, 40, ParameterDirection.Input) 'NOMBRE ACOMPAÑANTE
        conec.CrearParametro("RPA_FDA_RutAcomp", rutAcomp, SqlDbType.VarChar, 10, ParameterDirection.Input) 'RUT ACOMPAÑANTE
        conec.CrearParametro("RPA_FDA_TelAcomp", telAcomp, SqlDbType.VarChar, 15, ParameterDirection.Input) 'TELEFONO ACOMPAÑANTE
        conec.CrearParametro("PAC_Edad", Val(edad), SqlDbType.Int, 0, ParameterDirection.Input) 'EDAD PACIENTE
        conec.CrearParametro("Edificio", edificio, SqlDbType.Int, 0, ParameterDirection.Input) 'EDIFICIO (2)
        conec.CrearParametro("pacDiscapacidad", pacDiscapacidad, SqlDbType.VarChar, 2, ParameterDirection.Input) 'CODIGO DISCAPACIDAD SELECT

        conec.CrearParametro("RPA_FOR_QTC", qtc, SqlDbType.Int, 5, ParameterDirection.Input) 'SI EL VALOR ES VACIO, SE ENVIA (0), SINO SE ENVIA LO ESCRITO
        conec.CrearParametro("RPA_FCA_Modalidad", RTrim(modalidad), SqlDbType.VarChar, 4, ParameterDirection.Input) 'VALOR (I) O (L) SI EL SELECT FORMA PAGO ES (FONASA) (I), SI ES OTRA PREVISION (L) 

        conec.CrearParametro("RPA_FOR_Sala", salaEspera, SqlDbType.VarChar, 4, ParameterDirection.Input) 'VALOR (01)
        conec.CrearParametro("Admision", admision, SqlDbType.Int, 0, ParameterDirection.Input) ' VALOR (0)
        conec.CrearParametro("TAB_EstadCanceCodigo", RTrim(estadoCancelacion), SqlDbType.VarChar, 4, ParameterDirection.Input) 'VALOR (C)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_ValTotForm", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_ValorPagar", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_FolioRefer", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_ColecIndiv", "I", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_CodigoDetalle", "", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_MotEnfeCodigo", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_CantAtenc", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("Turno", "", SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("Rut_Turno", "00000001-9", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATA_Estado", "    ", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATA_Modifica", "", SqlDbType.VarChar, 4, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_GrabaForm_Exec = RTrim(reader("ATA_Estado"))
            End While
            conec.Cerrar_Conexion()
            VBG_SC_URG_GrabaFormParaCat_Exec(numFormu, numPaciente)
            GuardadoConvergenteAdmision(numFormu, RTrim(libreEleccion), RTrim(Trim(codPrevision)), RTrim(institucional))
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarOpcionHo(numForm As String) As String
        buscarOpcionHo = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TieneOpcionHo")
        conec.CrearParametro("RPA_NUMFORM", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarOpcionHo = reader("Mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub GrabaMotivoSinRut(numForm As String, motivo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaMotivoDauSinRut")
        conec.CrearParametro("Dau", numForm, SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("Motivo", motivo, SqlDbType.VarChar, 2500, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function getTienePermisoDau(obtUsuario As String) As String
        getTienePermisoDau = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TienePermisoGeneraDau")
        conec.CrearParametro("RPA_Usuario", obtUsuario, SqlDbType.VarChar, 12, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                getTienePermisoDau = reader("Mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub VBG_SC_URG_GrabaFormParaCat_Exec(numForm As String, numPaciente As Integer)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaDauParaCateg")
        conec.CrearParametro("Formulario", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("NumerPac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        'conec.CrearParametro("fechaDau", fechaSolic, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Function buscarCodigoGes(numForm As String) As String
        buscarCodigoGes = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetCodigoGes")
        conec.CrearParametro("@nroformulario", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarCodigoGes = CStr(reader("gesCodigo"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub EjecutarAtencionDirecta(numForm As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_QuitaLamadDemanda")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub MarcaAtencionDirecta(numForm As String, atencionDirecta As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_MarcaAtencionDirecta")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_AtencionDirecta", atencionDirecta, SqlDbType.VarChar, 2, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function valorizarPrestacion(numForm As String, tipoUrgenciaCodigo As String, modalidad As String, medioTransCodigo As String,
                                        codPrevision As String, codTipoPrevision As String, tipoLlamada As Integer, tipoAtencionCodigo As String,
                                        numPaciente As Integer) As String

        Dim prestacion As Hashtable = VBG_SC_RECAUD_BuscaPresta_Exec(numForm, tipoUrgenciaCodigo, modalidad, medioTransCodigo, tipoLlamada, tipoAtencionCodigo)
        prestacion = VBG_SC_RECAUD_ContItemPresu_Exec(prestacion, codPrevision)
        prestacion = VBG_SC_RECAUD_ValorizaPresta_Exec(prestacion, codPrevision, codTipoPrevision, tipoAtencionCodigo, modalidad)
        valorizarPrestacion = VBG_SC_RECAUD_GrabaPresta_Exec(prestacion, numForm, numPaciente, 0, "I")

        'buscar si tiene traslados SAMU
        tipoLlamada = 7
        'Busca la consulta medica que se debe asociar P o F

        prestacion = VBG_SC_RECAUD_BuscaPresta_Exec(numForm, tipoUrgenciaCodigo, modalidad, medioTransCodigo, tipoLlamada, tipoAtencionCodigo)

        If Trim(prestacion.Item("ATA_CodigoPre")) <> "" Then
            'Valoriza la consulta medica de acuerdo a la prestacion
            prestacion = VBG_SC_RECAUD_ValorizaPresta_Exec(prestacion, codPrevision, codTipoPrevision, tipoAtencionCodigo, modalidad)
            valorizarPrestacion = VBG_SC_RECAUD_GrabaPresta_Exec(prestacion, numForm, numPaciente, 0, "I") 'Graba las prestaciones al DAU
        End If
    End Function

    Public Function valorizarPrestacionProced(numForm As String, modalidad As String, codPrevision As String, codTipoPrevision As String,
                                              tipoAtencionCodigo As String, numPaciente As Integer, codMaterial As String, cantidad As Integer,
                                              lugarCall As Integer, tipoMovim As String, corrIns As Integer) As String
        Dim tiempo As CLS_Tiempo = getTiempo()
        Dim fecha As String = tiempo.getFecha
        Dim hora As String = tiempo.getHora
        Dim prestacion As Hashtable = New Hashtable

        Dim itemPresu As String = ""
        If lugarCall = 1 Then
            itemPresu = "010100501"
        Else
            Dim descPrestacion As Hashtable = LeerDescripcionPrestacion(codMaterial)
            itemPresu = descPrestacion.Item("PRE_PRE_ItemPresu")
        End If
        prestacion = VBG_SC_RECAUD_ContItemPresu_Exec(prestacion, codPrevision)
        prestacion.Add("ATA_CodigoPre", codMaterial)
        prestacion.Add("ATE_PRE_FechaEntre", fecha)
        prestacion.Add("ATE_PRE_HoraEntre", hora)
        prestacion.Add("ATA_FechaEntrePre", fecha)
        prestacion.Add(("ATA_CantidadPre"), cantidad)
        prestacion.Add("ATA_MontoPagarPre", 0)
        prestacion.Add("ATA_MontoTarifPre", 0)
        prestacion.Add("ATA_MontoFonasPre", 0)
        prestacion.Add("ATE_PRE_FechaDigit", fecha)
        prestacion.Add("PRE_PRE_ItemPresu", itemPresu)
        prestacion.Add("ATE_PRE_SalaExamen", "")
        prestacion.Add("ATE_CorrInsPre", corrIns)
        prestacion.Add("ATE_CorrSocio", 0)
        prestacion = VBG_SC_RECAUD_ValorizaPresta_Exec(prestacion, codPrevision, codTipoPrevision, tipoAtencionCodigo, modalidad)
        valorizarPrestacionProced = VBG_SC_RECAUD_GrabaPresta_Exec(prestacion, numForm, numPaciente, lugarCall, tipoMovim)
    End Function

    Public Function VBG_SC_RECAUD_BuscaPresta_Exec(numForm As String, tipoUrgenciaCodigo As String, modalidad As String, medioTransCodigo As String,
                                              tipoLlamada As Integer, tipoAtencionCodigo As String) As Hashtable
        VBG_SC_RECAUD_BuscaPresta_Exec = New Hashtable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RECAUD_BuscaPresta")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("SER_SER_Codigo2", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("CON_CON_Codigo1", "", SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("CON_CON_Codigo2", "", SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_TipoBenef", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoAtencionCodigo", RTrim(tipoAtencionCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RCA_TipoLlamada", tipoLlamada, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoUrgenciaCodigo", RTrim(tipoUrgenciaCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_Modalidad", RTrim(modalidad), SqlDbType.VarChar, 4, ParameterDirection.Input)
        'conec.CrearParametro("GLB_TAB_Codigo", RTrim(medioTransCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RCA_Estado", "    ", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_CodigoPre", reader("ATA_CodigoPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_DescripPre", reader("ATA_DescripPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_CantidadPre", reader("ATA_CantidadPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_MontoTarifPre", reader("ATA_MontoTarifPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_MontoPagarPre", reader("ATA_MontoPagarPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_MontoFonasPre", reader("ATA_MontoFonasPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_TipoPre", reader("ATA_TipoPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_FechaEntrePre", reader("ATA_FechaEntrePre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATE_PRE_HoraEntre", reader("ATE_PRE_HoraEntre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_CentroPre", reader("ATA_CentroPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("PRE_PRE_ItemPresu", reader("PRE_PRE_ItemPresu"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_TipoMovimPre", reader("ATA_TipoMovimPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATE_PRE_FechaDigit", reader("ATE_PRE_FechaDigit"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("PRE_PRE_ValorVaria", reader("PRE_PRE_ValorVaria"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATE_PRE_SalaExamen", reader("ATE_PRE_SalaExamen"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATE_CorrInsPre", reader("ATE_CorrInsPre"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATE_CorrSocio", reader("ATE_CorrSocio"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("BodegaCodigo", reader("BodegaCodigo"))
                VBG_SC_RECAUD_BuscaPresta_Exec.Add("ATA_MontoIva", reader("ATA_MontoIva"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarNumeroEstadia(numPaciente As Integer) As Double
        buscarNumeroEstadia = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarEstadiaHo")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarNumeroEstadia = reader("atc_num_est")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_RECAUD_ContItemPresu_Exec(prestacion As Hashtable, codPrevision As String) As Hashtable
        VBG_SC_RECAUD_ContItemPresu_Exec = prestacion
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RECAUD_ContItemPresuExec")
        conec.CrearParametro("TAB_FormaPagoCodigo", Trim(codPrevision), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RCA_ConItemPresu", " ", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_RECAUD_ContItemPresu_Exec.Add("RCA_ConItemPresu", reader("RCA_ConItemPresu"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_RECAUD_ValorizaPresta_Exec(ByRef prestacion As Hashtable, codPrevision As String, codTipoPrevision As String, tipoAtencionCodigo As String,
                                                 modalidad As String) As Hashtable
        VBG_SC_RECAUD_ValorizaPresta_Exec = prestacion
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RECAUD_ValorizaPresta")
        conec.CrearParametro("Cliente", Mid(Usuario_BD.obtUsuarioBD, 1, 4), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_Codigo", Trim(prestacion.Item("ATA_CodigoPre")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_FechaEntre", Trim(prestacion.Item("ATA_FechaEntrePre")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_HoraEntre", Trim(prestacion.Item("ATE_PRE_HoraEntre")), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_CentrResul", "", SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_Cantidad", Trim(prestacion.Item("ATA_CantidadPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("TAB_FormaPagoCodigo", Trim(codPrevision), SqlDbType.VarChar, 4, ParameterDirection.Input)
        Dim institucional As String = ""
        Dim libreEleccion As String = ""
        If codPrevision = "F" Then
            institucional = codTipoPrevision
        Else
            libreEleccion = codTipoPrevision
        End If
        conec.CrearParametro("CON_CON_Codigo1", Trim(libreEleccion), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("CON_CON_Codigo2", Trim(libreEleccion), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoBenefCodigo", Trim(institucional), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Tx_ModoAtencion", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoAtencionCodigo", Trim(tipoAtencionCodigo), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_Modalidad", Trim(modalidad), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoPagar", Trim(prestacion.Item("ATA_MontoPagarPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoTarif", Trim(prestacion.Item("ATA_MontoTarifPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoIva", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoFonas", Trim(prestacion.Item("ATA_MontoFonasPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATA_PRE_Estado", "    ", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_RECAUD_ValorizaPresta_Exec.Item("ATA_MontoTarifPre") = reader("ATE_PRE_MontoTarif")
                VBG_SC_RECAUD_ValorizaPresta_Exec.Item("ATA_MontoPagarPre") = reader("ATE_PRE_MontoPagar")
                VBG_SC_RECAUD_ValorizaPresta_Exec.Item("ATA_MontoFonasPre") = reader("ATE_PRE_MontoFonas")
                VBG_SC_RECAUD_ValorizaPresta_Exec.Add("ATE_PRE_MontoIva", reader("ATE_PRE_MontoIva"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarCategorizacionDAU(numForm As String) As String
        buscarCategorizacionDAU = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerCategorizacionForm")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarCategorizacionDAU = reader("RPA_Categorizacion")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_RECAUD_GrabaPresta_Exec(prestacion As Hashtable, numForm As String, numPaciente As Integer, lugarCall As Integer,
                                                   tipoMovimiento As String) As String
        VBG_SC_RECAUD_GrabaPresta_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RECAUD_GrabaPresta")
        conec.CrearParametro("RPA_FOR_NumerFormu", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", Trim(numPaciente), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_Codigo", Trim(prestacion.Item("ATA_CodigoPre")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_CodigUsuar", Trim(Mid(Usuario_BD.obtUsuarioBD, 1, 8)), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_Cantidad", Trim(prestacion.Item("ATA_CantidadPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_CentrResul", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_TipoMovim", tipoMovimiento, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoTarif", Trim(prestacion.Item("ATA_MontoTarifPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoPagar", Trim(prestacion.Item("ATA_MontoPagarPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoFonas", Trim(prestacion.Item("ATA_MontoFonasPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_MontoIva", Trim(prestacion.Item("ATE_PRE_MontoIva")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_FechaDigit", Trim(prestacion.Item("ATE_PRE_FechaDigit")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_FechaEntre", Trim(prestacion.Item("ATA_FechaEntrePre")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_HoraEntre", Trim(prestacion.Item("ATE_PRE_HoraEntre")), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ATA_LugarCall", lugarCall, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATA_Usuario", Trim(Mid(Usuario_BD.obtUsuarioBD, 1, 8)), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("PRE_PRE_ItemPresu", Mid(LTrim(RTrim(prestacion.Item("PRE_PRE_ItemPresu"))) + LTrim(RTrim(prestacion.Item("RCA_ConItemPresu"))), 1, 9),
                             SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("quien_llama2", 3, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_PRE_SalaExamen", Trim(prestacion.Item("ATE_PRE_SalaExamen")), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ATE_CorrInsPre", Trim(prestacion.Item("ATE_CorrInsPre")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATE_CorrSocio", Trim(prestacion.Item("ATE_CorrSocio")), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATA_Estado", "    ", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Fld_Servicio", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("BodegaCodigo", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_RECAUD_GrabaPresta_Exec = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function LeerDescripcionPrestacion(codPrestacion As String) As Hashtable
        LeerDescripcionPrestacion = New Hashtable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATCREC_LeerDescPrestac")
        conec.CrearParametro("ATE_PRE_Codigo", Trim(codPrestacion), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                LeerDescripcionPrestacion.Add("PRE_PRE_Descripcio", reader("PRE_PRE_Descripcio"))
                LeerDescripcionPrestacion.Add("PRE_PRE_ItemPresu", reader("PRE_PRE_ItemPresu"))
                LeerDescripcionPrestacion.Add("PRE_PRE_ValorVaria", reader("PRE_PRE_ValorVaria"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_RECAUD_CambiarProgramaAmb_Exec(numForm As String, codPrevisionPaciente As String, codPrevisionDau As String,
                                                          codTipoPrevisionDau As String) As String
        VBG_SC_RECAUD_CambiarProgramaAmb_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RECAUD_CambiarProgramaAmb")
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_FormaPagoOld", Trim(codPrevisionPaciente), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_FormaPagoNew", Trim(codPrevisionDau), SqlDbType.VarChar, 4, ParameterDirection.Input)
        Dim institucional As String = ""
        Dim libreEleccion As String = ""
        If codPrevisionDau = "F" Then
            institucional = codTipoPrevisionDau
        Else
            libreEleccion = codTipoPrevisionDau
        End If
        conec.CrearParametro("PAC_PAC_TipoBenef", Trim(institucional), SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Prevision", Trim(codPrevisionDau), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Codigo", Trim(libreEleccion), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_RECAUD_CambiarProgramaAmb_Exec = reader("GraboDatos")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function cargaRecepcion(numForm As String) As CLS_DauBD
        cargaRecepcion = Nothing
        Dim numPaciente As Integer = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaRecepcion_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaRecepcion = New CLS_DauBD(reader)
                numPaciente = reader("PAC_PAC_Numero")
            End While
            conec.Cerrar_Conexion()
            Dim paciente_BD As CLS_PacienteBD = buscaPacientePorNumPac(numPaciente)
            cargaRecepcion.obtPacienteBD = paciente_BD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function VBG_SC_URG_CambiarPrevision_Exec(numPaciente As Integer, codPrevision As String, codTipoPrevision As String) As String
        VBG_SC_URG_CambiarPrevision_Exec = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CambiarPrevision")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("TAB_FormaPagoCodigo2", RTrim(codPrevision), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoBenefCodigo2", RTrim(codTipoPrevision), SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_CambiarPrevision_Exec = reader("GraboBien")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    '************ Paciente Percápita
    '*******************************

    Public Function ATAPAC_RecuperaPercapita_Exec(numPaciente As Integer) As Hashtable
        ATAPAC_RecuperaPercapita_Exec = New Hashtable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_RecuperaPercapita")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                If reader("Existe") = "Sí" Then
                    ATAPAC_RecuperaPercapita_Exec.Add("PAC_PAC_Percapita", Trim(reader("PAC_PAC_Percapita")))
                    ATAPAC_RecuperaPercapita_Exec.Add("PAC_PAC_Procedencia", Trim(reader("PAC_PAC_Procedencia")))
                    ATAPAC_RecuperaPercapita_Exec.Add("PAC_PAC_DetProc", Trim(reader("PAC_PAC_DetProc")))
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function GrabarPercapita(numPaciente As Integer, percapita As String, procedencia As String, detProc As String) As String
        GrabarPercapita = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_GrabarPercapita")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Percapita", Trim(percapita), SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Procedencia", Trim(procedencia), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_DetProc", Trim(detProc), SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                GrabarPercapita = reader("GraboBien")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    '****** Accidentes
    '*****************

    Public Function generaNuevoNumeroAccidente() As Long
        generaNuevoNumeroAccidente = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_NuevoAcc")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                generaNuevoNumeroAccidente = reader("ACC_NroAccidente")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function getValorDiccionario() As Integer
        getValorDiccionario = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE.dbo.HCE_GetValorDiccionario")
        conec.CrearParametro("id", 44, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                getValorDiccionario = reader("valor")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaDetalleAccidenteEscolar(numPaciente As Integer, numForm As String) As CLS_AccidenteEscolarBD
        cargaDetalleAccidenteEscolar = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_LoadAccidAsoc")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Tipo_Llamada", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaDetalleAccidenteEscolar = New CLS_AccidenteEscolarBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function grabaDetalleAccidenteEscolar(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, ocasion As String, rutEmp As String, nombreEmp As String,
                                                 mecanismo As String, dia As String, codRegion As String, codCiudad As String, codComuna As String,
                                                 ubicacion As String, observacion As String, agenteCausal As String, fechaAccidente As String,
                                                 horaAccidente As String, codColegio As String, codCurso As String, codJornada As String,
                                                 codEstablecimiento As String) As String
        grabaDetalleAccidenteEscolar = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_GrabaDetalleAccidente")
        conec.CrearParametro("asociaacc", asociaAcc, SqlDbType.VarChar, 4, ParameterDirection.Input) 'VALOR FIJO (1)
        conec.CrearParametro("ACC_ClaseAccidente", claseAccidente, SqlDbType.VarChar, 4, ParameterDirection.Input) 'VALOR FIJO (03) ACCIDENTE ESCOLAR
        conec.CrearParametro("ACC_NroAccidente", nroAccidente, SqlDbType.Int, 0, ParameterDirection.Input) ' CORRELATIVO DE ACCIDENTE
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input) ' VALOR FIJO (0)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input) ' NUMERO PACIENTE
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input) ' NUMERO FORMULARIO
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input) ' VALOR FIJO (04)
        conec.CrearParametro("ACC_Ocasion", ocasion, SqlDbType.VarChar, 2, ParameterDirection.Input) ' OCACION (1),(2),(3)
        conec.CrearParametro("ACC_Ocupacion", "", SqlDbType.VarChar, 2, ParameterDirection.Input) ' VALOR FIJA ("")
        conec.CrearParametro("ACC_RutEmp", rutEmp, SqlDbType.VarChar, 10, ParameterDirection.Input) ' RUT DE EMPRESA
        conec.CrearParametro("ACC_NombreEmp", nombreEmp, SqlDbType.VarChar, 60, ParameterDirection.Input) ' NOMBRE EMPRESA
        conec.CrearParametro("ACC_Mecanismo", mecanismo, SqlDbType.VarChar, 2, ParameterDirection.Input) ' MECANISMO
        conec.CrearParametro("ACC_Dia", dia, SqlDbType.VarChar, 2, ParameterDirection.Input) ' DIA SEMANA
        conec.CrearParametro("TAB_Region_Codigo", codRegion, SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO REGION
        conec.CrearParametro("TAB_Ciudad_Codigo", codCiudad, SqlDbType.VarChar, 8, ParameterDirection.Input) 'CODIGO CIUDAD
        conec.CrearParametro("TAB_Comuna_Codigo", codComuna, SqlDbType.VarChar, 4, ParameterDirection.Input) 'CODIGO COMUNA
        conec.CrearParametro("ACC_Ubicacion", ubicacion, SqlDbType.VarChar, 30, ParameterDirection.Input) 'LUGAR ACCIDENTE
        conec.CrearParametro("ACC_Observacion", observacion, SqlDbType.VarChar, 100, ParameterDirection.Input) ' CIRCUSTANCIA
        conec.CrearParametro("ACC_AgeCausa", agenteCausal, SqlDbType.VarChar, 2, ParameterDirection.Input) ' AGENTE CAUSAL
        conec.CrearParametro("ACC_FechaAccidente", fechaAccidente, SqlDbType.VarChar, 10, ParameterDirection.Input) ' FECHA ACCIDENTE
        conec.CrearParametro("ACC_HoraAccidente", Trim(horaAccidente), SqlDbType.VarChar, 8, ParameterDirection.Input) ' HORA ACCIDENTE
        conec.CrearParametro("TAB_ColegioCodigo", codColegio, SqlDbType.VarChar, 2, ParameterDirection.Input) ' CODIGO COLEGIO
        conec.CrearParametro("TAB_CursoCodigo", codCurso, SqlDbType.VarChar, 2, ParameterDirection.Input) ' CODIGO CURSO
        conec.CrearParametro("TAB_JornadaCodigo", codJornada, SqlDbType.VarChar, 2, ParameterDirection.Input) ' CODIGO JORNADA
        conec.CrearParametro("TAB_EstabEducacional", codEstablecimiento, SqlDbType.Int, 0, ParameterDirection.Input) ' CODIGO ESTABLECIMIENTO
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaDetalleAccidenteEscolar = reader("ACC_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cambiarUsuarioSolicitud(solicitud As String, userMedico As String) As String
        cambiarUsuarioSolicitud = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CambiarUsuarioSolicitud")
        conec.CrearParametro("RPA_Solicitud", solicitud, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_UserMedico", userMedico, SqlDbType.VarChar, 12, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cambiarUsuarioSolicitud = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function

    Friend Function guardarDetalleCategorizacion(numForm As String, detalleCategorizadora As String, salaEspera As String) As String
        guardarDetalleCategorizacion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaDetalleCategorizacion")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_CategManual", detalleCategorizadora, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Sala", salaEspera, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                guardarDetalleCategorizacion = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function

    Public Function grabarEstablecimiento(tipoEstablecimiento As String, nuevoEstablecimiento As String) As String
        grabarEstablecimiento = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_Graba_Establecimiento")
        conec.CrearParametro("TAB_TipoEstablecimiento", RTrim(tipoEstablecimiento), SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("TAB_Descripcion", RTrim(nuevoEstablecimiento), SqlDbType.VarChar, 100, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabarEstablecimiento = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaDetalleAccidenteHogar(numPaciente As Integer, numForm As String) As CLS_AccidenteHogarBD
        cargaDetalleAccidenteHogar = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_ExisteDetaAcc")
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Tipo_Llamada", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaDetalleAccidenteHogar = New CLS_AccidenteHogarBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function grabaDetalleAccidenteHogar(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, fechaAccidente As String, horaAccidente As String, descripcion As String,
                                                 lugar As String, tipoAgresion As String) As String
        grabaDetalleAccidenteHogar = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_GrabaDetaAcc")
        conec.CrearParametro("asociaacc", asociaAcc, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroAccidente", nroAccidente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ACC_FechaAccidente", fechaAccidente, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_HoraAccidente", Trim(horaAccidente), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ACC_ClaseAccidente", claseAccidente, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_DescripcionAcc", descripcion, SqlDbType.VarChar, 40, ParameterDirection.Input)
        conec.CrearParametro("ACC_LugarAcc", lugar, SqlDbType.VarChar, 40, ParameterDirection.Input)
        conec.CrearParametro("ACC_TipoAgresionAcc", tipoAgresion, SqlDbType.VarChar, 40, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaDetalleAccidenteHogar = reader("ACC_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub actualizarLPP(numForm As String, var_LPP As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_UpdateLPP")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@valor", var_LPP, SqlDbType.VarChar, -1, ParameterDirection.Input)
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

    Public Sub generarNumeroFicha(numForm As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GenerarNumeroFicha")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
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
    Public Sub actualizarGesNo(numForm As String, valor As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_UpdateGesNo")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@valor", valor, SqlDbType.VarChar, 2, ParameterDirection.Input)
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
    Public Function actualizarGes(numForm As String) As Integer
        actualizarGes = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_UpdateGes")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                actualizarGes = reader("GES")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function GetExisteGes(numForm As String) As String
        GetExisteGes = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetExisteGes")
        conec.CrearParametro("nroformulario", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                GetExisteGes = reader("MSJ")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaDetalleAccidenteTrabajo(numPaciente As Integer, numForm As String) As CLS_AccidenteTrabajoBD
        cargaDetalleAccidenteTrabajo = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_LoadAccidAsoc")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Tipo_Llamada", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaDetalleAccidenteTrabajo = New CLS_AccidenteTrabajoBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function GetAcceptedUser(tipoUser As String) As String
        Dim respuesta As String = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetPermisoOtros")
        conec.CrearParametro("tipoUser", tipoUser, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                respuesta = reader("MSJ")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return respuesta
    End Function

    Public Function obtenerAlergia(formulario As String) As String
        obtenerAlergia = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerDetalleAlergia")
        conec.CrearParametro("RPA_FOR_NumerFormu", formulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerAlergia = reader("DESCRIPCION")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaWebServiceFonasa() As CLS_WebServiceBD
        cargaWebServiceFonasa = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("WS_BuscarEstablecimiento")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaWebServiceFonasa = New CLS_WebServiceBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function GetResultadosBectonDickinson(ByVal numeroPaciente As Double) As List(Of ResultadoBectonDickinson)
        Dim retorno As New List(Of ResultadoBectonDickinson)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetResultadoBD")
        comando.Parameters.Add(New SqlParameter("@numeroPaciente", numeroPaciente))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim resultado As New ResultadoBectonDickinson
                resultado.Filename = reader("Filename")
                resultado.ubicacion = reader("ubicacion")
                resultado.medico = reader("medico")
                resultado.Examen = reader("Examen")
                resultado.Muestra = reader("Muestra")
                resultado.fecha_solicitud = reader("fecha_solicitud")
                resultado.FechaResultado = reader("FechaResultado")
                resultado.FechaCarga = reader("FechaCarga")
                resultado.TipoDocumento = reader("TipoDocumento")
                retorno.Add(resultado)
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Throw ex
        End Try
    End Function

    Public Sub cambiarEstadoEditable(numeroFicha As String, correlativo As Integer, tipoIngreso As String, esEditable As Boolean)
        Dim estado As Integer
        If esEditable Then
            estado = 1
        Else
            estado = 0
        End If
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CambiarEstadoEditable")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numeroFicha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("@correlativo", correlativo, SqlDbType.Int, 20, ParameterDirection.Input)
        conec.CrearParametro("@tipoIngreso", tipoIngreso, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("@esEditable", estado, SqlDbType.Bit, -1, ParameterDirection.Input)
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

    Friend Sub ingresarTiempoViaVenosa(numForm As String, fechaIngreso As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_IngresarTiempoViaVenosa")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@fecha", fechaIngreso, SqlDbType.VarChar, -1, ParameterDirection.Input)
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

    Public Function grabaDetalleAccidenteTrabajo(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, fechaAccidente As String, horaAccidente As String, ocasion As String,
                                                 ocupacion As String, rutEmp As String, nombreEmp As String, mecanismo As String, dia As String,
                                                 codRegion As String, codCiudad As String, codComuna As String, ubicacion As String, agenteCausal As String,
                                                 fono As String, direccion As String, giro As String, observacion As String) As String
        grabaDetalleAccidenteTrabajo = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_GrabDetAccidTjo")
        conec.CrearParametro("asociaacc", asociaAcc, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_ClaseAccidente", claseAccidente, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroAccidente", nroAccidente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_Ocasion", ocasion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_Ocupacion", Trim(ocupacion), SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_RutEmp", rutEmp, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_NombreEmp", nombreEmp, SqlDbType.VarChar, 60, ParameterDirection.Input)
        conec.CrearParametro("ACC_Mecanismo", mecanismo, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_Dia", dia, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_Region_Codigo", codRegion, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_Ciudad_Codigo", codCiudad, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("TAB_Comuna_Codigo", codComuna, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_Ubicacion", ubicacion, SqlDbType.VarChar, 30, ParameterDirection.Input)
        conec.CrearParametro("ACC_AgeCausa", agenteCausal, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_FechaAccidente", fechaAccidente, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_HoraAccidente", Trim(horaAccidente), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ACC_Fono", fono, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_Direccion", direccion, SqlDbType.VarChar, 30, ParameterDirection.Input)
        conec.CrearParametro("ACC_Giro", giro, SqlDbType.VarChar, 40, ParameterDirection.Input)
        conec.CrearParametro("ACC_Observacion", observacion, SqlDbType.VarChar, 60, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaDetalleAccidenteTrabajo = reader("ACC_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function guardarFuturoDonante(pac_num As Integer, numForm As String) As String

        guardarFuturoDonante = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GuardarFuturoDonante")
        conec.CrearParametro("PAC_PAC_Numero", pac_num, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                guardarFuturoDonante = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub guardarRechazoHo(numForm As String, tieneRechazoHo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GrabaRechazoHospitalizacion")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_Rechazo", tieneRechazoHo, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ingresarFallecimiento(numForm As String, deceso As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ActualizarFallecimiento")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("F_Deceso", deceso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub guardarEnferNotGlosa(numForm As String, enfNotglosa As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GrabaIngresoEnferNotOblig_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_EnferNotOblig", enfNotglosa, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Friend Function validarCategorizacion(numForm As String) As String
        validarCategorizacion = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ValidaCategorizacion")
        conec.CrearParametro("RPA_Fomulario", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_TipoForm", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                validarCategorizacion = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function









    Friend Function ingresarAbandonoUE(numform As String, nomUsuario As String) As String
        ingresarAbandonoUE = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_IngresarAbandonoUE")
        conec.CrearParametro("RPA_FOR_NumerFormu", numform, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserEgresoBox", nomUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingresarAbandonoUE = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAbandono("04", numform)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function grabaTratamiento(numForm As String, tratamiento As String, usuario As String, fecha As String, hora As String, tipo As String) As String
        Dim fechaIndicacion As String = fecha + " " + hora
        grabaTratamiento = "si"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_PatchIndicacion")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tratamiento", tratamiento, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("fecha", fechaIndicacion, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, 1, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionPatchIndicacion(numForm)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grabaTratamiento = "no"
        End Try
    End Function
    Public Function grabaInfMedicaRegistroAtencion(numForm As String, anamnesis As String, numUsuario As String, tipo As String) As String
        grabaInfMedicaRegistroAtencion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaInfAnamnesis_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Anamnesis", anamnesis, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_User", numUsuario, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Tipo", tipo, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaInfMedicaRegistroAtencion = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionAnamnesisNet("04", numForm)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function grabaDiagnostico(numForm As String, diagnostico As String, usuario As String, fecha As String, hora As String) As String
        grabaDiagnostico = "si"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaDiagnostico")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("diagnostico", diagnostico, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("fecha", fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("hora", hora, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionGrabarRegistro(numForm, hora, "", "diagnostico", diagnostico)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grabaDiagnostico = "no"
        End Try
    End Function
    Private Sub grabarDiagnosticoEgresoComges11(numForm As String, txtDiagnosticoEgresoComges11 As String)
        If (txtDiagnosticoEgresoComges11 = "") Then
            Return
        End If
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_Set_Diagnostico_COMGES_11_Paciente")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("diagnostico", txtDiagnosticoEgresoComges11, SqlDbType.VarChar, 250, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionGrabarRegistro(numForm, "", txtDiagnosticoEgresoComges11, "diagnostico", "")
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        conec.Cerrar_Conexion()
    End Sub
    Public Function ingresarIndicacionTipoCama(numForm As String, usuario As String, tipocama As String, tipoIndicacion As String) As String
        ingresarIndicacionTipoCama = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RegistroIndicadorTipoCama")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_UsuarioDig", usuario, SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("RPA_TipoCama", tipocama, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_TipoIndicacion", tipoIndicacion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingresarIndicacionTipoCama = reader("Estado")
            End While
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionTipoCama(tipoIndicacion, numForm)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function registroTiempo(numForm As String, fechaIngreso As String, numUsuario As String, tipo As String) As String
        registroTiempo = ""
        conec.Conectar_Sin_Datos()
        If tipo = "IndFallecimiento" Then
            comando = conec.CrearComando("URG_RegistroFallecido")
        Else
            comando = conec.CrearComando("URG_RegistroTiemposDau")
        End If
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_ForTiempo", fechaIngreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_UsuarioDig", numUsuario, SqlDbType.VarChar, 12, ParameterDirection.Input)
        conec.CrearParametro("RPA_ForTipoTiempo", tipo, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                registroTiempo = reader("Estado")
            End While
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAtencionTipoDau(tipo, numForm, "04")
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub grabaDiagnosticosCIE10(dcie10 As List(Of CLS_Cie10), numForm As String)
        conec.Conectar_Sin_Datos()
        Try
            comando.ExecuteScalar()
            If dcie10.Count > 0 Then
                For Each diag As CLS_Cie10 In dcie10
                    comando = conec.CrearComando("URG_IngresarCie10")
                    conec.CrearParametro("PAC_HOJ_CodigDiagn", diag.obtCodigoCie, SqlDbType.VarChar, 8, ParameterDirection.Input)
                    conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
                    conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
                    comando.ExecuteScalar()

                Next
            End If
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteAlta(dcie10(0).obtCodigoCie, numForm, "04")
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Function grabaCategorizacionESI(categorizacion As String, numForm As String, categManual As String,
                                        quienCategroriza As String, salaEspera As String, consulta1 As String,
                                        consulta2 As String, consulta3 As String, consulta4 As String, varibleAVDI As String,
                                        varDistresado As String, varDolorEva As String) As String
        grabaCategorizacionESI = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaCategorizacionESI")
        conec.CrearParametro("RPA_FDA_Categorizacion", categorizacion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        ' conec.CrearParametro("RPA_FDA_CategManual", categManual, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_CategorizadorIngreso", quienCategroriza, SqlDbType.VarChar, 11, ParameterDirection.Input)
        ' conec.CrearParametro("RPA_FOR_Sala", salaEspera, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("URG_PreguntaA", consulta1, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_PreguntaB", consulta2, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_PreguntaC", consulta3, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_PreguntaD", consulta4, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_AVDI", varibleAVDI, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_Distrezado", varDistresado, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("URG_DolorEva", varDolorEva, SqlDbType.VarChar, 2, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaCategorizacionESI = reader("estado")
            End While
            conec.Cerrar_Conexion()
            If EsConvergenteActivo() Then
                GuardadoConvergenteCategorizacion(numForm, categorizacion, quienCategroriza)
            End If
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function EsConvergenteActivo() As Boolean
        Dim activo As Boolean = False
        Try
            conec.Conectar_Sin_Datos()
            ' Usamos el ID 998 que mencionaste
            comando = conec.CrearComando("Estado_ConvergenteUrgencias")
            conec.CrearParametro("idUrg", 998, SqlDbType.Int, 4, ParameterDirection.Input)

            ' Usamos ExecuteScalar porque solo nos interesa un único valor (el campo 'valor')
            Dim resultado = comando.ExecuteScalar()

            If resultado IsNot Nothing AndAlso resultado.ToString() = "1" Then
                activo = True
            End If

            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            ' En caso de error, por defecto asumimos que no está activo
            activo = False
        End Try
        Return activo
    End Function

    Public Sub GuardadoConvergenteCategorizacion(NumeroDau As String, Categorizacion As String, RutCategorizador As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-categorizacion?NumeroDau=" & Uri.EscapeDataString(NumeroDau) & "&Categorizacion=" & Uri.EscapeDataString(Categorizacion) & "&RutCategorizador=" & Uri.EscapeDataString(RutCategorizador) & ""

            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, NumeroDau)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAbandono(TAB_TipoFormuCodigo As String, RPA_FOR_NumerFormu As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-abandono?TAB_TipoFormuCodigo=" & Uri.EscapeDataString(TAB_TipoFormuCodigo) & "&RPA_FOR_NumerFormu=" & Uri.EscapeDataString(RPA_FOR_NumerFormu) & ""

            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, RPA_FOR_NumerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub

    Public Sub GuardadoConvergenteAdmision(RPA_FOR_NumerFormu As String, CON_CON_Codigo As String, TAB_FormaPagoCodigo As String, TAB_TipoBenefCodigo As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-admision?RPA_FOR_NumerFormu=" & Uri.EscapeDataString(RPA_FOR_NumerFormu) & "&CON_CON_Codigo=" & Uri.EscapeDataString(CON_CON_Codigo) & "&TAB_FormaPagoCodigo=" & Uri.EscapeDataString(TAB_FormaPagoCodigo) & "&TAB_TipoBenefCodigo=" & Uri.EscapeDataString(TAB_TipoBenefCodigo) & "&TAB_TipoFormuCodigo= 04"
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, RPA_FOR_NumerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAlta(PAC_HOJ_CodigDiagn As String, RPA_FOR_NumerFormu As String, RPA_FOR_TipoFormu As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-alta?PAC_HOJ_CodigDiagn=" & Uri.EscapeDataString(PAC_HOJ_CodigDiagn) & "&RPA_FOR_NumerFormu=" & Uri.EscapeDataString(RPA_FOR_NumerFormu) & "&RPA_FOR_TipoFormu=" & Uri.EscapeDataString(RPA_FOR_TipoFormu) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, RPA_FOR_NumerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAtencionPatchIndicacion(numForm As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-atencion-PatchIndicacion?numForm=" & Uri.EscapeDataString(numForm) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, numForm)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAtencionAnamnesisNet(TAB_TipoFormuCodigo As String, NumeroDau As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-atencion-AnamnesisNet?TAB_TipoFormuCodigo=" & Uri.EscapeDataString(TAB_TipoFormuCodigo) & "&NumeroDau=" & Uri.EscapeDataString(NumeroDau) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, NumeroDau)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAtencionGrabarRegistro(numerFormu As String, horaD As String, codRegistro As String, tiporeg As String, diagnostico As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-atencion-GrabarRegistro?numerFormu=" & Uri.EscapeDataString(numerFormu) & "&horaD=" & Uri.EscapeDataString(horaD) & "&codRegistro=" & Uri.EscapeDataString(codRegistro) & "&tiporeg=" & Uri.EscapeDataString(tiporeg) & "&diagnostico=" & Uri.EscapeDataString(diagnostico) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, numerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAtencionTipoCama(RPA_TipoIndicacion As String, RPA_FOR_NumerFormu As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-atencion-TipoCama?RPA_TipoIndicacion=" & Uri.EscapeDataString(RPA_TipoIndicacion) & "&RPA_FOR_NumerFormu=" & Uri.EscapeDataString(RPA_FOR_NumerFormu) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, RPA_FOR_NumerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Sub GuardadoConvergenteAtencionTipoDau(RPA_ForTipoTiempo As String, RPA_FOR_NumerFormu As String, RPA_FOR_TipoFormu As String)
        Try
            Dim sitioReportabilidad As String = GetConvergenteURL()
            Dim url As String = sitioReportabilidad & "/registrar-convergente-atencion-TipoDau?RPA_ForTipoTiempo=" & Uri.EscapeDataString(RPA_ForTipoTiempo) & "&RPA_FOR_NumerFormu=" & Uri.EscapeDataString(RPA_FOR_NumerFormu) & "&RPA_FOR_TipoFormu=" & Uri.EscapeDataString(RPA_FOR_TipoFormu) & ""
            Task.Run(
            Sub()
                Try
                    Using client As New WebClientConTimeout()
                        client.DownloadString(url)
                    End Using
                Catch ex As Exception
                    ' Si falla, guardamos el log con el número de formulario (RPA_FOR_NumerFormu)
                    Dim path As String = url.Split("?"c)(0)
                    Dim query As String = url.Split("?"c)(1)
                    RegistrarErrorLocal(path, query, ex.Message, RPA_FOR_NumerFormu)
                End Try
            End Sub)

        Catch ex As Exception
            MsgBox("Servidor convergente inaccesible", MsgBoxStyle.OkOnly, "SOLICITARIO")
        End Try
    End Sub
    Public Function GetConvergenteURL() As String
        Dim respuesta As String = "N"
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..ObtenerRutaConvergenteURG")
        comando.Parameters.Add(New SqlParameter("@id", "999"))
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            While reader.Read
                respuesta = reader("url")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return respuesta
    End Function
    ' Crea una clase personalizada para el WebClient con Timeout
    Public Class WebClientConTimeout
        Inherits Net.WebClient
        Protected Overrides Function GetWebRequest(address As Uri) As Net.WebRequest
            Dim request = MyBase.GetWebRequest(address)
            request.Timeout = 2000 ' 2 segundos máximo
            Return request
        End Function
    End Class
    Private Sub RegistrarErrorLocal(endpoint As String, parametros As String, mensaje As String, ficha As String)
        Try
            ' 1. Le pedimos la cadena completa (con password) al manejador
            Dim cadenaCompleta As String = conec.Get_StringConexionCompleta()

            ' 2. Abrimos la conexión independiente
            Using cn As New SqlClient.SqlConnection(cadenaCompleta)
                cn.Open()
                Using cmd As New SqlClient.SqlCommand("BD_ENTI_CORPORATIVA..URG_GuardarLogConvergente", cn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@Endpoint", SqlDbType.VarChar, 255).Value = endpoint
                    cmd.Parameters.Add("@Parametros", SqlDbType.Text).Value = parametros
                    cmd.Parameters.Add("@MensajeError", SqlDbType.Text).Value = mensaje
                    cmd.Parameters.Add("@Origen", SqlDbType.VarChar, 50).Value = "VB.NET"
                    cmd.Parameters.Add("@ReferenciaFicha", SqlDbType.VarChar, 50).Value = ficha

                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch exLog As Exception
            ' Registra en la consola de Visual Studio si algo falla, sin molestar al usuario
            Debug.WriteLine("Error crítico en log local: " & exLog.Message)
        End Try
    End Sub


    Friend Function obtenerTiempoLLamadoAtencion(numForm As String) As String
        obtenerTiempoLLamadoAtencion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CalculoAtencionMédica")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerTiempoLLamadoAtencion = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaDetalleAccidenteTransito(numPaciente As Integer, numForm As String) As CLS_AccidenteTransitoBD
        cargaDetalleAccidenteTransito = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_ExisteTransito")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Tipo_Llamada", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaDetalleAccidenteTransito = New CLS_AccidenteTransitoBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function grabaDetalleAccidenteTransito(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, nroPatente As String, rutConductor As String, nombreConductor As String,
                                                 apellPaterConductor As String, apellMaterConductor As String, involucrado As String, fechaAccidente As String,
                                                 horaAccidente As String, rutPropietario As String, nombrePropietario As String, apellPaterPropietario As String,
                                                 apellMaterPropietario As String, tipoAccidente As String, nroParte As String, fechaParte As String,
                                                 comisaria As String, seguro As String, tipoVehiculo As String, nroPoliza As String, vigenciaPoliza As String,
                                                 ubicacion As String) As String
        grabaDetalleAccidenteTransito = ""
        grabaDetalleAccidenteTransito = grabaLesionados(nroAccidente, nroPatente, rutConductor, nombreConductor,
                                                    apellPaterConductor, apellMaterConductor, involucrado,
                                                    numPaciente)
        grabaDetalleAccidenteTransito = grabaVehiculos(numPaciente, numForm, asociaAcc, claseAccidente,
                                                 nroAccidente, nroPatente, rutConductor, nombreConductor,
                                                 apellPaterConductor, apellMaterConductor, involucrado, fechaAccidente,
                                                 horaAccidente, rutPropietario, nombrePropietario, apellPaterPropietario,
                                                 apellMaterPropietario, tipoAccidente, nroParte, fechaParte,
                                                 comisaria, seguro, tipoVehiculo, nroPoliza, vigenciaPoliza,
                                                 ubicacion)
    End Function

    Public Function grabaLesionados(nroAccidente As Integer, nroPatente As String, rutConductor As String, nombreConductor As String,
                                                    apellPaterConductor As String, apellMaterConductor As String, involucrado As String,
                                                    numPaciente As Integer) As String
        grabaLesionados = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_GrabaLesionados")
        conec.CrearParametro("ACC_NroAccidente", nroAccidente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroPatente", Trim(nroPatente), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ACC_RutLes", Trim(rutConductor), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_NombreLes", Trim(nombreConductor), SqlDbType.VarChar, 40, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellPaterLes", Trim(apellPaterConductor), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellMaterLes", Trim(apellMaterConductor), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_Involucrado", Trim(involucrado), SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaLesionados = reader("ACC_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function grabaVehiculos(numPaciente As Integer, numForm As String, asociaAcc As Integer, claseAccidente As String,
                                                 nroAccidente As Integer, nroPatente As String, rutConductor As String, nombreConductor As String,
                                                 apellPaterConductor As String, apellMaterConductor As String, involucrado As String, fechaAccidente As String,
                                                 horaAccidente As String, rutPropietario As String, nombrePropietario As String, apellPaterPropietario As String,
                                                 apellMaterPropietario As String, tipoAccidente As String, nroParte As String, fechaParte As String,
                                                 comisaria As String, seguro As String, tipoVehiculo As String, nroPoliza As String, vigenciaPoliza As String,
                                                 ubicacion As String) As String
        grabaVehiculos = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ACC_GrabaVehiculos")
        conec.CrearParametro("asociaacc", asociaAcc, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_ClaseAccidente", claseAccidente, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_FechaAccidente", Trim(fechaAccidente), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_HoraAccidente", Trim(horaAccidente), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroAccidente", nroAccidente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("ATC_EST_Numero", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroPatente", nroPatente, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("ACC_RutPro", Trim(rutPropietario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_NombrePro", Trim(nombrePropietario), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellPaterPro", Trim(apellPaterPropietario), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellMaterPro", Trim(apellMaterPropietario), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_RutCon", Trim(rutConductor), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_NombreCon", Trim(nombreConductor), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellPaterCon", Trim(apellPaterConductor), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ApellMaterCon", Trim(apellMaterConductor), SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_TipoAccidente", tipoAccidente, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroParte", Mid(Trim(nroParte), 1, 4), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("ACC_FechaParte", fechaParte, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_Comisaria", comisaria, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("ACC_ComSeguros", seguro, SqlDbType.VarChar, 30, ParameterDirection.Input)
        conec.CrearParametro("ACC_TipoVehiculo", tipoVehiculo, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_NroPoliza", nroPoliza, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_VigenciaPoliza", vigenciaPoliza, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("ACC_Involucrado", involucrado, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ACC_Ubicacion", ubicacion, SqlDbType.VarChar, 30, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaVehiculos = reader("ACC_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    '**** Anular DAU
    '***************

    Public Function SC_URG_URG_AnulaDAU_Exec(numForm As String) As String
        SC_URG_URG_AnulaDAU_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_AnulaDAU")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                SC_URG_URG_AnulaDAU_Exec = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_URG_DesAnulaDAU_Exec(numForm As String) As String
        VBG_SC_URG_DesAnulaDAU_Exec = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ActivarDAU")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_DesAnulaDAU_Exec = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function BuscarUsuario(login As String) As String
        BuscarUsuario = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarUsuario")
        conec.CrearParametro("Login", login, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                BuscarUsuario = reader("Nombre")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            BuscarUsuario = ""
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function GrabarEstadoFormulario(numForm As String, fecha As String, estado As String, causa As String, usuario As String,
                                           observacion As String) As String
        GrabarEstadoFormulario = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaEstadoFormulario")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        'conec.CrearParametro("RPA_FOR_Fecha", fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Estado", estado, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Causa", causa, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Usuario", usuario, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Observacio", observacion, SqlDbType.VarChar, 30, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                GrabarEstadoFormulario = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscaFoliosPaciente(numPaciente As Integer) As List(Of Hashtable)
        buscaFoliosPaciente = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscaDAUPaciente")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("vigencia", reader("RPA_FOR_Vigencia"))
                tupla.Add("fechaDigit", reader("RPA_FOR_FechaDigit"))
                tupla.Add("tipoAtencion", reader("SER_SER_Descripcio"))
                tupla.Add("valor", reader("RPA_FCA_ValorPagar"))
                buscaFoliosPaciente.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarDiagnostico(var_nombre As String) As List(Of CLS_DiagnosticoNew)
        DiagnosticoNew_BD = Nothing
        Dim llenarLista As List(Of CLS_DiagnosticoNew) = New List(Of CLS_DiagnosticoNew)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaCIEDescrip")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaCIEDescrip_Net")
        conec.CrearParametro("Descripcion", var_nombre, SqlDbType.VarChar, 20, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                DiagnosticoNew_BD = New CLS_DiagnosticoNew(reader)
                llenarLista.Add(DiagnosticoNew_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function getDiagnosticoCie10(var_nombre As String) As List(Of CLS_Cie10)
        DiagnosticoCie10_BD = Nothing
        Dim llenarLista As List(Of CLS_Cie10) = New List(Of CLS_Cie10)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_DiagnosticoCie10")
        conec.CrearParametro("Descripcion", var_nombre, SqlDbType.VarChar, 20, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                DiagnosticoCie10_BD = New CLS_Cie10(reader)
                llenarLista.Add(DiagnosticoCie10_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Function buscarDiagnosticoHijoCie10(id As Integer) As List(Of CLS_Diagnostico)
        Diagnostico_BD = Nothing
        Dim llenarLista As List(Of CLS_Diagnostico) = New List(Of CLS_Diagnostico)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaCIEDescrip")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ObtHijoDiagnosticoCie10")
        conec.CrearParametro("CodPadreCie10", id, SqlDbType.Int, 0, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Diagnostico_BD = New CLS_Diagnostico(reader)
                llenarLista.Add(Diagnostico_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function consultarEstadosFormulario(numForm As String) As List(Of Hashtable)
        consultarEstadosFormulario = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ConsultarEstadoFormulario")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                If reader("Existe") = "Si" Then
                    tupla.Add("Estado", reader("Estado"))
                    tupla.Add("Hora", reader("Hora"))
                    tupla.Add("Fecha", reader("Fecha"))
                    tupla.Add("Motivo", reader("Motivo"))
                    tupla.Add("Observacion", reader("Observacion"))
                    tupla.Add("Usuario", reader("Usuario"))
                    consultarEstadosFormulario.Add(tupla)
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    '****** Quitar Paciente Llamado Box
    '**********************************

    Public Function listadoPacientesDemanda(fechaBusqueda As String, ordenamiento As String, codBox As String,
                                            criterio As String, codigoHospital As String, edificio As Integer) As List(Of Hashtable)
        If codBox = "" Then
            codBox = "01"
        End If
        listadoPacientesDemanda = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        If Trim(codigoHospital) = "101" Then
            comando = conec.CrearComando("URG_TraePacientesDemanda")
        Else
            comando = conec.CrearComando("CAN_URG_TraePacientesDemanda_netV2")
        End If
        conec.CrearParametro("FechaBusqueda", fechaBusqueda, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Orden", ordenamiento, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Box", codBox, SqlDbType.VarChar, 3, ParameterDirection.Input)
        conec.CrearParametro("Criterio", criterio, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Edificio", edificio, SqlDbType.VarChar, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("nombre", reader("NombreCompleto"))
                tupla.Add("edad", reader("Edad"))
                tupla.Add("tipoAtencion", reader("TAB_Text"))
                tupla.Add("tipoConsulta", reader("RPA_FDA_MotivConsu"))
                tupla.Add("motivoConsulta", reader("TAB_MotText"))
                tupla.Add("motivoConsultaCod", reader("TAB_MotCodigo"))
                tupla.Add("detConsulta", reader("TAB_MotConText"))
                tupla.Add("tipoAccidente", reader("Acc_Text"))
                tupla.Add("fecha", reader("Fecha"))
                tupla.Add("hora", reader("Hora"))
                tupla.Add("categorizacion", reader("Categorizacion"))
                tupla.Add("numerPac", reader("PAC_PAC_Numero"))
                tupla.Add("box", reader("Box"))
                tupla.Add("espera", reader("Espera"))
                'tupla.Add("detdisc", reader("PAC_DetalleDiscapacidad"))
                tupla.Add("horas_espera", reader("hora_espera"))
                listadoPacientesDemanda.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function listadoPacientesDemandaEspera(fechaBusqueda As String, edificio As Integer) As List(Of Hashtable)

        listadoPacientesDemandaEspera = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraePacientesDemandaEspera")
        conec.CrearParametro("FechaBusqueda", fechaBusqueda, SqlDbType.VarChar, 10, ParameterDirection.Input)
        'conec.CrearParametro("Edificio", box, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Edificio", edificio, SqlDbType.VarChar, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("nombre", reader("NombreCompleto"))
                tupla.Add("edad", reader("Edad"))
                tupla.Add("tipoAtencion", reader("TAB_Text"))
                tupla.Add("tipoConsulta", reader("RPA_FDA_MotivConsu"))
                tupla.Add("motivoConsulta", reader("TAB_MotText"))
                tupla.Add("motivoConsultaCod", reader("TAB_MotCodigo"))
                tupla.Add("detConsulta", reader("TAB_MotConText"))
                tupla.Add("tipoAccidente", reader("Acc_Text"))
                tupla.Add("fecha", reader("Fecha"))
                tupla.Add("hora", reader("Hora"))
                tupla.Add("categorizacion", reader("Categorizacion"))
                tupla.Add("numerPac", reader("PAC_PAC_Numero"))
                tupla.Add("box", reader("Box"))
                tupla.Add("espera", reader("Espera"))
                tupla.Add("detdisc", reader("PAC_DetalleDiscapacidad"))
                listadoPacientesDemandaEspera.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function listadoPacientesISD(codBox As String, criterio As String, edificio As Integer) As List(Of Hashtable)
        listadoPacientesISD = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_PacientesAtendidos")
        conec.CrearParametro("Box", codBox, SqlDbType.VarChar, 3, ParameterDirection.Input)
        conec.CrearParametro("Criterio", criterio, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Edificio", edificio, SqlDbType.VarChar, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("nombre", reader("NombreCompleto"))
                tupla.Add("edad", reader("Edad"))
                tupla.Add("tipoAtencion", reader("TAB_Text"))
                tupla.Add("tipoConsulta", reader("RPA_FDA_MotivConsu"))
                tupla.Add("motivoConsulta", reader("TAB_MotText"))
                tupla.Add("motivoConsultaCod", reader("TAB_MotCodigo"))
                tupla.Add("detConsulta", reader("TAB_MotConText"))
                tupla.Add("tipoAccidente", reader("Acc_Text"))
                tupla.Add("fecha", reader("Fecha"))
                tupla.Add("hora", reader("Hora"))
                tupla.Add("categorizacion", reader("Categorizacion"))
                tupla.Add("numerPac", reader("PAC_PAC_Numero"))
                tupla.Add("box", reader("Box"))
                tupla.Add("espera", reader("minutos_aten"))
                tupla.Add("detdisc", reader("PAC_DetalleDiscapacidad"))
                tupla.Add("horas_espera", reader("horas_aten"))
                listadoPacientesISD.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function getListaFavorito(codigo As String) As List(Of Hashtable)
        getListaFavorito = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetListaFavorito")
        conec.CrearParametro("Fld_Cod_Usuario", codigo, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("IdFavorito", reader("IdFavorito"))
                tupla.Add("Titulo", reader("Titulo"))
                tupla.Add("Descripcion", reader("Descripcion"))
                tupla.Add("Area", reader("Area"))
                getListaFavorito.Add(tupla)
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function getListaFavoritoCie10(codigo As String) As List(Of Hashtable)
        getListaFavoritoCie10 = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ObtenerCie10Fav")
        conec.CrearParametro("@UserFav", RTrim(codigo), SqlDbType.VarChar, 12, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("codigo", reader("CodCie10"))
                tupla.Add("descripcion", reader("DescCie10"))
                getListaFavoritoCie10.Add(tupla)
            End While
            conec.Cerrar_Conexion()

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function listadoPacientesAtendidosDemanda(fechaBusqueda As String, ordenamiento As String, codBox As String,
                                                     criterio As String, codigoHospital As String, edificio As String) As List(Of Hashtable)

        listadoPacientesAtendidosDemanda = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        If Trim(codigoHospital) = "101" Then
            comando = conec.CrearComando("URG_TraePacientesAtendidos_net")
            '04/07/2025,B,01,A,101,2
        Else
            comando = conec.CrearComando("CAN_URG_TraePacientesAtendidos_net")
        End If
        conec.CrearParametro("Orden", ordenamiento, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Box", codBox, SqlDbType.VarChar, 3, ParameterDirection.Input)
        conec.CrearParametro("Criterio", criterio, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Edificio", edificio, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("nombre", reader("NombreCompleto"))
                tupla.Add("edad", reader("Edad"))
                tupla.Add("tipoAtencion", reader("TAB_Text"))
                tupla.Add("tipoConsulta", reader("RPA_FDA_MotivConsu"))
                tupla.Add("motivoConsulta", reader("TAB_MotText"))
                tupla.Add("motivoConsultaCod", reader("TAB_MotCodigo"))
                tupla.Add("detConsulta", reader("TAB_MotConText"))
                tupla.Add("tipoAccidente", reader("Acc_Text"))
                tupla.Add("fecha", reader("Fecha"))
                tupla.Add("hora", reader("Hora"))
                tupla.Add("categorizacion", reader("Categorizacion"))
                tupla.Add("numerPac", reader("PAC_PAC_Numero"))
                tupla.Add("box", reader("Box"))
                tupla.Add("espera", reader("Espera"))
                tupla.Add("detdisc", reader("PAC_DetalleDiscapacidad"))
                tupla.Add("horas_espera", reader("horas_espera"))
                listadoPacientesAtendidosDemanda.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub VBG_SC_SacaPaciList_Exec(numForm As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_QuitaLamadBox_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '***** Registro Atención
    '***********************

    Public Function cargaRegAtencionUrgencia(numForm As String) As CLS_DauBD
        dau_BD = cargaRecepcion(numForm) ' 1) Primero carga el dau_BD
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaRegAtencionUrgencia_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim atencionUrgencia_BD As CLS_AtencionUrgenciaBD = New CLS_AtencionUrgenciaBD(reader)
                dau_BD.obtAtencionUrgenciaBD = atencionUrgencia_BD ' 2) Carga (obtAtencionUrgenciaBD) del (dau_BD)
            End While
            conec.Cerrar_Conexion()
            Return dau_BD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function grabaCategorizacion(categorizacion As String, numForm As String, categManual As String,
                                        quienCategroriza As String, salaEspera As String) As String
        grabaCategorizacion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaCategorizacion")
        conec.CrearParametro("RPA_FDA_Categorizacion", categorizacion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_CategManual", categManual, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("DPA_FDA_CategorizadorIngreso", quienCategroriza, SqlDbType.VarChar, 11, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Sala", salaEspera, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaCategorizacion = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function

    Public Function ObtNameHospital() As String
        ObtNameHospital = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtNameHospital")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ObtNameHospital = reader("NAMEHOSPITAL")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function

    Public Function grabaIngresoRegistroAtencion(numForm As String, horaIngreso As String, box As String, rutMedico As String,
                                                 rutMatrona As String, notifObligatoria As String, alcoholemia As String,
                                                 gradoAlcoholemia As String, turno As String, Permeabilidad As String,
                                                 conciencia As String, medLegal As String, motivoLegal As String,
                                                 numUsuario As String) As String
        grabaIngresoRegistroAtencion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaIngresoRegistroAtencion_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_FechaIngreso", horaIngreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Box", box, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_TurnoProfe", rutMedico, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_RutMatrona", rutMatrona, SqlDbType.VarChar, 15, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_EnferNotOblig", notifObligatoria, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Alcoholemia", alcoholemia, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_GradoAlco", gradoAlcoholemia, SqlDbType.VarChar, 5, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Turno", turno, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Permeabilidad", Permeabilidad, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Conciencia", conciencia, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_MotConTipo", medLegal, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_MotConUbic", motivoLegal, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserIngresoBox", numUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaIngresoRegistroAtencion = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try

    End Function

    Public Function grabaRegEnfermeriaRegistroAtencion(numForm As String, registroEnfermeria As String) As String
        grabaRegEnfermeriaRegistroAtencion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaRegEnfermeriaRegistroAtencion_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_RegistroEnfermeria", registroEnfermeria, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaRegEnfermeriaRegistroAtencion = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Function
    Public Function grabaRegAsistenteSocial(numForm As String, registroEnfermeria As String) As String
        grabaRegAsistenteSocial = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaRegAsistenteSocial_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_HipotDiagn", registroEnfermeria, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaRegAsistenteSocial = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Function

    Public Function BuscarDescripcionGes(Var_Clave As String) As String

        Dim Descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaDescripcionGES")
        conec.CrearParametro("codigo", Var_Clave, SqlDbType.VarChar, 8, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Descripcion = reader("NOMBRE")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Return Descripcion
    End Function
    Public Function BuscarDescripcion(Var_Clave As String) As String

        Dim Descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscaDescripcionCIE")
        conec.CrearParametro("codigo", Var_Clave, SqlDbType.VarChar, 8, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Descripcion = reader("NOMBRE")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
        Return Descripcion
    End Function

    Private Sub envioCorreoEgresoComges11(numForm As String)
        comando = conec.CrearComando("MAIL_InformarAltaUrgencia")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 250, ParameterDirection.Input)
        Try
            conec.Conectar_Sin_Datos()
            reader = comando.ExecuteReader
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ex
        End Try
        conec.Cerrar_Conexion()
    End Sub
    Public Function grabaEgresoRegistroAtencion(numForm As String, pronostico As String, destPaciente As String, observacion As String, destiotro As String,
                                                  pronostObs As String, estadoAtencion As String, pertinente As String, fechaEgreso As String,
                                                  caracterizacion As String, patologiaGes As String, indicacionesAlta As String, recetaMedicamentos As String,
                                                  reposo As String, controlPac As String, controlLugar As String, controlDetalle As String,
                                                  destinoPacHosp As String, diagCie10 As String, PatGes As String, dcie10 As List(Of CLS_Cie10),
                                                  numUsuario As String, medAlta As String, Optional txtDiagnosticoEgresoComges11 As String = "") As String
        Try
            grabarDiagnosticoEgresoComges11(numForm, txtDiagnosticoEgresoComges11)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
        grabaEgresoRegistroAtencion = ""
        conec.Conectar_Sin_Datos()
        If destPaciente = "EH" Then
            comando = conec.CrearComando("URG_GrabaEgresoEsperaHospitalizacion_net")
        Else
            comando = conec.CrearComando("URG_GrabaEgresoRegistroAtencion_net")
        End If
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Pronostico", pronostico, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_DestPaciente", destPaciente, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Observacion", observacion, SqlDbType.VarChar, 100, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_DestiOtro", destiotro, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_PronostObs", pronostObs, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_EstadoAtencion", estadoAtencion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Pertinente", pertinente, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_HoraEgreso", fechaEgreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Caracterizacion", caracterizacion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_PatologiaGes", patologiaGes, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_IndicacionesAlta", indicacionesAlta, SqlDbType.VarChar, 500, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_RecetaMedicamentos", recetaMedicamentos, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Reposo", reposo, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_ControlPac", controlPac, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_ControlLugar", controlLugar, SqlDbType.VarChar, 5, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_ControlDetalle", controlDetalle, SqlDbType.VarChar, 30, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_DestinoPacHosp", destinoPacHosp, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_PatGes", PatGes, SqlDbType.VarChar, 3, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserEgresoBox", numUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_MedicoAlta", medAlta, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaEgresoRegistroAtencion = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
            'grabaDiagnosticoCIE10(diagCie10, numForm, pertinente)
            grabaDiagnosticosCIE10(dcie10, numForm)

        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        'Try
        'envioCorreoEgresoComges11(numForm)
        'Catch ex As Exception
        'MessageBox.Show(ex.Message, "Información del sistema",
        'MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
    End Function

    Public Sub grabaDiagnosticoCIE10(diagCie10 As String, numForm As String, pertinente As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ModificarEspecDiagnC10")
        conec.CrearParametro("PAC_HOJ_CodigDiagn", diagCie10, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Especialidad", "", SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Hospitalizado", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Pertinente", pertinente, SqlDbType.VarChar, 2, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub guardarRegistro(numForm As String, correlativo As Integer, fecha As String, hora As String, codRegistro As String,
                               usuario As String, tipoRegistro As CLS_Registro.tipoRegistro)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabarRegistro")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("fecha", fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("hora", hora, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("codRegistro", codRegistro, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)

        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub guardarRegistroSignosVitales(numerFormu As String, presion As String, pulso As String, respiracion As String, temperatura As String,
                                            tempRectal As String, tempGlicemia As String, glasgow As String, sat02 As String, eva As String,
                                            fio2 As String, pam As String, correlativo As Integer, fecha As String, hora As String,
                                            usuario As String, tipoRegistro As CLS_Registro.tipoRegistro)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabarRegistro")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("fecha", fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("hora", hora, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("codRegistro", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("presion", presion, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("pulso", pulso, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("respiracion", respiracion, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("temperatura", temperatura, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("temprectal", tempRectal, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tempglicemia", tempGlicemia, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("glasgow", glasgow, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("sat02", sat02, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("eva", eva, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("fio2", fio2, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("pam", pam, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub guardarRegistroSignosVitalesESI(numerFormu As String, presion As String, pulso As String, respiracion As String, temperatura As String,
                                   tempRectal As String, tempGlicemia As String, glasgow As String, sat02 As String, eva As String, fecha As String,
                                   hora As String, usuario As String, tipoRegistro As CLS_Registro.tipoRegistro)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabarRegistroESI")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("fecha", fecha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("hora", hora, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("codRegistro", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("presion", presion, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("pulso", pulso, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("respiracion", respiracion, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("temperatura", temperatura, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("temprectal", tempRectal, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tempglicemia", tempGlicemia, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("glasgow", glasgow, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("sat02", sat02, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("eva", eva, SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("fio2", "", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("pam", "", SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    'Uso para nueva tabla de indicaciones'
    Public Function grabaIndicaciones(numForm As String, tratamiento As String, usuario As String, fecha As String, hora As String) As String
        Dim fechaIndicacion As String = fecha + " " + hora

        grabaIndicaciones = "si"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_PostIndicacion")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tratamiento", tratamiento, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("fecha", fechaIndicacion, SqlDbType.VarChar, 18, ParameterDirection.Input)

        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grabaIndicaciones = "no"
        End Try
    End Function
    Public Function grabaCuidadoEnfermeria(numForm As String, tratamiento As String, fecha As String, hora As String, tipo As String, numeroUsuario As String) As String
        Dim fechaIndicacion As String = fecha + " " + hora

        grabaCuidadoEnfermeria = "si"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_PostCuidadoEnfermeria")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tratamiento", tratamiento, SqlDbType.VarChar, 250, ParameterDirection.Input)
        conec.CrearParametro("fecha", fechaIndicacion, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("usuarioIndicacion", numeroUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grabaCuidadoEnfermeria = "no"
        End Try
    End Function
    Public Function updateFechaHoraIndicacionMedica(numForm As String, correlativo As String, fecha As String, hora As String) As String
        Dim fechaIndicacion As String = fecha + " " + hora
        updateFechaHoraIndicacionMedica = "si"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_PatchFechaHoraIndicacionMedica")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("fecha", fechaIndicacion, SqlDbType.VarChar, 18, ParameterDirection.Input)
        'conec.CrearParametro("usuarioIndicacion", numeroUsuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            updateFechaHoraIndicacionMedica = "no"
        End Try
    End Function

    Public Function buscarRegistro(texto As String, tipoRegistro As CLS_Registro.tipoRegistro) As List(Of Hashtable)
        buscarRegistro = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarRegistro")
        conec.CrearParametro("texto", texto, SqlDbType.VarChar, 30, ParameterDirection.Input)
        If tipoRegistro = 4 Then
            conec.CrearParametro("tiporeg", "tratamiento", SqlDbType.VarChar, 20, ParameterDirection.Input)
        Else
            conec.CrearParametro("tiporeg", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
        End If
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("codRegistro", reader("codRegistro"))
                tupla.Add("registro", reader("registro"))
                buscarRegistro.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function BuscarRegistros(texto As String, tipo As CLS_Registro.tipoRegistro) As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("codRegistro", GetType(String))
        dt.Columns.Add("registro", GetType(String))

        Dim rdr As SqlDataReader = Nothing
        Dim cmd As SqlCommand = Nothing

        Try
            conec.Conectar_Sin_Datos() ' debe abrir una NUEVA conexión
            If tipo = CLS_Registro.tipoRegistro.diagnostico Then
                cmd = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_DiagnosticoCie10")
                conec.CrearParametro("Descripcion", texto, SqlDbType.VarChar, 30, ParameterDirection.Input)
                rdr = cmd.ExecuteReader()
                While rdr.Read()
                    Dim row As DataRow = dt.NewRow()
                    row("codRegistro") = rdr("CODIGO").ToString()
                    row("registro") = rdr("NOMBRE").ToString()
                    dt.Rows.Add(row)
                End While
            Else
                cmd = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarRegistro")
                conec.CrearParametro("texto", texto, SqlDbType.VarChar, 30, ParameterDirection.Input)
                If tipo = CLS_Registro.tipoRegistro.procedimiento Then
                    conec.CrearParametro("tiporeg", tipo.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
                Else
                    conec.CrearParametro("tiporeg", "tratamiento", SqlDbType.VarChar, 20, ParameterDirection.Input)
                End If
                rdr = cmd.ExecuteReader()
                While rdr.Read()
                    Dim row As DataRow = dt.NewRow()
                    row("codRegistro") = rdr("codRegistro").ToString()
                    row("registro") = rdr("registro").ToString()
                    dt.Rows.Add(row)
                End While
            End If
            Return dt
        Finally
            If rdr IsNot Nothing Then rdr.Close()
            If cmd IsNot Nothing Then cmd.Dispose()
            conec.Cerrar_Conexion() ' solo una vez y SIEMPRE en Finally
        End Try
    End Function


    Public Function buscarTratamiento(texto As String, tipoRegistro As CLS_Registro.tipoRegistro) As List(Of Hashtable)
        buscarTratamiento = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarTratamiento")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("codRegistro", reader("codRegistro"))
                tupla.Add("registro", reader("registro"))
                buscarTratamiento.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarRegistroCie10(texto As String) As List(Of Hashtable)
        buscarRegistroCie10 = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_DiagnosticoCie10")
        conec.CrearParametro("Descripcion", texto, SqlDbType.VarChar, 30, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("codRegistro", reader("CODIGO"))
                tupla.Add("registro", reader("NOMBRE"))
                buscarRegistroCie10.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarRegistroRayos(texto As String, tipoRegistro As String) As List(Of Hashtable)
        buscarRegistroRayos = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarExamenRayoPorNombre")
        conec.CrearParametro("ATC_Descripcion", texto, SqlDbType.VarChar, 40, ParameterDirection.Input)
        conec.CrearParametro("ATC_Nombre", tipoRegistro, SqlDbType.VarChar, 200, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("codRegistro", reader("CODIGO"))
                tupla.Add("registro", reader("DESCRIPCION"))
                buscarRegistroRayos.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function cargaDatosRegistro(numFormu As String, tipoRegistro As CLS_Registro.tipoRegistro) As List(Of CLS_RegistroBD)
        cargaDatosRegistro = New List(Of CLS_RegistroBD)
        conec.Conectar_Sin_Datos()
        If tipoRegistro = CLS_Registro.tipoRegistro.diagnostico Then
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CargaDatosRegistroCie10")
        Else
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CargaDatosRegistro")
        End If
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_RegistroBD = New CLS_RegistroBD(reader)
                If tipoRegistro = CLS_Registro.tipoRegistro.signosvitales Then
                    procedimiento = New CLS_SignosVitalesBD(reader)
                End If
                cargaDatosRegistro.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function cargarIndicacion(numFormu As String, tipoRegistro As String) As List(Of CLS_IndicacionBD)
        cargarIndicacion = New List(Of CLS_IndicacionBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetIndicacionMedica")
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipoRegistro.ToString, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_IndicacionBD = New CLS_IndicacionBD(reader)
                cargarIndicacion.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function cargaDatosIndicaciones(numFormu As String, tipo As String) As List(Of CLS_RegistroBD)
        cargaDatosIndicaciones = New List(Of CLS_RegistroBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetIndicacionesMedicas")
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 20, ParameterDirection.Input)
        'conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, 1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_RegistroBD = New CLS_RegistroBD(reader)
                cargaDatosIndicaciones.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub eliminarRegistro(numerFormu As Long, correlativo As Integer)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("URG_EliminarRegistro")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_DeleteIndicacionMedica")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub eliminarDiagnostico(numerFormu As String, correlativo As Integer)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("URG_EliminarRegistro")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_EliminarDiagnosticoPaciente")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub eliminarIndicacionMedicaSos(numerFormu As String, correlativo As Integer)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("URG_EliminarRegistro")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_DeleteIndicacionMedicaSos")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub eliminarIndicacion(numerFormu As String, correlativo As Integer, tipo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_DeleteIndicacionMedica")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, 1, ParameterDirection.Input)

        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub eliminarRegistroExamen(numerFormu As String, tiporegistro As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_EliminarRegistroExamen")
        conec.CrearParametro("numerFormu", numerFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tiporegistro, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function cargaDatosRecaudInsumos(numformu As String) As List(Of Hashtable)
        cargaDatosRecaudInsumos = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaInsumos")
        conec.CrearParametro("RPA_FOR_NumerFormu", numformu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim insumo As Hashtable = New Hashtable
                If reader("Existe") = "Si" Then
                    insumo.Add("Fecha", reader("ATA_FechaEntrePre"))
                    insumo.Add("Hora", reader("ATE_PRE_HoraEntre"))
                    insumo.Add("Codigo", reader("ATA_CodigoPre"))
                    insumo.Add("Descripcion", reader("ATA_DescripPre"))
                    insumo.Add("Cantidad", reader("ATA_CantidadPre"))
                    insumo.Add("CorrIns", reader("ATE_CorrInsPre"))
                    cargaDatosRecaudInsumos.Add(insumo)
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Function

    Public Function cargaDatosQR(numForm As String) As String
        Dim Informacion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDatosQR")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Informacion = reader("Dato")
            End While
            conec.Cerrar_Conexion()

            Return Informacion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try

    End Function
    Public Function calcularEgreso(numForm As String) As Integer
        calcularEgreso = -1
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CalcularEgreso")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                calcularEgreso = reader("Dato")
            End While
            conec.Cerrar_Conexion()

            Return calcularEgreso
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return -1
        End Try
    End Function
    Public Function generarCorrelativoDAU(numForm As String) As String
        generarCorrelativoDAU = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CambCorrel")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                generarCorrelativoDAU = reader("Estado")
            End While
            conec.Cerrar_Conexion()

            Return generarCorrelativoDAU
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function cargaDatosRecaudProced(numformu As String) As List(Of Hashtable)
        cargaDatosRecaudProced = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaProcedimientos")
        conec.CrearParametro("RPA_FOR_NumerFormu", numformu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim insumo As Hashtable = New Hashtable
                If reader("Existe") = "Si" Then
                    insumo.Add("Fecha", reader("ATA_FechaEntrePre"))
                    insumo.Add("Hora", reader("ATE_PRE_HoraEntre"))
                    insumo.Add("Codigo", reader("ATA_CodigoPre"))
                    insumo.Add("Descripcion", reader("ATA_DescripPre"))
                    insumo.Add("Cantidad", reader("ATA_CantidadPre"))
                    insumo.Add("CorrIns", reader("ATE_CorrInsPre"))
                    cargaDatosRecaudProced.Add(insumo)
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Function
    Public Function cargaDatosPyxis(numformu As String, numPaciente As Integer, nombrecompleto As String) As String
        cargaDatosPyxis = "0"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_cargaDatosPyxisMatrona")
        conec.CrearParametro("dau", numformu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("numpac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("nombrepac", nombrecompleto, SqlDbType.VarChar, 55, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargaDatosPyxis = reader("AUX_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Function

    '********* Consulta de folios por periodo y tipo de atención
    '***********************************************************

    Public Function VBG_SC_URG_TraeDatosDau_Exec(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String,
                                                 numFormu As String) As List(Of Hashtable)
        VBG_SC_URG_TraeDatosDau_Exec = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraeDatosDau_net")
        conec.CrearParametro("AUX_FechaIni", fechaIni, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("AUX_FechaTerm", fechaFin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_MotConCodigo", motConsu, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoUrgenciaCodigo", tipoUrg, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_EstadCanceCodigo", estadoCance, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("AUX_NumerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("nombres", reader("ATA_PAC_PAC_Nombres"))
                tupla.Add("nDau", reader("RPA_FOR_NumerFormu"))
                tupla.Add("fecha", Mid(reader("RPA_FOR_FechaDigit"), 1, 10))
                tupla.Add("hora", reader("RPA_FOR_HoraDigit"))
                VBG_SC_URG_TraeDatosDau_Exec.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function VBG_SC_URG_TraeTotal_Exec(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String) As String
        VBG_SC_URG_TraeTotal_Exec = "0"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraeTotal_net")
        conec.CrearParametro("AUX_FechaIni", fechaIni, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("AUX_FechaTerm", fechaFin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_MotConCodigo", motConsu, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoUrgenciaCodigo", tipoUrg, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_EstadCanceCodigo", estadoCance, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                VBG_SC_URG_TraeTotal_Exec = reader("AUX_Total")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub VBG_SC_URG_TraeDatosDau_Excel(fechaIni As String, fechaFin As String, motConsu As String, tipoUrg As String, estadoCance As String,
                                                 numFormu As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraeDatosDauExcel_net")
        comando.CommandTimeout = 5000
        conec.CrearParametro("AUX_FechaIni", fechaIni, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("AUX_FechaTerm", fechaFin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_MotConCodigo", motConsu, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoUrgenciaCodigo", tipoUrg, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("TAB_EstadCanceCodigo", estadoCance, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("AUX_NumerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Exportar_ADO_Excel(reader, "BÚSQUEDA DAU")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '****** Antecedentes Clínicos
    '****************************

    Public Function buscarAntecedentesClinicos(numPaciente As Integer) As CLS_AntecedentesClinicos
        buscarAntecedentesClinicos = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_BuscarAntClin_net")
        conec.CrearParametro("NoPac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarAntecedentesClinicos = New CLS_AntecedentesClinicos(reader("FactRH"), reader("FactDU"), reader("Coombs"), reader("GSang"), reader("Alerg"), reader("Observacion"),
                                                                          reader("Diabetico"), reader("Hipertenso"), reader("Esquizofrenico"), reader("HIV"), reader("Anticoagulante"),
                                                                          reader("Fiebre"), reader("Epileptico"), reader("Embarazada"), reader("Identifica"), reader("Peso"), reader("Altura"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function


    Public Sub ActualizarPesoAlturaClinicos(numPaciente, _peso, _altura, _cardiopatia, _onco, _dm2)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_UpdateAntClinicPesoAltura_net")
        conec.CrearParametro("NoPac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("PAC_ANT_Peso", _peso, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("PAC_ANT_Altura", _altura, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("PAC_ANT_Cardiopatia", _cardiopatia, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("PAC_ANT_OncoAdulto", _onco, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("PAC_ANT_DM2", _dm2, SqlDbType.VarChar, 1, ParameterDirection.Input)

        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function ActualizarAntecedentesClinicos(numPaciente As Integer, antClinicos As CLS_AntecedentesClinicos) As Boolean
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_ActualizarAntecedentesClinicos_net")
        conec.CrearParametro("NoPac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("GSang", antClinicos.obtGSang, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("FactRH", antClinicos.obtFactRH, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("FactDU", antClinicos.obtFactDU, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Coombs", antClinicos.obtCoombs, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Alerg", antClinicos.obtAlerg, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Observacion", antClinicos.obtObservacion, SqlDbType.VarChar, 30, ParameterDirection.Input)
        conec.CrearParametro("HIV", antClinicos.obtHIV, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Embarazada", antClinicos.obtEmbarazada, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Diabetico", antClinicos.obtDiabetico, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Hipertenso", antClinicos.obtHipertenso, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Epileptico", antClinicos.obtEpileptico, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Esquizofrenico", antClinicos.obtEsquizofrenico, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Fiebre", antClinicos.obtFiebre, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Anticoagulante", antClinicos.obtAnticoagulante, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("Identifica", antClinicos.obtIdentifica, SqlDbType.VarChar, 30, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
            Return True
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    '************* Reportes

    Public Sub ReporteGecaExcel(fechaIni As String, fechaFin As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_DauPorPatologia")
        comando.CommandTimeout = 5000
        conec.CrearParametro("FechaI", fechaIni, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("FechaF", fechaFin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Exportar_ADO_Excel(reader, "ATENCION GECA")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteInsumosDauExcel(fechaIni As String, fechaFin As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_InsumosDau")
        comando.CommandTimeout = 5000
        conec.CrearParametro("fechaIn", fechaIni, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("fechaFin", fechaFin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Exportar_ADO_Excel(reader, "INSUMOS ATENCION URGENCIA")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteAccEscolarExcel(mes As Integer, anio As String, periodo As String, tipo As String, titulo As String)
        Dim titulo2 As String = "INFORME DE ACCIDENTES ESCOLARES: " + titulo
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_AccE_net")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Anho", anio, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Dim colBorrar As String = "N:O"
            If tipo = "05" Then
                crearExcelAccEscolarAll(reader, titulo2, periodo, colBorrar, tipo)
            Else
                crearExcelAcc(reader, titulo2, periodo, colBorrar, tipo)
            End If
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteAccTrabajoExcel(mes As Integer, anio As String, periodo As String, tipo As String, titulo As String)
        Dim titulo2 As String = "INFORME DE ACCIDENTES DEL TRABAJO: " + titulo
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_AccT_net")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Anho", anio, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Dim colBorrar As String = "Q:R"
            crearExcelAccTrabajo(reader, titulo2, periodo, colBorrar, tipo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteCategorizacionExcel(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ImprimeCategorizacion")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelCateg(reader, "Categorización", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteInsumosDau(periodo As String, fini As Date)
        Dim _inicio As String = fini.Day & "-" & fini.Month & "-" & fini.Year
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_InsumosDauDiario")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@fecha", _inicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        ' conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcel(reader, "Insumos ", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReportePrestacionRegDau(periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_PrestacionesRealizadas")
        comando.CommandTimeout = 5000
        ' conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        ' conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcel(reader, "Prestaciones Registradas", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteCategorizacionPediatricaExcel(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ImprimeCategorizacionPediatria")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelCateg(reader, "Categorización", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteTiemposCategExcel(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_TiemposCategorizacion")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelTiempoCateg(reader, "Tiempos Categorización", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteTiemposCategPediatricaExcel(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_TiemposCategorizacionPediatrica")
        comando.CommandTimeout = 5000
        conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelTiempoCateg(reader, "Tiempos Categorización", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteREMExcel(mes As String, anio As String, periodo As String, tipoProc As String)
        Dim titulo As String = String.Empty

        conec.Conectar_Sin_Datos()
        Select Case tipoProc
            Case "01"
                titulo = "REM 08B ATENCION SALUD DE URGENCIA"
                comando = conec.CrearComando("URG_ImprimeREM08B")
            Case "02"
                titulo = "REM 08B ATENCION SALUD DE URGENCIA HOSPITALIZADOS"
                comando = conec.CrearComando("URG_ImprimeREM08B_HOSPITALIZADOS")
            Case "03"
                titulo = "REM 08A ATENCION SALUD DE URGENCIA"
                comando = conec.CrearComando("URG_AtencionesREM08Excel")
        End Select
        comando.CommandTimeout = 5000
        conec.CrearParametro("Ano", anio, SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("Mes", mes, SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcel(reader, titulo, periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteIngresoMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_Consulta_Maternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelIngresoMaternal(reader, "Atención Urgencia Maternidad", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteDiu(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetDiu")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelDiu(reader, "Procedimiento de Extracción de DIU", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '************* Proceso para generar planilla excel con datos obtenidos desde BD SQL Server
    Private Sub Exportar_ADO_Excel(rec As SqlClient.SqlDataReader, var_Nombre As String)

        Dim Excel As Object
        Dim Libro As Object
        Dim Hoja As Object

        If rec.HasRows = True Then
            Excel = CreateObject("Excel.Application")
            Libro = Excel.Workbooks.Add
            Excel.Visible = True : Excel.UserControl = True
            Excel.Cells(1, 3).Formula = var_Nombre
            Excel.Cells(1, 3).Font.Size = 13
            Excel.Cells(1, 3).Font.Bold = True

            Hoja = Libro.Worksheets(1)

            Dim i As Integer = 1
            Dim j As Integer = 0
            Dim cantidadColumnas As Integer = rec.FieldCount()

            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        Hoja.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        Excel.Cells(i + 1, j + 1).Font.Size = 11
                        Excel.Cells(i + 1, j + 1).Font.Bold = True
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                Next
                i = i + 1
            End While
        Else
            MsgBox("NO Existen Datos Para Exportar", MsgBoxStyle.Critical, "SISTEMA DE URGENCIA")
            Exit Sub
        End If
    End Sub

    Sub crearExcel(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        'Dim Maxcol As Integer
        'Dim objXL As Excel.Application
        'Dim objWkb As Excel.Workbook
        'Dim objSht As Excel.Worksheet



        'titulo = titulo & " " & periodo

        'Maxcol = rec.FieldCount
        'Dim i As Integer
        'If rec.HasRows = True Then
        '    objXL = New Excel.Application
        '    objXL.Visible = True
        '    objWkb = objXL.Workbooks.Add
        '    objXL.Cells(1, 3).Formula = titulo
        '    objXL.Cells(1, 3).Font.Size = 13
        '    objXL.Cells(1, 3).Font.Bold = True

        '    objSht = objWkb.Worksheets(1)

        '    i = 1
        '    While rec.Read()
        '        If i = 1 Then
        '            For j = 0 To rec.FieldCount() - 1
        '                objSht.Cells(i + 1, j + 1).Value = rec.GetName(j)
        '                objSht.Cells(i + 1, j + 1).Font.Bold = True
        '                objSht.Cells(i + 1, j + 1).Interior.ColorIndex = 6
        '                objSht.Cells(i + 1, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
        '                objSht.Cells(i + 1, j + 1).Borders.color = Color.Black

        '            Next
        '            i = i + 1
        '        End If
        '        For j = 0 To rec.FieldCount() - 1
        '            objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
        '        Next
        '        i = i + 1
        '    End While

        '    objXL.Columns(18).Select()
        '    objXL.Selection.NumberFormat = "0"

        '    objXL.Columns("A:Z").EntireColumn.AutoFit()
        '    objXL.Range("A2:Z2").Select()

        '    With objXL.Selection
        '        .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
        '        .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
        '        .WrapText = False
        '        .Orientation = 0
        '        .AddIndent = False
        '        .IndentLevel = 0
        '        .ShrinkToFit = False
        '        '.ReadingOrder = xlContext
        '        .MergeCells = False

        '    End With
        'Else
        '    MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        'End If


        titulo = titulo & " " & periodo
        Dim Excel As Object
        Dim Libro As Object
        Dim Hoja As Object

        If rec.HasRows = True Then
            Excel = CreateObject("Excel.Application")
            Libro = Excel.Workbooks.Add
            Excel.Visible = True : Excel.UserControl = True
            Excel.Cells(1, 3).Formula = titulo
            Excel.Cells(1, 3).Font.Size = 13
            Excel.Cells(1, 3).Font.Bold = True

            Hoja = Libro.Worksheets(1)

            Dim i As Integer = 1
            Dim j As Integer = 0
            Dim cantidadColumnas As Integer = rec.FieldCount()

            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        Hoja.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        Excel.Cells(i + 1, j + 1).Font.Size = 11
                        Excel.Cells(i + 1, j + 1).Font.Bold = True
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                Next
                i = i + 1
            End While
        Else
            MsgBox("NO Existen Datos Para Exportar", MsgBoxStyle.Critical, "SISTEMA DE URGENCIA")
            Exit Sub
        End If



    End Sub
    Public Sub levantarReporteDiagnostico(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)


        titulo = titulo & " " & periodo
        Dim Excel As Object
        Dim Libro As Object
        Dim Hoja As Object

        If rec.HasRows = True Then
            Excel = CreateObject("Excel.Application")
            Libro = Excel.Workbooks.Add
            Excel.Visible = True : Excel.UserControl = True
            Excel.Cells(1, 3).Formula = titulo
            Excel.Cells(1, 3).Font.Size = 13
            Excel.Cells(1, 3).Font.Bold = True

            Hoja = Libro.Worksheets(1)

            Dim i As Integer = 1
            Dim j As Integer = 0
            Dim cantidadColumnas As Integer = rec.FieldCount()

            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1

                        Hoja.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        Excel.Cells(i + 1, j + 1).Font.Size = 11
                        Excel.Cells(i + 1, j + 1).Font.Bold = True

                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1

                    If Trim(rec.GetName(j)) = "FechaLlegada" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    ElseIf Trim(rec.GetName(j)) = "FechaAdmisión" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    ElseIf Trim(rec.GetName(j)) = "FechaCategorización" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    ElseIf Trim(rec.GetName(j)) = "FechaIngresoBox" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    ElseIf Trim(rec.GetName(j)) = "FechaAtencionMedico" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    ElseIf Trim(rec.GetName(j)) = "FechaEgresoUE" Then
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                        Hoja.Cells(i + 1, j + 1).NumberFormat = "dd/mm/yyyy"
                    Else
                        Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                    End If
                    'Hoja.Cells(i + 1, j + 1).Value = rec.Item(j)
                Next
                i = i + 1
            End While
        Else
            MsgBox("NO Existen Datos Para Exportar", MsgBoxStyle.Critical, "SISTEMA DE URGENCIA")
            Exit Sub
        End If



    End Sub
    Sub crearExcelIngresoMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B2:Y2").Merge()
            objXL.Range("B2:Y2").Value = "CONSULTA MATRONA"
            objXL.Range("B2:Y2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B2:Y2").Font.Bold = True
            objXL.Range("B2:Y2").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B2:Y2").Borders.Color = Color.Black

            objXL.Range("B3:G3").Merge()
            objXL.Range("B3:G3").Value = "CONSULTA POR BENEFICIO"
            objXL.Range("B3:G3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:G3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:G3").Borders.Color = Color.Black

            objXL.Range("H3:X3").Merge()
            objXL.Range("H3:X3").Value = "CONSULTA POR EDAD"
            objXL.Range("H3:X3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("H3:X3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("H3:X3").Borders.Color = Color.Black


            '--------------------------------------------------->
            objXL.Range("Z2:AW2").Merge()
            objXL.Range("Z2:AW2").Value = "CONSULTA MÉDICA"
            objXL.Range("Z2:AW2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("Z2:AW2").Font.Bold = True
            objXL.Range("Z2:AW2").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("Z2:AW2").Borders.Color = Color.Black

            objXL.Range("Z3:AE3").Merge()
            objXL.Range("Z3:AE3").Value = "CONSULTA POR BENEFICIO"
            objXL.Range("Z3:AE3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("Z3:AE3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("Z3:AE3").Borders.Color = Color.Black

            objXL.Range("AF3:AV3").Merge()
            objXL.Range("AF3:AV3").Value = "CONSULTA POR EDAD"
            objXL.Range("AF3:AV3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("AF3:AV3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("AF3:AV3").Borders.Color = Color.Black

            '--------------------------------------------------->
            objXL.Range("AX2:BD2").Merge()
            objXL.Range("AX2:BD2").Value = "INGRESOS HOSPITALIZADOS"
            objXL.Range("AX2:BD2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("AX2:BD2").Font.Bold = True
            objXL.Range("AX2:BD2").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("AX2:BD2").Borders.Color = Color.Black

            objXL.Range("AX3:BD3").Merge()
            objXL.Range("AX3:BD3").Value = ""
            objXL.Range("AX3:BD3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("AX3:BD3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("AX3:BD3").Borders.Color = Color.Black



            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next


            'objXL.Columns("A:Z").EntireColumn.AutoFit()
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
            'With objXL.Selection
            '.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            '.VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
            '.WrapText = False
            '.Orientation = 0
            '.AddIndent = False
            '.IndentLevel = 0
            '.ShrinkToFit = False
            '.ReadingOrder = xlContext
            '.MergeCells = False

            'End With
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub

    Sub crearExcelDiu(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:F3").Merge()
            objXL.Range("B3:F3").Value = "Beneficiaria"
            objXL.Range("B3:F3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:F3").Font.Bold = True
            objXL.Range("B3:F3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:F3").Borders.Color = Color.Black

            objXL.Range("D3:F3").Merge()
            objXL.Range("D3:F3").Value = "No Beneficiaria"
            objXL.Range("D3:F3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("D3:F3").Font.Bold = True
            objXL.Range("D3:F3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("D3:3").Borders.Color = Color.Black

            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(5, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next


            'objXL.Columns("A:Z").EntireColumn.AutoFit()
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
            'With objXL.Selection
            '.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            '.VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
            '.WrapText = False
            '.Orientation = 0
            '.AddIndent = False
            '.IndentLevel = 0
            '.ShrinkToFit = False
            '.ReadingOrder = xlContext
            '.MergeCells = False

            'End With
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelInterconsultaMatronas(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:F3").Merge()
            objXL.Range("B3:F3").Value = "Establecimientos"
            objXL.Range("B3:F3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:F3").Font.Bold = True
            objXL.Range("B3:F3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:F3").Borders.Color = Color.Black


            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next

            objXL.Range("A2:Z2").Select()
            objXL.Visible = True

        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelDerivadorMatronas(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:F3").Merge()
            objXL.Range("B3:F3").Value = "Establecimientos"
            objXL.Range("B3:F3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:F3").Font.Bold = True
            objXL.Range("B3:F3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:F3").Borders.Color = Color.Black


            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next

            objXL.Range("A2:Z2").Select()
            objXL.Visible = True

        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelAcc(rec As SqlClient.SqlDataReader, titulo As String, periodo As String, colBorrar As String, tipo As String)

        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet
        Dim maxcol As Integer
        Dim Total As Double
        Dim SumaTotal As Double
        Dim suma As Double

        suma = 0
        maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objXL.Cells(2, 1).Formula = "Hospital Regional de Antofagasta"
            objXL.Cells(2, 1).Font.Size = 12
            objXL.Cells(2, 1).Font.Bold = True

            objXL.Cells(3, 1).Formula = periodo
            objXL.Cells(3, 1).Font.Size = 11
            objXL.Cells(3, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)
            i = 3
            While rec.Read()
                If tipo <> "03" Then
                    Total = rec("Total")
                    SumaTotal = rec("SumTotal")
                End If
                If i = 3 Then
                    For j = 0 To rec.FieldCount() - 3
                        objSht.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 1, j + 1).Font.Bold = True
                        objSht.Cells(i + 1, j + 1).Interior.ColorIndex = 37
                        objSht.Cells(i + 1, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 1, j + 1).Borders.color = Color.Black
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 3
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                    If rec.GetName(j) = "Total$" Then
                        suma = suma + rec.Item(j)
                    End If
                Next
                i = i + 1
            End While

            objSht.Cells(i + 2, 1).Value = "No. Total de Folios:"
            objSht.Cells(i + 2, 1).Font.Bold = True
            objSht.Cells(i + 2, 2).Value = i - 4
            objSht.Cells(i + 2, 2).Font.Bold = True

            objSht.Cells(i + 2, maxcol - 3).Value = "TOTAL:"
            objSht.Cells(i + 2, maxcol - 3).Font.Bold = True
            objSht.Cells(i + 2, maxcol - 2).Value = suma
            objSht.Cells(i + 2, maxcol - 2).Font.Bold = True

            objXL.Columns(colBorrar).EntireColumn.Delete()

            objXL.Columns("C:J").EntireColumn.AutoFit()
            objXL.Range("A4:Z4").Select()
            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = False
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .MergeCells = False
            End With
        Else
            MsgBox("No Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelAccEscolarAll(rec As SqlClient.SqlDataReader, titulo As String, periodo As String, colBorrar As String, tipo As String)

        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet
        Dim maxcol As Integer
        Dim suma As Double

        suma = 0
        maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objXL.Cells(2, 1).Formula = "Hospital Regional de Antofagasta"
            objXL.Cells(2, 1).Font.Size = 12
            objXL.Cells(2, 1).Font.Bold = True

            objXL.Cells(3, 1).Formula = periodo
            objXL.Cells(3, 1).Font.Size = 11
            objXL.Cells(3, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)
            i = 3
            While rec.Read()
                If i = 3 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 1, j + 1).Font.Bold = True
                        objSht.Cells(i + 1, j + 1).Interior.ColorIndex = 37
                        objSht.Cells(i + 1, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 1, j + 1).Borders.color = Color.Black
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                    If rec.GetName(j) = "Total$" Then
                        suma = suma + rec.Item(j)
                    End If
                Next
                i = i + 1
            End While

            objSht.Cells(i + 2, 1).Value = "No. Total de Folios:"
            objSht.Cells(i + 2, 1).Font.Bold = True
            objSht.Cells(i + 2, 2).Value = i - 4
            objSht.Cells(i + 2, 2).Font.Bold = True

            objSht.Cells(i + 2, maxcol - 1).Value = "TOTAL:"
            objSht.Cells(i + 2, maxcol - 1).Font.Bold = True
            objSht.Cells(i + 2, maxcol).Value = suma
            objSht.Cells(i + 2, maxcol).Font.Bold = True

            objXL.Columns(colBorrar).EntireColumn.Delete()

            objXL.Columns("C:J").EntireColumn.AutoFit()
            objXL.Range("A4:Z4").Select()
            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = False
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .MergeCells = False
            End With
        Else
            MsgBox("No Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelAccTrabajo(rec As SqlClient.SqlDataReader, titulo As String, periodo As String, colBorrar As String, tipo As String)

        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet
        Dim maxcol As Integer
        Dim suma As Double

        suma = 0
        maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objXL.Cells(2, 1).Formula = "Hospital Regional de Antofagasta"
            objXL.Cells(2, 1).Font.Size = 12
            objXL.Cells(2, 1).Font.Bold = True

            objXL.Cells(3, 1).Formula = periodo
            objXL.Cells(3, 1).Font.Size = 11
            objXL.Cells(3, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)
            i = 3
            While rec.Read()
                If i = 3 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 1, j + 1).Font.Bold = True
                        objSht.Cells(i + 1, j + 1).Interior.ColorIndex = 37
                        objSht.Cells(i + 1, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 1, j + 1).Borders.color = Color.Black
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                    If rec.GetName(j) = "Monto" Then
                        suma = suma + rec.Item(j)
                    End If
                Next
                i = i + 1
            End While

            objSht.Cells(i + 2, 1).Value = "No. Total de Folios:"
            objSht.Cells(i + 2, 1).Font.Bold = True
            objSht.Cells(i + 2, 2).Value = i - 4
            objSht.Cells(i + 2, 2).Font.Bold = True

            Select Case tipo
                Case "04", "02"
                    objSht.Cells(i + 2, maxcol - 1).Value = "TOTAL:"
                    objSht.Cells(i + 2, maxcol - 1).Font.Bold = True
                    objSht.Cells(i + 2, maxcol).Value = suma
                    objSht.Cells(i + 2, maxcol).Font.Bold = True
                Case "05"
                    objSht.Cells(i + 2, maxcol - 2).Value = "TOTAL:"
                    objSht.Cells(i + 2, maxcol - 2).Font.Bold = True
                    objSht.Cells(i + 2, maxcol - 1).Value = suma
                    objSht.Cells(i + 2, maxcol - 1).Font.Bold = True
            End Select

            objXL.Columns(colBorrar).EntireColumn.Delete()

            objXL.Columns("C:J").EntireColumn.AutoFit()
            objXL.Range("A4:Z4").Select()
            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = False
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .MergeCells = False
            End With
        Else
            MsgBox("No Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelCateg(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 1).Formula = titulo
            objXL.Cells(1, 1).Font.Size = 13
            objXL.Cells(1, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            objSht.Cells(2, 1).Value = "Fecha"
            objSht.Cells(2, 2).Value = "Categorizados Atendidos"
            objXL.Range("B2:G2").Merge()
            objSht.Cells(2, 8).Value = "Atend. Sin Cat."
            objSht.Cells(2, 9).Value = "Cat. Atend. Sin Hora Registro"
            objXL.Range("I2:N2").Merge()
            objSht.Cells(2, 15).Value = "Pertinen"
            objXL.Range("O2:P2").Merge()
            objSht.Cells(2, 17).Value = "No Pert."
            objXL.Range("Q2:R2").Merge()
            objSht.Cells(2, 19).Value = "No/Regist."
            objXL.Range("S2:T2").Merge()
            objSht.Cells(2, 21).Value = "Folios categorizados NEA"
            objXL.Range("U2:Z2").Merge()

            objSht.Cells(2, 27).Value = "NEA Sin Cat."

            objSht.Cells(3, 2).Value = " C1 "
            objSht.Cells(3, 3).Value = " C2 "
            objSht.Cells(3, 4).Value = " C3 "
            objSht.Cells(3, 5).Value = " C4 "
            objSht.Cells(3, 6).Value = " C5 "
            objSht.Cells(3, 7).Value = "TOTAL"
            objXL.Range("H2:H3").Merge()
            objSht.Cells(3, 9).Value = " C1 "
            objSht.Cells(3, 10).Value = " C2 "
            objSht.Cells(3, 11).Value = " C3 "
            objSht.Cells(3, 12).Value = " C4 "
            objSht.Cells(3, 13).Value = " C5 "
            objSht.Cells(3, 14).Value = "TOTAL"
            objSht.Cells(3, 15).Value = "  C4  "
            objSht.Cells(3, 16).Value = "  C5  "
            objSht.Cells(3, 17).Value = "  C4  "
            objSht.Cells(3, 18).Value = "  C5  "
            objSht.Cells(3, 19).Value = "  C4  "
            objSht.Cells(3, 20).Value = "  C5  "
            objSht.Cells(3, 21).Value = " C1 "
            objSht.Cells(3, 22).Value = " C2 "
            objSht.Cells(3, 23).Value = " C3 "
            objSht.Cells(3, 24).Value = " C4 "
            objSht.Cells(3, 25).Value = " C5 "
            objSht.Cells(3, 26).Value = "TOTAL"
            objXL.Range("AA2:AA3").Merge()

            i = 3
            While rec.Read()
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                Next
                i = i + 1
            End While

            objXL.Range("A2:AA3").Select()

            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = True
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .Font.Bold = True
                .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                .Borders.color = Color.Black
                .Columns.AutoFit()
            End With

            objSht.Cells(39, 1).Value = "CATEGORIAS"
            objSht.Cells(39, 2).Value = "C1"
            objSht.Cells(40, 1).Value = "PAC. ATEN. CATEG."
            objXL.Range("B40").Formula = "=SUM(B4:B34)"
            objSht.Cells(39, 3).Value = "C2"
            objXL.Range("C40").Formula = "=SUM(C4:C34)"
            objSht.Cells(39, 4).Value = "C3"
            objXL.Range("D40").Formula = "=SUM(D4:D34)"
            objSht.Cells(39, 5).Value = "C4"
            objXL.Range("E40").Formula = "=SUM(E4:E34)"
            objSht.Cells(39, 6).Value = "C5"
            objXL.Range("F40").Formula = "=SUM(F4:F34)"
            objSht.Cells(39, 7).Value = "TOTAL"
            objXL.Range("G40").Formula = "=SUM(B40:F40)"
            objSht.Cells(41, 1).Value = "PORCENTAJE"
            objSht.Cells(42, 1).Value = "PAC. ATEN. NO CATEG."
            objXL.Range("G42").Formula = "=SUM(H4:H34)"
            objSht.Cells(43, 1).Value = "PAC. CATEG. QUE NO ESPERAN ATEN."
            objXL.Range("B43").Formula = "=SUM(U4:U34)"
            objXL.Range("C43").Formula = "=SUM(V4:V34)"
            objXL.Range("D43").Formula = "=SUM(W4:W34)"
            objXL.Range("E43").Formula = "=SUM(X4:X34)"
            objXL.Range("F43").Formula = "=SUM(Y4:Y34)"
            objXL.Range("G43").Formula = "=SUM(B43:F43)"
            objSht.Cells(44, 1).Value = "PORCENTAJE"
            objXL.Range("B41").Formula = "=(B40/G40)*100"
            objXL.Range("C41").Formula = "=(C40/G40)*100"
            objXL.Range("D41").Formula = "=(D40/G40)*100"
            objXL.Range("E41").Formula = "=(E40/G40)*100"
            objXL.Range("F41").Formula = "=(F40/G40)*100"
            objXL.Range("B44").Formula = "=(B43/G43)*100"
            objXL.Range("C44").Formula = "=(C43/G43)*100"
            objXL.Range("D44").Formula = "=(D43/G43)*100"
            objXL.Range("E44").Formula = "=(E43/G43)*100"
            objXL.Range("F44").Formula = "=(F43/G43)*100"

            objXL.Range("A39:G44").Select()

            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                .Borders.color = Color.Black
                .Columns.AutoFit()
            End With
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")
        End If
    End Sub

    Private Sub crearExcelTiempoCateg(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 1).Formula = titulo
            objXL.Cells(1, 1).Font.Size = 13
            objXL.Cells(1, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            objSht.Cells(2, 1).Value = "Fecha"
            objXL.Range("A2:A3").Merge()
            objSht.Cells(2, 2).Value = "Tiempo Espera en Minutos"
            objXL.Range("B2:G2").Merge()
            objSht.Cells(2, 8).Value = "Atención"
            objXL.Range("H2:I2").Merge()
            objSht.Cells(2, 11).Value = "Rangos Tiempo Categorizados"
            objXL.Range("K2:T3").Merge()

            objSht.Cells(3, 2).Value = "Categorizados Atendidos"
            objXL.Range("B3:G3").Merge()
            objSht.Cells(3, 8).Value = "Menos 5"
            objSht.Cells(3, 9).Value = "Menos 30"


            objSht.Cells(4, 2).Value = "  C1  "
            objSht.Cells(4, 3).Value = "  C2  "
            objSht.Cells(4, 4).Value = "  C3  "
            objSht.Cells(4, 5).Value = "  C4  "
            objSht.Cells(4, 6).Value = "  C5  "
            objSht.Cells(4, 7).Value = "TOTAL"
            'bjXL.Range("H2:H3").Merge
            objSht.Cells(4, 8).Value = "  C1  "
            objSht.Cells(4, 9).Value = "  C2  "
            objXL.Range("J2:J3").Merge()
            objSht.Cells(4, 10).Value = "HGT"
            objSht.Cells(4, 11).Value = " C1 "
            objXL.Range("K4:L4").Merge()
            objSht.Cells(4, 13).Value = " C2 "
            objXL.Range("M4:N4").Merge()
            objSht.Cells(4, 15).Value = " C3 "
            objXL.Range("O4:P4").Merge()
            objSht.Cells(4, 17).Value = " C4 "
            objXL.Range("Q4:R4").Merge()
            objSht.Cells(4, 19).Value = " C5 "
            objXL.Range("S4:T4").Merge()

            'objXL.Range("AA2:AA3").Merge
            i = 4
            While rec.Read()
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                Next
                i = i + 1
            End While

            objXL.Range("A2:O4").Select()

            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = True
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .Font.Bold = True
                .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                .Borders.color = Color.Black
                .Columns.AutoFit()
            End With

        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")
        End If
    End Sub

    Public Sub reporteC1C2(inicio As Date, fin As Date, procedimiento As String)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("URG_GetC1C2ForDateGlobal")
        comando = conec.CrearComando(procedimiento)
        comando.CommandTimeout = 5000
        'Dim _inicio As String = inicio.Month & "-" & inicio.Day & "-" & inicio.Year
        'Dim _fin As String = fin.Month & "-" & fin.Day & "-" & fin.Year
        Dim _inicio As String = inicio.Day & "-" & inicio.Month & "-" & inicio.Year
        Dim _fin As String = fin.Day & "-" & fin.Month & "-" & fin.Year
        conec.CrearParametro("@inicio", _inicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@fin", _fin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            'crearExcel(reader, "C1 a C5", _inicio & " a " & _fin)
            levantarReporteDiagnostico(reader, "C1 a C5", _inicio & " a " & _fin)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub reporteTotalDAU(inicio As Date, fin As Date, procedimiento As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(procedimiento)
        comando.CommandTimeout = 5000
        Dim _inicio As String = inicio.Day & "-" & inicio.Month & "-" & inicio.Year
        Dim _fin As String = fin.Day & "-" & fin.Month & "-" & fin.Year
        conec.CrearParametro("@inicio", _inicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@fin", _fin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            levantarReporteDiagnostico(reader, "DAU EMITIDOS", _inicio & " a " & _fin)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub reporteFallecidos(inicio As Date, fin As Date, procedimiento As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(procedimiento)
        comando.CommandTimeout = 5000
        Dim _inicio As String = inicio.Day & "-" & inicio.Month & "-" & inicio.Year
        Dim _fin As String = fin.Day & "-" & fin.Month & "-" & fin.Year
        conec.CrearParametro("@inicio", _inicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@fin", _fin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            levantarReporteDiagnostico(reader, "Fallecidos en Unidad de Emergencia", _inicio & " a " & _fin)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub reporteGestion(inicio As Date, fin As Date, procedimiento As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando(procedimiento)
        comando.CommandTimeout = 5000
        Dim _inicio As String = inicio.Day & "-" & inicio.Month & "-" & inicio.Year
        Dim _fin As String = fin.Day & "-" & fin.Month & "-" & fin.Year
        conec.CrearParametro("@inicio", _inicio, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@fin", _fin, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcel(reader, "Reporte Compromiso de Gestión", _inicio & " a " & _fin)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteInterconsultaMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetInterConsultaMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelInterconsultaMatronas(reader, "Interconsultas Box Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteDerivadorMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetDerivacionHospMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelDerivadorMatronas(reader, "Derivación de Hospital tipo IV", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteExamenesMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetExamenesMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelExamenesMaternal(reader, "Exámenes Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteTratamientosMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetTratamientoMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelTratamientosMaternal(reader, "Tratamientos Realizador Box Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteEstadisticasDiarias(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ImprimeEstadisticaDiaria")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@Ano", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@Mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelEstadisticaUE(reader, "Estadistica Diaria Unidad de Emergencia", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Sub ReporteDiagnosticosMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetDiagnosticosMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelDiagnosticosMaternal(reader, "Tratamientos Realizador Box Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteProcedimientoMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_GetProcedimientoMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelProcedimientoMaternal(reader, "Tratamientos Realizador Box Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteMedLegalMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_MedLegalMaternal")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelMedicoLegMaternal(reader, "Médico Legal - Maternal", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReportePostinorMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_Postinor")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelPostinor(reader, "Postinor", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ReporteMedicoEcoMaternal(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("RPT_MedicoEco")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            crearExcelPostinor(reader, "Médico Ecografías", periodo)
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub ReporteResumenUrgencia(mes As Integer, anio As String, periodo As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ReporteResumenUrgencia")
        comando.CommandTimeout = 5000
        conec.CrearParametro("@anio", anio, SqlDbType.Int, 4, ParameterDirection.Input)
        conec.CrearParametro("@mes", mes, SqlDbType.Int, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Call crearExcelForResumenUrg(reader, "RESUMEN DE ATENCIONES DE URGENCIA" & " (" & periodo & ")")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Sub crearExcelForResumenUrg(rec As SqlClient.SqlDataReader, titulo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1

            objXL.Range("B1:M1").Merge()
            objXL.Range("B1:M1").Value = titulo
            objXL.Range("B1:M1").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B1:M1").Font.Bold = True

            objXL.Range("B2:I2").Merge()
            objXL.Range("B2:I2").Value = "ADMISION DE URGENCIA"
            objXL.Range("B2:I2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B2:I2").Font.Bold = True
            objXL.Range("B2:I2").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B2:I2").Interior.ColorIndex = 6

            objXL.Range("J2:M2").Merge()
            objXL.Range("J2:M2").Value = "DIGITACION DE URGENCIA"
            objXL.Range("J2:M2").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("J2:M2").Font.Bold = True
            objXL.Range("J2:M2").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("J2:M2").Interior.ColorIndex = 6

            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(3, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 2, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 2, j + 1).Font.Bold = True
                        objSht.Cells(i + 2, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 2, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 2, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 2, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 2, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 2, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 2, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If


    End Sub

    Sub crearExcelExamenesMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:C3").Merge()
            objXL.Range("B3:C3").Value = "Exámenes"
            objXL.Range("B3:C3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:C3").Font.Bold = True
            objXL.Range("B3:C3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:C3").Borders.Color = Color.Black

            objXL.Range("D3:E3").Merge()
            objXL.Range("D3:E3").Value = "Ecografías"
            objXL.Range("D3:E3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("D3:E3").Font.Bold = True
            objXL.Range("D3:E3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("D3:E3").Borders.Color = Color.Black

            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub

    Sub crearExcelDiagnosticosMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:C3").Merge()
            objXL.Range("B3:C3").Value = "Pre Eclampsia"
            objXL.Range("B3:C3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:C3").Font.Bold = True
            objXL.Range("B3:C3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:C3").Borders.Color = Color.Black

            objXL.Range("D3:E3").Merge()
            objXL.Range("D3:E3").Value = "Eclampsia"
            objXL.Range("D3:E3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("D3:E3").Font.Bold = True
            objXL.Range("D3:E3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("D3:E3").Borders.Color = Color.Black

            objXL.Range("F3:G3").Merge()
            objXL.Range("F3:G3").Value = "Trabajo Parto Prematuro"
            objXL.Range("F3:G3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("F3:G3").Font.Bold = True
            objXL.Range("F3:G3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("F3:G3").Borders.Color = Color.Black

            objXL.Range("H3:I3").Merge()
            objXL.Range("H3:I3").Value = "Hemorragia I Trim"
            objXL.Range("H3:I3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("H3:I3").Font.Bold = True
            objXL.Range("H3:I3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("H3:I3").Borders.Color = Color.Black

            objXL.Range("J3:K3").Merge()
            objXL.Range("J3:K3").Value = "Hemorragia II Trim"
            objXL.Range("J3:K3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("J3:K3").Font.Bold = True
            objXL.Range("J3:K3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("J3:K3").Borders.Color = Color.Black


            objXL.Range("L3:M3").Merge()
            objXL.Range("L3:M3").Value = "Hemorragia II Trim"
            objXL.Range("L3:M3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("L3:M3").Font.Bold = True
            objXL.Range("L3:M3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("L3:M3").Borders.Color = Color.Black

            objXL.Range("N3:O3").Merge()
            objXL.Range("N3:O3").Value = "RCIU"
            objXL.Range("N3:O3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("N3:O3").Font.Bold = True
            objXL.Range("N3:O3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("N3:O3").Borders.Color = Color.Black

            objXL.Range("P3:Q3").Merge()
            objXL.Range("P3:Q3").Value = "Sifilis"
            objXL.Range("P3:Q3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("P3:Q3").Font.Bold = True
            objXL.Range("P3:Q3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("P3:Q3").Borders.Color = Color.Black

            objXL.Range("R3:S3").Merge()
            objXL.Range("R3:S3").Value = "Emb c/ VIH"
            objXL.Range("R3:S3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("R3:S3").Font.Bold = True
            objXL.Range("R3:S3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("R3:S3").Borders.Color = Color.Black

            objXL.Range("T3:U3").Merge()
            objXL.Range("T3:U3").Value = "Diabetes"
            objXL.Range("T3:U3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("T3:U3").Font.Bold = True
            objXL.Range("T3:U3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("T3:U3").Borders.Color = Color.Black

            objXL.Range("V3:W3").Merge()
            objXL.Range("V3:W3").Value = "Cesarea Ant"
            objXL.Range("V3:W3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("V3:W3").Font.Bold = True
            objXL.Range("V3:W3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("V3:W3").Borders.Color = Color.Black

            objXL.Range("X3:Y3").Merge()
            objXL.Range("X3:Y3").Value = "Insercion y/o Extracción DIU"
            objXL.Range("X3:Y3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("X3:Y3").Font.Bold = True
            objXL.Range("X3:Y3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("X3:Y3").Borders.Color = Color.Black

            objXL.Range("Z3:AA3").Merge()
            objXL.Range("Z3:AA3").Value = "Flebo"
            objXL.Range("Z3:AA3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("Z3:AA3").Font.Bold = True
            objXL.Range("Z3:AA3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("Z3:AA3").Borders.Color = Color.Black

            objXL.Range("AB3:AC3").Merge()
            objXL.Range("AB3:AC3").Value = "Total Diagnosticos Box Maternal"
            objXL.Range("AB3:AC3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("AB3:AC3").Font.Bold = True
            objXL.Range("AB3:AC3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("AB3:AC3").Borders.Color = Color.Black


            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelProcedimientoMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:C3").Merge()
            objXL.Range("B3:C3").Value = "SED. ORINA"
            objXL.Range("B3:C3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:C3").Font.Bold = True
            objXL.Range("B3:C3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:C3").Borders.Color = Color.Black

            objXL.Range("D3:E3").Merge()
            objXL.Range("D3:E3").Value = "EXS. SANGRE"
            objXL.Range("D3:E3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("D3:E3").Font.Bold = True
            objXL.Range("D3:E3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("D3:E3").Borders.Color = Color.Black

            objXL.Range("F3:G3").Merge()
            objXL.Range("F3:G3").Value = "Total Procedimientos Box Maternal"
            objXL.Range("F3:G3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("F3:G3").Font.Bold = True
            objXL.Range("F3:G3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("F3:G3").Borders.Color = Color.Black


            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelTratamientosMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:C3").Merge()
            objXL.Range("B3:C3").Value = "Branula"
            objXL.Range("B3:C3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:C3").Font.Bold = True
            objXL.Range("B3:C3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:C3").Borders.Color = Color.Black

            objXL.Range("D3:E3").Merge()
            objXL.Range("D3:E3").Value = "Curación Ambulatoria"
            objXL.Range("D3:E3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("D3:E3").Font.Bold = True
            objXL.Range("D3:E3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("D3:E3").Borders.Color = Color.Black

            objXL.Range("F3:G3").Merge()
            objXL.Range("F3:G3").Value = "RBNE"
            objXL.Range("F3:G3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("F3:G3").Font.Bold = True
            objXL.Range("F3:G3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("F3:G3").Borders.Color = Color.Black

            objXL.Range("H3:I3").Merge()
            objXL.Range("H3:I3").Value = "Tratamiento Intramuscular"
            objXL.Range("H3:I3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("H3:I3").Font.Bold = True
            objXL.Range("H3:I3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("H3:I3").Borders.Color = Color.Black

            objXL.Range("J3:K3").Merge()
            objXL.Range("J3:K3").Value = "Tratamiento Endovenosos"
            objXL.Range("J3:K3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("J3:K3").Font.Bold = True
            objXL.Range("J3:K3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("J3:K3").Borders.Color = Color.Black


            objXL.Range("L3:M3").Merge()
            objXL.Range("L3:M3").Value = "Tratamiento Oral"
            objXL.Range("L3:M3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("L3:M3").Font.Bold = True
            objXL.Range("L3:M3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("L3:M3").Borders.Color = Color.Black

            objXL.Range("N3:O3").Merge()
            objXL.Range("N3:O3").Value = "Total de Tratamientos Realizados"
            objXL.Range("N3:O3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("N3:O3").Font.Bold = True
            objXL.Range("N3:O3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("N3:O3").Borders.Color = Color.Black

            objXL.Columns("A:AE").ColumnWidth = 7.29
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                        If rec.GetName(j).Equals("T") Then
                            objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                        End If
                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    If rec.GetName(j).Equals("T") Then
                        objSht.Cells(i + 3, j + 1).Interior.Color = Color.Red
                    End If
                Next
                i = i + 1
            End While

            For j = 0 To rec.FieldCount() - 1
                objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                objSht.Cells(i + 3, j + 1).Interior.ColorIndex = 6
                If j = 0 Then
                    objSht.Cells(i + 3, j + 1).Formula = "T"
                Else
                    Dim formula As String = "=SUM("
                    formula = formula & objSht.Cells(5, j + 1).Address(False, False) & ":"
                    formula = formula & objSht.Cells(i + 2, j + 1).Address(False, False) & ")"
                    objSht.Cells(i + 3, j + 1).Formula = formula
                End If
            Next
            objXL.Range("A2:Z2").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Sub crearExcelMedicoLegMaternal(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            objXL.Range("B3:D3").Merge()
            objXL.Range("B3:D3").Value = "Datos Paciente"
            objXL.Range("B3:D3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            objXL.Range("B3:D3").Font.Bold = True
            objXL.Range("B3:D3").Borders.LineStyle = Excel.XlLineStyle.xlContinuous
            objXL.Range("B3:D3").Borders.Color = Color.Black

            objXL.Columns("A:AE").ColumnWidth = 7.29
            Dim diaAnterior As Integer = -1
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    Next
                    i = i + 1
                End If
                objSht.Cells(i + 3, 1).Borders.color = Color.Black
                If diaAnterior = rec.Item(0) Then
                    objSht.Cells(i + 3, 1).Value = " "
                    objSht.Cells(i + 3, 1).Borders.Item(3).Color = Color.White
                    objSht.Cells(i - 1 + 3, 1).Borders.Item(4).Color = Color.White
                Else
                    objSht.Cells(i + 3, 1).Value = " " & rec.Item(0)
                    objSht.Cells(i + 3, 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                End If
                diaAnterior = rec.Item(0)
                For j = 1 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                Next
                i = i + 1
            End While


            objXL.Columns("A:Z").EntireColumn.AutoFit()
            objXL.Range("A1").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub

    Sub crearExcelPostinor(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = False
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1

            objXL.Columns("A:AE").ColumnWidth = 7.29
            Dim diaAnterior As Integer = -1
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(4, j + 1).NumberFormat = "@"
                        objSht.Cells(i + 3, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 3, j + 1).Font.Bold = True
                        objSht.Cells(i + 3, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                        objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                    Next
                    i = i + 1
                End If
                objSht.Cells(i + 3, 1).Borders.color = Color.Black
                If diaAnterior = rec.Item(0) Then
                    objSht.Cells(i + 3, 1).Value = " "
                    objSht.Cells(i + 3, 1).Borders.Item(3).Color = Color.White
                    objSht.Cells(i - 1 + 3, 1).Borders.Item(4).Color = Color.White
                Else
                    objSht.Cells(i + 3, 1).Value = " " & rec.Item(0)
                    objSht.Cells(i + 3, 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                End If
                diaAnterior = rec.Item(0)
                For j = 1 To rec.FieldCount() - 1
                    objSht.Cells(i + 3, j + 1).Value = " " & rec.Item(j)
                    objSht.Cells(i + 3, j + 1).Borders.color = Color.Black
                    objSht.Cells(i + 3, j + 1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                Next
                i = i + 1
            End While


            objXL.Columns("A:Z").EntireColumn.AutoFit()
            objXL.Range("A1").Select()
            objXL.Visible = True
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If
    End Sub
    Public Function ObtrutaIndPac() As String
        ObtrutaIndPac = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtRutaEjecutable")
        conec.CrearParametro("Codigo", "PAC", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ObtrutaIndPac = reader("TAB_Text")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function
    Public Function ObtCodigoHospital() As String
        ObtCodigoHospital = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtNameHospital")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ObtCodigoHospital = reader("TAB_Codigo")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Function

    Public Function ActualizarDerivador(numForm As String, codProcedencia As String, codDerivador As String) As String
        ActualizarDerivador = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ActualizarProcedenciaDerivador")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("SER_PRO_Codigo", RTrim(codProcedencia), SqlDbType.VarChar, 8, ParameterDirection.Input)
        conec.CrearParametro("SER_DER_Codigo", RTrim(codDerivador), SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ActualizarDerivador = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub AltaCamilla(_idCamilla As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_AltaCamilla")
        comando.Parameters.Add(New SqlParameter("SER_OBJ_Codigo", _idCamilla))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub AltaCamillaXFormulario(_numerFormulario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_AltaCamillaXFormulario")
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", _numerFormulario))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function ExisteDauEnCamilla(numform As String) As String
        ExisteDauEnCamilla = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ExisteDauEnCamilla")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                ExisteDauEnCamilla = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub AsignarDauEnCamilla(numform As String, _idCamilla As Integer)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CAMILLA_FORMULARIO_INS")
        comando.Parameters.Add(New SqlParameter("TAB_URG_ID_Camilla", _idCamilla))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", numform))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_TipoFormu", "04"))

        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub AsignarActualizarDauEnCamilla(numform As String, _idCamilla As String, esHospi As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CAMILLA_FORMULARIO_INS_UPD")
        comando.Parameters.Add(New SqlParameter("SER_OBJ_Codigo", _idCamilla))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", numform))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_TipoFormu", "04"))
        comando.Parameters.Add(New SqlParameter("URG_Hospitalizado", esHospi))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub bloquearDesCamilla(numform As String, _idCamilla As String, esHospi As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CAMILLA_FORMULARIO_BLOQUEADO")
        comando.Parameters.Add(New SqlParameter("SER_OBJ_Codigo", _idCamilla))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", numform))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_TipoFormu", "04"))
        comando.Parameters.Add(New SqlParameter("URG_Hospitalizado", esHospi))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub SetLogCamilla(_idCamilla As String, numform As String, _log As String, tmovimiento As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_LOG_CAMILLA_INS")

        comando.Parameters.Add(New SqlParameter("SER_OBJ_Codigo", _idCamilla))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_NumerFormu", numform))
        comando.Parameters.Add(New SqlParameter("RPA_FOR_TipoFormu", "04"))
        comando.Parameters.Add(New SqlParameter("URG_LOG_Evento", _log))
        '    comando.Parameters.Add(New SqlParameter("URG_Movimiento", tmovimiento))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Function GetDauDeCamilla(_idCamilla As Integer) As String
        GetDauDeCamilla = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDauEnCamilla")
        comando.Parameters.Add(New SqlParameter("TAB_URG_ID_Camilla", _idCamilla))
        Try
            reader = comando.ExecuteReader
            While reader.Read
                GetDauDeCamilla = reader("RPA_FOR_NumerFormu")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub TrasladarCamilla(_idSala As String, _idCamilla As Integer)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_TrasladarCamilla")
        comando.Parameters.Add(New SqlParameter("TAB_URG_ID_Sala_Traslado", _idSala))
        comando.Parameters.Add(New SqlParameter("TAB_URG_ID_Camilla", _idCamilla))
        Try
            reader = comando.ExecuteScalar
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    '***** BEGIN PRESTACIONES REALIZADAS

    Public Function cargaDatosRegistros(numFormu As String, opcion As String) As List(Of CLS_RegistroBD)
        cargaDatosRegistros = New List(Of CLS_RegistroBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaDatosRegistroPrestaciones")
        'comando = conec.CrearComando("URG_CargaDatosRegistroIndicacionesMed")
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("opcion", opcion, SqlDbType.VarChar, 1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_RegistroBD = New CLS_RegistroBD(reader)
                cargaDatosRegistros.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    '***** BEGIN TOTAL PRESTACIONES REALIZADAS

    Public Function cargaDatosTotalRegistros(numFormu As String, opcion As String, busqueda As String, tipo As String) As List(Of CLS_RegistroTotalBD)
        cargaDatosTotalRegistros = New List(Of CLS_RegistroTotalBD)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("URG_CargaDatosRegistroPrestaciones")
        If opcion = "2" And busqueda = "A" Then
            comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetAllIndicacionesRealizadas")
        ElseIf opcion = "2" And busqueda = "N" Then
            comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetIndicacionesRealizadas")
        Else
            comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetIndicacionesSolicitadas")
        End If
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, SqlDbType.VarChar, 2, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_RegistroTotalBD = New CLS_RegistroTotalBD(reader)
                cargaDatosTotalRegistros.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub actualizarRegistro(numForm As String, codPresta As String, valPresta As String, usuario As String, tipoIndicacion As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_ValidarRegistroPrestacion")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("codRegistro", codPresta, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("realizado", valPresta, SqlDbType.VarChar, 1, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipoIndicacion, SqlDbType.VarChar, 1, ParameterDirection.Input)

        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function buscarRegistroPrestacion(descripcion As String)
        buscarRegistroPrestacion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarPrestacion")
        conec.CrearParametro("PRE_PRE_Descripcio", descripcion, SqlDbType.VarChar, 540, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarRegistroPrestacion = reader("PRE_PRE_Codigo")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarIndicacion(descripcion As String)
        buscarIndicacion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarIndicacion")
        conec.CrearParametro("URG_TO_Descripcio", descripcion, SqlDbType.VarChar, 540, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarIndicacion = reader("URG_TO_CodigTO")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function cargaDatosRecaudPresta(numformu As String) As List(Of Hashtable)
        cargaDatosRecaudPresta = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_CargaProcedimientos")
        conec.CrearParametro("RPA_FOR_NumerFormu", numformu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim insumo As Hashtable = New Hashtable
                If reader("Existe") = "Si" Then
                    insumo.Add("Fecha", reader("ATA_FechaEntrePre"))
                    insumo.Add("Hora", reader("ATE_PRE_HoraEntre"))
                    insumo.Add("Codigo", reader("ATA_CodigoPre"))
                    insumo.Add("Descripcion", reader("ATA_DescripPre"))
                    insumo.Add("Cantidad", reader("ATA_CantidadPre"))
                    insumo.Add("CorrIns", reader("ATE_CorrInsPre"))
                    cargaDatosRecaudPresta.Add(insumo)
                End If
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Function
    '

    Public Function grabaEvolucionEnfermera(numForm As String, anamnesis As String, numUsuario As String, tipo As Integer) As String
        grabaEvolucionEnfermera = ""
        conec.Conectar_Sin_Datos()
        If tipo = 1 Then
            comando = conec.CrearComando("URG_GrabaEvolucionEnfermera_net")
        ElseIf tipo = 2 Then
            comando = conec.CrearComando("URG_GrabaEvolucionTens")
        Else
            comando = conec.CrearComando("UNIDAD_EMERGENCIA_PatchEvolucionOtrosProf")
        End If

        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_Anamnesis", anamnesis, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_User", numUsuario, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabaEvolucionEnfermera = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try

    End Function
    Public Sub grabaQR(numForm As String, QR As Byte())

        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GrabaQR")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        '-- conec.CrearParametro("RPA_FOR_QR", QR, SqlDbType.Bit, 500, ParameterDirection.Input)
        comando.Parameters.Add("RPA_FOR_QR", System.Data.SqlDbType.Image).Value = QR

        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try

    End Sub
    Public Function Buscar_FolioEnCama(codigo As String) As String
        Dim folio As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarFolioEnCama")
        conec.CrearParametro("SER_OBJ_Codigo", Trim(codigo), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read

                folio = reader("RPA_FOR_NumerFormu")


            End While
            conec.Cerrar_Conexion()
            Return folio
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function Buscar_DesCama(codigo As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDesCama")
        conec.CrearParametro("SER_OBJ_Codigo", Trim(codigo), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read

                descripcion = reader("SER_OBJ_Descripcio")


            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Public Function buscarCamillaDau(numForm As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarCamaFolio")
        conec.CrearParametro("numForm", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                descripcion = reader("SER_OBJ_Codigo")
            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function Buscar_SiCamasOcupada(codigo As String) As String
        Dim ocupada As String = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Buscar_SiCamasOcupada")
        conec.CrearParametro("SER_OBJ_Codigo", Trim(codigo), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read

                ocupada = reader("Ocupada")


            End While
            conec.Cerrar_Conexion()
            Return ocupada
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "N"
        End Try
    End Function
    Public Function buscarSala(numForm As String) As CLS_Sala
        Sala_BD = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Buscar_SalaHosp")
        conec.CrearParametro("RPA_FOR_NumerFormu", Trim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Sala_BD = New CLS_Sala(reader)

            End While
            conec.Cerrar_Conexion()
            Return Sala_BD
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Function buscarCamas(var_lugar As String, tipo_aten As String) As List(Of CLS_Cama)
        Cama_BD = Nothing
        Dim llenarLista As List(Of CLS_Cama) = New List(Of CLS_Cama)
        conec.Conectar_Sin_Datos()
        'comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Buscar_Camas")
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Buscar_Camillas")

        conec.CrearParametro("SER_OBJ_NumPieza", Trim(var_lugar), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Tipo_Atencion", tipo_aten, SqlDbType.VarChar, 2, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Cama_BD = New CLS_Cama(reader)

                Cama_BD.get_folio = reader("RPA_FOR_NumerFormu")

                llenarLista.Add(Cama_BD)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function

    Public Function buscarHistorialAnamnesis(numFormulario As String, tipo As String) As List(Of CLS_Anamnesis)
        Dim llenarLista As List(Of CLS_Anamnesis) = New List(Of CLS_Anamnesis)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetHistorialAnamnesis_net")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numFormulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("@URG_Tipo", tipo, SqlDbType.VarChar, 1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim anamnesis As New CLS_Anamnesis(
                    reader("RPA_FOR_NumerFormu"),
                    reader("RPA_FOR_TipoFormu"),
                    reader("URG_Correlativo"),
                    reader("URG_FechaDigitacion"),
                    reader("URG_Usuario"),
                    reader("URG_Anamnesis_Corto"),
                    reader("URG_Anamnesis"),
                    reader("URG_Med"),
                    reader("URG_Editable")
                )

                llenarLista.Add(anamnesis)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function buscarEvolucionEnfermera(numFormulario As String) As List(Of CLS_Anamnesis)
        Dim llenarLista As List(Of CLS_Anamnesis) = New List(Of CLS_Anamnesis)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetEvolucionEnfermera_net")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numFormulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim anamnesis As New CLS_Anamnesis(
                    reader("RPA_FOR_NumerFormu"),
                    reader("RPA_FOR_TipoFormu"),
                    reader("URG_Correlativo"),
                    reader("URG_FechaDigitacion"),
                    reader("URG_Usuario"),
                    reader("URG_Anamnesis_Corto"),
                    reader("URG_Anamnesis"),
                    reader("URG_Med"),
                    reader("URG_Editable")
                )

                llenarLista.Add(anamnesis)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function buscarEvolucionOtrosProfesionales(numFormulario As String) As List(Of CLS_Anamnesis)
        Dim llenarLista As List(Of CLS_Anamnesis) = New List(Of CLS_Anamnesis)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetEvolucionOtrosProf")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numFormulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim anamnesis As New CLS_Anamnesis(
                    reader("RPA_FOR_NumerFormu"),
                    reader("RPA_FOR_TipoFormu"),
                    reader("URG_Correlativo"),
                    reader("URG_FechaDigitacion"),
                    reader("URG_Usuario"),
                    reader("URG_Anamnesis_Corto"),
                    reader("URG_Anamnesis"),
                    reader("URG_Med"),
                    reader("URG_Editable")
                )

                llenarLista.Add(anamnesis)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function buscarEvolucionTens(numFormulario As String) As List(Of CLS_Anamnesis)
        Dim llenarLista As List(Of CLS_Anamnesis) = New List(Of CLS_Anamnesis)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetEvolucionTens")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numFormulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim anamnesis As New CLS_Anamnesis(
                    reader("RPA_FOR_NumerFormu"),
                    reader("RPA_FOR_TipoFormu"),
                    reader("URG_Correlativo"),
                    reader("URG_FechaDigitacion"),
                    reader("URG_Usuario"),
                    reader("URG_Anamnesis_Corto"),
                    reader("URG_Anamnesis"),
                    reader("URG_Med"),
                    reader("URG_Editable")
                )

                llenarLista.Add(anamnesis)
            End While
            conec.Cerrar_Conexion()
            Return llenarLista
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function buscarDatosCie10Paciente(numformulario As String) As List(Of CLS_Cie10)
        Dim llenarListaCie10 As List(Of CLS_Cie10) = New List(Of CLS_Cie10)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetDatosCie10")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numformulario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim diagCie10 As New CLS_Cie10(
                    reader("CodCie10"),
                    reader("DescCie10")
                )

                llenarListaCie10.Add(diagCie10)
            End While
            conec.Cerrar_Conexion()
            Return llenarListaCie10
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try

    End Function
    Public Sub eliminarDeHistorialAnamnesis(numeroFicha As String, correlativo As Integer, usuarioElim As String, log_evento As String,
                                            tipoEvento As String, tipoIngreso As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_EliminarHistorialAnamnesis")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numeroFicha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("@correlativo", correlativo, SqlDbType.Int, 20, ParameterDirection.Input)
        conec.CrearParametro("@usuario_elim", usuarioElim, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("@evento", log_evento, SqlDbType.VarChar, 50, ParameterDirection.Input)
        conec.CrearParametro("@tipoAnamnesis", tipoEvento, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@tipoIngreso", tipoIngreso, SqlDbType.VarChar, 1, ParameterDirection.Input)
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
    Public Function obtenerTiempos(numForm As String, tipoTiempo As String) As CLS_TiempoAtencionMedicaBD
        obtenerTiempos = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CargaTiemposAtencionMed_net")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@RPA_ForTipoTiempo", tipoTiempo, SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerTiempos = New CLS_TiempoAtencionMedicaBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function cargarDatosAlcoholemia(numForm As String) As CLS_AlcoholemiaBD
        cargarDatosAlcoholemia = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CargaAlcoholemia_net")
        conec.CrearParametro("@RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                cargarDatosAlcoholemia = New CLS_AlcoholemiaBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    '***** END PRESTACIONES REALIZADAS
    Public Function getCausaConsentimientoInformado(rutProfesional As String) As List(Of String)
        Dim retorno As New List(Of String)
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GetCausasConsentimientoInformado")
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

    Public Sub GrabarCausaConsentimientoInformado(consentimiento As CLS_ConsentimientoInformado)
        Try
            conec.Conectar_Sin_Datos()
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ConsentimientoInformado_Guarda")
            comando.Parameters.Add(New SqlParameter("@SER_PRO_Rut", consentimiento.rutMedico))
            If consentimiento.fechaSolicitud = Date.MinValue Then
                comando.Parameters.Add(New SqlParameter("@URG_Fecha_Solicitud", DBNull.Value))
            Else
                comando.Parameters.Add(New SqlParameter("@URG_Fecha_Solicitud", consentimiento.fechaSolicitud))
            End If
            comando.Parameters.Add(New SqlParameter("@URG_PRE_Codigo", consentimiento.prestacion))
            comando.Parameters.Add(New SqlParameter("@URG_Proced_Interv", consentimiento.procedimiento))
            comando.Parameters.Add(New SqlParameter("@URG_Diagnostico", consentimiento.diagnostico))
            comando.Parameters.Add(New SqlParameter("@URG_UrgenciaVital", consentimiento.urgenciaVital))
            comando.Parameters.Add(New SqlParameter("@URG_NombreTestigo_UV", consentimiento.nombreTestigoUrgenciaVital))
            comando.Parameters.Add(New SqlParameter("@URG_RutTestigo_UV", consentimiento.rutTestigoUrgenciaVital))
            comando.Parameters.Add(New SqlParameter("@URG_AceptaProc", consentimiento.aceptaProcedimiento))
            comando.Parameters.Add(New SqlParameter("@URG_RechazaProc", consentimiento.rechazaProcedimiento))
            comando.Parameters.Add(New SqlParameter("@URG_QuienFirma", consentimiento.firmaPaciente))
            comando.Parameters.Add(New SqlParameter("@URG_NOM_Representante", consentimiento.nombreRepresentante))
            comando.Parameters.Add(New SqlParameter("@URG_APPAT_Representante", consentimiento.apellido1Representante))
            comando.Parameters.Add(New SqlParameter("@URG_APMAT_Representante", consentimiento.apellido2Representante))
            comando.Parameters.Add(New SqlParameter("@URG_RUT_Representante", consentimiento.rutRepresentante))
            comando.Parameters.Add(New SqlParameter("@URG_CausaReqRepresent", consentimiento.causaRequiereRepresentante))
            comando.Parameters.Add(New SqlParameter("@URG_FechaRevocacion", DBNull.Value))
            comando.Parameters.Add(New SqlParameter("@URG_RevocacionAcepta", DBNull.Value))
            comando.Parameters.Add(New SqlParameter("@URG_RevocacionRechaza", DBNull.Value))
            comando.Parameters.Add(New SqlParameter("@URG_RelacionRep_Pac", consentimiento.relacionRepresentantePaciente))
            comando.Parameters.Add(New SqlParameter("@URG_NumerFormu", consentimiento.numeroFormulario))
            comando.Parameters.Add(New SqlParameter("@URG_TipoFormu", consentimiento.tipoFormulario))
            comando.Parameters.Add(New SqlParameter("@URG_CargaSangre", consentimiento.cargaSangre))
            comando.Parameters.Add(New SqlParameter("@URG_DomicilioRepresentante", consentimiento.domicilioRepresentante))
            comando.Parameters.Add(New SqlParameter("@URG_GrupoSanguineo", consentimiento.grupoSanguineo))
            comando.Parameters.Add(New SqlParameter("@URG_RegistraSangre", consentimiento.registraSangre))
            comando.Parameters.Add(New SqlParameter("@URG_RutAyudante", consentimiento.rutAyudanteCirujano))
            comando.Parameters.Add(New SqlParameter("@URG_RutCirujano", consentimiento.rutCirujano))
            comando.Parameters.Add(New SqlParameter("@URG_TipoAnestesia", consentimiento.anestesia))
            reader = comando.ExecuteReader
            While reader.Read
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Throw ex
        End Try
    End Sub
    Public Function grabarMedicoFavorito(rutmedico As String, boxatencion As String) As String
        grabarMedicoFavorito = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaProfesionalFavorito")
        conec.CrearParametro("profesional", RTrim(rutmedico), SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("box", RTrim(boxatencion), SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                grabarMedicoFavorito = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function getAllMedicos() As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarMedicos")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Try
                    retorno.Add(reader("codigo"), reader("descripcion"))
                Catch ex As Exception

                End Try
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return retorno
        End Try
    End Function

    Public Function getAnestesias() As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("MM_PAB_anesol")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("TAB_Codigo"), reader("TAB_Descripcion"))
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return retorno
        End Try
    End Function

    Public Function getPrestacionFonasa(codigoPrestacion As String) As String
        getPrestacionFonasa = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GetPrestacionesFonasa")
        conec.CrearParametro("PRE_PRE_Codigo", RTrim(codigoPrestacion), SqlDbType.VarChar, 40, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                getPrestacionFonasa = reader("descripcion")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    'ATAPAC_LlenarCbGrSang 
    Public Function getTipoSangre() As Dictionary(Of String, String)
        Dim retorno As New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_LlenarCbGrSang")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                retorno.Add(reader("TAB_Codigo"), reader("TAB_Text"))
            End While
            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return retorno
        End Try
    End Function

    Public Function getPaciente(numeroFormulario As String) As Integer
        getPaciente = -1
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GetPacienteFormulario")
        conec.CrearParametro("@tipoFormulario", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("@numeroFormulario", RTrim(numeroFormulario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                getPaciente = reader("PAC_PAC_Numero")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub eliminarCie10(codCie10 As String, numForm As String)
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("URG_EliminarCie10Pac")
        conec.CrearParametro("@CodCie10", codCie10, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("@RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Sub eliminarCie10Fav(codCie10 As String, userFav As String)
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("URG_EliminarCie10Fav")
        conec.CrearParametro("@Codigo", codCie10, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("@UserFav", RTrim(userFav), SqlDbType.VarChar, 12, ParameterDirection.Input)
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Public Function Buscar_esHospitalizado(NumForm As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarEsHospitalizado")
        conec.CrearParametro("NumForm", Trim(NumForm), SqlDbType.VarChar, 10, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                descripcion = reader("URG_Hospitalizado")
            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function
    Public Function existeEnCamilla(numform As String) As String
        existeEnCamilla = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CAMILLA_FORMULARIO_EXISTE")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeEnCamilla = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub actualizarObservacion(numForm As String, obs As String)
        conec.Conectar_Sin_Datos()

        comando = conec.CrearComando("URG_ActualizarPacEnObservacion")
        conec.CrearParametro("@RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@obs", obs, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            comando.ExecuteScalar()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Public Function BloqDesbloqCama(codcama As String, causa As String, estadoCam As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATC_BloqueoCama")
        conec.CrearParametro("CodigoCama", codcama, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("CausaNoDisponible", causa, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("estado", estadoCam, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                descripcion = reader("EstadoActua")
            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Function guardarFechaHospiUE(numForm As String, fecha As String) As String
        Dim descripcion As String = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ActualizarPacHospitalizado")
        conec.CrearParametro("numForm", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("hospitalizado", "Si", SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("fechahospi", fecha, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                descripcion = reader("EstadoActua")
            End While
            conec.Cerrar_Conexion()
            Return descripcion
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try
    End Function

    Public Function buscarCodigoUsuario(codigouser As String, marcaSupervisor As Integer) As CLS_CodigoUserBD
        buscarCodigoUsuario = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarCodigoUsuario")
        conec.CrearParametro("Fld_Cod_Usuario", codigouser, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("soloSupervisor", marcaSupervisor, SqlDbType.Bit, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarCodigoUsuario = New CLS_CodigoUserBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function existeIngresoTiempos(numform As String, tipoTiempo As String) As String
        existeIngresoTiempos = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ValidaExisteTiemposMed")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_ForTipoTiempo", tipoTiempo, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeIngresoTiempos = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function existeIngresoAlcoholemia(numform As String) As String
        existeIngresoAlcoholemia = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ValidaExisteAlcoholemia")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeIngresoAlcoholemia = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function validarFechaT(ByVal numform As String) As String
        validarFechaT = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ValidaFechas")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                validarFechaT = reader("Resultado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function ingresarFechaObservacion(numForm As String, fechaIngreso As String, numUsuario As String) As String
        ingresarFechaObservacion = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_IngresoTiempoObservacion_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_HoraIngreso", fechaIngreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserIngresoBox", numUsuario, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingresarFechaObservacion = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function registroAlcoholemia(numForm As String, numUsuario As String, fechaIngreso As String, numfrasco As String,
                                        condicion As String, apreciacion As String, obs As String, medico As String,
                                        placa As String, numparte As String, fechaSuceso As String, unidadPolicial As String,
                                        juzgado As String) As String
        registroAlcoholemia = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RegistroAlcoholemia_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_UsuarioDig", numUsuario, SqlDbType.VarChar, 11, ParameterDirection.Input)
        conec.CrearParametro("FechaTomaMuestra", fechaIngreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("Frasco", numfrasco, SqlDbType.VarChar, 6, ParameterDirection.Input)
        conec.CrearParametro("CodCondicion", condicion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("CodApClinica", apreciacion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("CodObs", obs, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RutMedico", medico, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Placa", placa, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Parte", numparte, SqlDbType.VarChar, 5, ParameterDirection.Input)
        conec.CrearParametro("UnidadPolicial", unidadPolicial, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("Juzgado", juzgado, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("HoraSuceso", fechaSuceso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                registroAlcoholemia = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function ingresarFechasIndAtenMed(numForm As String, fechaAtenMed As String, fechaIndMed As String, numUsuario As String) As String
        ingresarFechasIndAtenMed = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_IngresoTiemposAtencion_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_FechaAtenMedica", fechaAtenMed, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_FechaIndHosp", fechaIndMed, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserIngresoBox", numUsuario, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingresarFechasIndAtenMed = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function ingresarIndPabellon(numForm As String, fechaIngreso As String, numUsuario As String) As String
        ingresarIndPabellon = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_IngresoIndPabellon_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_HoraIngreso", fechaIngreso, SqlDbType.VarChar, 18, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_UserIngresoBox", numUsuario, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ingresarIndPabellon = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub crearExcelEstadisticaUE(rec As SqlClient.SqlDataReader, titulo As String, periodo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo & " " & periodo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 1).Formula = titulo
            objXL.Cells(1, 1).Font.Size = 13
            objXL.Cells(1, 1).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            objSht.Cells(2, 22).Value = "CATEGORIZACION DE PACIENTES"
            objXL.Range("V2:AO2").Merge()
            objSht.Cells(3, 1).Value = "Fecha"
            objXL.Range("A2:A4").Merge()
            objSht.Cells(3, 2).Value = "N° DAU Confeccionados"
            objXL.Range("B2:E3").Merge()
            objSht.Cells(3, 6).Value = "Tiempo Espera Categorización(prom. min)"
            objXL.Range("F2:I3").Merge()
            objSht.Cells(3, 10).Value = "Tiempo Espera Atención Box UE(prom. min)"
            objXL.Range("J2:M3").Merge()
            objSht.Cells(3, 14).Value = "Paciente Indicados para Hospitalizar"
            objXL.Range("N2:Q3").Merge()
            objSht.Cells(3, 18).Value = "Tiempo Espera Hospitalizar en Piso (prom. min)"
            objXL.Range("R2:U3").Merge()
            objSht.Cells(3, 22).Value = "Adulto"
            objXL.Range("V3:Z3").Merge()
            objSht.Cells(3, 27).Value = "Pediátrico"
            objXL.Range("AA3:AE3").Merge()
            objSht.Cells(3, 32).Value = "Ginecológico"
            objXL.Range("AF3:AJ3").Merge()
            objSht.Cells(3, 37).Value = "Dental"
            objXL.Range("AK3:AO3").Merge()
            objSht.Cells(3, 42).Value = "Atencion Respiratoria"
            objXL.Range("AP2:AP4").Merge()
            objSht.Cells(3, 43).Value = "Atencion No Respiratoria"
            objXL.Range("AQ2:AQ4").Merge()
            objSht.Cells(3, 44).Value = "Total Atenciones"
            objXL.Range("AR2:AR4").Merge()
            objSht.Cells(3, 45).Value = "N° Fallecidos"
            objXL.Range("AS2:AS4").Merge()
            objSht.Cells(3, 46).Value = "N° Hospitalizados"
            objXL.Range("AT2:AT4").Merge()
            objSht.Cells(3, 47).Value = "N° Derivados Pabellón"
            objXL.Range("AU2:AU4").Merge()
            objSht.Cells(3, 48).Value = "N° Uso VM"
            objXL.Range("AV2:AV4").Merge()
            objSht.Cells(3, 49).Value = "N° Cánula Nasal"
            objXL.Range("AW2:AW4").Merge()
            objSht.Cells(4, 2).Value = " Adulto "
            objSht.Cells(4, 3).Value = " Pediátrico "
            objSht.Cells(4, 4).Value = " Ginecológico "
            objSht.Cells(4, 5).Value = " Dental "
            objSht.Cells(4, 6).Value = " Adulto "
            objSht.Cells(4, 7).Value = " Pediátrico "
            objSht.Cells(4, 8).Value = " Ginecológico "
            objSht.Cells(4, 9).Value = " Dental "
            objSht.Cells(4, 10).Value = " Adulto "
            objSht.Cells(4, 11).Value = " Pediátrico "
            objSht.Cells(4, 12).Value = " Ginecológico "
            objSht.Cells(4, 13).Value = " Dental "
            objSht.Cells(4, 14).Value = " Adulto "
            objSht.Cells(4, 15).Value = " Pediátrico "
            objSht.Cells(4, 16).Value = " Ginecológico "
            objSht.Cells(4, 17).Value = " Dental "
            objSht.Cells(4, 18).Value = " Adulto "
            objSht.Cells(4, 19).Value = " Pediátrico "
            objSht.Cells(4, 20).Value = " Ginecológico "
            objSht.Cells(4, 21).Value = " Dental "
            objSht.Cells(4, 22).Value = " C1 "
            objSht.Cells(4, 23).Value = " C2 "
            objSht.Cells(4, 24).Value = " C3 "
            objSht.Cells(4, 25).Value = " C4 "
            objSht.Cells(4, 26).Value = " C5 "
            objSht.Cells(4, 27).Value = " C1 "
            objSht.Cells(4, 28).Value = " C2 "
            objSht.Cells(4, 29).Value = " C3 "
            objSht.Cells(4, 30).Value = " C4 "
            objSht.Cells(4, 31).Value = " C5 "
            objSht.Cells(4, 32).Value = " C1 "
            objSht.Cells(4, 33).Value = " C2 "
            objSht.Cells(4, 34).Value = " C3 "
            objSht.Cells(4, 35).Value = " C4 "
            objSht.Cells(4, 36).Value = " C5 "
            objSht.Cells(4, 37).Value = " C1 "
            objSht.Cells(4, 38).Value = " C2 "
            objSht.Cells(4, 39).Value = " C3 "
            objSht.Cells(4, 40).Value = " C4 "
            objSht.Cells(4, 41).Value = " C5 "

            'objXL.Range("AA2:AA3").Merge
            i = 4
            While rec.Read()
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                Next
                i = i + 1
            End While

            objXL.Range("A2:AW4").Select()

            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = True
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .Font.Bold = True
                .Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                .Borders.color = Color.Black
                .Columns.AutoFit()
            End With

        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")
        End If
    End Sub

    Public Function listadoPacientesRecategorizar() As List(Of Hashtable)
        listadoPacientesRecategorizar = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraePacientesRecategorizar")

        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("numerFormu", reader("RPA_FOR_NumerFormu"))
                tupla.Add("nombre", reader("NombreCompleto"))
                tupla.Add("edad", reader("Edad"))
                tupla.Add("tipoAtencion", reader("TAB_Text"))
                tupla.Add("tipoConsulta", reader("RPA_FDA_MotivConsu"))
                tupla.Add("motivoConsulta", reader("TAB_MotText"))
                tupla.Add("motivoConsultaCod", reader("TAB_MotCodigo"))
                tupla.Add("detConsulta", reader("TAB_MotConText"))
                tupla.Add("tipoAccidente", reader("Acc_Text"))
                tupla.Add("fecha", reader("Fecha"))
                tupla.Add("hora", reader("Hora"))
                tupla.Add("categorizacion", reader("Categorizacion"))
                tupla.Add("numerPac", reader("PAC_PAC_Numero"))
                tupla.Add("box", reader("Box"))
                tupla.Add("espera", reader("Espera"))
                listadoPacientesRecategorizar.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function existeFamiliaDau(numform As String) As String
        existeFamiliaDau = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_ValidaExisteFamiliaDau")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numform), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_TipoFormu", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                existeFamiliaDau = reader("Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub levantarEntregaTurno(ByVal box As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_EntregaTurno")
        conec.CrearParametro("RPA_FDA_Box", RTrim(box), SqlDbType.VarChar, 4, ParameterDirection.Input)
        comando.CommandTimeout = 5000
        Try
            reader = comando.ExecuteReader
            crearExcelPacientesCat(reader, "Entrega de Turno")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub levantarReporteCategorizacion()
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_RPT_ListadoCategorizados")
        comando.CommandTimeout = 5000
        Try
            reader = comando.ExecuteReader
            crearExcelPacientesCat(reader, "Categorización Pacientes")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub levantarDetallePacientes(ByVal box As String, ByVal criterio As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_GetExcellPacientes")
        conec.CrearParametro("Box", RTrim(box), SqlDbType.VarChar, 4, ParameterDirection.Input)
        comando.CommandTimeout = 5000
        Try
            reader = comando.ExecuteReader
            crearExcelPacientesCat(reader, "")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub levantarExcellPacientesAtendidos(ByVal box As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraePacientesAtendidos_net")
        conec.CrearParametro("Box", RTrim(box), SqlDbType.VarChar, 4, ParameterDirection.Input)
        comando.CommandTimeout = 5000
        Try
            reader = comando.ExecuteReader
            crearExcelPacientesCat(reader, "Pacientes Atendidos")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub levantarExcellPacientesEspera(fechaBusqueda As String, ByVal box As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_TraePacientesDemanda")
        conec.CrearParametro("FechaBusqueda", fechaBusqueda, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("Box", RTrim(box), SqlDbType.VarChar, 4, ParameterDirection.Input)
        comando.CommandTimeout = 5000
        Try
            reader = comando.ExecuteReader
            crearExcelPacientesCat(reader, "Pacientes Esperando Atención")
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Sub crearExcelPacientesCat(rec As SqlClient.SqlDataReader, titulo As String)
        Dim Maxcol As Integer
        Dim objXL As Excel.Application
        Dim objWkb As Excel.Workbook
        Dim objSht As Excel.Worksheet

        titulo = titulo

        Maxcol = rec.FieldCount
        Dim i As Integer
        If rec.HasRows = True Then
            objXL = New Excel.Application
            objXL.Visible = True
            objWkb = objXL.Workbooks.Add
            objXL.Cells(1, 3).Formula = titulo
            objXL.Cells(1, 3).Font.Size = 13
            objXL.Cells(1, 3).Font.Bold = True

            objSht = objWkb.Worksheets(1)

            i = 1
            While rec.Read()
                If i = 1 Then
                    For j = 0 To rec.FieldCount() - 1
                        objSht.Cells(i + 1, j + 1).Value = rec.GetName(j)
                        objSht.Cells(i + 1, j + 1).Font.Bold = True
                        objSht.Cells(i + 1, j + 1).Interior.ColorIndex = 6
                        objSht.Cells(i + 1, j + 1).Borders.LineStyle = Excel.XlLineStyle.xlContinuous
                        objSht.Cells(i + 1, j + 1).Borders.color = Color.Black

                    Next
                    i = i + 1
                End If
                For j = 0 To rec.FieldCount() - 1
                    objSht.Cells(i + 1, j + 1).Value = " " & rec.Item(j)
                Next
                i = i + 1
            End While

            objXL.Columns(18).Select()
            objXL.Selection.NumberFormat = "0"

            objXL.Columns("A:Z").EntireColumn.AutoFit()
            objXL.Range("A2:Z2").Select()

            With objXL.Selection
                .HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .VerticalAlignment = Excel.XlVAlign.xlVAlignBottom
                .WrapText = False
                .Orientation = 0
                .AddIndent = False
                .IndentLevel = 0
                .ShrinkToFit = False
                '.ReadingOrder = xlContext
                .MergeCells = False

            End With
        Else
            MsgBox("Error en la Importacion a Excel o no Existen Datos a Exportar")

        End If


    End Sub

    Public Sub actualizarUsuarioExamen(numForm As String, tiporegistro As String, numUsuario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_UpdateUserIndicacion")

        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        'conec.CrearParametro("tipo", tiporegistro, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("usuario", numUsuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub actualizarUsuarioProgramacionIndicacion(numForm As String, correlativo As String, numUsuario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("UNIDAD_EMERGENCIA_UpdateUsuarioProgramacionIndicacion")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("correlativo", correlativo, SqlDbType.Int, 20, ParameterDirection.Input)
        conec.CrearParametro("usuario", numUsuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub cambiarEstadoExamen(numForm As String, tiporegistro As String, numUsuario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_actualizarEstadoExamen")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tiporeg", tiporegistro, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("usuario", numUsuario, SqlDbType.VarChar, 20, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Nuevo, Tomás para cargar los registros realizados 15/01/2017.
    Public Function cargaDatosRegistroLAB(numFormu As String) As List(Of CLS_RegistroBD)
        cargaDatosRegistroLAB = New List(Of CLS_RegistroBD)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ExamenesLabRealizados")
        conec.CrearParametro("numerFormu", numFormu, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim procedimiento As CLS_RegistroBD = New CLS_RegistroBD(reader)
                cargaDatosRegistroLAB.Add(procedimiento)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarCodigoActual(usuario As String) As String
        buscarCodigoActual = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarCodigo")
        conec.CrearParametro("USR_Cuenta", usuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarCodigoActual = reader("codigo")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function generarCodigoUsuario(usuario As String, codant As String) As String
        generarCodigoUsuario = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GenerarCodigo")
        conec.CrearParametro("USR_Cuenta", usuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("USR_Codigo", codant, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                generarCodigoUsuario = reader("codigo")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub cambiarClaveSistemas(usuario As String, newpass As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CambiaContrase")
        conec.CrearParametro("USR_Cuenta", usuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("USR_NewPass", newpass, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            comando.ExecuteNonQuery()
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function buscarNea(numForm As String) As String
        buscarNea = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarNEa")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarNea = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Function calcularEdadMeses(numForm As String) As Integer
        calcularEdadMeses = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_EdadCategorizacion")
        conec.CrearParametro("RPA_Formulario", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                calcularEdadMeses = reader("EdadMeses")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarIndicacionHospitalizacionMedico(numForm As String) As String
        buscarIndicacionHospitalizacionMedico = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarIndHospitalizacion")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarIndicacionHospitalizacionMedico = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function esEnfermeraESI(quienCategroriza As String) As String
        esEnfermeraESI = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarEnfermeraEsi")
        conec.CrearParametro("quienCategoriza", quienCategroriza, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                esEnfermeraESI = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarEdad(numPaciente As Integer) As Integer
        buscarEdad = 0
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CalcularEdadEsi")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarEdad = reader("EDAD")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function generarTablasDauESI(numForm As String, numPaciente As Integer, fechaSolic As String, usuarioESI As String,
                                        edad As Integer, tipoAtencion As String, edificio As String, admision As Integer) As String
        generarTablasDauESI = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GrabaFormESI_net")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_FechaSolic", RTrim(fechaSolic), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_CodigRecep", usuarioESI, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("TAB_EstadCanceCodigo", RTrim("C"), SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_ValTotForm", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FCA_ValorPagar", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_FolioRefer", 0, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_ColecIndiv", "I", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_CodigoLug", "", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_CodigoDetalle", "", SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("TAB_MotEnfeCodigo", "", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("RPA_FDA_CantAtenc", 1, SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("Turno", "", SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("Rut_Turno", "00000001-9", SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("PAC_Edad", Val(edad), SqlDbType.Int, 0, ParameterDirection.Input)
        conec.CrearParametro("TipoAtencion", tipoAtencion, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("Edificio", edificio, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("Admision", admision, SqlDbType.VarChar, 2, ParameterDirection.Input)
        conec.CrearParametro("ATA_Estado", "", SqlDbType.VarChar, 4, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                generarTablasDauESI = RTrim(reader("ATA_Estado"))
            End While
            conec.Cerrar_Conexion()
            VBG_SC_URG_GrabaFormParaCat_Exec(numForm, numPaciente)
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function validaExisteCategorizacion(numForm As String) As String
        validaExisteCategorizacion = "no"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ValidaCategorizacionESI")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                validaExisteCategorizacion = reader("ATA_Estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function buscarDatosConIdentificacion(numForm As String) As CLS_DatosPacienteEsiBD
        buscarDatosConIdentificacion = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDatosCategorizacionESI")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarDatosConIdentificacion = New CLS_DatosPacienteEsiBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function buscarDatosSinIdentificacion(numForm As String) As CLS_DatosPacEsiSinRutBD
        buscarDatosSinIdentificacion = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDatosSinIdentificacion")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarDatosSinIdentificacion = New CLS_DatosPacEsiSinRutBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Public Function obtenerLugarAtencion(numForm As String) As CLS_LugarAtencionBD
        obtenerLugarAtencion = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarLugarAtencion")
        conec.CrearParametro("numerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerLugarAtencion = New CLS_LugarAtencionBD(reader)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Function crearPacienteNuevo(rut As String, detalle As String, sexo As String) As Integer
        crearPacienteNuevo = -1
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..ATAPAC_CrearPaciente_Sin_Info")
        conec.CrearParametro("PAC_PAC_Rut", rut, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_ApellPater", detalle, SqlDbType.VarChar, 20, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Sexo", sexo, SqlDbType.VarChar, 1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                crearPacienteNuevo = reader("PAC_PAC_Numero")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Function buscarDiagnosticoInter(numForm As String) As String
        buscarDiagnosticoInter = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_DiagnosticoPetitorio")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numForm), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarDiagnosticoInter = reader("Descripcion")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Function buscarNombreCategorizador(rutCategoriza As String) As String
        buscarNombreCategorizador = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarNombreCategorizador")
        conec.CrearParametro("RPA_Rut", RTrim(rutCategoriza), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarNombreCategorizador = reader("Nombre")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function desbloquearCamillaTomada(numFormulario As String) As String
        desbloquearCamillaTomada = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_LiberarCamilla")
        conec.CrearParametro("RPA_FOR_NumerFormu", RTrim(numFormulario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                desbloquearCamillaTomada = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Function

    Public Function UsuarioPuedeRealizarTrasladoEntreUrgencias(usuario As String) As String
        UsuarioPuedeRealizarTrasladoEntreUrgencias = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_UsuarioPuedeRealizarTrasladoEntreUrgencias")
        conec.CrearParametro("usuario", RTrim(usuario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                UsuarioPuedeRealizarTrasladoEntreUrgencias = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function obtenerSupervisor(usuario As String) As String
        obtenerSupervisor = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerSupervisor")
        conec.CrearParametro("usuario", RTrim(usuario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerSupervisor = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function anularEgresoUrgencias(numForm As String, usuario As String, causa As String) As String
        anularEgresoUrgencias = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_AnularEgresoUrgencia")
        conec.CrearParametro("RPA_FOR_Usuario", RTrim(usuario), SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_Causa", causa, SqlDbType.VarChar, 8, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                anularEgresoUrgencias = reader("mensaje")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarTipoDiscapacidad(numPaciente As Integer) As String
        buscarTipoDiscapacidad = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarTipoDiscapacidadPaciente")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarTipoDiscapacidad = reader("PAC_PAC_Discapacidad")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function buscarDetalleDiscapacidad(numPaciente As Integer) As String
        buscarDetalleDiscapacidad = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_BuscarDetalleDiscapacidadPaciente")
        conec.CrearParametro("PAC_PAC_Numero", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarDetalleDiscapacidad = reader("DetDiscapacidad")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub ingresarCountDown(numForm As String, timeCountDown As String, timerCount As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GuardarTimeCountDownCategorizacion")
        conec.CrearParametro("RPA_NumerFormu", numForm, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("RPA_TimerCountDown", timeCountDown, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_TimerCount", timerCount, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub UpdateRequestPetitionCenter(correlativo As String, tipoSolicitud As Integer, usuario As String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_UpdateUserSolicitud")
        conec.CrearParametro("correlativo", correlativo, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("tipoSolicitud", tipoSolicitud, SqlDbType.Int, -1, ParameterDirection.Input)
        conec.CrearParametro("usuario", usuario, SqlDbType.VarChar, 10, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function obtenerPercapitaPaciente(numForm As String) As String
        obtenerPercapitaPaciente = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerPercapitaPaciente")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerPercapitaPaciente = reader("DESCRIPCION")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Function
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
            Return retorno

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                   MessageBoxButtons.OK, MessageBoxIcon.Error)
            conec.Cerrar_Conexion()
        End Try

    End Function
    Public Sub grabarArchivoSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                    ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String,
                                    ByVal numform As String, ByVal fechaAdmision As String, ByVal fechaEgreso As String)

        '   Dim dataRetorno As DataTable = New DataTable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GrabarDauRechazado")
        conec.CrearParametro("numeroPaciente", numPac, DbType.Double, 10, ParameterDirection.Input)
        conec.CrearParametro("servicio", servicio, DbType.String, 8, ParameterDirection.Input)
        conec.CrearParametro("rutMedico", rutProfesional, DbType.String, 10, ParameterDirection.Input)
        conec.CrearParametro("archivo", nombreArchivo, DbType.String, 200, ParameterDirection.Input)
        conec.CrearParametro("tipo", tipo, DbType.Int16, 1, ParameterDirection.Input)
        conec.CrearParametro("nombre", nombre, DbType.String, 100, ParameterDirection.Input)
        conec.CrearParametro("numform", numform, DbType.String, 10, ParameterDirection.Input)
        conec.CrearParametro("fechaAdmision", fechaAdmision, DbType.String, -1, ParameterDirection.Input)
        conec.CrearParametro("fechaEgreso", fechaEgreso, DbType.String, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            Dim retorno As String = ""
            While reader.Read
                retorno = reader(0)
            End While
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                   MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        conec.Cerrar_Conexion()
    End Sub
    Public Sub grabarIdentidadPaciente(ByVal numPac As Double, ByVal servicio As String, ByVal nombreArchivo As String, ByVal nombre As String)

        '   Dim dataRetorno As DataTable = New DataTable
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_GrabarIdentidadPaciente")
        conec.CrearParametro("numeroPaciente", numPac, DbType.Double, 10, ParameterDirection.Input)
        conec.CrearParametro("servicio", servicio, DbType.String, 8, ParameterDirection.Input)
        conec.CrearParametro("archivo", nombreArchivo, DbType.String, 200, ParameterDirection.Input)
        conec.CrearParametro("nombre", nombre, DbType.String, 100, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            Dim retorno As String = ""
            While reader.Read
                retorno = reader(0)
            End While
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                   MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        conec.Cerrar_Conexion()
    End Sub
    Public Function DescubrirConexionesFtp() As Dictionary(Of String, Logica.DireccionFtp)
        DescubrirConexionesFtp = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_DescubrirFtp")
        Dim retorno As New Dictionary(Of String, Logica.DireccionFtp)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim direccion As New Logica.DireccionFtp(
                    direccion:=reader("direccion"),
                    usuario:=reader("usuario"),
                    contrasenia:=reader("contrasenia"))
                retorno.Add(reader("nombre"), direccion)
            End While
            DescubrirConexionesFtp = retorno
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                   MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function listadoDauRechazados(dateInicio As Date, dateFin As Date) As List(Of Hashtable)
        Dim inicio As String = Convert.ToDateTime(dateInicio).ToString("dd/MM/yyyy")
        Dim fin As String = Convert.ToDateTime(dateFin).ToString("dd/MM/yyyy")
        listadoDauRechazados = New List(Of Hashtable)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarDauArchivados")
        conec.CrearParametro("DateInicio", inicio, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("DateFin", fin, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                Dim tupla As Hashtable = New Hashtable
                tupla.Add("dgID", reader("ID"))
                tupla.Add("dgDau", reader("FORMULARIO"))
                tupla.Add("dgNombrePac", reader("NPACIENTE"))
                tupla.Add("dgRut", reader("RUT"))
                tupla.Add("dgFechaAdm", reader("FADMISION"))
                tupla.Add("dgFechaEgreso", reader("FEGRESO"))
                tupla.Add("dgFechaArchivo", reader("FECHA"))
                tupla.Add("dgNombreArchivo", reader("NOMBRE"))
                tupla.Add("dgArchivo", reader("ARCHIVO"))
                listadoDauRechazados.Add(tupla)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Function obtenerDiagnosticoCompleto(obtNumForm As String) As String
        obtenerDiagnosticoCompleto = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_Get_diagnostico")
        conec.CrearParametro("RPA_FOR_NumerFormu", obtNumForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerDiagnosticoCompleto = reader("URG_DG_Descripcio")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Function

    Public Function ObtenerTratamientoCompleto(obtNumForm As String) As String
        ObtenerTratamientoCompleto = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_Get_tratamiento_ipd")
        conec.CrearParametro("RPA_FOR_NumerFormu", obtNumForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                ObtenerTratamientoCompleto = reader("URG_TO_Descripcio")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Function

    Public Function BuscarCorrelativoIPD(codges As String, numForm As String, numUsuario As String) As String
        BuscarCorrelativoIPD = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_Get_CorrelativoIPD")
        conec.CrearParametro("COD_Ges", codges, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("PAC_PAC_Numero", numUsuario, SqlDbType.VarChar, -1, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                BuscarCorrelativoIPD = reader("Correlativo")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Function

    Public Function buscarAntecedentesClinicosRegistroAtencion(numPaciente As Integer) As CLS_SubAntecedentesClinicos
        buscarAntecedentesClinicosRegistroAtencion = Nothing
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("ATAPAC_BuscarAntClin_net")
        conec.CrearParametro("NoPac", numPaciente, SqlDbType.Int, 0, ParameterDirection.Input)
        Try
            reader = comando.ExecuteReader
            While reader.Read
                buscarAntecedentesClinicosRegistroAtencion = New CLS_SubAntecedentesClinicos(reader("FactRH"), reader("FactDU"), reader("Coombs"), reader("GSang"), reader("Alerg"), reader("Observacion"),
                                                                          reader("Diabetico"), reader("Hipertenso"), reader("Esquizofrenico"), reader("HIV"), reader("Anticoagulante"),
                                                                          reader("Fiebre"), reader("Epileptico"), reader("Embarazada"), reader("Identifica"),
                                                                          reader("Peso"), reader("Altura"), reader("Cardiopatia"), reader("OncoAdulto"), reader("Dm2"))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function obtenerDiagnosticosCIE10() As Dictionary(Of String, String)
        obtenerDiagnosticosCIE10 = New Dictionary(Of String, String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerDiagnosticosCIE10")

        'AGREGAR LA OPCIÓN POR DEFECTO
        obtenerDiagnosticosCIE10.Add("0", "SELECCIONE DIAGNOSTICO")
        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerDiagnosticosCIE10.Add(reader("CODIGO"), reader("NOMBRE"))

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function obtenerDiagnosticoCIE10Ingresado(numForm As String) As String
        obtenerDiagnosticoCIE10Ingresado = ""
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_ObtenerDiagnosticoCIE10Paciente")
        conec.CrearParametro("@numerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                obtenerDiagnosticoCIE10Ingresado = reader("NOMBRE")

            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function guardarDiagnosticoCIE10Paciente(numForm As String, tipoForm As String, codigoDiag As String) As String
        guardarDiagnosticoCIE10Paciente = "N"
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("URG_GuardarDiagnosticoCIE10Paciente")
        conec.CrearParametro("RPA_FOR_NumerFormu", numForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("@RPA_FOR_TipoFormu", tipoForm, SqlDbType.VarChar, -1, ParameterDirection.Input)
        conec.CrearParametro("@URG_CodDiagnCIE10", codigoDiag, SqlDbType.VarChar, -1, ParameterDirection.Input)

        Try
            reader = comando.ExecuteReader
            While reader.Read
                guardarDiagnosticoCIE10Paciente = reader("estado")
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function


    Public Sub cambiarEstadoEditableEvolucion(numeroFicha As String, correlativo As Integer, esEditable As Boolean, tipo As Integer)
        Dim estado As Integer
        If esEditable Then
            estado = 1
        Else
            estado = 0
        End If
        conec.Conectar_Sin_Datos()
        If tipo = 1 Then
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CambiarEstadoEditableEvolucion")
        Else
            comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_CambiarEstadoEditableTens")
        End If
        conec.CrearParametro("@RPA_FOR_NumerFormu", numeroFicha, SqlDbType.VarChar, 10, ParameterDirection.Input)
        conec.CrearParametro("@TAB_TipoFormuCodigo", "04", SqlDbType.VarChar, 4, ParameterDirection.Input)
        conec.CrearParametro("@correlativo", correlativo, SqlDbType.Int, 20, ParameterDirection.Input)
        conec.CrearParametro("@esEditable", estado, SqlDbType.Bit, -1, ParameterDirection.Input)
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


    Public Function GetItemFromDictionary(ByVal ide As Integer) As String
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_HCE..HCE_GetValorDiccionario") ' REVISAR YA QUE ME ARROJO ERRO ACA, ESPECIFICAMENTE EN EL THROW DE ABAJO
        comando.Parameters.Add(New SqlParameter("@id", ide))
        Dim retorno As String = ""

        Try
            reader = comando.ExecuteReader()

            ' Verificar si hay filas antes de leer
            If reader.HasRows Then
                reader.Read()
                retorno = If(reader(0) IsNot DBNull.Value, reader(0).ToString(), "")
            Else
                retorno = "" ' O puedes lanzar una excepción personalizada si lo prefieres
            End If

            conec.Cerrar_Conexion()
            Return retorno
        Catch ex As Exception
            conec.Cerrar_Conexion()
            Throw ' No uses Throw ex, porque pierdes el stack trace original
        End Try
    End Function

    Public Function getDiagnosticosCOMGES11() As List(Of String)
        Dim retorno As New List(Of String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_Get_Diagnosticos_COMGES_11")
        Try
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
    Public Function getExcluyenteGes() As List(Of String)
        Dim retorno As New List(Of String)
        conec.Conectar_Sin_Datos()
        comando = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetTipoGes")
        Try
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

    Public Function getListaBacteriasResistentes(ByVal numPaciente As Double) As List(Of CLS_BacteriaResistente)
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_HCE..HCE_GetPac_BactResistente")
        comando.Parameters.Add(New SqlParameter("@pacNumero", numPaciente))
        Dim lista As New List(Of CLS_BacteriaResistente)
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            While reader.Read
                lista.Add(New CLS_BacteriaResistente(
                          numeroPaciente:=reader("PAC_Numero"),
                          Id:=reader("Id"),
                          IdBacteria:=reader("IdBacteria"),
                          IdBacteriaTipo:=reader("IdBacteriaTipo"),
                          FechaDeteccion:=reader("FechaDeteccion"),
                          UsuarioDetecta:=reader("UsuarioDetecta"),
                          FechaRegistra:=reader("FechaRegistra"),
                          Vigente:=reader("Vigente"),
                          Bacteria:=reader("Bacteria"),
                          BacteriaTipo:=reader("BacteriaTipo")))
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, caption:=$"Información del sistema",
                            buttons:=MessageBoxButtons.OK, icon:=MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Function getPacientesIndicacionSinProgramar() As List(Of CLS_PacienteIndicacionSinProgramar)
        Dim lista As List(Of CLS_PacienteIndicacionSinProgramar) = New List(Of CLS_PacienteIndicacionSinProgramar)
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_GetPacientesIndicacionSinProgramar")
        Try
            Dim reader = comando.ExecuteReader
            While (reader.Read)
                Dim pacienteIndicacionSinProgramar As CLS_PacienteIndicacionSinProgramar = New CLS_PacienteIndicacionSinProgramar(New CLS_PacienteIndicacionSinProgramarBD(reader))
                lista.Add(pacienteIndicacionSinProgramar)
            End While
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, caption:=$"Información del sistema",
                          buttons:=MessageBoxButtons.OK, icon:=MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Function EnviarMensajeDietTool(ByVal numeroPaciente As Integer, ByVal numeroFormulario As String)
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_EnviarMensageDietTool")
        comando.Parameters.Add(New SqlParameter("@PAC_PAC_Numero", numeroPaciente))
        comando.Parameters.Add(New SqlParameter("@RPA_FOR_NumerFormu", numeroFormulario))
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub setCuidadoNoRealizado(numForm As String, correlativo As String, usuario As String)
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..UNIDAD_EMERGENCIA_SetCuidadoEnfermeriaNoRealizado")
        comando.Parameters.Add(New SqlParameter("@numerFormu", numForm))
        comando.Parameters.Add(New SqlParameter("@correlativo", correlativo))
        comando.Parameters.Add(New SqlParameter("@usuario", usuario))
        Try
            Dim reader As SqlDataReader = comando.ExecuteReader
            conec.Cerrar_Conexion()
        Catch ex As Exception
            conec.Cerrar_Conexion()
            MessageBox.Show(ex.Message, "Información del sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function getCodigoTipoUsuario(ByVal usuario As String) As String
        Dim CodigoTipoUsuario As String = String.Empty
        conec.Conectar_Sin_Datos()
        Dim comando As SqlCommand = conec.CrearComando("BD_ENTI_CORPORATIVA..URG_BuscarTipoUsuario")
        comando.Parameters.Add(New SqlParameter("@Usuario", usuario))
        Try
            reader = comando.ExecuteReader
            If reader.Read() Then
                If Not reader.IsDBNull(reader.GetOrdinal("codigo")) Then
                    CodigoTipoUsuario = reader("codigo").ToString()
                End If
            End If

            Return CodigoTipoUsuario

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Información del sistema",
                       MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""

        Finally
            If reader IsNot Nothing Then
                reader.Close()
            End If
            conec.Cerrar_Conexion()
        End Try

    End Function


End Class








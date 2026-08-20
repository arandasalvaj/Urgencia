Option Strict Off
Option Explicit On


Imports System
Imports System.Diagnostics
Imports System.Threading
Imports System.IO
Imports Solicitario.Clases_Generales
Imports Solicitario.Clases.Farmacia
Imports Solicitario.Clases
'Imports VB = Microsoft.VisualBasic
'Imports cr = CrystalDecisions.CrystalReports.Engine

Public Class CLS_Logica

    'Private Declare Function SQLDataSources Lib "ODBC32.DLL" (ByVal henv As Integer, ByVal fDirection As Short, ByVal szDSN As String, ByVal cbDSNMax As Short, ByRef pcbDSN As Short, ByVal szDescription As String, ByVal cbDescriptionMax As Short, ByRef pcbDescription As Short) As Short
    'Private Declare Function SQLAllocEnv Lib "ODBC32.DLL" (ByRef env As Integer) As Short
    Const SQL_SUCCESS As Integer = 0
    Const SQL_FETCH_NEXT As Integer = 1
    Private Const STATUS_PENDING = &H103&
    Private mAssembly As System.Reflection.Assembly
    Private mLocation As String
    Private mFileVersionInfo As System.Diagnostics.FileVersionInfo
    Private Persistencia As CLS_Persistencia

    Public Function GetRegistroUrgencia(numeroPaciente As Double, numeroEstadia As String) As Dictionary(Of String, String)
        Return Persistencia.GetRegistroUrgencia(numeroPaciente, numeroEstadia)
    End Function

    Private Usuario_Logica As CLS_Usuario

#Region "login" ' Utilizado para la conexión con base de datos
    ''' <summary>
    ''' Devuelve el listado de servidores, K: Nombre del Servidor; V: Ip Servidor
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getListadoServidores() As Dictionary(Of String, String)
        Return Persistencia.GetListadoServidores
    End Function
    ''' <summary>
    ''' Conexión con base de datos
    ''' </summary>
    ''' <param name="Var_Usuario">Usuario de base de datos</param>
    ''' <param name="Var_Contraseña">Contraseña</param>
    ''' <param name="Var_Servidor">Ip del Servidor</param>
    ''' <param name="Var_BaseDatos">Nombre de base de datos</param>
    ''' <param name="Var_Odbc">Nombre del Servidor</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function Crear_Usuario(ByVal Var_Usuario As String, ByVal Var_Contraseña As String, ByVal Var_Servidor As String, ByVal Var_BaseDatos As String, ByVal Var_Odbc As String) As CLS_Usuario
        Dim usuarioBD As CLS_UsuarioBD
        Usuario_Logica = New CLS_Usuario(Var_Usuario, Var_Contraseña, Var_Servidor, Var_BaseDatos, Var_Odbc)
        usuarioBD = Persistencia.Obtener_Usuario(Usuario_Logica)
        Usuario_Logica.odbc = Var_Odbc
        If Not usuarioBD Is Nothing Then
            Crear_Usuario = New CLS_Usuario(usuarioBD.usuarioBD, usuarioBD.contraseñaBD, usuarioBD.servidorBD, usuarioBD.baseDatosBD, usuarioBD.odbcConexionBD)
            'Crear_Usuario = Me.Envia_Usuario(Usuario_Logica)
        Else
            Crear_Usuario = Nothing
        End If
    End Function
#End Region

    Private Paciente As CLS_Paciente
    Public Sub New()
        Persistencia = New CLS_Persistencia()
    End Sub


    Public Sub CargarComboServidores(ByVal combo As ComboBox)
        If combo.Items.Count = 0 Then
            combo.Items.Add("HRA")
            combo.Items.Add("HRA_NEW")
            combo.Items.Add("CALAMA")
            combo.Items.Add("CAN")
            combo.Items.Add("PRAIS_CAL")
            combo.Items.Add("PRAIS_ANT")
            combo.Items.Add("TOCOPILLA")
            combo.Items.Add("RESPALDO BD")
            combo.Items.Add("DESARROLLO")
            combo.Items.Add("DES CALAMA")
            combo.Items.Add("DESARROLLOCAN")
        End If
        combo.SelectedIndex = 0
    End Sub

    Public Function SeleccionaServidor(ByVal Var_Servidor, ByRef Var_BaseDatos) As String
        Select Case Var_Servidor
            Case "HRA"
                SeleccionaServidor = "10.67.84.200"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "HRA_NEW"
                SeleccionaServidor = "10.6.29.54"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "DESARROLLO"
                SeleccionaServidor = "DESARROLLO\COLOSO"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "DES CALAMA"
                SeleccionaServidor = "10.8.87.246"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "SOCOMPA"
                SeleccionaServidor = "10.6.29.54"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "CAN"
                SeleccionaServidor = "10.4.73.14"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "TOCOPILLA"
                SeleccionaServidor = "10.5.52.202"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "CALAMA"
                SeleccionaServidor = "10.5.148.95"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "RESPALDO BD"
                SeleccionaServidor = "10.6.51.56"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "DESARROLLOCAN"
                SeleccionaServidor = "10.4.73.12"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "PRAIS_CAL"
                SeleccionaServidor = "10.8.87.243"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case "PRAIS_ANT"
                SeleccionaServidor = "10.8.87.242"
                Var_BaseDatos = "BD_ENTI_CORPORATIVA"
            Case Else
                SeleccionaServidor = ""
                Var_BaseDatos = ""
        End Select
    End Function

    Public Function getEspec_Derivador(ByVal codDerivador) As List(Of ClsCombo)
        Return Persistencia.getEspec_Derivador(codDerivador)
    End Function

    Public Function LlenarCombo(ByVal Var_Tipo As ClsCombo.Tipocombo) As List(Of ClsCombo)
        Dim ListaCombo As List(Of ClsCombo) = Persistencia.llenarCombo(Var_Tipo)
        LlenarCombo = ListaCombo
    End Function
    Public Sub set_BaseDatos(ByVal Base_de_Datos As String)
        Usuario_Logica.Base_Datos = Base_de_Datos
    End Sub
    Public Function verificarIngcomite_Rut(ByVal rut As String) As Double
        Return Persistencia.verificarIngcomite_Rut(rut)
    End Function

    Public Function ContarSobrecupo(rutProfesional As String, servicio As String, fecha As String) As String
        Return Persistencia.ContarSobrecupo(rutProfesional, servicio, fecha)
    End Function

    Public Function verificarIngcomite_Ficha(ByVal ficha As String) As Double
        Return Persistencia.verificarIngcomite_Ficha(ficha)
    End Function
    Public Function verificar_Rut(ByVal rut As String) As Double
        Return Persistencia.Verificar_Rut(rut)
    End Function
    Public Function Validar_Rut(ByVal rut As String) As Boolean
        Return Persistencia.Validar_Rut(rut)
    End Function
    Public Function obtDatosPaciente(ByVal numeroDePaciente As Double) As CLS_Paciente
        Dim paciente_bd As CLS_PacienteBD
        paciente_bd = Persistencia.buscarDatosPaciente(numeroDePaciente)
        Persistencia.buscarDatosAnexosPaciente(numeroDePaciente, paciente_bd)
        If Not paciente_bd Is Nothing Then
            Paciente = New CLS_Paciente(paciente_bd)
            Paciente.obtNumeroPaciente = numeroDePaciente
            Paciente.antecedentesClinicos = Me.getAntecedenteClinicosDelPaciente(numeroDePaciente)
        Else
            Return Nothing
        End If
        obtDatosPaciente = Paciente
    End Function
    Public Function getAntecedenteClinicosDelPaciente(ByVal numPaciente As Double) As CLS_AntecedenteClinicos
        Dim antecedenteClinicos_bd As CLS_AntecedenteClinicosBD
        Dim antecedenteClinicos As CLS_AntecedenteClinicos = Nothing
        antecedenteClinicos_bd = Persistencia.getAntecedenteClinicosDelPaciente(numPaciente)
        If Not antecedenteClinicos_bd Is Nothing Then
            antecedenteClinicos = New CLS_AntecedenteClinicos(antecedenteClinicos_bd)
        End If
        Return antecedenteClinicos
    End Function
    Public Function BuscarDescripcion(ByVal Var_Tipo As ClsCombo.Tipocombo, ByVal Var_Clave As String) As String
        BuscarDescripcion = Persistencia.BuscarDescripcion(Var_Tipo, Var_Clave)
    End Function
    Public Function getFotoPaciente(ByVal numPaciente As Double) As Image
        Return Persistencia.getFotoPaciente(numPaciente)
    End Function
    Public Function getPacientexFicha(ByVal numeroFicha As Double) As CLS_Paciente
        Dim numeroPaciente As Double
        numeroPaciente = Persistencia.getNumeroPacientexFicha(numeroFicha)
        Return obtDatosPaciente(numeroPaciente)
    End Function


    Friend Function GetMaximoCantDias(servicio As String) As Integer
        Return Persistencia.GetMaximoCantDias(servicio)
    End Function



    Public Function getSolicitudPabellonDelPaciente(ByVal _numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellon
        Dim solicitudPabellon As CLS_SolicitudPabellon = Nothing
        Dim solicitudPabellonBD As CLS_SolicitudPabellonBD

        solicitudPabellonBD = Persistencia.getSolicitudPabellonDelPaciente(_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion)
        If Not solicitudPabellonBD Is Nothing Then
            solicitudPabellon = New CLS_SolicitudPabellon(solicitudPabellonBD)
        End If

        Return solicitudPabellon
    End Function

    Public Function getSolicitudPabellonDelPacienteAmbulatoria(ByVal _numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellon
        Dim solicitudPabellon As CLS_SolicitudPabellon = Nothing
        Dim solicitudPabellonBD As CLS_SolicitudPabellonBD

        solicitudPabellonBD = Persistencia.getSolicitudPabellonDelPacienteAmbulatoria(_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion)
        If Not solicitudPabellonBD Is Nothing Then
            solicitudPabellon = New CLS_SolicitudPabellon(solicitudPabellonBD)
        End If

        Return solicitudPabellon
    End Function

    Public Function getSolicitudPabellonDelPacienteCerrada(ByVal numeroPaciente As Double, ByVal estadia As Double) As List(Of CLS_SolicitudPabellon)
        Dim retorno As New List(Of CLS_SolicitudPabellon)

        For Each sol As CLS_SolicitudPabellonBD In Persistencia.getSolicitudPabellonDelPacienteCerrada(numeroPaciente, estadia)
            retorno.Add(New CLS_SolicitudPabellon(sol))
        Next

        Return retorno
    End Function


    Public Function getPabellonDelPaciente(ByVal _tipoAmbiente As String, ByVal _numFicha As Double, ByVal numPaciente As Double) As List(Of CLS_Pabellon)
        Dim lista_bd As List(Of CLS_PabellonBD)
        Dim lista As New List(Of CLS_Pabellon)
        Dim pabellon_bd As CLS_PabellonBD
        lista_bd = Persistencia.getPabellonDelPaciente(_tipoAmbiente, _numFicha, numPaciente)
        For Each pabellon_bd In lista_bd
            lista.Add(New CLS_Pabellon(pabellon_bd))
        Next
        Return lista
    End Function

    Public Function getServicioDelProfesional(ByVal _ambito As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String) As List(Of CLS_Servicio)
        Dim lista_bd As List(Of CLS_ServicioBD)
        Dim lista As New List(Of CLS_Servicio)
        Dim servicio_bd As CLS_ServicioBD
        lista_bd = Persistencia.getServicioDelProfesional(_ambito, _rutProfesional, _fechaCitac)
        For Each servicio_bd In lista_bd
            lista.Add(New CLS_Servicio(servicio_bd))
        Next
        Return lista
    End Function

    Public Function getServicioDelProfesional(ByVal _rutProfesional As String) As List(Of ClsCombo)
        Return Persistencia.getServicioDelProfesional(_rutProfesional)
    End Function

    Public Function GetTipoProfComite() As List(Of ClsCombo)
        Return Persistencia.GetTipoProfComite()
    End Function

    Friend Function GetDetalleSolicitudPabellon(ide As Integer) As Dictionary(Of Integer, String)
        Return Persistencia.GetDetalleSolicitudPabellon(ide)
    End Function

    Friend Function EsMedicamentoAbiertoEspecial() As Boolean
        Return EsMedicamentoAbiertoEspecial()
    End Function



    Public Function getTiempo() As CLS_Tiempo
        Dim tiempo_bd As CLS_TiempoBD
        tiempo_bd = Persistencia.getTiempo
        getTiempo = New CLS_Tiempo(tiempo_bd)
    End Function

    Public Function getPrivilegionUsuario(ByVal _sistema As String, ByVal _usuarioInterface As CLS_Usuario) As String
        Return Persistencia.getPrivilegionUsuario(_sistema, _usuarioInterface)
    End Function
    Public Function getUsuarioEsOnco(ByVal rutUsuario As String) As Boolean
        Return Persistencia.getUsuarioEsOnco(rutUsuario)
    End Function
    Public Function getTipoProfUsuario(ByVal rutUsuario As String) As String
        Return Persistencia.getTipoProfUsuario(rutUsuario)
    End Function

    Public Function getNombreEstablecimiento() As String
        Return Persistencia.getNombreEstablecimiento()
    End Function
    Public Function getNombreProcedimiento(ByVal _numeroFormulario As String, ByVal _tipoFormulario As String) As String
        Return Persistencia.getNombreProcedimiento(_numeroFormulario, _tipoFormulario)
    End Function
    Public Function getAlergia(ByVal _numPaciente As Double) As String
        Return Persistencia.getAlergia(_numPaciente)
    End Function
    Public Function getFuncionarioRecaudacion(ByVal _loginUsuarioRecaudacion As String) As String
        Return Persistencia.getFuncionarioRecaudacion(_loginUsuarioRecaudacion)
    End Function
    Public Sub grabarFotoPaciente(ByVal numPaciente As Double, ByVal BytesOriginal() As Byte)
        Persistencia.grabarFotoPaciente(numPaciente, BytesOriginal)
    End Sub



    Public Sub setHistorialFicha(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _anamnesis As String, ByVal _examenFisico As String,
    ByVal _diagnostico As String, ByVal _tratamiento As String, ByVal _tipoHce As String, ByVal _tpoEstimadoNSecuandario As String, ByVal _fechaControlInd As String, ByVal _obsAps As String, ByVal _DetalleRayo As String)
        Persistencia.setHistorialFicha(_idHce, _periodo, _anamnesis, _examenFisico, _diagnostico, _tratamiento, _tipoHce, _tpoEstimadoNSecuandario, _fechaControlInd, _obsAps, _DetalleRayo)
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
        Persistencia.setPertinenciaAltaAugePaciente(_codigoServicio, _rutProfesional, _fechaCitac, _numeroPaciente, _pertinente, _pertinenteTiempo, _alta, _auge)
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
        Return Persistencia.getPertinencia(_codigoServicio, _rutProfesional, _fechaCitac, _numeroPaciente)
    End Function

    ''' <summary>
    ''' obtiene el codigo de la especialidad
    ''' </summary>
    ''' <param name="var_codigoServicio">codigo del servicio</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getCodigoEspecialidad(ByVal var_codigoServicio As String) As String
        Return Persistencia.getCodigoEspecialidad(var_codigoServicio)
    End Function
    ''' <summary>
    ''' establece si el paciente se presentó, no se presentó, rechazado
    ''' </summary>
    ''' <param name="var_numeroFolio"></param>
    ''' <param name="var_numeroPaciente"></param>
    ''' <param name="var_estado"></param>
    ''' <remarks></remarks>
    Public Sub setCambioDeEstadoPaciente(ByVal var_numeroFolio As Double, ByVal var_numeroPaciente As Double, ByVal var_estado As String)
        Persistencia.setCambioDeEstadoPaciente(var_numeroFolio, var_numeroPaciente, var_estado)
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
        Persistencia.setEvolucion(_idHce, _periodo, _tipoHce, _numPaciente, _numeroEstadia, _codigoCamaActual, _codigoServicioActual, _rutProfesional)
    End Sub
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
        Persistencia.updEvolucionClinica(_idHce, _periodo, _tipoHce, _evolucion, _fechaEvolucion)
    End Sub
    ''' <summary>
    ''' pregunta si el paciente se encuentra hospitalizado actualmente
    ''' </summary>
    ''' <param name="var_numeroPaciente">id del paciente</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function estaPacienteHospitalizado(ByVal var_numeroPaciente As Double) As Boolean
        Return Persistencia.estaPacienteHospitalizado(var_numeroPaciente)
    End Function

    Public Sub setAntecedentesClinicos(ByVal _numeroPaciente As Double, ByVal _grupoSanguineo As String, ByVal _factorRH As String, ByVal _factorDU As String, ByVal _esAlergico As String, ByVal _observacion As String, ByVal _esHIV As String,
                                       ByVal _esEmbarazada As String, ByVal _esDiabetico As String, ByVal _esHipertenso As String, ByVal _esEpileptico As String, ByVal _esEsquizofrenico As String, ByVal _esDialisis As String,
                                       ByVal _esHemofilico As String, ByVal _esOncoInf As String, ByVal _fiebre As String, ByVal _anticoagulante As String, ByVal _identifica As String, ByVal _descAlergia As String,
                                       ByVal _medicRegular As String, ByVal _descMedRegular As String, ByVal _histCirugia As String, ByVal esPacienteMedioambiental As Boolean?)
        Persistencia.setAntecedentesClinicos(_numeroPaciente, _grupoSanguineo, _factorRH, _factorDU, _esAlergico, _observacion, _esHIV, _esEmbarazada, _esDiabetico, _esHipertenso, _esEpileptico, _esEsquizofrenico, _esDialisis, _esHemofilico, _esOncoInf, _fiebre, _anticoagulante, _identifica, _descAlergia, _medicRegular, _descMedRegular, _histCirugia, esPacienteMedioambiental)
    End Sub



    Public Function AgregarClasDiagnostico(ByVal _desDiagnos As String, ByVal _codigoServicio As String) As String
        Return Persistencia.AgregarClasDiagnostico(_desDiagnos, _codigoServicio)
    End Function
    Public Function EliminarClasDiagnostico(ByVal _desDiagnos As String, ByVal _codigoServicio As String) As String
        Return Persistencia.EliminarClasDiagnostico(_desDiagnos, _codigoServicio)
    End Function

    Public Sub GuardarDiagnosPac(ByVal _numeroPac As Double, ByVal _fechaAten As String, ByVal _fechaAlt As String, ByVal _diag As String, ByVal _profesion As String, ByVal _espe As String)
        Persistencia.GuardarDiagnosEspecialidad(_numeroPac, _fechaAten, _fechaAlt, _diag, _profesion, _espe)
    End Sub



    Public Sub GuardarTextoEpi(ByVal texto As String, ByVal numeropaciente As Double, ByVal estadia As Double, ByVal usuario As String, ByVal codTexto As String, ByVal fechaAlta As DateTime, ByVal HoraAlta As String, ByVal infIntraH As String)

        Persistencia.GuardarTextoEpi(texto, numeropaciente, estadia, usuario, codTexto, fechaAlta, HoraAlta, infIntraH)

    End Sub
    Public Function getMovimientosXNPaciente_AgrupadosPorEspecialidad(ByVal var_numeroPaciente As Double) As List(Of ClsCombo)
        Return Persistencia.getMovimientosXNPaciente_AgrupadosPorEspecialidad(var_numeroPaciente)
    End Function

    Public Function getProcedencia() As List(Of ClsCombo)
        Return Persistencia.getProcedencia()
    End Function
    Public Function getDerivador(ByVal var_codigoProcedencia As String) As List(Of ClsCombo)
        Return Persistencia.getDerivador(var_codigoProcedencia)
    End Function
    Public Function getLugarDeAtencion(ByVal var_codigoServicio As String) As ClsCombo
        Return Persistencia.getLugarDeAtencion(var_codigoServicio)
    End Function

    Public Function getPlantillaExamenLaboratorio(ByVal var_codigoEspecialidad As String) As List(Of ClsCombo)
        Return Persistencia.getPlantillaExamenLaboratorio(var_codigoEspecialidad)
    End Function
    Public Function getProfesionalPorRut(ByVal var_rutProfesional As String) As CLS_Profesional
        Dim _obj_profesionalBD As CLS_ProfesionalBD
        _obj_profesionalBD = Persistencia.getProfesionalPorRut(var_rutProfesional)
        If _obj_profesionalBD Is Nothing Then
            Return Nothing
        Else
            Return New CLS_Profesional(_obj_profesionalBD)
        End If
    End Function
    Public Sub updEstadoPacienteEnNomina(ByVal var_numeroFolio As Double, ByVal var_numeroPaciente As Double, ByVal var_pertinente As String, ByVal var_alta As String,
                                     ByVal var_tipoConsulta As String, ByVal var_tipoEnfermedadCronica As String)
        Persistencia.updEstadoPacienteEnNomina(var_numeroFolio, var_numeroPaciente, var_pertinente, var_alta, var_tipoConsulta, var_tipoEnfermedadCronica)
    End Sub

    Public Sub guardarSolicitudExamenLaboratorio(ByVal var_CodExamen As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.guardarSolicitudExamenLaboratorio(var_CodExamen, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)

    End Sub
    Public Sub guardarSolicitudProced(ByVal var_CodProced As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.guardarSolicitudProced(var_CodProced, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)

    End Sub
    Public Sub guardarSolicitudExamenRayo(ByVal var_CodExamenRayo As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.guardarSolicitudExamenRayo(var_CodExamenRayo, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)
    End Sub
    Public Function guardarSolHospi(ByVal _numeroPaciente, ByVal _codigoEspecialidadaRegistrar, ByVal _rutProfesional, ByVal FechaCitacion,
       ByVal _motHospi, ByVal _prioHospi, ByVal _otroDia, ByVal _hemograma, ByVal _vhs, ByVal _glicemia, ByVal _orina, ByVal _baciloscopia, ByVal _ureico,
       ByVal _coagulacion, ByVal _diagnostico, ByVal _eeg, ByVal _endoscopia, ByVal _biopsia, ByVal _otroEco, ByVal _causalUrgencia, ByVal _examenRealizar,
       ByVal _tratamientos, ByVal requiereDonantes, ByVal cantDonantes)
        Return Persistencia.guardarSolHospi(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, FechaCitacion,
         _motHospi, _prioHospi, _otroDia, _hemograma, _vhs, _glicemia, _orina, _baciloscopia, _ureico, _coagulacion, _diagnostico,
         _eeg, _endoscopia, _biopsia, _otroEco, _causalUrgencia, _examenRealizar, _tratamientos, requiereDonantes, cantDonantes)
    End Function
    Public Function guardarConsentimientoInformado(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal _FechaCitacion As String,
                                                   ByVal _PRE_Codigo As String, ByVal _Proced_Interv As String, ByVal _Diagnostico As String, ByVal _UrgenciaVital As Boolean, ByVal _NombreTestigo_UV As String,
                                                   ByVal _RutTestigo_UV As String, ByVal _AceptaProc As Boolean, ByVal _RechazaProc As Boolean, ByVal _CausaReqRepresent As Integer,
                                                   ByVal _FechaRevocacion As String, ByVal _RevocacionAcepta As Boolean, ByVal _RevocacionRechaza As Boolean, ByVal _quienFirma As String,
                                                   ByVal _nombreRep As String, ByVal _apellPatRep As String, ByVal _apellMatRep As String, ByVal _rutRep As String, ByVal _relacionPac As String) As String

        Return Persistencia.guardarConsentimientoInformado(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, _FechaCitacion, _PRE_Codigo, _Proced_Interv, _Diagnostico, _UrgenciaVital,
                                                            _NombreTestigo_UV, _RutTestigo_UV, _AceptaProc, _RechazaProc, _CausaReqRepresent, _FechaRevocacion, _RevocacionAcepta,
                                                            _RevocacionRechaza, _quienFirma, _nombreRep, _apellPatRep, _apellMatRep, _rutRep, _relacionPac)
    End Function
    Public Function guardarSolicitudPabellon(ByVal idListaEspera As Int64?, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal FechaCitacion As DateTime, ByVal _CodigoFonasa As String, ByVal _Detalle As String, ByVal _Anestesia As String, ByVal _Cirujano As String, ByVal _Ayudante As String, ByVal _FechaSol As String, ByVal _Hora As String, ByVal _CodigoFonasa_2 As String, ByVal _CodigoFonasa_3 As String, ByVal plano1 As String, ByVal plano2 As String, ByVal plano3 As String, ByVal extremidad1 As String, ByVal extremidad2 As String, ByVal extremidad3 As String, ByVal estadia1 As Double, ByVal estadia2 As Double, ByVal estadia3 As Double, ByVal diagnostico As String, ByVal esOncologico As String, ByVal necesidadEspecial As String, ByVal ambito As String, Optional ByVal nEstad As Integer = 0, Optional ByVal ide As Double = 0, Optional ByVal esGes As Boolean = False) As String
        Return Persistencia.guardarSolicitudPabellon(idListaEspera, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, FechaCitacion, _CodigoFonasa, _Detalle, _Anestesia, _Cirujano, _Ayudante, _FechaSol, _Hora, _CodigoFonasa_2, _CodigoFonasa_3, plano1, plano2, plano3, extremidad1, extremidad2, extremidad3, estadia1, estadia2, estadia3, diagnostico, esOncologico, necesidadEspecial, ambito, nEstad, ide, esGes)
    End Function

    Public Function mostrarBotonListaEspera(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal FechaCitacion As String) As Boolean
        Return Persistencia.mostrarBotonListaEspera(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, FechaCitacion)
    End Function

    Public Function guardarSolicitudInterconsulta(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal _FechaCitacion As String, ByVal _establecimiento As String, ByVal _especialidad As String, ByVal _tipoEnvioConsulta As String, ByVal _otro As String, ByVal _fundamentoDiagno As String, ByVal _ExamenReali As String) As String
        Return Persistencia.guardarSolicitudInterconsulta(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, _FechaCitacion, _establecimiento, _especialidad, _tipoEnvioConsulta, _otro, _fundamentoDiagno, _ExamenReali)
    End Function
    Public Sub eliminarSolicitudExamenLaboratorio(ByVal var_CodExamen As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.eliminarSolicitudExamenLaboratorio(var_CodExamen, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)

    End Sub
    Public Sub eliminarSolicitudProcedimiento(ByVal var_Codproc As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.eliminarSolicitudProcedimiento(var_Codproc, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)

    End Sub
    Public Function eliminarSolicitudInterConsulta(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        Return Persistencia.eliminarSolicitudInterConsulta(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)
    End Function

    Public Function eliminarSolicitudHospitalizacion(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        Return Persistencia.eliminarSolicitudHospitalizacion(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)
    End Function


    Public Function eliminarConsentimientoInformado(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String) As String
        Return Persistencia.eliminarConsentimientoInformado(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)
    End Function

    Public Sub eliminarSolicitudExamenRayo(ByVal var_CodExamenRayo As String, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String)
        Persistencia.eliminarSolicitudExamenRayo(var_CodExamenRayo, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)

    End Sub


    Public Function generarNomina(ByVal var_servicio As String, ByVal var_medico As String, ByVal var_fecha As String) As String
        Return Persistencia.generarNomina(var_servicio, var_medico, var_fecha)
    End Function


    Public Function EliminarDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal NumeroCorrelativo As String) As Boolean
        EliminarDiagnostico = Persistencia.EliminarDiagnostico(NumeroPaciente, NumeroEstadia, NumeroCorrelativo)
    End Function
    Public Function EliminarRegistroDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal IdDiagnostico As String) As Boolean
        EliminarRegistroDiagnostico = Persistencia.EliminarRegistroDiagnostico(NumeroPaciente, NumeroEstadia, IdDiagnostico)
    End Function
    Public Function ObtenerDetallesEpicrisis(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTexto As String) As String
        ObtenerDetallesEpicrisis = Persistencia.ObtenerDetallesEpicrisis(NumeroPaciente, NumeroEstadia, CodigoTexto)
    End Function
    Public Function LlenarListaDindoClavien() As Hashtable
        LlenarListaDindoClavien = Persistencia.LlenarListaDindoClavien()
    End Function
    Public Function ObtieneMedicos() As DataSet
        ObtieneMedicos = Persistencia.ObtieneMedicos()
    End Function
    Public Function ObtieneMedicoTratante(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As CLS_Medico
        ObtieneMedicoTratante = Persistencia.ObtieneMedicoTratante(NumeroPaciente, NumeroEstadia)
    End Function
    Public Function ObtenerTipoDiagnostico() As DataSet
        ObtenerTipoDiagnostico = Persistencia.ObtenerTipoDiagnostico
    End Function
    Public Function ObtenerDiagnostico() As DataSet
        ObtenerDiagnostico = Persistencia.ObtenerDiagnostico
    End Function
    Public Function ObtieneDiagnosticoPorCodigo() As DataSet
        ObtieneDiagnosticoPorCodigo = Persistencia.ObtenerDiagnosticoPorCodigo
    End Function
    Public Function ObtenerDiagnosticoPaciente(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As IList(Of CLS_DiagnosticoPaciente)
        ObtenerDiagnosticoPaciente = Persistencia.ObtenerDiagnosticoPaciente(NumeroPaciente, NumeroEstadia)
    End Function
    Public Function ObtenerFechaHospitalizacion() As CLS_Fechas
        ObtenerFechaHospitalizacion = Persistencia.ObtenerFechaHospitalizacion()
    End Function
    Public Function BuscarDiagnosticosSC(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As IList(Of CLS_DiagnosticoPacienteSinCodigo)
        BuscarDiagnosticosSC = Persistencia.BuscarDiagnosticosSC(NumeroPaciente, NumeroEstadia)
    End Function
    Public Function Actualizar_Medico(ByVal PAC_PAC_Numero As String, ByVal ATC_EST_Numero As String, ByVal RutMedico As String) As Boolean
        Actualizar_Medico = Persistencia.Actualizar_Medico(PAC_PAC_Numero, ATC_EST_Numero, RutMedico)
    End Function
    Public Function GuardarEpicrisis(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTipoTexto As String, ByVal Descripcion As String, ByVal Fecha As String, ByVal Hora As String, ByVal Infeccion As String) As Boolean ', Linea2 As String, Linea3 As String, Linea4 As String, Linea5 As String)
        GuardarEpicrisis = Persistencia.GuardarEpicrisis(NumeroPaciente, NumeroEstadia, CodigoTipoTexto, Descripcion, Fecha, Hora, Infeccion)
    End Function
    Public Function IngresarRegistroDiagnostico(ByVal Correlativo As String, ByVal FechaDiagnostico As String, ByVal CodigoTipodiagnostico As String, ByVal CodigoDiagnostico As String, ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal ObservacionesDiagn As String) As Boolean
        IngresarRegistroDiagnostico = Persistencia.IngresarRegistroDiagnostico(Correlativo, FechaDiagnostico, CodigoTipodiagnostico, CodigoDiagnostico, NumeroPaciente, NumeroEstadia, ObservacionesDiagn)
    End Function
    Public Function ObtenerCorrelativoDiagnostico(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String) As String
        ObtenerCorrelativoDiagnostico = Persistencia.ObtenerCorrelativoDiagnostico(NumeroPaciente, NumeroEstadia)
    End Function
    Public Function IngresarRegistroDiagnosticoSinCodigo(ByVal NumeroPaciente As String, ByVal NumeroEstadia As String, ByVal CodigoTipodiagnostico As String, ByVal Diagnostico As String, ByVal FechaDiag As String, ByVal ID_Diagnostico As String, ByVal ObservacionesDiagn As String) As Boolean
        IngresarRegistroDiagnosticoSinCodigo = Persistencia.IngresarRegistroDiagnosticoSinCodigo(NumeroPaciente, NumeroEstadia, CodigoTipodiagnostico, Diagnostico, FechaDiag, ID_Diagnostico, ObservacionesDiagn)
    End Function
    Public Function getMiembrosComite(ByVal codEspecialidad As String) As List(Of ClsCombo)
        Return Persistencia.getMiembrosComite(codEspecialidad)
    End Function


    Public Sub EliminarIntegrantes(ByVal Id As Integer, ByVal _integrantesEliminar As String)
        Persistencia.EliminarIntegrantes(Id, _integrantesEliminar)
    End Sub
    Public Sub EliminarEspecProxCita(ByVal Id As Integer, ByVal _CitacEliminar As String)
        Persistencia.EliminarEspecProxCita(Id, _CitacEliminar)
    End Sub

    Public Function getProblemasGes() As List(Of ClsCombo)
        Return Persistencia.getProblemasGes()
    End Function
    Public Function getCausasExcep(ByVal tipo As String) As List(Of ClsCombo)
        Return Persistencia.getCausasExcep(tipo)
    End Function

    Public Function getNombresFarmacos(ByVal tipoProf As String, ByVal bodega As String) As List(Of String)
        Return Persistencia.getNombresFarmacos(tipoProf, bodega)
    End Function

    Public Function EsComite(ByVal codEspecialidad As String) As Boolean
        Return Persistencia.EsComite(codEspecialidad)
    End Function
    Public Function EsPacienteOncologico(ByVal numeroPac) As Boolean
        Return Persistencia.EsPacienteOncologico(numeroPac)
    End Function
    Public Function GrabarTipoIntegrante(ByVal tipo As String) As Integer
        Return Persistencia.GrabarTipoIntegrante(tipo)
    End Function


    'Valida la password del usuario
    Public Function ValidaPassword(ByVal login As String) As Boolean
        Return Persistencia.ValidaPassword(login)
    End Function
    Public Function GrabaObservaciones(ByVal Receta As Double, ByVal NumeroPaciente As Double, ByVal TipoReceta As Integer, ByVal Reposo As String, ByVal Regimen As String, ByVal Ventilacion As String) As Boolean
        Return Persistencia.GrabaObservaciones(Receta, NumeroPaciente, TipoReceta, Reposo, Regimen, Ventilacion)
    End Function


    Public Function getFichasOncologicas(ByVal key As String) As List(Of ClsCombo)
        Return Persistencia.getFichasOncologicas(key)
    End Function

    Public Function getDocumentoOncologico(ByVal key As String) As List(Of Dictionary(Of String, String))
        Return Persistencia.getDocumentoOncologico(key)
    End Function

    Public Function grabaOrdenQuimio(ByVal comite As String, ByVal orden As String, ByVal peso As String, ByVal talla As String, ByVal sc As String) As String
        Return Persistencia.grabaOrdenQuimio(comite, orden, peso, talla, sc)
    End Function
    Public Function grabaOrdenQuimio(ByVal ide As String, ByVal comite As String, ByVal orden As String, ByVal peso As String, ByVal talla As String, ByVal sc As String) As String
        Return Persistencia.grabaOrdenQuimio(ide, comite, orden, peso, talla, sc)
    End Function
    Public Function grabarDetalleOrdenQuimico(ByVal ide_sec As String, ByVal ide_exa As String, ByVal val As String, ByVal pos As Integer) As Boolean
        Return Persistencia.grabarDetalleOrdenQuimico(ide_sec, ide_exa, val, pos)
    End Function

    Public Function getCabeceraPacienteOnco(ByVal numPac As Integer) As Dictionary(Of String, String)
        Return Persistencia.getCabeceraPacienteOnco(numPac)
    End Function

    Public Function getIdFichasOncologicas(ByVal numPac As Integer) As List(Of Int64)
        Return Persistencia.getIdFichasOncologicas(numPac)
    End Function
    Public Function getIdIngresosRT(ByVal numPac As Integer) As List(Of Int64)
        Return Persistencia.getIdIngresosRT(numPac)
    End Function


    Public Function borrarFicha(ByVal _numFicha As Int64) As Boolean
        Return Persistencia.borrarFicha(_numFicha)
    End Function
    Public Function getDatosComiteForFicha(ByVal ide As Int64) As List(Of String)
        Return Persistencia.getDatosComiteForFicha(ide)
    End Function

    Public Function getHeaderOrdenOnco(ByVal ideOrden As Int64) As Dictionary(Of String, String)
        Return Persistencia.getHeaderOrdenOnco(ideOrden)
    End Function
    Public Function getDetalleOrdenOnco(ByVal ideOrden As Int64) As Dictionary(Of Int64, String())
        Return Persistencia.getDetalleOrdenOnco(ideOrden)
    End Function
    Public Function getMedicamentosOrdenOnco(ByVal ideOrden As Int64) As List(Of Dictionary(Of String, String))
        Return Persistencia.getMedicamentosOrdenOnco(ideOrden)
    End Function
    Public Function borrarIngresoOnco(ByVal _numIngreso As Int64) As Boolean
        Return Persistencia.borrarIngresoOnco(_numIngreso)
    End Function


    Public Function getTodasSecciones() As List(Of ClsCombo)
        Return Persistencia.getTodasSecciones()
    End Function

    Public Function generarNuevaPlantilla(ByVal idPadre As String, ByVal valor As String) As Int32
        Return Persistencia.generarNuevaPlantilla(idPadre, valor)
    End Function
    Public Function borrarDetallePlantilla(ByVal id As String) As Boolean
        Return Persistencia.borrarDetallePlantilla(id)
    End Function
    Public Function grabarDetallePlantilla(ByVal idPlantilla As String, ByVal ideSeccion As String, ByVal valor As String, ByVal contador As Integer) As Boolean
        Return Persistencia.grabarDetallePlantilla(idPlantilla, ideSeccion, valor, contador)
    End Function
    Public Function grabarMedicamentoPlantilla(ByVal nombre As String,
                                               ByVal idPadre As String,
                                               ByVal dosisSugerida As String,
                                               ByVal diasAdministracion As String,
                                               ByVal dilucionVolumen As String,
                                               ByVal dosisAdministrado As String,
                                               ByVal tiempoAdministrado As String,
                                               ByVal cantidadDias As String) As Boolean
        Persistencia.grabarMedicamentoPlantilla(nombre,
                                                idPadre,
                                                dosisSugerida,
                                                diasAdministracion,
                                                dilucionVolumen,
                                                dosisAdministrado,
                                                tiempoAdministrado,
                                                cantidadDias)
    End Function

    Public Function Cargarprofesionales(ByVal rutUsuario As String, ByVal login As String) As List(Of ClsCombo)
        Return Persistencia.Cargarprofesionales(rutUsuario, login)
    End Function

    Public Function GetInformeEstaFinalizado(ByVal _NroInicial As String, ByVal _anio As String, ByVal _bandera As String, ByVal _pac_numero As Double) As String
        Return Persistencia.GetInformeEstaFinalizado(_NroInicial, _anio, _bandera, _pac_numero)
    End Function

    Public Function getUsuario() As CLS_Usuario
        Return Me.Usuario_Logica
    End Function

    Public Function siclopePodraGrabar(ByVal fecha As DateTime) As Boolean
        Return Persistencia.siclopePodraGrabar(fecha)
    End Function
    Public Function eliminarSolicitudPabellon(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String, ByVal solicitud As CLS_SolicitudPabellon) As String
        Persistencia.eliminarListaEsperaPabellon(_numeroPaciente, solicitud)
        Return Persistencia.eliminarSolicitudPabellon(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion)
    End Function

    Public Function getEnfermedadesCronicasPaciente(ByVal numeroFicha As String) As Dictionary(Of String, String)
        Return Persistencia.getEnfermedadesCronicasPaciente(numeroFicha)
    End Function

    Public Sub guardarEnfermedadesCronicaPaciente(ByVal numeroFicha As String, ByVal codEnfermedad As String, ByVal usuario As String)
        Persistencia.guardarEnfermedadesCronicaPaciente(numeroFicha, codEnfermedad, usuario)
    End Sub

    Public Sub eliminarEnfermedadesCronicaPaciente(ByVal numeroPaciente As String, ByVal codEnfermedad As String)
        Persistencia.eliminarEnfermedadesCronicaPaciente(numeroPaciente, codEnfermedad)
    End Sub

    Public Function getNow() As DateTime
        Return Persistencia.getNow()
    End Function


    Public Function getPlanillaExamenesLaboratorio() As DataTable
        Return Persistencia.getPlanillaExamenesLaboratorio
    End Function

    Public Function getHospitalesV2(ByVal codRegion As String) As Dictionary(Of Integer, String)
        Return Persistencia.getHospitalesV2(codRegion)
    End Function

    Public Function getServiciosV2() As Dictionary(Of String, String)
        Return Persistencia.getServiciosV2()
    End Function



    Public Function getCausaConsentimientoInformado(ByVal rutProfesional As String) As List(Of String)
        Return Persistencia.getCausaConsentimientoInformado(rutProfesional)
    End Function



    Public Function getNumeroEstadiaPrehospitalizacion(ByVal numeroPaciente As Double, ByVal servicio As String,
                                                       ByVal especialidad As String, ByVal fechaPosible As DateTime) _
                                                As Integer
        Return Persistencia.getNumeroEstadiaPrehospitalizacion(numeroPaciente, servicio, especialidad, fechaPosible)
    End Function

    Public Function getRegiones() As Dictionary(Of String, String)
        Return Persistencia.getRegiones
    End Function

    Public Function getAbreviaturas() As Dictionary(Of String, String)
        Return Persistencia.getAbreviaturas
    End Function

    Public Sub grabarAbreviatura(ByVal id As String, ByVal texto As String)
        Persistencia.grabarAbreviatura(id, texto)
    End Sub

    Public Sub grabarOpcionesUsuario(ByVal rut As String, ByVal textoGrande As Boolean)
        Persistencia.grabarOpcionesUsuario(rut, textoGrande)
    End Sub

    Public Function getOpcionesUsuario(ByVal rut As String) As Boolean
        Return Persistencia.getOpcionesUsuario(rut)
    End Function



    Public Function getPdfPorProcedimiento(ByVal idProcedimiento As String) As String
        Return Persistencia.getPdfPorProcedimiento(idProcedimiento)
    End Function

    Public Function getMensajeUltimoGes(ByVal numeroPaciente As Double, ByVal idServicio As String) As String
        Return Persistencia.getMensajeUltimoGes(numeroPaciente, idServicio)
    End Function



    Public Sub grabarArchivoSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                   ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String)
        Persistencia.grabarArchivoSiclope(numPac, servicio, rutProfesional, nombreArchivo, tipo, nombre)
    End Sub

    Public Function getImagenSiclope(ByVal numPac As Double, ByVal tipo As Integer) As List(Of CLS_Imagen)
        Return Persistencia.getArchivoSiclope(numPac, tipo)
    End Function

    Public Function test() As String
        Return Persistencia.test
    End Function

    Public Function getServiciosAll() As Dictionary(Of String, String)
        Return Persistencia.getServiciosAll
    End Function

    Public Function getMereceTimbre(ByVal numeroPaciente As Double, ByVal ahora As DateTime) As Boolean
        Return Persistencia.getMereceTimbre(numeroPaciente, ahora)
    End Function

    Public Function getUnidadMedida(ByVal codigoMaterial As String) As String
        Return Persistencia.getUnidadMedida(codigoMaterial)
    End Function

    Public Function getSala(ByVal cama As String)
        Return Persistencia.getSala(cama)
    End Function

    Public Function getFarmacoNoProgramado(ByVal id As String) As CLS_FarmacoNoProgramado
        Return Persistencia.getFarmacoNoProgramado(id)
    End Function

    Public Function getSiEsHospitalNuevo() As Boolean
        Return Persistencia.getSiEsHospitalNuevo
    End Function

    'LÓGICA PARA PROGRAMACIÓN --- RBC 12/07/17 12:37:00
    Public Function getActividades() As List(Of ClsCombo)
        Return Persistencia.getActividades()
    End Function

    Public Function getBloquesHorarios() As List(Of ClsCombo)
        Return Persistencia.getBloquesHorarios()
    End Function

    Public Function insertarProgramacionActividad(ByVal numEstadia As Integer,
                                             ByVal numPaciente As Integer,
                                             ByVal codPrestacion As String,
                                             ByVal usuario As String,
                                             ByVal fechaProg As DateTime) As Integer
        Return Persistencia.insertarProgramacionActividad(numEstadia, numPaciente, codPrestacion, usuario, fechaProg)
    End Function

    Public Function GetProgramacionEnfermeria(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        Return Persistencia.GetProgramacionEnfermeria(fecha, numPaciente, numEstadia)
    End Function

    Public Sub insertarEjecucionActividad(ByVal idProgramacion As Integer,
                                         ByVal horaProgramada As DateTime)
        Persistencia.insertarEjecucionActividad(idProgramacion, horaProgramada)
    End Sub



    Public Function ObtenerCIE10Tabulares() As Dictionary(Of String, String)
        Return Persistencia.ObtenerCIE10Tabulares
    End Function

    Public Function ObtenerCIE10Grupos(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Return Persistencia.ObtenerCIE10Grupos(inicial, final)
    End Function

    Public Function ObtenerCIE10Categorias(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Return Persistencia.ObtenerCIE10Categorias(inicial, final)
    End Function

    Public Function ObtenerCIE10SubCategorias(ByVal categoria As String) As Dictionary(Of String, String)
        Return Persistencia.ObtenerCIE10SubCategorias(categoria)
    End Function

    Public Function ObtenerCIE10SubCategoriasBusquedaLibre(ByVal patron As String) As Dictionary(Of String, String)
        Return Persistencia.ObtenerCIE10SubCategoriasBusquedaLibre(patron)
    End Function

    Public Sub GrabarIndicacionEnfermeria(numPac As Double, numEst As Double, actividad As String, observacion As String)
        Persistencia.GrabarIndicacionEnfermeria(numPac, numEst, actividad, observacion)
    End Sub

    Public Function tienePermisoRegistroHospitalizacion(opcion As Integer) As Boolean
        Return Persistencia.tienePermisoRegistroHospitalizacion(opcion)
    End Function

    Public Sub eliminarActividad(id As Integer)
        Persistencia.eliminarActividad(id)
    End Sub

    Public Function getIndicacionesMedicas() As List(Of ClsCombo)
        Return Persistencia.getIndicacionesMedicas()
    End Function

    Public Sub GrabarIndicacionMedicaNF(numPac As Double, numEst As Double, actividad As String, observacion As String)
        Persistencia.GrabarIndicacionMedicaNF(numPac, numEst, actividad, observacion)
    End Sub

    Public Function getProgrIndicMNF(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        Return Persistencia.getProgrIndicMNF(fecha, numPaciente, numEstadia)
    End Function

    Sub GrabarIndicacionMedicaNF(glosa As String)
        Persistencia.GrabarIndicacionMedicaNF(glosa)
    End Sub

    Public Sub suspenderActividad(idIndicacion As String)
        Persistencia.suspenderActividad(idIndicacion)
    End Sub

    Public Sub reactivarActividad(idIndicacion As String)
        Persistencia.reactivarActividad(idIndicacion)
    End Sub

    Public Function getNombreUsuario(user As String) As String
        Return Persistencia.getNombreUsuario(user)
    End Function

    Public Function PersonaPerteneceServicio(servicio As String, rutProfesional As String) As Boolean
        Return Persistencia.PersonaPerteneceServicio(servicio, rutProfesional)
    End Function


    Public Function SetToken() As KeyValuePair(Of String, String)
        Return Persistencia.SetToken()
    End Function

    Public Function GetUrlReportabilidadWeb() As String
        Return Persistencia.GetUrlReportabilidadWeb()
    End Function

    Public Function EsProfAutorizadoParaInvalidarSolicitudGes(ByVal usuario As String) As Boolean
        Return Persistencia.EsProfAutorizadoParaInvalidarSolicitudGes(usuario)
    End Function

    Public Function EsGesInvalido(ByVal IDHce As Int32) As Boolean
        Return Persistencia.EsGesInvalido(IDHce)
    End Function

    Public Function InvalidaGes(ByVal IDHce As Int32, ByVal codMotivo As String, ByVal explicacionMotivo As String, ByVal tipo As Integer, ByVal periodoHce As Integer) As Boolean
        Return Persistencia.InvalidaGes(IDHce, codMotivo, explicacionMotivo, tipo, periodoHce)
    End Function

    Public Function InvalidaGesPorDesfaseFecha(ByVal IDHce As Int32, ByVal nuevaFecha As DateTime, ByVal tipo As Integer, ByVal periodoHce As Integer) As Int32
        Return Persistencia.InvalidaGesPorDesfaseFecha(IDHce, nuevaFecha, tipo, periodoHce)
    End Function

    Public Function getListaMotivosInvalidacionGes() As List(Of ClsCombo)
        Return Persistencia.getListaMotivosInvalidacionGes()
    End Function

    Public Function getMotivosGES() As List(Of ClsCombo)
        Return Persistencia.getMotivosGES()
    End Function

    Public Function ValidaExtremidad(ByVal _prestacion As String) As String
        Return Persistencia.ValidaExtremidad(_prestacion)
    End Function

    Public Function getPrestaciones() As List(Of KeyValuePair(Of String, String))
        Return Persistencia.getPrestaciones
    End Function

    Public Function getPlanoPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Return Persistencia.getPlanoPrestacion(prestacion)
    End Function

    Public Function getExtremidadPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Return Persistencia.getExtremidadPrestacion(prestacion)
    End Function
    Public Function ValidaLateralidad(ByVal _prestacion As String) As String
        Return Persistencia.ValidaLateralidad(_prestacion)
    End Function
    Public Function getPrestacionesSmart(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Return Persistencia.getPrestacionesSmart(texto)
    End Function
    Public Function getLock(ByVal fechaSolicitud As DateTime) As Boolean
        Return Persistencia.getLock(fechaSolicitud)
    End Function
    Public Function getSearchCie10(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Return Persistencia.getSearchCie10(texto)
    End Function
    Public Function pabellonDebeRegistrarListaEspera(ByVal prestacion As String, ByVal pac As Double) As String
        Return Persistencia.pabellonDebeRegistrarListaEspera(prestacion, pac)
    End Function
    Public Sub AsociaDiagnosticoLE(ByVal _numero, ByVal lb_codigo, ByVal _estadia)
        Persistencia.AsociaDiagnosticoLE(_numero, lb_codigo, _estadia)
    End Sub
    Public Sub asociaPrestacionLE(ByVal _numero, ByVal lb_codPrestacion, ByVal _estadia, ByVal ges, ByVal onco, ByVal idListaEspera)
        Persistencia.asociaPrestacionLE(_numero, lb_codPrestacion, _estadia, ges, onco, idListaEspera)
    End Sub
    Public Function GrabarLE(ByVal numero, ByVal fecha, ByVal estadia, ByVal extremidad, ByVal plano, ByVal esGes, ByVal diagnostico, ByVal especialidad) As Int64?
        Return Persistencia.GrabarLE(numero, fecha, estadia, extremidad, plano, esGes, diagnostico, especialidad)
    End Function
    Public Sub grabarDiagnosticoLE(ByVal _codigo, ByVal _Fecha, ByVal _tipo, ByVal _numero, ByVal _estadia, ByVal _usuario)
        Persistencia.grabarDiagnosticoLE(_codigo, _Fecha, _tipo, _numero, _estadia, _usuario)
    End Sub
    Public Function getDiagnosticoAsociado(ByVal numPaciente As Double, ByVal rutProfesional As String, ByVal codEspecialidad As String) As CLS_Diagnostico

        Dim diagnostico_bd As CLS_DiagnosticoBD
        Dim diagnostico As CLS_Diagnostico
        diagnostico_bd = Persistencia.getDiagnosticoAsociado(numPaciente, rutProfesional, codEspecialidad)
        If Not diagnostico_bd Is Nothing Then

            diagnostico = New CLS_Diagnostico(diagnostico_bd)
            diagnostico.getDes_diagnos = diagnostico_bd.getDes_diagnos
            Return diagnostico
        End If
        Return Nothing

    End Function

End Class
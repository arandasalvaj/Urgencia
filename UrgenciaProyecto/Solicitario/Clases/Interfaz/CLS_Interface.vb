Imports System.IO
Imports Solicitario.Clases_Generales

Public Class CLS_Interface
    Private Logica As CLS_Logica
    Private Usuario_Interfase As CLS_Usuario
    'Private Menu As MenuPrincipal
    Private Servidor As String
    Private dt As New DataTable
    Public _loginUsuario As String
    Public interfaz As CLS_Interface
    Public _usuarioGlobal As CLS_Usuario
    Sub New()
        Logica = New CLS_Logica()
    End Sub

#Region "Login" ' Utilizado para la conexión con base de datos
    ''' <summary>
    ''' Devuelve el listado de servidores, K: Nombre del Servidor; V: Ip Servidor
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function getListadoServidores() As Dictionary(Of String, String)
        Return Logica.getListadoServidores
    End Function

    Public Function GetRegistroUrgencia(numeroPaciente As Double, numeroEstadia As String) As Dictionary(Of String, String)
        Return Logica.GetRegistroUrgencia(numeroPaciente, numeroEstadia)
    End Function

    ''' <summary>
    ''' Conexión con base de datos
    ''' </summary>
    ''' <param name="usuario">Usuario de base de datos</param>
    ''' <param name="password">Contraseña</param>
    ''' <param name="Servidor">Ip del Servidor</param>
    ''' <param name="odbc">Nombre del Servidor</param>
    ''' <returns>Usuario logeado</returns>
    ''' <remarks></remarks>
    Public Function Crear_Usuario(ByVal usuario As String, ByVal password As String, ByVal Servidor As String, ByVal odbc As String) As CLS_Usuario
        Return Logica.Crear_Usuario(usuario, password, Servidor, "BD_ENTI_CORPORATIVA", odbc)
    End Function
    Public Function Get_DatosUsuario(ByVal usuario As CLS_Usuario) As String
        Dim privilegioUsuario As String = interfaz.getPrivilegionUsuario("40", usuario)
        Usuario_Interfase = New CLS_Usuario(usuario)
        _loginUsuario = usuario.usuario
        Usuario_Interfase.privilegio = privilegioUsuario
        ' Usuario_Interfase.esOncologico = interfaz.getUsuarioEsOnco()
        'Usuario_Interfase.TipoProfesional = interfaz.getTipoProfUsuario
        _usuarioGlobal = Usuario_Interfase
        _usuarioGlobal._letraGrande = interfaz.getOpcionesUsuario(_usuarioGlobal.rutUsuario)
        _usuarioGlobal.Permiso = privilegioUsuario
        Return privilegioUsuario
    End Function
#End Region
    Private Function getUsuarioEsOnco() As Boolean
        If Usuario_Interfase.odbcConexion <> "HRA" And Usuario_Interfase.odbcConexion <> "DESARROLLO" Then
            Return False
        End If
        Return Logica.getUsuarioEsOnco(Usuario_Interfase.rutUsuario)

    End Function
    Public Function getTipoProfUsuario() As String
        Return Logica.getTipoProfUsuario(Usuario_Interfase.rutUsuario)
    End Function

    Public Function Get_DatosUsuarioContraseña(ByVal Var_Usuario As String, ByVal Var_Contraseña As String, ByVal Servidor As String, ByVal odbc As String) As Boolean
        Dim usuario As CLS_Usuario
        Dim Var_BaseDatos As String = "BD_ENTI_CORPORATIVA"
        Dim privilegioUsuario As String
        usuario = Logica.Crear_Usuario(Var_Usuario, Var_Contraseña, Servidor, Var_BaseDatos, odbc)
        If Not usuario Is Nothing Then
            Usuario_Interfase = New CLS_Usuario(usuario.usuario, usuario.contraseña, Servidor, usuario.Base_Datos, usuario.odbcConexion)
            _loginUsuario = Usuario_Interfase.usuario
            privilegioUsuario = interfaz.getPrivilegionUsuario("40", Usuario_Interfase)
            Usuario_Interfase.privilegio = privilegioUsuario
            Return True
        Else
            Return False
        End If
    End Function


    Public Sub Terminar_Aplicacion(ByVal Obj_Formulario As Form)
        Obj_Formulario.Hide()
        Obj_Formulario.Close()

    End Sub
    Public Sub Cerrar_Formulario(ByVal Obj_Formulario As Form)
        Obj_Formulario.Hide()
    End Sub
    Public Sub Abrir_Formulario(ByVal Obj_Formulario As Form)
        Obj_Formulario.Activate()
        Obj_Formulario.BringToFront()
        Obj_Formulario.Show()
    End Sub
    Public Sub desplegar_Formulario(ByVal Obj_Formulario As Object)
        Dim formulario As Form
        formulario = Obj_Formulario
        Abrir_Formulario(formulario)
    End Sub

    Public Sub eliminarActividad(id As Integer)
        Logica.eliminarActividad(id)
    End Sub

    Public Function verificar_Rut(ByVal rut As String) As Double
        Return Logica.verificar_Rut(rut)
    End Function
    Public Function verificarIngcomite_Rut(ByVal rut As String) As Double
        Return Logica.verificarIngcomite_Rut(rut)
    End Function
    Public Function verificarIngcomite_Ficha(ByVal ficha As String) As Double
        Return Logica.verificarIngcomite_Ficha(ficha)
    End Function
    Public Function Validar_Rut(ByVal rut As String) As Boolean
        Return Logica.Validar_Rut(rut)
    End Function
    Public Sub limpiar_variables()
        dt.Clear()
        dt.Reset()
    End Sub
    Public Shared Sub LimpiarGrilla(ByVal obj_Grilla As DataGridView)
        Dim i As Integer
        For i = 0 To obj_Grilla.Rows.Count - 1
            obj_Grilla.Rows.RemoveAt(0)
        Next i

        obj_Grilla.Rows.Clear()
        obj_Grilla.ClearSelection()
    End Sub
    Public Sub efectoOpacity(ByVal Obj_Formulario As Form)
        Dim i As Double
        For i = 0 To 3 Step 0.5
            Threading.Thread.Sleep(40)
            Obj_Formulario.Opacity = i
        Next
    End Sub

    Public Function ContarSobrecupo(rutProfesional As String, servicio As String, fecha As String) As String
        Return Logica.ContarSobrecupo(rutProfesional, servicio, fecha)
    End Function

    Public Sub cargarComboBox(ByVal pCombo As ComboBox, ByVal coleccion As Collection)
        Dim combo As ClsCombo
        pCombo.ResetText()
        For Each combo In coleccion
            pCombo.SelectedText = combo.ObtId & "-" & combo.ObtDescripcion
        Next
    End Sub

    Public Function BuscarDescripcion(ByVal Var_Tipo As ClsCombo.Tipocombo, ByVal Var_Clave As String) As String
        BuscarDescripcion = Logica.BuscarDescripcion(Var_Tipo, Var_Clave)
    End Function
    Public Function getFotoPaciente(ByVal numPaciente As Double) As Image
        Return Logica.getFotoPaciente(numPaciente)
    End Function
    Public Sub grabarFotoPaciente(ByVal numPaciente As Double, ByVal BytesOriginal() As Byte)
        Logica.grabarFotoPaciente(numPaciente, BytesOriginal)
    End Sub

    Public Function getSolicitudPabellonDelPaciente(ByVal _numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellon
        Return Logica.getSolicitudPabellonDelPaciente(_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion)

    End Function

    Public Function getSolicitudPabellonDelPacienteAmbulatoria(ByVal _numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As DateTime) As CLS_SolicitudPabellon
        Return Logica.getSolicitudPabellonDelPacienteAmbulatoria(_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion)
    End Function

    Public Function getSolicitudPabellonDelPacienteCerrada(ByVal numeroPaciente As Double, ByVal estadia As Double) As List(Of CLS_SolicitudPabellon)
        Return Logica.getSolicitudPabellonDelPacienteCerrada(numeroPaciente, estadia)
    End Function


    Friend Function GetMaximoCantDias(servicio As String) As Integer
        Return Logica.GetMaximoCantDias(servicio)
    End Function


    Public Sub llenarCombo(ByVal combo As ComboBox, ByVal lista As ListBox, ByVal _listaClsCombo As List(Of ClsCombo))
        Dim clsCombo As ClsCombo
        For Each clsCombo In _listaClsCombo
            combo.Items.Add(clsCombo.ObtDescripcion)
            lista.Items.Add(clsCombo.ObtId)
        Next clsCombo
    End Sub

    Public Sub llenarCombo(ByVal combo As ComboBox, ByVal _listaClsCombo As List(Of ClsCombo))
        combo.DataSource = _listaClsCombo
        combo.DisplayMember = "obtDescripcion"
        combo.ValueMember = "obtId"

    End Sub

    Public Sub LlenarCombo(ByVal Var_Tipo As ClsCombo.Tipocombo, ByVal combo As ComboBox)
        Dim Datos As List(Of ClsCombo) = Logica.LlenarCombo(Var_Tipo)
        combo.DataSource = Datos
        combo.DisplayMember = "obtDescripcion"
        combo.ValueMember = "obtId"
    End Sub

    Public Sub LlenarComboSinEspacio(ByVal Var_Tipo As ClsCombo.Tipocombo, ByVal combo As ComboBox)
        Dim Datos As List(Of ClsCombo) = Logica.LlenarCombo(Var_Tipo)
        combo.DataSource = Datos
        combo.DisplayMember = "obtDescripcion"
        combo.ValueMember = "IdSinEspacio"
    End Sub
    Public Sub llenarCombo(ByVal combo As DataGridViewComboBoxColumn, ByVal _listaClsCombo As List(Of ClsCombo))
        combo.DataSource = _listaClsCombo
        combo.DisplayMember = "obtDescripcion"
        'combo.ValueMember = "obtId"

    End Sub
    Public Sub llenarCombo(ByVal _checkedListBox As CheckedListBox, ByVal _listaClsCombo As List(Of ClsCombo))
        _checkedListBox.DataSource = _listaClsCombo.ToList
        _checkedListBox.DisplayMember = "obtDescripcion"
    End Sub


    Friend Function EsMedicamentoAbiertoEspecial() As Boolean
        Return Logica.EsMedicamentoAbiertoEspecial()
    End Function

    Friend Function GetDetalleSolicitudPabellon(ide As Integer) As Dictionary(Of Integer, String)
        Return Logica.GetDetalleSolicitudPabellon(ide)
    End Function


    Public Sub cargarPabellon(ByVal _listaPabellon As List(Of CLS_Pabellon), ByVal _grilla As DataGridView, ByVal inicio As Integer, ByVal fin As Integer)
        Dim _pabellon As CLS_Pabellon
        Dim posicion As Integer = 0
        If _listaPabellon.Count > 0 Then
            Dim indice As Integer = 0
            For Each _pabellon In _listaPabellon
                If (posicion >= inicio) And (posicion < fin) Then
                    _grilla.Item(0, indice).Value = Format(_pabellon.getFechaSolicitud, "dd/MM/yyyy")
                    _grilla.Item(1, indice).Value = _pabellon.getTipoIntervencion
                    _grilla.Item(2, indice).Value = _pabellon.getIntervencion
                    _grilla.Item(3, indice).Value = _pabellon.getServicioDerivador
                    _grilla.Item(4, indice).Value = _pabellon.getNumeroSolicitud
                    _grilla.Item(5, indice).Value = _pabellon.getCodigoIntervencion
                    _grilla.Rows.Add()
                    indice = indice + 1
                End If
                posicion = posicion + 1
            Next _pabellon
        End If
        _grilla.Columns.Item(0).Width = 75
        _grilla.Columns.Item(1).Width = 75
        _grilla.Columns.Item(2).Width = 150
        _grilla.Columns.Item(3).Width = 150
        _grilla.Columns.Item(4).Width = 100
        _grilla.Columns.Item(5).Width = 150
    End Sub


    Public Function getPrivilegionUsuario(ByVal _sistema As String, ByVal _usuarioInterface As CLS_Usuario) As String
        Return Logica.getPrivilegionUsuario(_sistema, _usuarioInterface)
    End Function
    Public Function getNombreEstablecimiento() As String
        Return Logica.getNombreEstablecimiento()
    End Function


    Public Function getServicioDelProfesional(ByVal _ambito As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String) As List(Of CLS_Servicio)
        Return Logica.getServicioDelProfesional(_ambito, _rutProfesional, _fechaCitac)
    End Function

    Public Sub DisplayPageInfo(ByVal txtDisplayPageNo As TextBox, ByVal txtPageSize As TextBox, ByVal currentPage As Integer, ByVal PageCount As Integer)
        txtDisplayPageNo.Text = currentPage.ToString '"Page " & currentPage.ToString & "/ " & PageCount.ToString
        txtPageSize.Text = 3 'PageCount.ToString
    End Sub



    Public Sub Imprime_ReporteSolicitudPabellon(ByVal var_numeroPaciente As Double, ByVal var_codigoEspecialidad As String, ByVal var_rutProfesional As String, ByVal var_fechaCitacion As String, ByVal var_Diagnostico As String, ByVal var_Ges As String, ByVal temp As Integer)
        If temp = 1 Then
            Genera_Reporte(New CLS_ReporteSolicitudPabellon("PABSOLICITUDIII.rpt", var_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion, var_Diagnostico), var_Ges)
        Else
            Genera_Reporte(New CLS_ReporteSolicitudPabellon("RPT_Comprobante_Recepcion_Pabellon.rpt", var_numeroPaciente, var_codigoEspecialidad, var_rutProfesional, var_fechaCitacion, var_Diagnostico), var_Ges)
        End If

    End Sub


    Public Sub Genera_Reporte(ByVal Obj_Reporte As CLS_Reporte)
        Call Solicitud_Datos(Obj_Reporte)
    End Sub
    Public Sub Genera_Reporte(ByVal List_Obj_Reporte As List(Of CLS_Reporte))
        Call Solicitud_Datos(List_Obj_Reporte)
    End Sub
    Public Sub Genera_Reporte(ByVal Obj_Reporte As CLS_Reporte, ByVal PacGes As String)
        Call Solicitud_Datos(Obj_Reporte, PacGes)
    End Sub
    Public Sub Solicitud_Datos(ByVal Obj_Reporte As CLS_Reporte)
        Dim Reporte As CLS_Reporte
        Reporte = New CLS_Reporte("", "", "", "")
        Reporte.getusuarioConectado = Usuario_Interfase
        Reporte.MostrarReporte(Obj_Reporte)
    End Sub
    Public Sub Solicitud_Datos(ByVal Obj_Reporte As CLS_Reporte, ByVal PacGes As String)
        Dim Reporte As CLS_Reporte
        Reporte = New CLS_Reporte("", "", "", "")
        Reporte.getusuarioConectado = Usuario_Interfase
        Reporte.PacienteGes = PacGes
        Reporte.MostrarReporte(Obj_Reporte)
    End Sub
    Public Sub Solicitud_Datos(ByVal List_Obj_Reporte As List(Of CLS_Reporte))
        Dim Reporte As CLS_Reporte
        Reporte = New CLS_Reporte("", "", "", "")
        Reporte.getusuarioConectado = Usuario_Interfase
        Reporte.MostrarReporte(List_Obj_Reporte)
    End Sub

    'metodo que graba historial de la ficha
    Public Sub setHistorialFicha(ByVal _idHce As Integer, ByVal _periodo As String, ByVal _anamnesis As String, ByVal _examenFisico As String,
    ByVal _diagnostico As String, ByVal _tratamiento As String, ByVal _tipoHce As String, ByVal _tpoEstimadoNSecuandario As String, ByVal _fechaControlInd As String, ByVal _obsAps As String, ByVal _DetalleRayo As String)
        Logica.setHistorialFicha(_idHce, _periodo, _anamnesis, _examenFisico, _diagnostico, _tratamiento, _tipoHce, _tpoEstimadoNSecuandario, _fechaControlInd, _obsAps, _DetalleRayo)
    End Sub

    Public Sub setPertinenciaAltaAugePaciente(ByVal _codigoServicio As String, ByVal _rutProfesional As String, ByVal _fechaCitac As String,
                                          ByVal _numeroPaciente As Double, ByVal _pertinente As String, ByVal _pertinenteTiempo As String, ByVal _alta As String, ByVal _auge As String)
        Logica.setPertinenciaAltaAugePaciente(_codigoServicio, _rutProfesional, _fechaCitac, _numeroPaciente, _pertinente, _pertinenteTiempo, _alta, _auge)
    End Sub

    Public Function eliminarSolicitudPabellon(ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal var_FechaCitacion As String, ByVal solicitud As CLS_SolicitudPabellon) As String
        Return (Logica.eliminarSolicitudPabellon(_numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, var_FechaCitacion, solicitud))
    End Function

    Public Function ValidaPassword(ByVal login As String) As Boolean
        Return Logica.ValidaPassword(login)
    End Function

    Public Function getUsuario() As CLS_Usuario
        Return Logica.getUsuario
    End Function

    Public Function getNow() As DateTime
        Return Logica.getNow()
    End Function

    Public Function getRutProfesional() As String
        Return Usuario_Interfase.rutUsuario
    End Function

    Public Function validarRut(ByVal rut As String) As Boolean
        Try
            rut = rut.Trim

            If rut.Equals("") Then
                Return False
            End If

            Dim Digito As Integer
            Dim Contador As Integer
            Dim Multiplo As Integer
            Dim Acumulador As Integer
            Dim str_AuxDig As String = Nothing
            Dim str_Digito As String = Mid(rut.ToUpper(), rut.Length(), 1)
            Dim str_Rut As String = Mid(rut, 1, rut.Length() - 2)
            Contador = 2
            Acumulador = 0
            While str_Rut <> 0
                Multiplo = (str_Rut Mod 10) * Contador
                Acumulador = Acumulador + Multiplo
                str_Rut = str_Rut \ 10
                Contador = Contador + 1
                If Contador = 8 Then
                    Contador = 2
                End If
            End While
            Digito = 11 - (Acumulador Mod 11)
            str_AuxDig = CStr(Digito)
            Select Case Digito
                Case Is = 1 : str_AuxDig = "K"
                Case Is = 0 : str_AuxDig = "0"
                Case Else : str_AuxDig = str_AuxDig
            End Select
            Return str_Digito = str_AuxDig
        Catch ex As Exception
            Return False
        End Try
    End Function



    Public Function getHospitalesV2(ByVal codRegion As String) As Dictionary(Of Integer, String)
        Return Logica.getHospitalesV2(codRegion)
    End Function

    Public Function getServiciosV2() As Dictionary(Of String, String)
        Return Logica.getServiciosV2()
    End Function


    Public Function getCausaConsentimientoInformado(ByVal rutProfesional As String) As List(Of String)
        Return Logica.getCausaConsentimientoInformado(rutProfesional)
    End Function


    Public Function getNumeroEstadiaPrehospitalizacion(ByVal numeroPaciente As Double, ByVal servicio As String,
                                                       ByVal especialidad As String, ByVal fechaPosible As DateTime) _
                                                As Integer
        Return Logica.getNumeroEstadiaPrehospitalizacion(numeroPaciente, servicio, especialidad, fechaPosible)
    End Function

    Public Function getRegiones() As Dictionary(Of String, String)
        Dim temp As Dictionary(Of String, String) = Logica.getRegiones
        Dim retorno As Dictionary(Of String, String) = New Dictionary(Of String, String)
        retorno.Add("-1", "Todas")
        For Each llave As String In temp.Keys
            retorno.Add(llave, temp(llave))
        Next
        Return retorno
    End Function

    Public Function getAbreviaturas() As Dictionary(Of String, String)
        Return Logica.getAbreviaturas
    End Function

    Public Sub grabarAbreviatura(ByVal id As String, ByVal texto As String)
        Logica.grabarAbreviatura(id, texto)
    End Sub

    Public Sub grabarOpcionesUsuario(ByVal rut As String, ByVal textoGrande As Boolean)
        Logica.grabarOpcionesUsuario(rut, textoGrande)
    End Sub

    Public Function getOpcionesUsuario(ByVal rut As String) As Boolean
        Return Logica.getOpcionesUsuario(rut)
    End Function


    Public Sub grabarImagenSiclope(ByVal numPac As Double, ByVal servicio As String, ByVal rutProfesional As String,
                                   ByVal nombreArchivo As String, ByVal tipo As Integer, ByVal nombre As String)
        Logica.grabarArchivoSiclope(numPac, servicio, rutProfesional, nombreArchivo, tipo, nombre)
    End Sub

    Public Function getImagenSiclope(ByVal numPac As Double, ByVal tipo As Integer) As List(Of CLS_Imagen)
        Return Logica.getImagenSiclope(numPac, tipo)
    End Function

    Public Function getServiciosAll() As Dictionary(Of String, String)
        Return Logica.getServiciosAll
    End Function

    Public Function test() As String
        Return Logica.test
    End Function

    Public Function getMereceTimbre(ByVal numeroPaciente As Double, ByVal ahora As DateTime) As Boolean
        Return Logica.getMereceTimbre(numeroPaciente, ahora)
    End Function

    Public Function getUnidadMedida(ByVal codigoMaterial As String) As String
        Return Logica.getUnidadMedida(codigoMaterial)
    End Function

    Public Function getSala(ByVal cama As String)
        Return Logica.getSala(cama)
    End Function

    Public Function getFarmacoNoProgramado(ByVal id As String) As CLS_FarmacoNoProgramado
        Return Logica.getFarmacoNoProgramado(id)
    End Function

    Public Function getSiEsHospitalNuevo() As Boolean
        Return Logica.getSiEsHospitalNuevo
    End Function

    Public Function insertarProgramacionActividad(ByVal numEstadia As Integer,
                                             ByVal numPaciente As Integer,
                                             ByVal codPrestacion As String,
                                             ByVal usuario As String,
                                             ByVal fechaProg As DateTime) As Integer
        Return Logica.insertarProgramacionActividad(numEstadia, numPaciente, codPrestacion, usuario, fechaProg)
    End Function

    Public Function GetProgramacionEnfermeria(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        Return Logica.GetProgramacionEnfermeria(fecha, numPaciente, numEstadia)
    End Function

    Public Sub insertarEjecucionActividad(ByVal idProgramacion As Integer,
                                        ByVal horaProgramada As DateTime)
        Logica.insertarEjecucionActividad(idProgramacion, horaProgramada)
    End Sub

    Public Function ObtenerCIE10SubCategoriasBusquedaLibre(ByVal patron As String) As Dictionary(Of String, String)
        Return Logica.ObtenerCIE10SubCategoriasBusquedaLibre(patron)
    End Function

    Public Function ObtenerCIE10Tabulares() As Dictionary(Of String, String)
        Return Logica.ObtenerCIE10Tabulares
    End Function

    Public Function ObtenerCIE10Grupos(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Return Logica.ObtenerCIE10Grupos(inicial, final)
    End Function

    Public Function ObtenerCIE10Categorias(ByVal inicial As String, ByVal final As String) As Dictionary(Of String, String)
        Return Logica.ObtenerCIE10Categorias(inicial, final)
    End Function

    Public Function ObtenerCIE10SubCategorias(ByVal categoria As String) As Dictionary(Of String, String)
        Return Logica.ObtenerCIE10SubCategorias(categoria)
    End Function

    Public Sub GrabarIndicacionEnfermeria(numPac As Double, numEst As Double, actividad As String, observacion As String)
        Logica.GrabarIndicacionEnfermeria(numPac, numEst, actividad, observacion)
    End Sub



    Public Function tienePermisoRegistroHospitalizacion(opcion As Integer) As Boolean
        Return Logica.tienePermisoRegistroHospitalizacion(opcion)
    End Function

    Public Sub GrabarIndicacionMedicaNF(numPac As Double, numEst As Double, actividad As String, observacion As String)
        Logica.GrabarIndicacionMedicaNF(numPac, numEst, actividad, observacion)
    End Sub

    Public Function getProgrIndicMNF(ByVal fecha As String, ByVal numPaciente As Double, ByVal numEstadia As Double) As DataTable
        Return Logica.getProgrIndicMNF(fecha, numPaciente, numEstadia)
    End Function

    Public Sub GrabarIndicacionMedicaNF(glosa As String)
        Logica.GrabarIndicacionMedicaNF(glosa)
    End Sub

    Public Sub suspenderActividad(idIndicacion As String)
        Logica.suspenderActividad(idIndicacion)
    End Sub

    Public Sub reactivarActividad(idIndicacion As String)
        Logica.reactivarActividad(idIndicacion)
    End Sub

    Public Function getNombreUsuario(user As String) As String
        Return Logica.getNombreUsuario(user)
    End Function

    Public Function PersonaPerteneceServicio(servicio As String, rutProfesional As String) As Boolean
        Return Logica.PersonaPerteneceServicio(servicio, rutProfesional)
    End Function

    Public Function SetToken() As KeyValuePair(Of String, String)
        Return Logica.SetToken()
    End Function

    Public Function GetUrlReportabilidadWeb() As String
        Return Logica.GetUrlReportabilidadWeb()
    End Function

    Public Function EsProfAutorizadoParaInvalidarSolicitudGes(ByVal usuario As String) As Boolean
        Return Logica.EsProfAutorizadoParaInvalidarSolicitudGes(usuario)
    End Function

    Public Function EsGesInvalido(ByVal IDHce As Int32) As Boolean
        Return Logica.EsGesInvalido(IDHce)
    End Function

    Public Function InvalidaGes(ByVal IDHce As Int32, ByVal codMotivo As String, ByVal explicacionMotivo As String, ByVal tipo As Integer, ByVal periodoHce As Integer) As Boolean
        Return Logica.InvalidaGes(IDHce, codMotivo, explicacionMotivo, tipo, periodoHce)
    End Function

    Public Function InvalidaGesPorDesfaseFecha(ByVal IDHce As Int32, ByVal nuevaFecha As DateTime, ByVal tipo As Integer, ByVal periodoHce As Integer) As Int32
        Return Logica.InvalidaGesPorDesfaseFecha(IDHce, nuevaFecha, tipo, periodoHce)
    End Function
    Public Function ValidaExtremidad(ByVal _prestacion As String) As String ' S si tiene lateralidad
        Return Logica.ValidaExtremidad(_prestacion)
    End Function
    Public Function getPrestaciones() As List(Of KeyValuePair(Of String, String))
        Return Logica.getPrestaciones
    End Function

    Public Function ValidaLateralidad(ByVal _prestacion As String) As String ' S si tiene lateralidad
        Return Logica.ValidaLateralidad(_prestacion)
    End Function
    Public Function getPlanoPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Return Logica.getPlanoPrestacion(prestacion)
    End Function

    Public Function getExtremidadPrestacion(ByVal prestacion As String) As Dictionary(Of String, String)
        Return Logica.getExtremidadPrestacion(prestacion)
    End Function
    Public Function getPrestacionesSmart(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Return Logica.getPrestacionesSmart(texto)
    End Function
    Public Function getSearchCie10(ByVal texto As String) As List(Of KeyValuePair(Of String, String))
        Return Logica.getSearchCie10(texto)
    End Function
    Public Function getLock(ByVal fechaSolicitud As DateTime) As Boolean
        Return Logica.getLock(fechaSolicitud)
    End Function
    Public Function pabellonDebeRegistrarListaEspera(ByVal prestacion As String, ByVal pac As Double) As String
        Return Logica.pabellonDebeRegistrarListaEspera(prestacion, pac)
    End Function
    Public Sub AsociaDiagnosticoLE(ByVal _numero, ByVal lb_codigo, ByVal _estadia)
        Logica.AsociaDiagnosticoLE(_numero, lb_codigo, _estadia)
    End Sub
    Public Sub asociaPrestacionLE(ByVal _numero, ByVal lb_codPrestacion, ByVal _estadia, ByVal ges, ByVal onco, ByVal idListaEspera)
        Logica.asociaPrestacionLE(_numero, lb_codPrestacion, _estadia, ges, onco, idListaEspera)
    End Sub
    Public Function grabarLE(ByVal numero, ByVal fecha, ByVal estadia, ByVal extremidad, ByVal plano, ByVal esGes, ByVal diagnostico, ByVal especialidad) As Int64?
        Return Logica.GrabarLE(numero, fecha, estadia, extremidad, plano, esGes, diagnostico, especialidad)
    End Function
    Public Sub grabarDiagnosticoLE(ByVal _codigo, ByVal _Fecha, ByVal _tipo, ByVal _numero, ByVal _estadia, ByVal _usuario)
        Logica.grabarDiagnosticoLE(_codigo, _Fecha, _tipo, _numero, _estadia, _usuario)
    End Sub
    Public Function guardarSolicitudPabellon(ByVal idListaEspera As Int64?, ByVal _numeroPaciente As Double, ByVal _codigoEspecialidadaRegistrar As String, ByVal _rutProfesional As String, ByVal FechaCitacion As DateTime, ByVal _CodigoFonasa As String, ByVal _Detalle As String, ByVal _Anestesia As String, ByVal _Cirujano As String, ByVal _Ayudante As String, ByVal _FechaSol As String, ByVal _Hora As String, ByVal _CodigoFonasa_2 As String, ByVal _CodigoFonasa_3 As String, ByVal plano1 As String, ByVal plano2 As String, ByVal plano3 As String, ByVal extremidad1 As String, ByVal extremidad2 As String, ByVal extremidad3 As String, ByVal estadia1 As Double, ByVal estadia2 As Double, ByVal estadia3 As Double, ByVal diagnostico As String, ByVal esOncologico As String, ByVal necesidadEspecial As String, ByVal ambito As String, Optional ByVal nEstad As Integer = 0, Optional ByVal ide As Double = 0, Optional ByVal esGes As Boolean = False) As String
        Return Logica.guardarSolicitudPabellon(idListaEspera, _numeroPaciente, _codigoEspecialidadaRegistrar, _rutProfesional, FechaCitacion, _CodigoFonasa, _Detalle, _Anestesia, _Cirujano, _Ayudante, _FechaSol, _Hora, _CodigoFonasa_2, _CodigoFonasa_3, plano1, plano2, plano3, extremidad1, extremidad2, extremidad3, estadia1, estadia2, estadia3, diagnostico, esOncologico, necesidadEspecial, ambito, nEstad, ide, esGes)
    End Function
    Public Function getDiagnosticoAsociado(ByVal numPaciente As Double, ByVal rutProfesional As String, ByVal codEspecialidad As String) As CLS_Diagnostico
        Return Logica.getDiagnosticoAsociado(numPaciente, rutProfesional, codEspecialidad)
    End Function
End Class

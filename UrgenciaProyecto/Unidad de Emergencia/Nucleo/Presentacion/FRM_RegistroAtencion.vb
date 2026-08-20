'Formulario donde se ingresa el registro de la atención del paciente en el box correspondiente. También se despliega al usuario el listado de los pacientes en espera
'y atención agrupados por box.
' @author Patricio Marín Tapia
Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports Unidad_de_Emergencia.Nucleo.Presentacion.Registro_Atencion

Public Class FRM_RegistroAtencion
    Private ValidateDestinoPac As Boolean = True
    Private dau As CLS_Dau
    Private numForm As String
    Private Ordenamiento As String
    Private controlador As CLS_Controlador
    Private codigoHospital As String
    Private medLegal As String
    Private motivoLegal As String
    Private PatGes As String = ""
    Private datoCategorizacion As String = ""
    Private _sala As String
    Private _camillaSelec As String = ""
    Private marcaObs As String = "no"
    Private marcaHosp As String = "no"
    Private numUsuario As String
    Private tipoUser As String
    Private rutUser As String
    Private codbox As String
    Private enproceso As Boolean
    Private salaEspera As String
    Private tipoIndicacion As String
    Private tiempoAtenMedica As CLS_TiempoAtencionMedica
    Private marcaCambioClave As String
    Private patologiaGes As String = ""
    Private edificio As String
    Private salaDescripcion As String
    Public tieneEgreso As String
    Public tieneCama As String
    Private tieneControl As String
    Private controlLugar As String = ""
    Private tieneVentilacion As String = ""
    Private tieneRechazoHo As String = ""
    Private tieneCanula As String = ""
    Private marcaIndicacion As String = ""

    Private _tipoBazalete As String = ""
    Private _tipoBebeNN As String = ""
    Private criterioPac As String = ""

    Private listaProced As List(Of Hashtable)
    Private sexoPaciente As String = ""

    Private diagnosticoCompleto As String
    Private tratamientoCompleto As String
    Private CorrelativoSolicitud As String

    Private atc_num_estadia As Double

    Private _acceptedUserProfession As New List(Of String) From {"0001", "0010"} ' Medicos y Enfermerx
    Private _acceptedUserEvolucionMedico As New List(Of String) From {"0001", "0002"} ' Medicos y Medicos Becados
    Private _acceptedUserEvolucionEnf As New List(Of String) From {"0009", "0010"} ' Matrona y Enfermerx
    Private _acceptedUserTens As New List(Of String) From {"0008", "0007"} ' Profesional Paramedico, PARAMÉDICO RAYOS
    Private _acceptedUserOtrosProfesionales As New List(Of String) From {"0011", "0021", "0019"} ' Psicologo, Asistente Social, Psiquiatra.
    Private _acceptedUserIndicaciones As New List(Of String) From {"0001", "0009"} ' Medico y Matrona
    Private _acceptedUserEvolucionKine As New List(Of String) From {"0012"} 'Kinesiólogo

    Private _diagCIE10 As String
    Private marcaGes As String

    Private _detCategorizacion As String

    Private var_LPP As String
    Private listaIndicacionesSeleccionados As List(Of DataGridViewRow) = New List(Of DataGridViewRow)
    Private listaTratamientos As List(Of Hashtable)
    '***** TRATAMIENTO***** 
    Private WithEvents _debounce As New Timer() With {.Interval = 300} ' 300 ms
    Private _textoPendiente As String = ""
    Private _tipoPendiente As CLS_Registro.tipoRegistro = CLS_Registro.tipoRegistro.tratamiento
    Private _cachePorTipo As New Dictionary(Of CLS_Registro.tipoRegistro, DataTable)
    Private _locksPorTipo As New Dictionary(Of CLS_Registro.tipoRegistro, Threading.SemaphoreSlim) From {
        {CLS_Registro.tipoRegistro.tratamiento, New Threading.SemaphoreSlim(1, 1)},
        {CLS_Registro.tipoRegistro.diagnostico, New Threading.SemaphoreSlim(1, 1)},
        {CLS_Registro.tipoRegistro.procedimiento, New Threading.SemaphoreSlim(1, 1)}
    }
    Private filaAnterior As DataGridViewRow = Nothing
    Private _tratamientoEstado As Boolean = False
    Private _diagnosticoEstado As Boolean = False
    Private _procedimientoEstado As Boolean = False
    '***** TRATAMIENTO***** 


    'Se crea una nueva instancia del formulario
    Sub New(_numForm As String, _controlador As CLS_Controlador, _edificio As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        numForm = _numForm
        controlador = _controlador
        edificio = _edificio
        _diagCIE10 = ""
    End Sub
    Private Sub cambiarUsuario()
        Dim usuario As CLS_Usuario = controlador.autentificarUsuario(cuser.Text, cpassword.Text, Me.cmb_servidor.Text)
        If usuario IsNot Nothing Then
            If usuario.obtEstaVigente = "si" Then
                If usuario.obtPrivilegio <> "" Then
                    If marcaCambioClave = "camclave" Then
                        Dim userClaverChange As FRM_CambioCodigoClave = New FRM_CambioCodigoClave(controlador, usuario)
                        CLS_Controlador.Abrir_Formulario(userClaverChange, True)
                        Dim cod As String = userClaverChange.codCambio
                    End If
                    txt_usuario_conectado.Text = controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtUsuario))
                    If cuser.Items.IndexOf(controlador.get_Usuario.obtUsuario) = -1 Then
                        cuser.Items.Add(controlador.get_Usuario.obtUsuario)
                    End If
                    grupo_usuarios.Enabled = True
                    grupo_pacientes.Enabled = True
                    grupo_cambiousuario.Visible = False
                    bt_anClinicos.Enabled = True
                    Btn_antecedPaciente.Enabled = True
                    If RPA_FOR_NumerFormu.Text <> "" Then
                        EnterNumerForm()
                    End If
                    Call Privilegios(controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtPrivilegio)), controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtTipo)))
                Else
                    MessageBox.Show("Usted no posee privilegios para ingresar al sistema, pongase en contacto con el Departamento de Informática.",
                                "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            Else
                MessageBox.Show("Su Clave no está vigente pongase en contacto con el Departamento de Informática. Gracias !!!",
                                    "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        End If
    End Sub
    'Se inicializan los elementos del formulario
    Private Sub FRM_RegistroAtencion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim cargando As FRM_Cargando = New FRM_Cargando
        cargando.Show()
        DesactivarBotonLPP()
        limpiarDatosIniciales()
        BuscarHospital()
        'Se ocula pestaña tratamientos realizados ya que ahora los tratamientos e indicaciones van en la pestaña procedimientos de enfermeria'
        'evaluar en futuro si es necesario quitar la pestaña a nivel de codigo'
        Datos_RegistroAtencion.TabPages.RemoveAt(11)
        controlador.Llenar_ComboServidores(cmb_servidor)
        txt_usuario_conectado.Text = controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtUsuario))
        btnIrMicro.Visible = False 'BOTON DE SOLICITUD DE MICROBIOLOGIA
        btnIrCompraServiciosLab.Visible = False
        'If edificio = "3" Then
        'lblLugarAtencion.Text = "ATENCION NO RESPIRATORIA"
        'ElseIf edificio = "2" Then
        lblLugarAtencion.Text = "ATENCION RESPIRATORIA"
        'End If

        cmb_servidor.Text = controlador.get_Usuario.obtServidor
        cuser.Items.Add(controlador.get_Usuario.obtUsuario)

        Ordenamiento = "B" 'BASICO (?)
        InicializaTiempos()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, box_busq) 'Box de atencion Sector (Adulto,Dental, Maternal, Pediatrico )
        box_busq.SelectedValue = "01" ' EL Combo box de atencion parte de (Sector Adulto)
        BT_AnularDAU.Enabled = True
        bloquearControles()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, TAB_BoxText) ' Ingreso Box (Box)
        TAB_BoxText.SelectedValue = "01" ' El combo box parte del box 1 
        controlador.LlenarCombo(CLS_Combo.tipoCombo.notificacionObligatoria, Nothing, TAB_EnferNotGlosa2) ' Diagnosticos (Notificacion Obligatoria)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.destinoPaciente, Nothing, TAB_Text_DestinoPac) ' Egreso box (Destino)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.patGes, Nothing, cb_patologiasGes) ' Egreso box (Patologia Ges)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoProfesional, Nothing, cbxTipoAlta) ' Egreso box (Tipo Profesional)

        If Trim(numForm) <> "" Then
            RPA_FOR_NumerFormu.Text = numForm
            EnterNumerForm()
        End If
        cargando.Dispose()
        grupo_rau.Enabled = True


        Call Privilegios(controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtPrivilegio)), controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtTipo)))

        If Trim(codigoHospital) = "101" And TAB_BoxText.Text = "Box Adulto" Then
            btnCamilla.Visible = True

        End If
        'LAS FUNCIONES DE ABAJO ESTABAN ACTIVAS PERO DENTRO DE CADA METODO ESTABA TODO COMENTADO, DEBIDO A ESTO SE COMENTAN.
        'ConfigurarSolicitudesLab()
        'ConfigurarSolicitudesImagenologia()
        'ConfigurarSolicitudesBcoSangre()

    End Sub
    Private Sub ConfigurarTiempoIndicacion()

        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Dim fi_tratamiento As String = FormatDateTime(tiempo.getFecha, DateFormat.ShortDate)
        Dim hr_tratamiento As String = FormatDateTime(tiempo.getHora, DateFormat.LongTime)

        dtp_FechaIndicador.MinDate = fi_tratamiento 'DateTime.Now
        mtb_HoraIndicacion.Text = hr_tratamiento

    End Sub

    Private Sub Privilegios(privilegio As String, profesional As String)
        Datos_RegistroAtencion.Enabled = True

        '{"0001", "0010"} ' Medicos y Enfermerx
        '{"0001", "0002"} ' Medicos y Medicos Becados
        '{"0009", "0010"} ' Matrona y Enfermerx
        '{"0008", "0007"} ' Profesional Paramedico, PARAMÉDICO RAYOS
        '{"0011", "0021", "0019"} ' Psicologo, Asistente Social, Psiquiatra.
        '{"0001", "0009"} ' Medico y Matrona
        '{"0012"} 'Kinesiólogo

        Select Case Trim(privilegio)
            Case "01" 'si es super usuario no apagamos nada
                lb_tipoProf.Text = "SUPERUSUARIO"

                signos_vitales.Enabled = True 'signos_vitales
                ingreso.Enabled = True 'ingreso
                anamnesis.Enabled = True 'anamnesis
                tpExamenFisico.Enabled = True ' Examen físico
                evEnfermera.Enabled = True ' Evaluación Enfermería
                diagnosticos.Enabled = True 'diagnosticos
                btnIrLaboratorio.Enabled = True 'laboratorio
                btnIrMicro.Enabled = True 'laboratorio
                btnIrCompraServiciosLab.Enabled = True 'laboratorio
                btnIrRayos.Enabled = True 'rayos
                tratamiento.Enabled = True 'tratamiento
                btnIrReceta.Enabled = True 'farmacos
                procedimientos.Enabled = True 'procedimientos
                egreso.Enabled = True 'egreso

            Case Else ' verificar que registro tiene de funcionario
                Select Case Trim(profesional)
                    Case "0001", "0002", "0003", "0020" ' Medico
                        lb_tipoProf.Text = "MEDICO"
                        signos_vitales.Enabled = True 'signos_vitales
                        ingreso.Enabled = True 'ingreso
                        anamnesis.Enabled = True 'anamnesis
                        tpExamenFisico.Enabled = True ' Examen físico
                        evEnfermera.Enabled = True ' Evaluación Enfermería
                        diagnosticos.Enabled = True 'diagnosticos
                        btnIrLaboratorio.Enabled = True 'laboratorio
                        btnIrMicro.Enabled = True 'laboratorio
                        btnIrCompraServiciosLab.Enabled = True 'laboratorio
                        btnIrRayos.Enabled = True 'rayos
                        tratamiento.Enabled = True 'tratamiento
                        btnIrReceta.Enabled = True 'farmacos
                        procedimientos.Enabled = True 'procedimientos
                        egreso.Enabled = True 'egreso
                    Case "0010" ' Enfermero
                        lb_tipoProf.Text = "ENFERMERO(A)"
                        signos_vitales.Enabled = True 'signos_vitales
                        ingreso.Enabled = True 'ingreso
                        anamnesis.Enabled = True 'anamnesis
                        tpExamenFisico.Enabled = True ' Examen físico
                        evEnfermera.Enabled = True ' Evaluación Enfermería
                        diagnosticos.Enabled = False 'diagnosticos
                        btnIrLaboratorio.Enabled = False 'laboratorio
                        btnIrMicro.Enabled = False 'laboratorio
                        btnIrCompraServiciosLab.Enabled = False 'laboratorio
                        btnIrRayos.Enabled = False 'rayos
                        tratamiento.Enabled = False 'tratamiento
                        btnIrReceta.Enabled = False 'farmacos
                        procedimientos.Enabled = True 'procedimientos
                        egreso.Enabled = True 'egreso
                    Case "0009"
                        lb_tipoProf.Text = "MATRON(A)"
                        signos_vitales.Enabled = True 'signos_vitales
                        ingreso.Enabled = True 'ingreso
                        anamnesis.Enabled = True 'anamnesis
                        tpExamenFisico.Enabled = True ' Examen físico
                        evEnfermera.Enabled = True ' Evaluación Enfermería
                        diagnosticos.Enabled = True 'diagnosticos
                        btnIrLaboratorio.Enabled = True 'laboratorio
                        btnIrMicro.Enabled = True 'laboratorio
                        btnIrCompraServiciosLab.Enabled = True 'laboratorio
                        btnIrRayos.Enabled = True 'rayos
                        tratamiento.Enabled = True 'tratamiento
                        btnIrReceta.Enabled = True 'farmacos
                        procedimientos.Enabled = True 'procedimientos
                        egreso.Enabled = True 'egreso
                    Case "0008", "0007" ' Paramedico
                        lb_tipoProf.Text = "PARAMEDICO"
                        signos_vitales.Enabled = True 'signos_vitales
                        ingreso.Enabled = True 'ingreso
                        anamnesis.Enabled = False 'anamnesis
                        tpExamenFisico.Enabled = False ' Examen físico
                        evEnfermera.Enabled = False ' Evaluación Enfermería
                        diagnosticos.Enabled = False 'diagnosticos
                        btnIrLaboratorio.Enabled = False 'laboratorio
                        btnIrMicro.Enabled = False 'laboratorio
                        btnIrCompraServiciosLab.Enabled = False 'laboratorio
                        btnIrRayos.Enabled = False 'rayos
                        tratamiento.Enabled = False 'tratamiento
                        btnIrReceta.Enabled = False 'farmacos
                        procedimientos.Enabled = True 'procedimientos
                        egreso.Enabled = True 'egreso
                    Case Else
                        lb_tipoProf.Text = "SIN PERMISOS"
                        Datos_RegistroAtencion.Enabled = False

                End Select
        End Select
    End Sub


    Private Sub limpiarDatosIniciales()
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_Rut.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""
        '  Me.laboratorio.Parent = Nothing

    End Sub
    Private Sub bloquearControles()
        bt_anClinicos.Enabled = False
        Btn_antecedPaciente.Enabled = False
        Datos_RegistroAtencion.Enabled = False
        Btn_ImprimirDato.Enabled = False
        Btn_ImprimirDato100.Enabled = False
        btn_brazalete.Enabled = False
        btnBacteriasResistentes.Enabled = False
    End Sub

    Private Sub desbloquearControles()
        bt_anClinicos.Enabled = True
        Btn_antecedPaciente.Enabled = True
        Datos_RegistroAtencion.Enabled = True
        Btn_ImprimirDato.Enabled = True
        Btn_ImprimirDato100.Enabled = True
        btn_brazalete.Enabled = True
        btnBacteriasResistentes.Enabled = True
    End Sub

    Private Sub TraePrivilegioUsuario()
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        Dim tipo As String = usuario.obtTipo
        Datos_RegistroAtencion.Visible = True
        grupo_datospaciente.Enabled = True
        grupo_pacientes.Enabled = True
        pan_categorizacion.Visible = True

        If Trim(codigoHospital) <> "101" Then
            lbl_box_horaAtencion.Visible = False
            lbl_box_horaEgreso.Visible = False
            RPA_FDA_HoraIngreso.Visible = False
            AUX_HoraEgreso.Visible = False
        End If

        If usuario.obtPrivilegio <> "01" Then
            Select Case usuario.obtTipo
                Case "0001", "0009" 'Médico'
                    'todos los privilegios
                Case "0008", "0007" 'Paramédico
                    pan_categorizacion.Visible = False
                    Datos_RegistroAtencion.TabPages("anamnesis").Enabled = False
                    Datos_RegistroAtencion.TabPages("tpExamenFisico").Enabled = False
                    Datos_RegistroAtencion.TabPages("evEnfermera").Enabled = False
                    Datos_RegistroAtencion.TabPages("tpSolicitudes").Enabled = False
                    Datos_RegistroAtencion.TabPages("diagnosticos").Enabled = False
                    Datos_RegistroAtencion.TabPages("tratamiento").Enabled = False
                Case Else 'Otro
                    Datos_RegistroAtencion.Visible = False
                    grupo_datospaciente.Enabled = False
                    grupo_pacientes.Enabled = False
            End Select
        Else
            lbl_box_horaAtencion.Visible = True
            lbl_box_horaEgreso.Visible = True
            RPA_FDA_HoraIngreso.Visible = True
            AUX_HoraEgreso.Visible = True
        End If
    End Sub

    Private Sub InicializaTiempos()
        Timer1.Start()
    End Sub

    Private Sub BuscarPacientes()
        cargaGrillaLlamadoBox()
        coloresGrillaPorCategorizacion()
    End Sub
    Private Sub coloresGrillaPorCategorizacion()
        For i = 0 To GR_Pacientes.Rows.Count - 1
            Select Case GR_Pacientes.Rows(i).Cells("gr_categ").Value
                Case "C1"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Red
                Case "C2"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Orange
                Case "C3"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                Case "C4"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                Case "C5"
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightSteelBlue
                Case Else
                    GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.LightGray
            End Select
        Next
    End Sub

    Private Sub MarcarPacientesMotCardiovascular()
        For i = 0 To GR_Pacientes.RowCount - 1
            If Trim(GR_Pacientes.Rows(i).Cells("gr_motcod").Value) = "3" Then
                GR_Pacientes.Rows(i).DefaultCellStyle.BackColor = Color.Red
            End If
        Next
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As System.EventArgs) Handles Timer1.Tick
        Call BuscarPacientes()  ' refresca la informacion de la pantalla
    End Sub

    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            If numForm = "" Then
                Return
            Else
                EnterNumerForm()
            End If
        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If


    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub txt_tto_Click(sender As Object, e As System.EventArgs) Handles txt_tto.Click
        'txt_tto.BackColor = Color.LightSteelBlue
        'txt_tto.Text = ""
    End Sub

    Private Sub txt_tto_LostFocus(sender As Object, e As System.EventArgs) Handles txt_tto.LostFocus
        txt_tto.BackColor = Color.Yellow
    End Sub

    Private Sub Elim_ExamenSol_Click(sender As System.Object, e As System.EventArgs)
        Try
            'Eliminar fila
        Catch ex As Exception

        End Try
    End Sub
    Public Sub buscarNumerForm()
        EnterNumerForm()
    End Sub
    Public Sub AntecedenteClinico()
        Dim antecedClinicos As CLS_SubAntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicosRegistroAtencion(dau.obtPaciente.obtNumPaciente) 'AL CARGAR INFO DEL PACIENTE

        If antecedClinicos IsNot Nothing Then
            If RTrim(antecedClinicos.obtPeso) <> "" Then
                Me.lblDatoPesoPac.Text = antecedClinicos.obtPeso.ToString + " kg"
            Else
                Me.lblDatoPesoPac.Text = "N/A"
            End If

            If RTrim(antecedClinicos.obtAltura) <> "" Then
                Me.lblDatoAlturaPac.Text = antecedClinicos.obtAltura.ToString + " cm"
            Else
                Me.lblDatoAlturaPac.Text = "N/A"
            End If

            If (Trim(antecedClinicos.obtDiabetico) = "S") Then

                Me.lb_diabetico.Visible = True
            Else
                Me.lb_diabetico.Visible = False
            End If

            If (Trim(antecedClinicos.obtAlerg) = "S") Then
                Me.lb_alergico.Visible = True
            Else
                Me.lb_alergico.Visible = False
            End If

            If (Trim(antecedClinicos.obtHipertenso) = "S") Then
                Me.lb_hipertenso.Visible = True
            Else
                Me.lb_hipertenso.Visible = False
            End If
            If (Trim(antecedClinicos.obtAnticoagulante) = "S") Then
                Me.LBL_TACO.Visible = True
            Else
                Me.LBL_TACO.Visible = False
            End If
            If (Trim(antecedClinicos.obtHIV) = "S") Then
                Me.LBL_GES18.Visible = True
            Else
                Me.LBL_GES18.Visible = False
            End If
            If (Trim(antecedClinicos.obtEsquizofrenico) = "S") Then
                Me.LBL_EQZ.Visible = True
            Else
                Me.LBL_EQZ.Visible = False
            End If
            If (Trim(antecedClinicos.obtOncoAdulto) = "S") Then
                Me.LBL_ONCO.Visible = True
            Else
                Me.LBL_ONCO.Visible = False
            End If
            If (Trim(antecedClinicos.obtDm2) = "S") Then
                Me.LBL_DM2.Visible = True
            Else
                Me.LBL_DM2.Visible = False
            End If
            If (Trim(antecedClinicos.obtCardiopatia) = "S") Then
                Me.LBL_CARDIO.Visible = True
            Else
                Me.LBL_CARDIO.Visible = False
            End If
        End If

    End Sub

    Private Sub EnterNumerForm()
        LimpiaFormRegistroAtencion()
        Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm) 'si y no
        If existeDau = "si" Then
            dau = controlador.cargaRegAtencionUrgencia(numForm)

            Dim dauRecepcion As CLS_Dau = controlador.cargaRecepcion(numForm)
            Me.lblDatosFamNombre.Text = "--:--"
            Me.lblDatosFamTelef.Text = "--:--"

            If dauRecepcion IsNot Nothing Then
                Me.lblDatosFamNombre.Text = dauRecepcion.obtNombAcomp.ToString
                Me.lblDatosFamTelef.Text = dauRecepcion.obtTelAcomp.ToString
            End If

            QrCodeImgControl1.Text = controlador.cargaDatosQR(dau.obtNumForm)
            If dau.obtVigencia = "N" Then ' (N) NO VIGENTE, (V) VIGENTE
                MessageBox.Show("DAU NO VIGENTE", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If RTrim(dau.obtAtencionUrgencia.obtDestPaciente) = "AB" Then
                MessageBox.Show("PACIENTE ABANDONA ATENCION MEDICA", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            'Dim esEgreso As Integer = controlador.calcularEgreso(numForm)

            'If esEgreso > 0 Then
            '    MessageBox.Show("PACIENTE EGRESADO DE URGENCIA: Fecha, " & dau.obtAtencionUrgencia.obtFechaEgreso, "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '    tieneEgreso = "S"
            'Else
            '    tieneEgreso = ""
            'End If

            If dau.obtAtencionUrgencia.obtFechaEgreso <> "" Then
                MessageBox.Show("PACIENTE EGRESADO DE URGENCIA: Fecha, " & dau.obtAtencionUrgencia.obtFechaEgreso, "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
                tieneEgreso = "S"
            Else
                tieneEgreso = ""
            End If

            desbloquearControles()
            TraePrivilegioUsuario()  ' Doctor Selector otros

            '--- EGRESO BOX ---
            'Datos registro atención: 
            'Estado al dejar box 
            If dau.obtAtencionUrgencia.obtEstadoAtencion = "E" Then
                OpDejarEst.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtEstadoAtencion = "I" Then
                OpDejarInest.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtEstadoAtencion = "F" Then
                OpDejarFallec.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtEstadoAtencion = "C" Then
                OpDejarCrit.Checked = True
            End If
            'Pronóstico Egreso Alc.
            If dau.obtAtencionUrgencia.obtPronostico = "LE" Then
                OpLE.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtPronostico = "MG" Then
                OpMG.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtPronostico = "GR" Then
                OpGR.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtPronostico = "SL" Then
                OpSL.Checked = True
            End If
            '--- EGRESO BOX ---

            '--- SIGNOS VITALES ---
            'Categorización

            lb_QuienCategoriza.Text = dau.obtAtencionUrgencia.obtNombreCategorizador

            If dau.obtAtencionUrgencia.obtCategorizacion = "C1" Then
                gbViaVenosa.Visible = True
                OpC1.Checked = True
                CarC1.Checked = True ' categorizacion que se muestra al egreso
            End If
            If dau.obtAtencionUrgencia.obtCategorizacion = "C2" Then
                gbViaVenosa.Visible = True
                OpC2.Checked = True
                CarC2.Checked = True ' categorizacion que se muestra al egreso
            End If
            If dau.obtAtencionUrgencia.obtCategorizacion = "C3" Then
                OpC3.Checked = True
                CarC3.Checked = True ' categorizacion que se muestra al egreso
            End If
            If dau.obtAtencionUrgencia.obtCategorizacion = "C4" Then
                OpC4.Checked = True
                CarC4.Checked = True ' categorizacion que se muestra al egreso
            End If
            If dau.obtAtencionUrgencia.obtCategorizacion = "C5" Then
                OpC5.Checked = True
                CarC5.Checked = True ' categorizacion que se muestra al egreso
            End If
            'Pertinencia
            If dau.obtAtencionUrgencia.obtPertinente = "Si" Then
                OpPS.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtPertinente = "No" Then
                OpPN.Checked = True
            End If
            lbl_Isapre.Visible = True
            'Isapre Paciente
            Select Case RTrim(dau.obtPrevisionCodigo)
                Case "P"
                    lbl_Isapre.Text = "Particular"
                Case "I"
                    lbl_Isapre.Text = "Isapres"
                Case "C"
                    lbl_Isapre.Text = "Convenio"
                Case "F"
                    lbl_Isapre.Text = "Fonasa"
                Case "PAD"
                    lbl_Isapre.Text = "Fonasa PAD"
                Case "S"
                    lbl_Isapre.Text = "SISA"
                Case Else
                    lbl_Isapre.Text = "Sin Dato"
            End Select

            'Alcoholemia
            Dim alcoholemia As String
            If dau.obtAtencionUrgencia.obtAlcoholemia = "si" Then
                ChA.Checked = True
                btnAlcohol.Enabled = True
                TxtGrado.Enabled = True
                alcoholemia = "S"
            Else
                ChA.Checked = False
                btnAlcohol.Enabled = False
                TxtGrado.Enabled = False
                alcoholemia = "N"
            End If
            TxtGrado.Text = Trim(dau.obtAtencionUrgencia.obtGradoAlco)

            '---Médico legal---
            Dim medLegalDau As String

            If Trim(dau.obtAtencionUrgencia.obtMedLegal) = "11" Then
                chb_mlegal.Checked = True
                If Trim(dau.obtAtencionUrgencia.obtMotivoLegal) <> "" Then
                    controlador.LlenarCombo(CLS_Combo.tipoCombo.clasificacionConsulta, Nothing, TAB_MotUbicacion)
                    TAB_MotUbicacion.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtMotivoLegal)
                End If
                TAB_MotUbicacion.Visible = True
                medLegal = dau.obtAtencionUrgencia.obtMedLegal
                motivoLegal = dau.obtAtencionUrgencia.obtMotivoLegal
                medLegalDau = "S"
            Else
                chb_mlegal.Checked = False
                TAB_MotUbicacion.Visible = False
                medLegal = dau.obtAtencionUrgencia.obtMedLegal
                motivoLegal = dau.obtAtencionUrgencia.obtMotivoLegal
                medLegalDau = "N"
            End If
            VisualizarPronosticoEgresoAlcoholemia(alcoholemia, medLegalDau)
            '---Médico legal---

            '---Permeabilidad---
            If dau.obtAtencionUrgencia.obtPermeabilidad = "S" Then
                OpPerm.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtPermeabilidad = "N" Then
                OpNoPerm.Checked = True
            End If
            '---Permeabilidad---

            '---Conciencia---
            If dau.obtAtencionUrgencia.obtConciencia = "S" Then
                OpConciente.Checked = True
            End If

            If dau.obtAtencionUrgencia.obtConciencia = "N" Then
                OpInConciente.Checked = True
            End If

            TAB_BoxText.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtBoxAtencion)

            If RTrim(dau.obtAtencionUrgencia.obtDestPaciente) = "OH" Then
                ValidateDestinoPac = False
                TAB_Text_DestinoPac.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtDestPaciente)
                ValidateDestinoPac = True
                TAB_Text_DestinoPacHosp.Visible = True
                TAB_Text_DestinoPacHosp.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtDestinoPacHosp)
                Dim paramDest As List(Of String) = New List(Of String)
                paramDest.Add(TAB_Text_DestinoPacHosp.SelectedValue)
                controlador.LlenarCombo(CLS_Combo.tipoCombo.areasFuncionales, paramDest, cbx_AreasFunc)
                cbx_AreasFunc.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtDestiOtro)
                'Tiene rechazo hospitalario
                Dim opcionHo As String = controlador.buscarOpcionHo(dau.obtNumForm)
                If opcionHo = "S" Then
                    rbHoAcepta.Checked = True
                    rbHoRechazo.Checked = False
                    tieneRechazoHo = opcionHo
                ElseIf opcionHo = "N" Then
                    rbHoAcepta.Checked = False
                    rbHoRechazo.Checked = True
                    tieneRechazoHo = opcionHo
                Else
                    rbHoAcepta.Checked = False
                    rbHoRechazo.Checked = False
                    tieneRechazoHo = ""
                End If

            Else
                rbHoAcepta.Checked = False
                rbHoRechazo.Checked = False
                ValidateDestinoPac = False
                TAB_Text_DestinoPac.SelectedValue = RTrim(dau.obtAtencionUrgencia.obtDestPaciente)
                ValidateDestinoPac = True
                TAB_Text_DestinoPacHosp.Visible = False
                cbx_AreasFunc.Visible = False
            End If

            lbl_FechaAtencion.Text = dau.obtAtencionUrgencia.obtFechaIngreso
            RPA_FDA_HoraIngreso.Text = dau.obtAtencionUrgencia.obtHoraIngreso

            If dau.obtAtencionUrgencia.obtHoraIngreso = "" Then
                lbl_HoraAtencion.Text = "--:--"
            Else
                lbl_HoraAtencion.Text = dau.obtAtencionUrgencia.obtHoraIngreso
            End If

            AUX_HoraEgreso.Text = dau.obtAtencionUrgencia.obtHoraEgreso

            ' Datos de Registros de Atencion
            Txt_FechaDigit.Text = dau.obtFechaDigit
            Txt_HoraDigit.Text = dau.obtHoraDigit
            Txt_Recep.Text = controlador.BuscarUsuario(Trim(dau.obtCodigRecep))

            Txt_FechaCategREG.Text = dau.obtAtencionUrgencia.obtRPA_FDA_FechaCategorizacion
            Txt_RecepCategREG.Text = lb_QuienCategoriza.Text

            Txt_FechaInBoxREG.Text = lbl_FechaAtencion.Text & " " & lbl_HoraAtencion.Text
            Txt_RecepIngresoBox.Text = dau.obtAtencionUrgencia.obtNombreIngresoBox

            Txt_FechaEgBoxREG.Text = dau.obtAtencionUrgencia.obtFechaEgreso & " " & dau.obtAtencionUrgencia.obtHoraEgreso
            Txt_RecepEgresoBox.Text = dau.obtAtencionUrgencia.obtNombreEgresoBox

            'TAB_EnferNotGlosa.SelectedValue = Trim(dau.obtAtencionUrgencia.obtEnferNotOblig)
            RPA_FDA_PronostObs.Text = dau.obtAtencionUrgencia.obtPronostObs
            cbxTipoAlta.SelectedValue = Trim(dau.obtAtencionUrgencia.obtTipoMedAlta)
            cbxMedAlta.SelectedValue = Trim(dau.obtAtencionUrgencia.obtMedicoAlta)
            txt_registro_enfermeria.Text = dau.obtAtencionUrgencia.obtRegistroEnfermeria
            '***********************************INICIO EVOLUCION PACIENTE
            txt_anamnesis.Clear()
            dgvHisotorialAnamnesis.Rows.Clear()
            If dau.obtAtencionUrgencia.obtAnamnesis <> "" Then
                txt_anamnesis_historial.Text = dau.obtAtencionUrgencia.obtAnamnesis
                LblCaracteresHist.Text = Len(txt_anamnesis_historial.Text)
                txt_anamnesis_historial.SelectionStart = txt_anamnesis_historial.Text.Length - 1
                txt_anamnesis.Focus()
                txt_anamnesis_historial.ScrollToCaret()
            End If
            Dim cont As Integer = 0
            Try

                Dim historialAnamnesis As List(Of CLS_Anamnesis) = controlador.buscarHistorialAnamnesis(numForm, "1")
                For Each anamnesis As CLS_Anamnesis In historialAnamnesis
                    dgvHisotorialAnamnesis.Rows.Add(anamnesis.numeroFormulario,
                                                anamnesis.tipoFormulario,
                                                anamnesis.correlativo,
                                                anamnesis.fechaDigitacion,
                                                anamnesis.nomMedico,
                                                anamnesis.usuario,
                                                anamnesis.anamnesiscorto,
                                                anamnesis.anamnesis,
                                                anamnesis.editable)
                    cont = cont + 1
                Next
            Catch ex As Exception
                MessageBox.Show("Can't load Web page:" & cont & vbCrLf & ex.Message)

            End Try
            '************************************FIN EVOLUCION PACIENTE

            'LPP
            If dau.obtAtencionUrgencia.obtLPP = "N" Then
                rbtLPP_No.Checked = True
                var_LPP = "N"

            ElseIf dau.obtAtencionUrgencia.obtLPP = "S" Then
                rbtLPP_Si.Checked = True
                var_LPP = "S"
            Else
                rbtLPP_Si.Checked = False
                rbtLPP_No.Checked = False
                var_LPP = ""
            End If

            '************************************INICIO EVOLUCION ENFERMERA PACIENTE
            txt_anamnesisEnf.Clear()
            dgvEvolucionEnfermera.Rows.Clear()
            Try
                Dim evolucionEnfermeria As List(Of CLS_Anamnesis) = controlador.buscarEvolucionEnfermera(numForm)
                For Each evolucion As CLS_Anamnesis In evolucionEnfermeria
                    dgvEvolucionEnfermera.Rows.Add(evolucion.numeroFormulario,
                                                evolucion.tipoFormulario,
                                                evolucion.correlativo,
                                                evolucion.fechaDigitacion,
                                                evolucion.nomMedico,
                                                evolucion.usuario,
                                                evolucion.anamnesiscorto,
                                                evolucion.anamnesis,
                                                evolucion.editable)
                Next
            Catch ex As Exception

            End Try
            '************************************FIN EVOLUCION ENFERMERA PACIENTE
            '************************************INICIO EXAMEN FISICO MEDICO
            txtExamenFisico.Clear()
            dgvExamenFisico.Rows.Clear()
            Try
                Dim ExamenFisicoMedico As List(Of CLS_Anamnesis) = controlador.buscarHistorialAnamnesis(numForm, "2")
                For Each evolucion As CLS_Anamnesis In ExamenFisicoMedico
                    dgvExamenFisico.Rows.Add(evolucion.numeroFormulario,
                                                evolucion.tipoFormulario,
                                                evolucion.correlativo,
                                                evolucion.fechaDigitacion,
                                                evolucion.nomMedico,
                                                evolucion.usuario,
                                                evolucion.anamnesiscorto,
                                                evolucion.anamnesis,
                                                evolucion.editable)
                Next
            Catch ex As Exception

            End Try
            '************************************FIN EXAMEN FISICO MEDICO
            '************************************INICIO REGISTRO TENS
            txt_evtens.Clear()
            dgv_Tens.Rows.Clear()
            Try
                Dim evolucionTens As List(Of CLS_Anamnesis) = controlador.buscarEvoluciontTens(numForm)
                For Each evolucion As CLS_Anamnesis In evolucionTens
                    dgv_Tens.Rows.Add(evolucion.numeroFormulario,
                                                evolucion.tipoFormulario,
                                                evolucion.correlativo,
                                                evolucion.fechaDigitacion,
                                                evolucion.nomMedico,
                                                evolucion.usuario,
                                                evolucion.anamnesiscorto,
                                                evolucion.anamnesis,
                                                evolucion.editable)
                Next
            Catch ex As Exception

            End Try
            '************************************FIN REGISTRO TENS
            '************************************INICIO REGISTRO OTROS FUNCIONARIOS
            txt_regotrosprof.Clear()
            dgv_otrosProf.Rows.Clear()
            Try
                Dim regOtros As List(Of CLS_Anamnesis) = controlador.buscarEvolucionOtrosProfesionales(numForm)
                For Each registro As CLS_Anamnesis In regOtros
                    dgv_otrosProf.Rows.Add(registro.numeroFormulario,
                                                registro.tipoFormulario,
                                                registro.correlativo,
                                                registro.fechaDigitacion,
                                                registro.nomMedico,
                                                registro.usuario,
                                                registro.anamnesiscorto,
                                                registro.anamnesis,
                                                registro.editable)
                Next
            Catch ex As Exception

            End Try
            '************************************FIN REGISTRO OTROS FUNCIONARIOS

            txt_examenfisico.Text = "-DECREPTED-"
            txt_evolucion.Text = "-DECREPTED-"
            txt_indicacionesAlta.Text = dau.obtAtencionUrgencia.obtIndicacionesAlta
            txt_recetamedicamentos.Text = dau.obtAtencionUrgencia.obtRecetaMedicamentos
            If RTrim(dau.obtAtencionUrgencia.obtCategManual) = "" Then
                _detCategorizacion = ""
            Else
                _detCategorizacion = RTrim(dau.obtAtencionUrgencia.obtCategManual)
                txt_detalleCateg.Text = RTrim(dau.obtAtencionUrgencia.obtCategManual)
            End If

            txt_reg_asistente.Text = RTrim(dau.obtAtencionUrgencia.obtHipotDiagn)

            Dim param2 As List(Of String) = New List(Of String)

            'CIE10
            dgvCie10.Rows.Clear()
            Me.lb_codigo.Text = dau.obtAtencionUrgencia.obtDiagCie10
            Me.lb_descripcion.Text = controlador.BuscarDescripcion(lb_codigo.Text)
            Try
                Dim codigosCie10 As List(Of CLS_Cie10) = controlador.buscarDatosCie10Paciente(numForm)
                For Each cCie10 As CLS_Cie10 In codigosCie10
                    dgvCie10.Rows.Add(cCie10.obtCodigoCie, cCie10.obtDescripcionCie)
                Next
            Catch ex As Exception

            End Try

            ' Caracterización
            If dau.obtAtencionUrgencia.obtCaracterizacion = "C1" Then
                CarC1.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtCaracterizacion = "C2" Then
                CarC2.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtCaracterizacion = "C3" Then
                CarC3.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtCaracterizacion = "C4" Then
                CarC4.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtCaracterizacion = "C5" Then
                CarC5.Checked = True
            End If

            'Patología GES
            If dau.obtAtencionUrgencia.obtPatologiaGes = "si" Then 'SI POR DEFECTO ES "NO"
                pGesSi.Checked = True
                cb_patologiasGes.Visible = True
                cb_patologiasGes.SelectedValue = Trim(dau.obtAtencionUrgencia.obtPatGes())
                rbGesSi.Checked = True
                patologiaGes = "si"
                PatGes = controlador.buscarCodigoGes(numForm)
                'TextBox1.Visible = True
                'TextBox1.Text = Trim(controlador.BuscarDescripcionGes(cb_patologiasGes.SelectedValue))
                'CorrelativoSolicitud = controlador.BuscarCorrelativoIPD(Trim(dau.obtAtencionUrgencia.obtPatGes()), numForm, Trim(dau.obtPaciente.obtNumPaciente))
            End If
            If dau.obtAtencionUrgencia.obtPatologiaGes = "no" Then 'SI POR DEFECTO ES "SI"
                PGesNo.Checked = True
                cb_patologiasGes.Visible = False
                TextBox1.Visible = False
                TextBox1.Text = " "
                patologiaGes = "no"
                rbGesNo.Checked = True
            End If

            ' Reposo
            If dau.obtAtencionUrgencia.obtReposo = "si" Then
                ReposoSi.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtReposo = "no" Then
                ReposoNo.Checked = True
            End If

            ' Control Paciente
            If dau.obtAtencionUrgencia.obtControlPac = "si" Then
                rbControlSi.Checked = True
                rbControlNo.Checked = False
                tieneControl = "si"
            ElseIf dau.obtAtencionUrgencia.obtControlPac = "no" Then
                rbControlSi.Checked = False
                rbControlNo.Checked = True
                tieneControl = "no"
            Else
                rbControlSi.Checked = False
                rbControlNo.Checked = False
                tieneControl = ""
            End If

            ' Lugar Control Paciente
            If dau.obtAtencionUrgencia.obtControlLugar = "cons" Then
                Dim namePercapita As String
                namePercapita = controlador.ObtenerPercapitaPaciente(numForm)
                lblPacPercapita.Text = namePercapita
                lblPacPercapita.Visible = True
                contr_cons.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtControlLugar = "polic" Then
                contr_polic.Checked = True
            End If
            If dau.obtAtencionUrgencia.obtControlLugar = "otros" Then
                contr_otros.Checked = True
            End If
            txt_controldetalle.Text = dau.obtAtencionUrgencia.obtControlDetalle

            gbObs.Visible = True
            ' Observación
            If Trim(dau.obtAtencionUrgencia.obtObservacion) = "No" Then
                ObsNo.Checked = True
            End If
            If Trim(dau.obtAtencionUrgencia.obtObservacion) = "Sí" Then
                ObsSi.Checked = True
            End If

            If Trim(dau.obtAtencionUrgencia.obtObservacion) = "" Then
                chbObs.Checked = False
            End If

            'Datos recep folio
            RPA_FOR_NumerFormu.Text = dau.obtNumForm
            If dau.obtMotivConsu = 0 Then
                lbl_motivoAtencion.Text = "Accidente"
                lbl_motivoAtencionUbic.Text = dau.obtClaseAccGlosa

            Else
                lbl_motivoAtencion.Text = dau.obtMotConGlosa
                lbl_motivoAtencionUbic.Text = dau.obtMotUbicacionGlosa
            End If
            Me.lb_observacion.Text = dau.obtEnferText '         enferTextBD()

            'bacteria resistente
            Dim activarBacterias As Integer = controlador.GetItemFromDictionary(59)
            Dim bacteriasResistentes As List(Of CLS_BacteriaResistente) = controlador.getListaBacteriasResistentes(dau.obtPaciente.obtNumPaciente)

            'If bacteriasResistentes.Count > 0 And activarBacterias = 1 Then
            If bacteriasResistentes.Count > 0 Then
                btnBacteriasResistentes.Visible = True
                Dim FRM_BacteriasResistentes As New FRM_BacteriasResistentes
                FRM_BacteriasResistentes.cargaInfo(bacteriasResistentes)
                FRM_BacteriasResistentes.Show()
            Else
                btnBacteriasResistentes.Visible = False
            End If

            dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)
            Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " _
            & dau.obtPaciente.obtApMaterno & " [Registro de Atención]"
            PAC_PAC_Rut.Text = dau.obtPaciente.obtRut
            PAC_PAC_Nombre.Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " & dau.obtPaciente.obtApMaterno 'obtNumPaciente
            PAC_NUM.Text = dau.obtPaciente.obtNumPaciente
            PAC_CAR_NumerFicha.Text = dau.obtPaciente.obtNumFicha
            PAC_Edad.Text = dau.obtPaciente.obtEdad
            PAC_Unidad.Text = dau.obtPaciente.obtUnidadEdad
            sexoPaciente = dau.obtPaciente.obtSexo



            cargarDiscapacidadPaciente()
            'cargaGrillaSignosVitales()

            '***** BEGIN PRESTACIONES REALIZADAS
            'cargaGrillaPretacionesRealizadas()
            '***** END PRESTACIONES REALIZADAS
            'cargaGrillaTratamientos()
            'cargarGrillaIntervenciones()
            'cargarGrillaIntervencionesRealizadas()
            'cargaGrillaProcedEnfermeria()
            'cargaGrillaDiagnosticos() ' HAY QUE REVISAR SI LOS diagnosticos EXISTEN, SI NO ENTREGA DBNULL
            '********* CARGA TIEMPOS DE ATENCION
            cargarTiemposAtencion()
        Else
            MessageBox.Show("NO EXISTE DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error)
            RPA_FOR_NumerFormu.Select()
            bloquearControles()
            Exit Sub
        End If

        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        RPA_FDA_FechaIngreso.Text = tiempo.getFecha
        RPA_FDA_HoraIngreso.Text = tiempo.getHora
        RPA_FDA_FechaEgreso.Text = tiempo.getFecha
        AUX_HoraEgreso.Text = tiempo.getHora

        AntecedenteClinico()

        Dim sala As CLS_Sala = controlador.buscarSala(dau.obtNumForm)
        If sala.get_codCama <> "" Then
            TAB_BoxText.Text = sala.get_desBox
            cb_sala.Text = sala.get_descripcion
            salaDescripcion = sala.get_descripcion
            _sala = sala.get_codigo
            lb_camilla.Text = sala.get_codCama
            _camillaSelec = sala.get_codCama
            lb_camDes.Text = controlador.Buscar_DesCama(sala.get_codCama)
            lblesH.Text = controlador.Buscar_esHospitalizado(dau.obtNumForm)
            atc_num_estadia = controlador.buscarNumeroEstadia(dau.obtPaciente.obtNumPaciente)

            Select Case lblesH.Text
                Case "01"
                    chbObs.Checked = False
                    cbPacHospi.Checked = True
                    gbHospitalizado.Visible = True
                Case "03"
                    chbObs.Checked = True
                    cbPacHospi.Checked = False
                    gbHospitalizado.Visible = False
                Case Else
                    chbObs.Checked = False
                    cbPacHospi.Checked = False
                    gbHospitalizado.Visible = False
            End Select
            btn_grIngreso.Enabled = True
            bt_traslado.Enabled = True
            tieneCama = "S"
            BuscarMapa()
        Else
            tieneCama = "N"
            btn_grIngreso.Enabled = True
            bt_traslado.Enabled = False
        End If

        op_adulto.Checked = False
        op_niño.Checked = False
        op_bebe.Checked = False
        Me._tipoBazalete = ""
    End Sub



    Private Sub VisualizarPronosticoEgresoAlcoholemia(alcoholemia As String, medLegalDau As String)
        If alcoholemia = "S" And medLegalDau = "N" Then
            Me.PronosticoEgresoAlcoholemia.Visible = True
        ElseIf alcoholemia = "N" And medLegalDau = "S" Then
            Me.PronosticoEgresoAlcoholemia.Visible = True
        ElseIf alcoholemia = "S" And medLegalDau = "S" Then
            Me.PronosticoEgresoAlcoholemia.Visible = True
        Else
            Me.PronosticoEgresoAlcoholemia.Visible = False
        End If

    End Sub

    Private Sub cargarDiscapacidadPaciente()
        Dim discapacidad As String
        discapacidad = controlador.buscarDetalleDiscapacidad(dau.obtPaciente.obtNumPaciente)

        If discapacidad = "" Then
            lblPacDiscapacidad.Text = "Ninguna"
        Else
            lblPacDiscapacidad.Text = discapacidad
        End If
        lblPacDiscapacidad.Visible = True
    End Sub

    Private Sub apagarBotonesRegistro()
        btn_grRegEnfermeria.Enabled = False
        btn_grabarCateg.Enabled = False
        Agregar_SignosVitales.Enabled = False
        Quitar_SignosVitales.Enabled = False
        btn_grIngreso.Enabled = False
        btn_grDatMed.Enabled = False
        agregar_diag.Enabled = False
        quitar_diag.Enabled = False
        agregar_trat.Enabled = False
        quitar_tto.Enabled = False
        'agregar_farm.Enabled = False
        'quitar_farm.Enabled = False
        agregar_proced.Enabled = False
        quitar_proced.Enabled = False
        btn_grEgreso.Enabled = False
    End Sub
    Private Sub encenderBotonesRegistro()
        btn_grRegEnfermeria.Enabled = True
        btn_grabarCateg.Enabled = True
        Agregar_SignosVitales.Enabled = True
        Quitar_SignosVitales.Enabled = True
        btn_grIngreso.Enabled = True
        btn_grDatMed.Enabled = True
        agregar_diag.Enabled = True
        quitar_diag.Enabled = True
        agregar_trat.Enabled = True
        quitar_tto.Enabled = True
        'agregar_farm.Enabled = True
        'quitar_farm.Enabled = True
        agregar_proced.Enabled = True
        quitar_proced.Enabled = True
        btn_grEgreso.Enabled = True
    End Sub
    Private Sub LimpiaFormRegistroAtencion()
        'Habilitar Tab
        Datos_RegistroAtencion.SelectedTab.Enabled = True

        'Estado al dejar el box
        OpDejarEst.Checked = False
        OpDejarInest.Checked = False
        OpDejarFallec.Checked = False
        OpDejarCrit.Checked = False

        'Pronóstico
        OpLE.Checked = False
        OpMG.Checked = False
        OpGR.Checked = False

        'Categorización
        OpC1.Checked = False
        OpC2.Checked = False
        OpC3.Checked = False
        OpC4.Checked = False
        OpC5.Checked = False

        'Pertinencia
        OpPS.Checked = False
        OpPN.Checked = False

        'observacion
        ObsSi.Checked = False
        ObsNo.Checked = False

        'Alcoholemia
        ChA.Checked = False
        btnAlcohol.Enabled = False

        'permeabilidad
        Me.OpConciente.Checked = False
        Me.OpInConciente.Checked = False

        'conciencia
        OpPerm.Checked = False
        Me.OpNoPerm.Checked = False

        'hospitalizado
        cbPacHospi.Checked = False
        gbHospitalizado.Visible = False

        'observacion
        chbObs.Checked = False
        gbObs.Visible = False


        TAB_Text_DestinoPac.SelectedValue = -1
        RPA_FDA_DestiOtro.Text = ""
        RPA_FDA_DestiOtro.Visible = False
        RPA_FDA_HoraIngreso.Text = ""
        AUX_HoraEgreso.Text = ""
        lbl_HoraAtencion.Text = "--:--"
        TAB_BoxText.SelectedValue = RTrim(box_busq.SelectedValue)
        TxtGrado.Text = ""
        RPA_FDA_PronostObs.Text = ""
        cbxTipoAlta.SelectedValue = -1
        cbxMedAlta.SelectedValue = -1
        chb_mlegal.Checked = False
        txt_registro_enfermeria.Text = ""
        txt_anamnesis.Text = ""
        txt_anamnesis_historial.Text = ""
        txt_examenfisico.Text = "-DECREPTED-"
        txt_evolucion.Text = "-DECREPTED-"
        txt_indicacionesAlta.Text = ""
        txt_recetamedicamentos.Text = ""
        txt_detalleCateg.Text = ""
        _detCategorizacion = ""
        TAB_Text_DestinoPacHosp.SelectedValue = -1
        TAB_Text_DestinoPacHosp.Visible = False
        cbx_AreasFunc.SelectedValue = -1
        cbx_AreasFunc.Visible = False
        cmb_cie10.SelectedValue = -1

        ' Caracterización
        CarC1.Checked = False
        CarC2.Checked = False
        CarC3.Checked = False
        CarC4.Checked = False
        CarC5.Checked = False

        'Patología GES
        pGesSi.Checked = False
        PGesNo.Checked = False
        cb_patologiasGes.Text = ""
        cb_patologiasGes.Visible = False
        TextBox1.Text = ""
        TextBox1.Visible = False
        imp_ges.Visible = False

        'variables ges
        rbGesSi.Checked = False
        rbGesNo.Checked = False
        patologiaGes = ""
        marcaGes = ""
        PatGes = ""

        ' Reposo
        ReposoSi.Checked = False
        ReposoNo.Checked = False

        ' Control Paciente
        rbControlNo.Checked = False
        rbControlSi.Checked = False

        ' Lugar Control Paciente
        controlLugar = ""
        tieneControl = ""
        contr_cons.Checked = False
        contr_polic.Checked = False
        contr_otros.Checked = False
        txt_controldetalle.Text = ""

        'Datos recep folio
        Txt_FechaDigit.Text = "----------"
        Txt_HoraDigit.Text = "--:--:--"
        Txt_Recep.Text = "----------"
        RPA_FOR_NumerFormu.Text = ""
        lbl_motivoAtencion.Text = "----------"
        lbl_motivoAtencionUbic.Text = "----------"
        lb_observacion.Text = "----------"
        Text = ""
        PAC_PAC_Rut.Text = ""
        PAC_PAC_Nombre.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""

        txt_diag.Text = ""
        txt_tto.Text = ""
        txt_proced.Text = ""
        txt_cantproc.Text = 1

        Me.lb_codigo.Text = ""
        Me.lb_descripcion.Text = ""
        'registro lpp
        rbtLPP_Si.Checked = False
        rbtLPP_No.Checked = False
        var_LPP = ""

        LimpiaGrilla(RAU_GrillaSignosVitales)
        LimpiaGrilla(RAU_GrillaTratamientos)
        LimpiaGrilla(RAU_GrillaProcedimientos)
        LimpiaGrilla(grilla_resultproced)
        LimpiarGrilla(dgvCie10)
        '***** BEGIN PRESTACIONES REALIZADAS
        LimpiaGrilla(grilla_resultprestacrealizadas)
        LimpiaGrilla(RAU_GrillaPrestacionesRealizadas)
        '***** END PRESTACIONES REALIZADAS
        LimpiaGrilla(RAU_GrillaDiagnosticos)
        LimpiaGrilla(grilla_resultdiag)

        Me.lb_diabetico.Visible = False
        Me.lb_alergico.Visible = False
        Me.lb_hipertenso.Visible = False
        Me.LBL_CARDIO.Visible = False
        Me.LBL_TACO.Visible = False
        Me.LBL_ONCO.Visible = False
        Me.LBL_DM2.Visible = False
        Me.LBL_EQZ.Visible = False
        Me.LBL_GES18.Visible = False


        Me.lblPacDiscapacidad.Visible = False
        Me.lblPacDiscapacidad.Text = "lblPacDiscapacidad"
        If box_busq.Text = "Sector Adulto" And Trim(codigoHospital) = "101" Then
            'If box_busq.Text = "Box Adulto" And Trim(codigoHospital) = "101" Then
            btnCamilla.Visible = True
        Else
            btnCamilla.Visible = False
        End If
        '--tiempos de indicaciones
        lblFechaIndObs.Text = "."
        lblHoraIndObs.Text = "."
        lblMedIndObs.Text = "."
        chbIndObs.Checked = False
        chbIndObs.Enabled = True
        lblFechaIndHosp.Text = "."
        lblHoraIndHosp.Text = "."
        lblMedIndHosp.Text = "."
        chbIndHospitalizacion.Checked = False
        chbIndHospitalizacion.Enabled = True
        lblFechaIndPab.Text = "."
        lblHoraIndPab.Text = "."
        lblMedIndPab.Text = "."
        chbIndPabellon.Checked = False
        chbIndPabellon.Enabled = True
        'Isapre
        lbl_Isapre.Visible = False
        '-------
        'camillas
        lb_camilla.Text = ":"
        _camillaSelec = ""
        _sala = ""
        lb_camDes.Text = ""
        salaDescripcion = ""
        lblPacPercapita.Text = ""
        lblPacPercapita.Visible = False

        '----Registro Ventilación
        tieneVentilacion = ""
        tieneCanula = ""
        chbInicioVentilacion.Checked = False
        chbInicioVentilacion.Enabled = True
        lblDateInicioVent.Text = "."
        lblHoraInicioVent.Text = "."
        chbRetiroVentilacion.Checked = False
        chbRetiroVentilacion.Enabled = True
        lblDateRetiroVent.Text = "."
        lblHoraRetiroVent.Text = "."
        chbInicioCanula.Checked = False
        chbInicioCanula.Enabled = True
        lbl_DateInicioCanula.Text = "."
        lbl_HoraInicioCanula.Text = "."
        chbRetiroCanula.Checked = False
        chbRetiroCanula.Enabled = True
        lbl_DateRetiroCanula.Text = "."
        lbl_HoraRetiroCanula.Text = "."

        '----Rechazo Hospitalizacion
        rbHoAcepta.Checked = False
        rbHoRechazo.Checked = False
        tieneRechazoHo = ""
        tieneCama = ""
        tieneEgreso = ""
        atc_num_estadia = 0


        gbViaVenosa.Visible = False
        cbViaVenosa.Checked = False
        cbViaVenosa.Enabled = True
        Btn_ImprimirDato.Visible = True
        ConfigurarTiempoIndicacion()
    End Sub

    Private Sub LimpiaGrilla(grilla As DataGridView)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        grilla.ClearSelection()
    End Sub

    Private Sub bt_anClinicos_Click(sender As System.Object, e As System.EventArgs) Handles bt_anClinicos.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        Else
            buscarAntecedentesClinicos()
        End If
    End Sub
    Private Sub buscarAntecedentesClinicos()
        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(dau.obtPaciente.obtNumPaciente, controlador, Me)
        CLS_Controlador.Abrir_Formulario(antClinicos, True)
        Dim antecedClinicos As CLS_SubAntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicosRegistroAtencion(dau.obtPaciente.obtNumPaciente) 'AL CERRAR VENTANA DE ANTECEDENTES CLÍNICOS
        'INICIALIZAR PESO Y ALTURA EN NADA
        Me.lblDatoPesoPac.Text = "N/A"
        Me.lblDatoAlturaPac.Text = "N/A"
        If antecedClinicos IsNot Nothing Then
            Me.lblDatoPesoPac.Text = antecedClinicos.obtPeso.ToString + " kg"
            Me.lblDatoAlturaPac.Text = antecedClinicos.obtAltura.ToString + " cm"
            If (antecedClinicos.obtDiabetico = "S") Then
                Me.lb_diabetico.Visible = True
            Else
                Me.lb_diabetico.Visible = False
            End If

            If (antecedClinicos.obtAlerg = "S") Then
                Me.lb_alergico.Visible = True
            Else
                Me.lb_alergico.Visible = False
            End If

            If (antecedClinicos.obtHipertenso = "S") Then
                Me.lb_hipertenso.Visible = True
            Else
                Me.lb_hipertenso.Visible = False
            End If
        End If
    End Sub
    Private Sub GR_Pacientes_Click(sender As Object, e As System.EventArgs) Handles GR_Pacientes.Click
        Try
            ' Verificar si hay una fila seleccionada
            If GR_Pacientes.CurrentRow IsNot Nothing AndAlso
               GR_Pacientes.CurrentRow.Cells.Count > 0 AndAlso
               GR_Pacientes.CurrentRow.Cells(0).Value IsNot Nothing Then

                Dim cellValue As String = GR_Pacientes.CurrentRow.Cells(0).Value.ToString()
                BT_AnularDAU.Enabled = Not String.IsNullOrEmpty(cellValue)
                lblesH.Text = ""
            Else
                BT_AnularDAU.Enabled = False
            End If
        Catch ex As Exception
            ' Es recomendable al menos registrar el error
            MessageBox.Show("Ocurrió un error al procesar la selección: " & ex.Message)
            BT_AnularDAU.Enabled = False
        End Try
    End Sub

    Private Sub GR_Pacientes_DoubleClick(sender As Object, e As System.EventArgs) Handles GR_Pacientes.DoubleClick
        If GR_Pacientes.CurrentCellAddress.X >= 0 Then
            numForm = GR_Pacientes.CurrentRow.Cells(0).Value
            EnterNumerForm()
        End If
    End Sub

    Private Sub box_busq_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles box_busq.SelectedIndexChanged
        Try
            LimpiaFormRegistroAtencion()
            BuscarPacientes()
        Catch ex As Exception

        End Try

    End Sub
    Public Shared Sub LimpiarGrilla(obj_Grilla As DataGridView)
        Dim i As Integer
        For i = 0 To obj_Grilla.Rows.Count - 1
            obj_Grilla.Rows.RemoveAt(0)
        Next i

        ' obj_Grilla.Rows.Clear()
        obj_Grilla.ClearSelection()
    End Sub

    Private Sub btn_grabarCateg_Click(sender As System.Object, e As System.EventArgs) Handles btn_grabarCateg.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Exit Sub
        End If
        If _detCategorizacion = "" Then
            If txt_detalleCateg.Text = "" Then
                MessageBox.Show("Debe registrar información", "Detalle Categorización", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
            Else
                guardarDetalleCategorizacion()
            End If

        Else
            If txt_detalleCateg.Text = "" Then
                MessageBox.Show("No se puede eliminar información ya registrada", "Detalle Categorización", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
                txt_detalleCateg.Text = _detCategorizacion
            Else
                txt_detalleCateg.Text = _detCategorizacion
            End If
        End If
    End Sub
    Private Sub guardarDetalleCategorizacion()

        Dim estado As String = controlador.guardarDetalleCategorizacion(numForm, txt_detalleCateg.Text, "01")
        If estado = "no" Then
            MessageBox.Show("No se encontró DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1)
        Else
            BuscarPacientes()
            MessageBox.Show("Categorización grabada correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                MessageBoxDefaultButton.Button1)
        End If
    End Sub
    Private Sub cargarCaracterización()
        If datoCategorizacion = "C1" Then
            CarC1.Checked = True
        End If
        If datoCategorizacion = "C2" Then
            CarC2.Checked = True
        End If
        If datoCategorizacion = "C3" Then
            CarC3.Checked = True
        End If
        If datoCategorizacion = "C4" Then
            CarC4.Checked = True
        End If
        If datoCategorizacion = "C4" Then
            CarC5.Checked = True
        End If
    End Sub

    Private Sub TAB_BoxText_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_BoxText.SelectedIndexChanged
        Dim param As List(Of String) = New List(Of String)
        param = New List(Of String)
        limpiarMapa()
        cb_sala.Text = ""

        Try
            If Not TAB_BoxText.SelectedItem Is Nothing Then
                Dim param3 As List(Of String) = New List(Of String)
                param3.Add(TAB_BoxText.SelectedValue)
                param3.Add(0) 'Disponibles
                param3.Add("")
                controlador.LlenarCombo(CLS_Combo.tipoCombo.camillasDisponibilidad, param3, Cmb_Camilla)
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btn_grIngreso_Click(sender As System.Object, e As System.EventArgs) Handles btn_grIngreso.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        If (Trim(TAB_BoxText.SelectedValue) = "03" And sexoPaciente = "M") Then ' BOX 03 DE MATERNAL Y SEXO DE PACIENTE (M)ASCULINO
            MsgBox("¡Ingreso box maternal sólo pacientes femeninos!", 16, "Grabación del DAU")
            Exit Sub
        End If

        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarIngresoBox()
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo

            If numUsuario = "" Or numUsuario Is Nothing Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                guardarIngresoBox()
            End If
        End If
    End Sub
    Private Sub guardarIngresoBox()
        Dim _registroFecha As Date
        Dim _IngresoFecha As Date

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        _registroFecha = Txt_FechaDigit.Text.Substring(0, 10)
        _IngresoFecha = RPA_FDA_FechaIngreso.Text.Substring(0, 10)

        If _registroFecha > _IngresoFecha Then
            MsgBox("Fecha de Ingreso a BOX , no puede ser menor a fecha de Registro del Paciente", vbCritical)
            Exit Sub
        Else
            If _registroFecha = _IngresoFecha Then
                If Txt_HoraDigit.Text > RPA_FDA_HoraIngreso.Text Then
                    MsgBox("Hora de Ingreso a BOX , no puede ser menor a Hora de Registro del Paciente", vbCritical)
                    Exit Sub
                End If
            End If
        End If

        Dim fechaIngreso As String
        Dim horaIngreso As String = ""

        If controlador.get_Usuario.obtPrivilegio <> "01" Then
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            If lbl_HoraAtencion.Text = "--:--" Then
                horaIngreso = tiempo.getHora
            Else
                horaIngreso = lbl_HoraAtencion.Text
            End If
        Else
            horaIngreso = Trim(RPA_FDA_HoraIngreso.Text)
            If Not controlador.validarHora(horaIngreso) Then
                Exit Sub
            End If
        End If

        fechaIngreso = RPA_FDA_FechaIngreso.Text & " " & horaIngreso

        Dim estado As String = ""
        Dim matronaHRA As String = ""

        If _camillaSelec = "" Then
            MsgBox("Debe Selecciona Una Camilla")
            Exit Sub
        End If

        'Permeabilidad
        Dim Permeabilidad As String = ""
        If OpPerm.Checked = True Then
            Permeabilidad = "S"
        End If

        If OpNoPerm.Checked = True Then
            Permeabilidad = "N"
        End If

        'Conciencia
        Dim conciencia As String = ""
        If OpConciente.Checked = True Then
            conciencia = "S"
        End If

        If OpInConciente.Checked = True Then
            conciencia = "N"
        End If

        'Alcoholemia
        Dim alcoholemia As String = ""
        If ChA.Checked = True Then
            alcoholemia = "si"
            If Trim(TxtGrado.Text) = "" Then
                MsgBox("Debe indicar Grado Alcoholico", 16, "Grabación")
                Exit Sub
            End If
            Dim tieneA As String = controlador.existeIngresoAlcoholemia(numForm)
            If tieneA = "no" Then
                MsgBox("No ha ingresado los datos relacionados a la Alcoholemia", 16, "Grabación")
                Exit Sub
            End If
        Else
            alcoholemia = "no"
        End If

        'Medico Legal, para Matronas
        If chb_mlegal.Checked = True Then
            medLegal = "11"
            motivoLegal = TAB_MotUbicacion.SelectedValue
        End If


        If RTrim(TAB_BoxText.SelectedValue) <> "" Then

            estado = controlador.grabaIngresoRegistroAtencion(numForm, fechaIngreso, TAB_BoxText.SelectedValue, "", "",
                                                              "", alcoholemia, Trim(TxtGrado.Text),
                                                              "", Permeabilidad, conciencia, medLegal, motivoLegal, numUsuario)
        Else
            MsgBox("¡ Debe Indicar box de atención !", 16, "Grabación")
            Exit Sub
        End If
        '****************Camillas
        'If RTrim(_camillaSelec) <> "" Then
        '    Dim _evento As String
        '    _evento = "Se Actualizó  DAU " & numForm & " en camilla " & _camillaSelec 'Cmb_Camilla.SelectedValue
        '    controlador.SetLogCamilla(_camillaSelec, numForm, _evento) 'Cmb_Camilla.SelectedValue
        '    Select Case Trim(lblesH.Text)
        '        Case "01"
        '            controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "01") 'camilla hospitalizado
        '        Case "02"
        '            controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "02") 'camilla normal
        '        Case "03"
        '            controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "03") 'camilla observación
        '        Case ""
        '            controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "02") 'camilla normal
        '    End Select
        'End If
        '******************
        If matronaHRA = "" Then
            Call grabarCama(RTrim(lb_camilla.Text), "I")
        End If

        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                'controlador.VBG_SC_SacaPaciList_Exec(numForm)
                bt_traslado.Enabled = True
                btn_grIngreso.Enabled = True

                BuscarPacientes()
                EnterNumerForm()
            End If
        End If
        If _sala = "" Then
            getRefreshMapa()
        Else
            BuscarMapa()
        End If

    End Sub

    Private Sub grabarCama(_camillaSelec As String, tmovimiento As String)
        If RTrim(_camillaSelec) <> "" Then
            Dim _evento As String
            _evento = "Se Actualizó  DAU " & numForm & " en camilla " & _camillaSelec 'Cmb_Camilla.SelectedValue

            If _camillaSelec <> ":" Then
                controlador.SetLogCamilla(_camillaSelec, numForm, _evento, tmovimiento) 'Cmb_Camilla.SelectedValue
            End If

            Select Case Trim(Me.lblesH.Text)
                Case "01"
                    controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "01") 'camilla hospitalizado
                Case "02"
                    controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "02") 'camilla normal
                Case "03"
                    controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "03") 'camilla observación
                Case "esH"
                    controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "02") 'camilla normal
                Case ""
                    controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, "02") 'camilla normal
            End Select
        End If
    End Sub



    Private Sub btn_grDatMed_Click(sender As System.Object, e As System.EventArgs) Handles btn_grDatMed.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_anamnesis.Text = ""
            Return
        End If
        If tieneCama = "N" Then
            MessageBox.Show("Paciente no Registra ingreso a box, no se puede evolucionar", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim text = txt_anamnesis.Text
        If RTrim(text) = "" Then
            MsgBox("Campo de datos vacío, debe ingresar detalle de anamnesis", vbObjectError)
            Exit Sub
        End If

        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarAnamnesis(numUsuario, "1", text)
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
                Exit Sub
            End If

            If (Not _acceptedUserEvolucionMedico.Contains(tipoUser)) Then
                MsgBox("Sólo Médicos pueden ingresar evolución. ")
                Exit Sub
            Else
                Dim estado As String = controlador.buscarIndicacionHospitalizacionMedico(numForm)

                If estado = "SI" Then
                    guardarAnamnesis(numUsuario, "1", text)
                Else
                    Dim Message As String = "El paciente tiene indicación de Hospitalizacion?"
                    Dim Caption As String = "Indicación Hospitalización"
                    Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

                    Dim Result As DialogResult

                    Result = MessageBox.Show(Message, Caption, Buttons)

                    If Result = System.Windows.Forms.DialogResult.Yes Then
                        ingresarTipoCamaIndicacionHo(numUsuario, numForm)
                    End If
                    guardarAnamnesis(numUsuario, "1", text)
                End If
            End If
        End If
    End Sub
    Private Sub guardarAnamnesis(numUsuario As String, tipo As String, text As String)
        Dim estado As String = ""

        If (text.Trim().Equals("")) Then

            If (tipo = "1") Then
                MsgBox("¡ Debe escribir la anamnesis del paciente !", 16, "Grabación")
                Return
            End If
            If (tipo = "2") Then
                MsgBox("¡ Debe escribir el examen físico del paciente !", 16, "Grabación")
                Return
            End If
        End If

        LblCaracteresHist.Text = Len(txt_anamnesis_historial.Text)
        estado = controlador.grabaInfMedicaRegistroAtencion(numForm, Trim(text), numUsuario, tipo)

        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                If patologiaGes = "" Then
                    Dim Message As String = "Debe indicar si la atención es GES?"
                    Dim Caption As String = "Indicación Prestación GES"
                    Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

                    Dim Result As DialogResult

                    Result = MessageBox.Show(Message, Caption, Buttons)

                    If Result = System.Windows.Forms.DialogResult.Yes Then
                        marcaGes = "S"
                        rbGesSi.PerformClick()
                    Else
                        rbGesNo.Checked = True
                        controlador.actualizarGesNo(numForm, "no")
                    End If
                End If
                EnterNumerForm()
            End If
        End If

    End Sub

    Public Sub guardarDesdeFav(numUsuario As String, tipo As String, text As String)
        guardarAnamnesis(numUsuario, tipo, text)
    End Sub
    Public Sub guardarDiagDesdeFav(numUsuario As String, codigo As String)
        Try

            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            controlador.guardarRegistro(numForm, -1, tiempo.getFecha, tiempo.getHora, codigo, numUsuario, CLS_Registro.tipoRegistro.diagnostico)
            cargaGrillaDiagnosticos()
        Catch ex As Exception
            ' No se ha seleccionado examen
        End Try
    End Sub
    Public Sub guardarDiagEgresoDesdeFav(codigo As String, descripcion As String)
        Try
            dgvCie10.Rows.Add(codigo, descripcion)
        Catch ex As Exception
            ' No se ha seleccionado examen
        End Try
    End Sub 'guardarDiagEgresoDesdeFav
    Private Sub btn_grRegEnfermeria_Click(sender As System.Object, e As System.EventArgs) Handles btn_grRegEnfermeria.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Exit Sub
        End If

        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim estado As String = ""
        If Trim(txt_registro_enfermeria.Text) <> "" Then
            estado = controlador.grabaRegEnfermeriaRegistroAtencion(numForm, Trim(txt_registro_enfermeria.Text))

        Else
            MsgBox("¡ No puede enviar el campo vacío !", 16, "Grabación")
            Exit Sub
        End If
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                EnterNumerForm()
            End If
        End If
    End Sub

    Private Sub btn_grEgreso_Click(sender As System.Object, e As System.EventArgs) Handles btn_grEgreso.Click
        If tieneEgreso = "S" Then
            Return
        End If
        chequearDatosEgreso()
    End Sub

    Private Sub BT_AnularDAU_Click(sender As System.Object, e As System.EventArgs) Handles BT_AnularDAU.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        Dim categoria As Boolean = OpC1.Checked

        If categoria Then
            MsgBox("Paciente ha sido Categorizado ESI 1, no se puede ejecutar abandono.", vbInformation + vbOKOnly, "Sistema de Urgencia")
            Exit Sub
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 1)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            If numUsuario = "" Or numUsuario Is Nothing Then
                MsgBox("Esta opción está reservada únicamente para supervisores autorizados. No tienes los permisos necesarios para utilizarla.", vbCritical)
                Exit Sub
            Else
                Dim Message As String = "Está seguro de indicar Abandono ?"
                Dim Caption As String = "Unidad de Emergencia"
                Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

                Dim Result As DialogResult

                Result = MessageBox.Show(Message, Caption, Buttons)
                If Result = System.Windows.Forms.DialogResult.Yes Then
                    ingresarAbandono(RPA_FOR_NumerFormu.Text, numUsuario)
                End If
            End If
        End If


    End Sub
    Private Sub ingresarAbandono(numform As String, nomUser As String)
        Dim estado As String = controlador.ingresarAbandonoUE(numform, nomUser)
        If estado = "si" Then
            MsgBox("Atención:Los Datos han sido ingresados...", vbInformation)
            BuscarPacientes()
            EnterNumerForm()
        Else
            MsgBox("Problemas al ingresar dato de abandono, comunicarse con infórmatica", vbCritical)
            Exit Sub
        End If
    End Sub
    Private Sub anularDauHRA()
        Dim time As CLS_Tiempo = controlador.getTiempo
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        Dim Message As String = "Desea Anular Dau por NEA (No espera atención) ?"
        Dim Caption As String = "Unidad de Emergencia"
        Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

        Dim Result As DialogResult

        Result = MessageBox.Show(Message, Caption, Buttons)

        If Result = System.Windows.Forms.DialogResult.Yes Then
            Call controlador.SC_URG_URG_AnulaDAU_Exec(numForm)
            Dim grabo As String = controlador.GrabarEstadoFormulario(numForm, time.getFecha, "01", "01", usuario.obtUsuario, "No espera atención")
            If grabo = "si" Then
                MsgBox("Atención:Los Datos han sido ingresados...", vbInformation)
                '***************Grabar alta Camilla
                Dim camillaPac As String = controlador.existeEnCamilla(numForm)
                If Trim(camillaPac) = "Si" Then
                    controlador.AltaCamillaXFormulario(numForm)
                    Dim _evento As String
                    _evento = "Se anuló  DAU " & numForm & " de camilla " & lb_camilla.Text 'Cmb_Camilla.SelectedValue
                    controlador.SetLogCamilla(lb_camilla.Text, numForm, _evento, "E")
                End If
                '*******
            End If
        End If
    End Sub
    Private Sub anularOtrosHospitales()
        If GR_Pacientes.CurrentRow.Cells(0).Value <> "" Then
            Dim camilla As String = lb_camilla.Text
            Dim numForm As String = Convert.ToString(GR_Pacientes.CurrentRow.Cells(0).Value)
            Dim nombreCompleto As String = Convert.ToString(GR_Pacientes.CurrentRow.Cells(1).Value)
            Dim estadoFormulario As String = "01"
            Dim anularRecepcion As FRM_AnularRecepcion = New FRM_AnularRecepcion(camilla, estadoFormulario, numForm, nombreCompleto, controlador, "atencion")
            CLS_Controlador.Abrir_Formulario(anularRecepcion, True)
            BuscarPacientes()
            EnterNumerForm()
        Else
            MsgBox("Debe seleccionar un Paciente del Listado", vbCritical)
        End If
    End Sub
    Private Sub boton_conexion_user_Click(sender As System.Object, e As System.EventArgs) Handles boton_conexion_user.Click
        grupo_pacientes.Enabled = False
        'grupo_datospaciente.Enabled = False
        bt_anClinicos.Enabled = False
        Btn_antecedPaciente.Enabled = False
        Datos_RegistroAtencion.Enabled = False
        grupo_usuarios.Enabled = False
        grupo_cambiousuario.Visible = True
        Btn_ImprimirDato.Enabled = False

        cuser.SelectedIndex = -1
        controlador.get_Usuario = Nothing
        txt_usuario_conectado.Text = "-------------"
        cpassword.Text = ""
        marcaCambioClave = "camusuario"
    End Sub

    Private Sub btn_cambiarUsuario_Click(sender As System.Object, e As System.EventArgs) Handles btn_cambiarUsuario.Click
        cambiarUsuario()
    End Sub

    Private Sub cambiarCodigoUrg()
        Dim usuario As CLS_Usuario = controlador.autentificarUsuario(cuser.Text, cpassword.Text, Me.cmb_servidor.Text)
        If usuario IsNot Nothing Then
            Dim userClaverChange As FRM_CambioCodigoClave = New FRM_CambioCodigoClave(controlador, usuario)
            CLS_Controlador.Abrir_Formulario(userClaverChange, True)
            Dim cod As String = userClaverChange.codCambio
            txt_usuario_conectado.Text = controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtUsuario))
            If cuser.Items.IndexOf(controlador.get_Usuario.obtUsuario) = -1 Then
                cuser.Items.Add(controlador.get_Usuario.obtUsuario)
            End If
            grupo_usuarios.Enabled = True
            grupo_pacientes.Enabled = True
            grupo_cambiousuario.Visible = False
            bt_anClinicos.Enabled = True
            Btn_antecedPaciente.Enabled = True
            If RPA_FOR_NumerFormu.Text <> "" Then
                EnterNumerForm()
            End If
            Call Privilegios(controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtPrivilegio)), controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtTipo)))
        Else
            MessageBox.Show("Su Clave no está vigente pongase en contacto con el Departamento de Informática. Gracias !!!",
                                    "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btn_cambiarCancel_Click(sender As System.Object, e As System.EventArgs) Handles btn_cambiarCancel.Click
        End
    End Sub

    Private Sub cpassword_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cpassword.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            cambiarUsuario()
        End If
    End Sub
    Private Sub signos_vitales_Enter(sender As Object, e As System.EventArgs) Handles signos_vitales.Enter
        cargaGrillaSignosVitales()

    End Sub

    Private Sub tpExamenFisico_Enter(sender As Object, e As EventArgs) Handles tpExamenFisico.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub evEnfermera_Enter(sender As Object, e As EventArgs) Handles evEnfermera.Enter
        verificarIngresoPaciente()
    End Sub

    Private Sub UcSolicitudLaboratorio1_Enter(sender As Object, e As EventArgs)
        verificarIngresoPaciente()
    End Sub

    Private Sub SolicitudRayos1_Enter(sender As Object, e As EventArgs)
        verificarIngresoPaciente()
    End Sub

    Private Sub registroprestacionesrealizadas_Enter(sender As Object, e As EventArgs) Handles registroprestacionesrealizadas.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub tpSolicitudes_Enter(sender As Object, e As EventArgs) Handles tpSolicitudes.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub ingreso_Enter(sender As Object, e As System.EventArgs) Handles ingreso.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub anamnesis_Enter(sender As Object, e As System.EventArgs) Handles anamnesis.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub diagnosticos_Enter(sender As Object, e As System.EventArgs) Handles diagnosticos.Enter
        verificarIngresoPaciente()
        cargaGrillaDiagnosticos()
    End Sub
    Private Sub laboratorio_Enter(sender As Object, e As System.EventArgs)
        verificarIngresoPaciente()
    End Sub

    Private Sub rayos_Enter(sender As Object, e As System.EventArgs)
        verificarIngresoPaciente()
    End Sub
    Private Sub tratamiento_Enter(sender As Object, e As System.EventArgs) Handles tratamiento.Enter
        verificarIngresoPaciente()
        cargaGrillaTratamientos()
    End Sub
    Private Sub farmacos_Enter(sender As Object, e As System.EventArgs)
        verificarIngresoPaciente()
    End Sub
    Private Sub procedimientos_Enter(sender As Object, e As System.EventArgs) Handles procedimientos.Enter
        verificarIngresoPaciente()
        cargaGrillaProcedEnfermeria()
    End Sub
    Private Sub egreso_Enter(sender As Object, e As System.EventArgs) Handles egreso.Enter
        verificarIngresoPaciente()
    End Sub
    Private Sub tblProcedimientoEnfermeria__Enter(sender As Object, e As System.EventArgs) Handles tblProcedimientoEnfermeria.Enter
        verificarIngresoPaciente()
        cargarGrillaIntervencionesRealizadas()
        cargaGrillaPretacionesRealizadas()
    End Sub
    Private Sub verificarIngresoPaciente()

        DesactivarBotonAlimentacion()

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Datos_RegistroAtencion.SelectedTab.Enabled = False
            Return
        Else
            If Datos_RegistroAtencion.SelectedTab.Name = "anamnesis" Or Datos_RegistroAtencion.SelectedTab.Name = "tratamiento" Then
                cargaGrillaDiagnosticos()
                If RAU_GrillaDiagnosticos.RowCount = 0 Then
                    MessageBox.Show("Para registrar evolución por Norma Técnica Nro. 149 debe registrar hipótesis diagnostica. !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Datos_RegistroAtencion.SelectedTab = diagnosticos
                End If
            End If
            Datos_RegistroAtencion.SelectedTab.Enabled = True
        End If

        'If lbl_HoraAtencion.Text = "--:--" And controlador.get_Usuario.obtPrivilegio <> "01" Then
        '    MessageBox.Show("Paciente No Registra Ingreso al Box, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    Datos_RegistroAtencion.SelectedTab = ingreso
        'End If
    End Sub

    Private Sub Btn_ImprimirDato_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ImprimirDato.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        Else
            Dim RutPaciente As String = RTrim(PAC_PAC_Rut.Text)
            Dim FichaPaciente As String = RTrim(PAC_CAR_NumerFicha.Text)
            Dim NombreCompleto As String = RTrim(PAC_PAC_Nombre.Text)
            dau = controlador.cargaRegAtencionUrgencia(numForm)
            Dim xx As Form1 = New Form1(RutPaciente, NombreCompleto, numForm, FichaPaciente, dau.obtPaciente.obtNumPaciente, controlador)
            CLS_Controlador.Abrir_Formulario(xx, True)
        End If


    End Sub

    Private Sub Btn_BuscarDau_Click(sender As System.Object, e As System.EventArgs) Handles Btn_BuscarDau.Click
        Dim buscarDau As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(0, controlador)
        CLS_Controlador.Abrir_Formulario(buscarDau, True)
        numForm = buscarDau.numForm
        EnterNumerForm()
    End Sub

    Private Sub Btn_antecedPaciente_Click(sender As System.Object, e As System.EventArgs) Handles Btn_antecedPaciente.Click
        Dim antecedentes As FRM_AntecedentesPac = New FRM_AntecedentesPac(controlador)
        CLS_Controlador.Abrir_Formulario(antecedentes, True)
    End Sub

    'Private Sub BT_SacarLlamado_Click(sender As System.Object, e As System.EventArgs) Handles BT_SacarLlamado.Click
    '    If GR_Pacientes.CurrentRow.Cells(0).Value <> "" Then
    '        Dim numForm As String = Convert.ToString(GR_Pacientes.CurrentRow.Cells(0).Value)

    '        controlador.VBG_SC_SacaPaciList_Exec(numForm)
    '        BuscarPacientes()
    '        EnterNumerForm()
    '    Else
    '        MsgBox("Debe seleccionar un Paciente del Listado", vbCritical)
    '    End If
    'End Sub

    '**** SIGNOS VITALES
    Private Sub Agregar_SignosVitales_Click(sender As System.Object, e As System.EventArgs) Handles Agregar_SignosVitales.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Exit Sub
        End If

        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        AgregarSignosVitales("add", Nothing)
    End Sub

    Private Sub RAU_GrillaSignosVitales_Click(sender As Object, e As System.EventArgs) Handles RAU_GrillaSignosVitales.Click
        GR_CambiarColorFilaSeleccionada(RAU_GrillaSignosVitales)
    End Sub

    Private Sub RAU_GrillaSignosVitales_DoubleClick(sender As Object, e As System.EventArgs) Handles RAU_GrillaSignosVitales.DoubleClick
        AgregarSignosVitales("edit", RAU_GrillaSignosVitales)
    End Sub

    Public Sub AgregarSignosVitales(modo As String, grilla As DataGridView)
        Dim agregarSignosVitales As FRM_AgregarSignosVitales = New FRM_AgregarSignosVitales(numForm, modo, grilla, controlador)
        CLS_Controlador.Abrir_Formulario(agregarSignosVitales, True)
        cargaGrillaSignosVitales()
    End Sub

    Private Sub Quitar_SignosVitales_Click(sender As System.Object, e As System.EventArgs) Handles Quitar_SignosVitales.Click
        If tieneEgreso = "S" Then
            Return
        End If
        EliminarRegistro(RAU_GrillaSignosVitales, CLS_Registro.tipoRegistro.signosvitales)
    End Sub

    '**** DIAGNOSTICO
    Private Sub grilla_resultdiag_Click(sender As Object, e As System.EventArgs) Handles grilla_resultdiag.Click
        GR_CambiarColorFilaSeleccionada(grilla_resultdiag)
    End Sub

    Private Sub RAU_GrillaDiagnosticos_Click(sender As Object, e As System.EventArgs) Handles RAU_GrillaDiagnosticos.Click
        GR_CambiarColorFilaSeleccionada(RAU_GrillaDiagnosticos)
    End Sub

    Private Sub grilla_resultdiag_DoubleClick(sender As Object, e As System.EventArgs) Handles grilla_resultdiag.DoubleClick

        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) = "101" Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo

            If numUsuario = "" Or numUsuario Is Nothing Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
            Else
                AgregarRegistro(grilla_resultdiag, RAU_GrillaDiagnosticos, CLS_Registro.tipoRegistro.diagnostico, numUsuario)
            End If
        Else
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            AgregarRegistro(grilla_resultdiag, RAU_GrillaDiagnosticos, CLS_Registro.tipoRegistro.diagnostico, usuario.obtUsuario)
        End If


    End Sub

    Private Sub btn_grDiagManual_Click(sender As System.Object, e As System.EventArgs) Handles btn_grDiagManual.Click
        Dim obj = New FRM_AccesoListaFavorito(controlador, "vardiag")
        obj.Show()
    End Sub
    Private Sub guardarDiagnosticos(cuentaUser As String)
        Dim diag As String = Trim(txt_diag.Text)
        If diag <> "" Then
            Dim tiempo As CLS_Tiempo = controlador.getTiempo

            Dim grabo As String = controlador.grabaDiagnostico(numForm, diag, cuentaUser, tiempo.getFecha, tiempo.getHora)
            If grabo = "si" Then
                cargaGrillaDiagnosticos()
            End If
        End If
    End Sub
    Private Sub quitar_diag_Click(sender As System.Object, e As System.EventArgs) Handles quitar_diag.Click
        If tieneEgreso = "S" Then
            Return
        End If

        EliminarDiagnostico(RAU_GrillaDiagnosticos, CLS_Registro.tipoRegistro.diagnostico)

    End Sub

    Private Sub txt_diag_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_diag.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            btn_grDiagManual_Click(e, e)
        End If
    End Sub

    Private Sub txt_diag_TextChanged(sender As Object, e As System.EventArgs) Handles txt_diag.TextChanged
        'buscarDiagnosticoCie10(grilla_resultdiag, Trim(txt_diag.Text))
        LanzarBusqueda(grilla_resultdiag, CLS_Registro.tipoRegistro.diagnostico, txt_diag.Text)
    End Sub

    Private Sub agregar_diag_Click(sender As System.Object, e As System.EventArgs) Handles agregar_diag.Click
        If tieneEgreso = "S" Then
            Return
        End If
        grilla_resultdiag_DoubleClick(e, e)
    End Sub
    '***----------***  TABLA DE REGISTROS ***----------*** 
    Private Sub LanzarBusqueda(grilla As DataGridView, tipo As CLS_Registro.tipoRegistro, texto As String)
        _textoPendiente = Trim(texto)
        _tipoPendiente = tipo
        _debounce.Tag = grilla ' guardo referencia a la grilla que disparó
        _debounce.Stop()
        _debounce.Start()
    End Sub

    Private Async Sub _debounce_Tick(sender As Object, e As EventArgs) Handles _debounce.Tick
        _debounce.Stop()
        Dim texto = _textoPendiente
        Dim tipo = _tipoPendiente
        Dim grilla = TryCast(_debounce.Tag, DataGridView)

        If grilla Is Nothing Then Exit Sub

        If Not _cachePorTipo.ContainsKey(tipo) OrElse _cachePorTipo(tipo) Is Nothing Then
            Await CacheAsync(tipo, texto)
        End If

        If grilla Is grilla_resultto Then
            AplicarFiltroGenerico(grilla_resultto, tipo, texto, _tratamientoEstado)
        ElseIf grilla Is grilla_resultdiag Then
            AplicarFiltroGenerico(grilla_resultdiag, tipo, texto, _diagnosticoEstado)
        ElseIf grilla Is grilla_resultproced Then
            AplicarFiltroGenerico(grilla_resultproced, tipo, texto, _procedimientoEstado)
        Else
            Dim dummy As Boolean = False
            AplicarFiltroGenerico(grilla, tipo, texto, dummy)
        End If
    End Sub


    Private Async Function CacheAsync(tipo As CLS_Registro.tipoRegistro, seed As String) As Task
        If _cachePorTipo.ContainsKey(tipo) AndAlso _cachePorTipo(tipo) IsNot Nothing Then Return

        Dim sem = _locksPorTipo(tipo)
        Await sem.WaitAsync()
        Try
            If Not _cachePorTipo.ContainsKey(tipo) OrElse _cachePorTipo(tipo) Is Nothing Then
                Dim textoConsulta As String = ""
                If Not SpAceptaVacio() AndAlso (seed IsNot Nothing AndAlso seed.Length >= 4) Then
                    textoConsulta = seed
                End If

                Dim dt = Await Task.Run(Function() controlador.BuscarRegistros(textoConsulta, tipo))
                _cachePorTipo(tipo) = dt
            End If
        Finally
            sem.Release()
        End Try
    End Function

    Private Function SpAceptaVacio() As Boolean
        ' Cambia a False si tu SP no devuelve nada con texto=""
        Return True
    End Function

    Private Sub ConfigurarGrillaGenerica(grilla As DataGridView, tipo As CLS_Registro.tipoRegistro, ByRef Estado As Boolean)
        If Estado Then Exit Sub
        grilla.AutoGenerateColumns = False
        If grilla.Columns.Count < 2 Then
            grilla.Columns.Clear()
            grilla.Columns.Add(New DataGridViewTextBoxColumn()) ' 0 = Código
            grilla.Columns.Add(New DataGridViewTextBoxColumn()) ' 1 = Descripción
        End If
        Dim colCodigo = DirectCast(grilla.Columns(0), DataGridViewTextBoxColumn)
        Dim colDesc = DirectCast(grilla.Columns(1), DataGridViewTextBoxColumn)

        Select Case tipo
            Case CLS_Registro.tipoRegistro.tratamiento
                colCodigo.HeaderText = "Código" : colCodigo.DataPropertyName = "codRegistro" : colCodigo.Visible = False
                colDesc.HeaderText = "Procedimiento" : colDesc.DataPropertyName = "registro" : colDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            Case CLS_Registro.tipoRegistro.diagnostico
                colCodigo.HeaderText = "Código" : colCodigo.DataPropertyName = "codRegistro" : colCodigo.Visible = False
                colDesc.HeaderText = "Diagnóstico" : colDesc.DataPropertyName = "registro" : colDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            Case CLS_Registro.tipoRegistro.procedimiento
                colCodigo.HeaderText = "Código" : colCodigo.DataPropertyName = "codRegistro" : colCodigo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                colDesc.HeaderText = "Procedimiento" : colDesc.DataPropertyName = "registro" : colDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End Select

        Estado = True
    End Sub

    Private Function EscapeLikeValue(value As String) As String
        ' Escapa caracteres especiales para RowFilter (', %, [, ])
        If value Is Nothing Then Return String.Empty
        Return value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("]", "[]]")
    End Function

    Private ReadOnly _cacheLock As New Object() ' si ya tienes uno, usa ese

    Private Sub AplicarFiltroGenerico(grilla As DataGridView, tipo As CLS_Registro.tipoRegistro, texto As String, ByRef Estado As Boolean)
        Dim dt As DataTable = Nothing

        ' --- Bloque crítico: tomar snapshot del DataTable una sola vez ---
        SyncLock _cacheLock
            If _cachePorTipo Is Nothing OrElse Not _cachePorTipo.TryGetValue(tipo, dt) OrElse dt Is Nothing Then
                grilla.DataSource = Nothing
                grilla.Rows.Clear()
                Exit Sub
            End If
        End SyncLock
        ' ----------------------------------------------------------------

        ' OJO: si ConfigurarGrillaGenerica toca el diccionario, muévela arriba del SyncLock
        ConfigurarGrillaGenerica(grilla, tipo, Estado)

        Dim dv As DataView = dt.DefaultView ' usamos la referencia local, no volvemos a tocar el diccionario

        Dim t As String = If(texto, String.Empty)
        t = EscapeLikeValue(t)

        If t.Length >= 1 Then
            dv.RowFilter = $"registro LIKE '%{t}%'"
        ElseIf t.Length = 0 Then
            dv.RowFilter = ""
        Else
            dv.RowFilter = "1=0"
        End If

        grilla.DataSource = dv
        grilla.ClearSelection()
    End Sub

    Private Sub CambiarColorFilaSeleccionada(grilla As DataGridView)
        ' Restaurar color de la fila anterior
        If filaAnterior IsNot Nothing Then
            filaAnterior.DefaultCellStyle.BackColor = Color.White
            filaAnterior.DefaultCellStyle.SelectionBackColor = Color.White
            filaAnterior.DefaultCellStyle.ForeColor = Color.Black
            filaAnterior.DefaultCellStyle.SelectionForeColor = Color.Black
        End If

        ' Colorear la fila actual
        If grilla.CurrentRow IsNot Nothing Then
            Dim fila = grilla.CurrentRow

            fila.DefaultCellStyle.BackColor = Color.Yellow
            fila.DefaultCellStyle.SelectionBackColor = Color.Yellow
            fila.DefaultCellStyle.ForeColor = Color.Black
            fila.DefaultCellStyle.SelectionForeColor = Color.Black

            ' Guardar como fila anterior
            filaAnterior = fila
        End If
    End Sub
    '***----------***  TABLA DE REGISTROS ***----------*** 

    '***** TRATAMIENTO***** 
    Private Sub txt_tto_TextChanged(sender As Object, e As System.EventArgs) Handles txt_tto.TextChanged
        LanzarBusqueda(grilla_resultto, CLS_Registro.tipoRegistro.tratamiento, txt_tto.Text)
    End Sub

    Private Sub grilla_resultto_Click(sender As Object, e As System.EventArgs) Handles grilla_resultto.Click
        CambiarColorFilaSeleccionada(grilla_resultto)
    End Sub

    Private Sub grilla_resultto_DoubleClick(sender As Object, e As System.EventArgs) Handles grilla_resultto.DoubleClick
        If tieneEgreso = "S" Then
            Return
        End If

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        Else
            ' ### SI GUARDA PROFESIONAL ENTONCES "NO" SE PUEDE ELIMINAR, SI NO SE GUARDA EL PROFESINAL "SI" SE PUEDE ELIMINAR
            ' ### SI SE INGRESA USUARIO SIGNIFICA QUE SE ENCUENTRA VALIDADO
            If Trim(codigoHospital) = "101" Then
                AgregarRegistro(grilla_resultto, RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento, "")
            Else
                Dim usuario As CLS_Usuario = controlador.get_Usuario
                AgregarRegistro(grilla_resultto, RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento, usuario.obtUsuario)
            End If
        End If
    End Sub

    Private Sub agregar_trat_Click(sender As System.Object, e As System.EventArgs) Handles agregar_trat.Click
        If tieneEgreso = "S" Then
            Return
        End If

        If grilla_resultto.SelectedCells.Count > 0 Then
            grilla_resultto_DoubleClick(e, e)
        End If
    End Sub

    Private Sub quitar_tto_Click(sender As System.Object, e As System.EventArgs) Handles quitar_tto.Click
        If tieneEgreso = "S" Then
            Return
        End If
        eliminarIndicacion(RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento)
        cargaGrillaTratamientos()
    End Sub
    Private Sub RAU_GrillaTratamientos_Click(sender As Object, e As System.EventArgs)
        GR_CambiarColorFilaSeleccionada(RAU_GrillaTratamientos)
    End Sub



    '***** PROCEDIMIENTOS DE ENFERMERÍA
    Private Sub btn_agregarProced_Click(sender As System.Object, e As System.EventArgs)
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        Try
            ' 1. Validar que exista una fila seleccionada
            If grilla_resultproced.CurrentRow Is Nothing Then
                MsgBox("Por favor, seleccione una fila de la lista de procedimientos.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' 2. Validar que la celda no sea nula antes de convertir a String
            Dim cellValue = grilla_resultproced.CurrentRow.Cells(0).Value
            Dim codProced As String = If(cellValue IsNot Nothing, cellValue.ToString(), "")

            If String.IsNullOrEmpty(codProced) Then
                MsgBox("El procedimiento seleccionado no es válido.")
                Exit Sub
            End If

            ' ... resto de tu lógica de grabado ...
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            Dim usuario As CLS_Usuario = controlador.get_Usuario

            codProced = controlador.valorizarPrestacionProced(numForm, dau.obtModalidad, dau.obtPrevisionCodigo, dau.obtTipoPrevisionCodigo, dau.obtTipoAtencion, dau.obtPaciente.obtNumPaciente, codProced, txt_cantproc.Text, 0, "I", 0)

            cargaGrillaProcedEnfermeria()
            txt_cantproc.Text = "1"

        Catch ex As Exception
            MsgBox("Error al agregar procedimiento: " & ex.Message)
        End Try
    End Sub

    Private Sub txt_proced_TextChanged(sender As Object, e As System.EventArgs) Handles txt_proced.TextChanged
        'buscarResultados(grilla_resultproced, Trim(txt_proced.Text), CLS_Registro.tipoRegistro.procedimiento)
        LanzarBusqueda(grilla_resultproced, CLS_Registro.tipoRegistro.procedimiento, txt_proced.Text)
        'Console.WriteLine(CLS_Registro.tipoRegistro.procedimiento) ' 5 = procedimiento
    End Sub

    Private Sub grilla_resultproced_Click(sender As Object, e As System.EventArgs) Handles grilla_resultproced.Click
        GR_CambiarColorFilaSeleccionada(grilla_resultproced)
    End Sub

    Private Sub grilla_resultproced_DoubleClick(sender As Object, e As System.EventArgs) Handles grilla_resultproced.DoubleClick
        If tieneEgreso = "S" Then
            Return
        End If
        btn_agregarProced_Click(e, e)
    End Sub

    Private Sub RAU_GrillaProcedimientos_CellEndEdit(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles RAU_GrillaProcedimientos.CellEndEdit
        Dim codProced As String = RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_codigo").Value
        Dim graboBien As String = controlador.valorizarPrestacionProced(numForm, dau.obtModalidad, dau.obtPrevisionCodigo, dau.obtTipoPrevisionCodigo, dau.obtTipoAtencion,
                                                                        dau.obtPaciente.obtNumPaciente, codProced, RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_cantidad").Value, 0, "I",
                                                                        RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_corrins").Value)
        cargaGrillaProcedEnfermeria()
    End Sub

    Private Sub RAU_GrillaProcedimientos_Click(sender As Object, e As System.EventArgs) Handles RAU_GrillaProcedimientos.Click
        GR_CambiarColorFilaSeleccionada(RAU_GrillaProcedimientos)
    End Sub

    Private Sub agregar_proced_Click(sender As Object, e As System.EventArgs) Handles agregar_proced.Click
        If tieneEgreso = "S" Then
            Return
        End If
        Call grilla_resultproced_DoubleClick(e, e)
    End Sub

    Private Sub quitar_proced_Click(sender As System.Object, e As System.EventArgs) Handles quitar_proced.Click
        If tieneEgreso = "S" Then
            Return
        End If
        If RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_codigo").Value IsNot Nothing Then
            Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el procedimiento de enfermería seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
            If respuesta = Windows.Forms.DialogResult.Yes Then
                Dim codProced As String = RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_codigo").Value
                Dim graboBien As String = controlador.valorizarPrestacionProced(numForm, dau.obtModalidad, dau.obtPrevisionCodigo, dau.obtTipoPrevisionCodigo, dau.obtTipoAtencion,
                                                                        dau.obtPaciente.obtNumPaciente, codProced, RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_cantidad").Value, 0, "E",
                                                                        RAU_GrillaProcedimientos.CurrentRow.Cells("gr_pro_corrins").Value)
                cargaGrillaProcedEnfermeria()
            End If
        End If
    End Sub

    '***** CARGA GRILLAS
    Private Sub cargaGrillaDiagnosticos()
        cargaGrillaRegistros(RAU_GrillaDiagnosticos, CLS_Registro.tipoRegistro.diagnostico)
    End Sub
    Private Sub cargaGrillaTratamientos()
        'cargaGrillaRegistros(RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento)
        cargaDatosIndicaciones(RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento)
    End Sub
    Private Sub cargaGrillaSignosVitales()
        cargaGrillaRegistros(RAU_GrillaSignosVitales, CLS_Registro.tipoRegistro.signosvitales)
    End Sub
    'Private Sub CargarGrillaIndicaciones()
    '    cargaGrillaIndicacion(RAU_GrillaTratamientos, "I")
    'End Sub
    Private Sub cargaGrillaProcedEnfermeria()
        Dim listaProced As List(Of Hashtable)
        listaProced = controlador.cargaDatosRecaudProced(dau.obtNumForm)
        RAU_GrillaProcedimientos.DataSource = Nothing
        RAU_GrillaProcedimientos.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim procedimiento As Hashtable = listaProced.Item(i)
                RAU_GrillaProcedimientos.Rows.Add()
                RAU_GrillaProcedimientos.Item("gr_pro_fecha", i).Value = procedimiento.Item("Fecha")
                RAU_GrillaProcedimientos.Item("gr_pro_hora", i).Value = procedimiento.Item("Hora")
                RAU_GrillaProcedimientos.Item("gr_pro_codigo", i).Value = procedimiento.Item("Codigo")
                RAU_GrillaProcedimientos.Item("gr_pro_descripcion", i).Value = procedimiento.Item("Descripcion")
                RAU_GrillaProcedimientos.Item("gr_pro_cantidad", i).Value = procedimiento.Item("Cantidad")
                RAU_GrillaProcedimientos.Item("gr_pro_corrins", i).Value = procedimiento.Item("CorrIns")
            Next
            RAU_GrillaProcedimientos.ClearSelection()
        End If
    End Sub

    Private Sub cargaGrillaRegistros(grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        Dim listaRegistros As List(Of CLS_Registro)
        If tipoRegistro = 4 Then
            listaIndicacionesSeleccionados = New List(Of DataGridViewRow) ' LIMPIA LOS REGISTROS SELECCIONADOS DE TRATAMIENTOS
        End If


        If dau Is Nothing Then
            Exit Sub
        End If


        listaRegistros = controlador.cargaDatosRegistro(dau.obtNumForm, tipoRegistro)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim registro As CLS_Registro = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = registro.obtCorrelativo
                grilla.Item(1, i).Value = registro.obtFecha
                grilla.Item(2, i).Value = registro.obtHora
                grilla.Item(3, i).Value = registro.obtRegistro
                grilla.Item(4, i).Value = registro.obtProfesional
                'MsgBox(registro.obtProfesionalProgramacion)
                'grilla.Item(5, i).Value = registro.obtProfesionalProgramacion
                If tipoRegistro = CLS_Registro.tipoRegistro.signosvitales Then
                    Dim signosVitales As CLS_SignosVitales = registro
                    grilla.Item(5, i).Value = signosVitales.obtPresion
                    grilla.Item(6, i).Value = signosVitales.obtPam
                    grilla.Item(7, i).Value = signosVitales.obtPulso
                    grilla.Item(8, i).Value = signosVitales.obtRespiracion
                    grilla.Item(9, i).Value = signosVitales.obtTemperatura
                    grilla.Item(10, i).Value = signosVitales.obtGlasgow
                    grilla.Item(11, i).Value = signosVitales.obtfio
                    grilla.Item(12, i).Value = signosVitales.obtTempGlicemia
                    grilla.Item(13, i).Value = signosVitales.obtsat02
                    grilla.Item(14, i).Value = signosVitales.obteva
                End If

            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub cargaGrillaIndicacion(grilla As DataGridView, tipoRegistro As String)
        Dim listaRegistros As List(Of CLS_Indicacion)
        listaRegistros = controlador.cargarIndicacion(dau.obtNumForm, tipoRegistro)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If (listaRegistros IsNot Nothing) Then
            For i = 0 To listaRegistros.Count - 1
                Dim registro As CLS_Indicacion = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = registro.getCorrelativo
                grilla.Item(1, i).Value = registro.getFechaIndicacion
                grilla.Item(2, i).Value = registro.getHoraIndicacion
                grilla.Item(3, i).Value = registro.getDescripcion
                grilla.Item(4, i).Value = registro.getProfesional
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub cargaDatosIndicaciones(grilla As DataGridView, tipoRegistro As String) ' (RAU_GrillaTratamientos, "I")
        Dim listaRegistros As List(Of CLS_Registro)
        'limpia el listado de indicaciones seleccionadas'
        listaIndicacionesSeleccionados = New List(Of DataGridViewRow)
        listaRegistros = controlador.cargaDatosIndicaciones(dau.obtNumForm, tipoRegistro)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim registro As CLS_Registro = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = registro.obtCorrelativo
                grilla.Item(1, i).Value = registro.obtFecha
                grilla.Item(2, i).Value = registro.obtHora
                grilla.Item(3, i).Value = registro.obtRegistro
                grilla.Item(4, i).Value = registro.obtProfesional
                grilla.Item(5, i).Value = registro.obtProfesionalProgramacion
            Next
            grilla.ClearSelection()
        End If
    End Sub
    'Private Sub CargarListadoTratamientosIndicaciones(texto As String, grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
    'Dim listaTratamientos As List(Of Hashtable)
    '   listaTratamientos = controlador.buscarRegistro(texto, CLS_Registro.tipoRegistro.procedimiento)
    '  grilla.DataSource = Nothing
    ' grilla.Rows.Clear()
    'If listaTratamientos IsNot Nothing Then
    'For i = 0 To listaTratamientos.Count - 1
    'Dim tupla As Hashtable = listaTratamientos.Item(i)
    '           grilla.Rows.Add()
    '          grilla.Item(0, i).Value = tupla.Item("codRegistro")
    '         grilla.Item(1, i).Value = tupla.Item("registro")
    'Next
    '       grilla.ClearSelection()
    'End If
    'End Sub
    Private Sub buscarResultados(grillaResultados As DataGridView, texto As String, tipoRegistro As CLS_Registro.tipoRegistro)
        grillaResultados.DataSource = Nothing
        grillaResultados.Rows.Clear()
        If texto.Length >= 4 Then
            Try
                cargaGrillaResultadosRegistros(texto, grillaResultados, tipoRegistro)
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub buscarDiagnosticoCie10(grillaResultados As DataGridView, texto As String)
        grillaResultados.DataSource = Nothing
        grillaResultados.Rows.Clear()
        If texto.Length >= 4 Then
            Try
                cargaGrillaDiagnosticoCie10(texto, grillaResultados)
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub buscarExamenesRayos(grillaResultados As DataGridView, codigoRayos As String, tipoRegistro As String)
        grillaResultados.DataSource = Nothing
        grillaResultados.Rows.Clear()
        Try
            cargaGrillaResultadosRegistrosRayos(codigoRayos, grillaResultados, tipoRegistro)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub cargaGrillaResultadosRegistros(texto As String, grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        Dim listaRegistros As List(Of Hashtable)
        listaRegistros = controlador.buscarRegistro(texto, tipoRegistro)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim tupla As Hashtable = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = tupla.Item("codRegistro")
                grilla.Item(1, i).Value = tupla.Item("registro")
            Next
            grilla.ClearSelection()
        End If
    End Sub


    Private Sub cargaGrillaDiagnosticoCie10(texto As String, grilla As DataGridView)
        Dim listaRegistros As List(Of Hashtable)
        listaRegistros = controlador.buscarRegistroCie10(texto)

        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim tupla As Hashtable = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = tupla.Item("codRegistro")
                grilla.Item(1, i).Value = tupla.Item("registro")
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub cargaGrillaResultadosRegistrosRayos(codigoRayos As String, grilla As DataGridView, tipoRegistro As String)
        Dim listaRegistros As List(Of Hashtable)
        listaRegistros = controlador.buscarRegistroRayos(codigoRayos, tipoRegistro)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim tupla As Hashtable = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = tupla.Item("codRegistro")
                grilla.Item(1, i).Value = tupla.Item("registro")
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub GR_CambiarColorFilaSeleccionada(grilla As DataGridView)
        ' Primero recorremos todas las filas para establecer los colores base
        For i = 0 To grilla.Rows.Count - 1
            If (grilla.Rows(i).DefaultCellStyle.BackColor.Name <> "OrangeRed") Then
                grilla.Rows(i).DefaultCellStyle.BackColor = Color.White
                grilla.Rows(i).DefaultCellStyle.SelectionBackColor = Color.White
                If (grilla.Rows(i).DefaultCellStyle.ForeColor.Name = "OrangeRed") Then
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.OrangeRed
                    grilla.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                    grilla.Rows(i).DefaultCellStyle.SelectionForeColor = Color.Black
                End If
            End If
        Next

        ' Luego manejamos la fila seleccionada (si existe)
        If grilla.CurrentRow IsNot Nothing Then
            Try
                If (grilla.CurrentRow.DefaultCellStyle.BackColor.Name = "OrangeRed") Then
                    grilla.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.ForeColor = Color.OrangeRed
                    grilla.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.OrangeRed
                Else
                    grilla.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.ForeColor = Color.Black
                    grilla.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.Black
                End If
            Catch ex As Exception
                ' Manejo de errores adicional si es necesario
            End Try
        End If
    End Sub


    Private Sub GR_CambiarColorFilaSeleccionadaInterv(grilla As DataGridView)
        ' Primero recorremos todas las filas para establecer los colores base
        For i = 0 To grilla.Rows.Count - 1
            If (grilla.Rows(i).DefaultCellStyle.BackColor.Name <> "OrangeRed") Then
                grilla.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                grilla.Rows(i).DefaultCellStyle.SelectionBackColor = Color.LightGreen
                If (grilla.Rows(i).DefaultCellStyle.ForeColor.Name = "OrangeRed") Then
                    grilla.Rows(i).DefaultCellStyle.BackColor = Color.OrangeRed
                    grilla.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                    grilla.Rows(i).DefaultCellStyle.SelectionForeColor = Color.Black
                End If
            End If
        Next

        ' Luego manejamos la fila seleccionada (si existe)
        If grilla.CurrentRow IsNot Nothing Then
            Try
                If (grilla.CurrentRow.DefaultCellStyle.BackColor.Name = "OrangeRed") Then
                    grilla.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.ForeColor = Color.OrangeRed
                    grilla.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.OrangeRed
                Else
                    grilla.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
                    grilla.CurrentRow.DefaultCellStyle.ForeColor = Color.Black
                    grilla.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.Black
                End If
            Catch ex As Exception
                ' Manejo de errores adicional si es necesario
            End Try
        End If
    End Sub

    Private Sub AgregarRegistro(grillaResultado As DataGridView, grillaRegistro As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro, cuentaUser As String)
        '(grilla_resultto, RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento, "")
        Try

            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            controlador.guardarRegistro(numForm, -1, tiempo.getFecha, tiempo.getHora, grillaResultado.CurrentRow.Cells(0).Value, cuentaUser,
                                            tipoRegistro)
            If tipoRegistro = CLS_Registro.tipoRegistro.tratamiento Then
                cargaGrillaTratamientos()
            ElseIf tipoRegistro = CLS_Registro.tipoRegistro.diagnostico Then
                cargaGrillaRegistros(grillaRegistro, tipoRegistro)
            End If

        Catch ex As Exception
            ' No se ha seleccionado examen
        End Try

    End Sub

    Private Sub EliminarRegistro(grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        If grilla.SelectedCells.Count > 0 Then
            If grilla.CurrentRow.Cells(4).Value <> "" Then
                MessageBox.Show("No es posible eliminar una indicación que ya ha sido validada", "UNIDAD DE EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If
            If grilla.CurrentRow.Cells(0).Value IsNot Nothing Then
                Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.Yes Then
                    controlador.eliminarRegistro(numForm, grilla.CurrentRow.Cells(0).Value)
                    cargaGrillaPretacionesRealizadas()
                End If
            End If
        Else
            MsgBox("Debe seleccionar una indicación", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub EliminarDiagnostico(grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        If grilla.SelectedCells.Count > 0 Then
            'If grilla.CurrentRow.Cells(4).Value <> "" Then
            'MessageBox.Show("No es posible eliminar una indicación que ya ha sido validada", "UNIDAD DE EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            'Return
            'End If
            If grilla.CurrentRow.Cells(0).Value IsNot Nothing Then
                Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el diagnóstico seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.Yes Then

                    If Trim(codigoHospital) = "101" Then
                        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
                        CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
                        numUsuario = buscarCodigo.numCodigo

                        If numUsuario = "" Or numUsuario Is Nothing Then
                            MsgBox("No tiene código asociado, comunicarse con infórmatica")
                        Else
                            controlador.eliminarDiagnostico(numForm, grilla.CurrentRow.Cells(0).Value)
                        End If
                    Else
                        controlador.eliminarDiagnostico(numForm, grilla.CurrentRow.Cells(0).Value)
                    End If

                    LimpiaGrilla(RAU_GrillaDiagnosticos)
                    cargaGrillaDiagnosticos()
                End If
            End If
        Else
            MsgBox("Debe seleccionar una indicación", MsgBoxStyle.Information)
        End If
    End Sub
    Private Sub EliminarIndicacion(grilla As DataGridView, tipoRegistro As String)
        If grilla.SelectedCells.Count > 0 Then
            If grilla.CurrentRow.Cells(4).Value <> "" Then
                MessageBox.Show("No es posible eliminar una indicación que ya ha sido validada", "UNIDAD DE EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If
            If grilla.CurrentRow.Cells(0).Value IsNot Nothing Then
                Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.Yes Then
                    controlador.eliminarIndicacion(numForm, grilla.CurrentRow.Cells(0).Value, tipoRegistro)
                    grilla.Rows.Remove(grilla.CurrentRow)
                    cargaGrillaPretacionesRealizadas()
                End If
            End If
        End If
    End Sub

    Private Sub eliminarIndicacionMedicaSos(grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        If grilla.SelectedCells.Count > 0 Then
            If grilla.CurrentRow.Cells(0).Value IsNot Nothing Then
                'Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                'If respuesta = Windows.Forms.DialogResult.Yes Then
                controlador.eliminarIndicacionMedicaSos(numForm, grilla.CurrentRow.Cells(0).Value)
                cargaGrillaPretacionesRealizadas()
                'End If
            End If
        Else
            MsgBox("Debe seleccionar una indacacion", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub eliminarIndicacion(grilla As DataGridView, tipoRegistro As CLS_Registro.tipoRegistro)
        If listaIndicacionesSeleccionados.Count > 0 Then
            Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
            If respuesta = Windows.Forms.DialogResult.Yes Then
                For i = 1 To listaIndicacionesSeleccionados.Count
                    If listaIndicacionesSeleccionados(i - 1).Cells(4).Value <> "" Then
                        MessageBox.Show("No es posible eliminar una indicación que ya ha sido validada", "UNIDAD DE EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Return
                    Else
                        If (listaIndicacionesSeleccionados(i - 1).Cells(0).Value IsNot Nothing) Then
                            controlador.eliminarRegistro(numForm, listaIndicacionesSeleccionados(i - 1).Cells(0).Value)
                        End If
                    End If
                Next
                cargaGrillaTratamientos()
            End If
        Else
            MsgBox("Debe seleccionar un tratamiento/indicación", MsgBoxStyle.Information)
        End If
    End Sub



    Private Sub Btn_ImprimirDato100_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ImprimirDato100.Click
        'Select Case Trim(codigoHospital)
        '    Case "103", "103", "350", "102", "104"
        '        controlador.levantarReporteDau("DauPImpTaltal.rpt", numForm)
        '    Case "101"
        '        controlador.levantarReporteDauTotal("DauPImp.rpt", numForm, 1)
        '    Case Else
        '        If pGesSi.Checked = True Then
        '            If cb_patologiasGes.Text = "" Then
        '                MsgBox("¡ El paciente es Ges, debe indicar Patología !", 16, "Impresión Dau")
        '                Exit Sub
        '            End If
        '        End If
        '        controlador.levantarReporteDauTotal("DauPImp.rpt", numForm, 1)
        '        If pGesSi.Checked = True Then
        '            Dim detPatGes As String = cb_patologiasGes.SelectedValue
        '            controlador.imprimirGes("RPT_ConstanciaGes.rpt", numForm, detPatGes)
        '            If CorrelativoSolicitud <> "" Then
        '                Dim rpt As New RPT_SolicitudGesInforme
        '                rpt.SetParameterValue(0, 1)
        '                rpt.SetParameterValue(1, CorrelativoSolicitud)
        '                CLS_Reporte.Conexion_CrystalE(rpt, controlador.get_Usuario())
        '                CLS_Reporte.MostrarReporteE(rpt)
        '            End If
        '        End If
        'End Select
        ''End If
        controlador.levantarReporteDauTotal("DauRegional.rpt", numForm, 1, " ")
    End Sub
    Private Sub RPA_FDA_HoraIngreso_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FDA_HoraIngreso.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "0123456789:" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub AUX_HoraEgreso_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles AUX_HoraEgreso.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "0123456789:" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub


    Private Sub bt_tratamiento_Click(sender As System.Object, e As System.EventArgs) Handles bt_tratamiento.Click
        If tieneEgreso = "S" Then
            Return
        End If
        Dim fechaTratamiento As String
        Dim horaTratamiento As String
        If Trim(txt_tto.Text) <> "" And Trim(txt_tto.Text) <> "Las indicaciones de fármacos van en la pestaña siguiente." Then
            Dim tto As String = RTrim(txt_tto.Text)
            If tto <> "" Then
                If (numForm) <> "" Then
                    ' Verifica si el MaskedTextBox está vacío o contiene un formato inválido
                    If IsMaskedTextBoxEmpty(mtb_HoraIndicacion) Then
                        MessageBox.Show("Debe indicar Hora o contiene un formato inválido.", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If

                    Dim usuario As CLS_Usuario = controlador.get_Usuario

                    fechaTratamiento = dtp_FechaIndicador.Value.ToShortDateString
                    horaTratamiento = RTrim(mtb_HoraIndicacion.Text)

                    Dim grabo As String
                    If Trim(codigoHospital) = "101" Then
                        grabo = controlador.grabaIndicaciones(numForm, tto, "", fechaTratamiento, horaTratamiento)
                        'grabo = controlador.grabaTratamiento(numForm, tto, "", fechaTratamiento, horaTratamiento, "I")
                    Else
                        grabo = controlador.grabaIndicaciones(numForm, tto, usuario.obtUsuario, fechaTratamiento, horaTratamiento)
                        'grabo = controlador.grabaTratamiento(numForm, tto, usuario.obtUsuario, fechaTratamiento, horaTratamiento, "I")
                    End If

                    cargaGrillaTratamientos()
                Else
                    MsgBox("Debe seleccionar un paciente para ingresar tratamiento/indicación", MsgBoxStyle.Critical)
                End If
            End If
            txt_tto.Text = ""
            ConfigurarTiempoIndicacion()
        Else
            MsgBox("Debe ingresar tratamiento/indicación", MsgBoxStyle.Information)
        End If
    End Sub
    Private Function IsMaskedTextBoxEmpty(maskedTextBox As MaskedTextBox) As Boolean
        ' Obtiene el texto del MaskedTextBox sin los caracteres de lugar
        Dim unmaskedText As String = maskedTextBox.Text.Replace(maskedTextBox.PromptChar.ToString(), "").Trim()

        ' Verifica si el texto sin los caracteres de lugar está vacío
        Return String.IsNullOrEmpty(unmaskedText) OrElse Not IsValidTimeFormat(maskedTextBox.Text)
    End Function

    Private Function IsValidTimeFormat(time As String) As Boolean
        ' Intenta convertir el texto en un DateTime
        Dim tempTime As DateTime
        Return DateTime.TryParseExact(time, "HH:mm", Nothing, Globalization.DateTimeStyles.None, tempTime)
    End Function
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub



    Private Sub btn_brazalete_Click(sender As System.Object, e As System.EventArgs) Handles btn_brazalete.Click
        controlador.grabaQR(numForm, controlador.ImageToByteArray(QrCodeImgControl1.Image))

        If _tipoBazalete = "" Then
            MsgBox("Debe Indicar Tipo de Brazalete a Imprimir")
            Exit Sub
        Else
            Select Case _tipoBazalete
                Case "A"
                    controlador.imprimirBrazalete("Brazalete.rpt", numForm)
                Case "N"
                    If RTrim(codigoHospital) = "101" Then
                        controlador.imprimirBrazalete("BrazaleteNiñoHRA.rpt", numForm)
                    Else
                        controlador.imprimirBrazalete("BrazaleteNiño.rpt", numForm)
                    End If
                Case "B"
                    If RTrim(codigoHospital) = "101" Then
                        If _tipoBebeNN = "S" Then
                            Dim tieneFam As String = controlador.existeFamiliaDau(numForm)
                            If tieneFam = "S" Then
                                controlador.imprimirBrazalete("BrazaleteBebeHRANN.rpt", numForm)
                            Else
                                MsgBox("No tiene familia asociada, favor de entrar a indice de pacientes e ingresar familiares", 16, "Grabación")
                                Exit Sub
                            End If
                        Else
                            controlador.imprimirBrazalete("BrazaleteBebeHRA.rpt", numForm)
                        End If
                    Else
                        controlador.imprimirBrazalete("BrazaleteBebe.rpt", numForm)
                    End If
            End Select
        End If
    End Sub
    Private Sub bt_buscarCIE_Click(sender As System.Object, e As System.EventArgs)
        Dim Obj_Formulario As FRM_Diagnostico = New FRM_Diagnostico(controlador, Me, Nothing)
        Obj_Formulario.Activate()
        Obj_Formulario.BringToFront()
        Obj_Formulario.ShowDialog()
    End Sub

    Private Sub bt_buscarCIE_Click_1(sender As System.Object, e As System.EventArgs) Handles bt_buscarCIE.Click
        Dim ObjetoDiagnostico As FRM_Diagnostico = New FRM_Diagnostico(controlador, Me, Nothing)
        ObjetoDiagnostico.Activate()
        ObjetoDiagnostico.BringToFront()
        ObjetoDiagnostico.ShowDialog()
        cargarGrillaCie10()
    End Sub
    Private Sub pGesSi_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles pGesSi.CheckedChanged
        If Me.pGesSi.Checked = True Then
            cb_patologiasGes.SelectedIndex = -1
            cb_patologiasGes.Visible = True
            TextBox1.Visible = False
            imp_ges.Visible = False
            patologiaGes = "si"
        End If
    End Sub
    Private Sub cargarGrillaCie10()
        If lb_codigo.Text <> "" Then
            If ExisteDatoEnGrid() = True Then
                lb_codigo.Text = ""
                lb_descripcion.Text = ""
                Exit Sub
            Else
                dgvCie10.Rows.Add(lb_codigo.Text, lb_descripcion.Text)
            End If
        End If
    End Sub
    Private Function ExisteDatoEnGrid() As Boolean
        Dim UltimaFila As Integer

        UltimaFila = dgvCie10.Rows.Count - 1

        For Each row As DataGridViewRow In dgvCie10.Rows
            'Si es la última fila, se termina la funcion
            If row.Index = UltimaFila Then
                Exit Function
            End If

            'Pregunto si el dato de la primera columna es igual a lo ingresado en
            'la ultima fila por el cliente
            If System.Convert.ToString(row.Cells(0).Value) = lb_codigo.Text Then
                MsgBox("Este dato ya exite", MsgBoxStyle.Critical)
                ExisteDatoEnGrid = True
                Exit Function
            End If
        Next
    End Function
    Private Sub PGesNo_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles PGesNo.CheckedChanged
        If Me.PGesNo.Checked = True Then
            cb_patologiasGes.Visible = False
            cb_patologiasGes.Text = ""
            TextBox1.Text = ""
            TextBox1.Visible = False
            PatGes = ""
            imp_ges.Visible = False
            patologiaGes = "no"
        End If
    End Sub

    Private Sub cb_patologiasGes_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles cb_patologiasGes.SelectionChangeCommitted
        Dim combo As CLS_Combo
        combo = Me.cb_patologiasGes.SelectedItem
        PatGes = cb_patologiasGes.SelectedValue


        'generarGes(dau.obtNumForm, dau.obtPaciente.obtNumPaciente)

    End Sub
    Private Sub generarIPD(ByVal numFormulario As String, ByVal numpaciente As Integer)
        If (Not CanIUseRequest()) Then
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numFormulario)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Else
            'buscar detalle completo de todos los diagnosticos del paciente
            diagnosticoCompleto = controlador.obtenerDiagnosticoCompleto(numFormulario)

            'buscar todos los tratamientos que se realizó el paciente.
            tratamientoCompleto = controlador.ObtenerTratamientoCompleto(numFormulario)
            Dim camilla As String = controlador.buscarCamillaDau(numForm)

            Dim ipd As New FRM_SolicitudIPD(controlador, numFormulario, numpaciente, diagnosticoCompleto, tratamientoCompleto, PatGes)
            CLS_Controlador.Abrir_Formulario(ipd, False)

        End If
    End Sub
    Private Sub generarGes(ByVal numFormulario As String, ByVal numpaciente As Integer, codges As Integer, usuarioMed As String)

        'buscar detalle completo de todos los diagnosticos del paciente
        diagnosticoCompleto = controlador.obtenerDiagnosticoCompleto(numFormulario)

        'buscar todos los tratamientos que se realizó el paciente.
        tratamientoCompleto = controlador.ObtenerTratamientoCompleto(numFormulario)
        Dim camilla As String = controlador.buscarCamillaDau(numForm)

        Dim frmges As New FRM_Ges(controlador, numFormulario, numpaciente, diagnosticoCompleto, tratamientoCompleto, codges, camilla, usuarioMed)

        AddHandler frmges.OnCargarGes, AddressOf ExisteGes

        CLS_Controlador.Abrir_Formulario(frmges, False)

    End Sub
    Private Sub ExisteGes(args As EventArgs)

        Dim existe As String = controlador.GetExisteGes(numForm)
        If existe = "N" Then
            rbGesSi.Checked = False
        Else
            Dim codges As Integer
            codges = controlador.actualizarGes(numForm)
            If codges <> 0 Then
                PatGes = CStr(codges)
            End If

        End If
    End Sub
    Private Sub bt_entregaTurno_Click(sender As System.Object, e As System.EventArgs) Handles bt_entregaTurno.Click
        controlador.levantarEntregaTurno(box_busq.SelectedValue)
    End Sub

    Private Sub txt_examenfisico_TextChanged(sender As System.Object, e As System.EventArgs) Handles txt_examenfisico.TextChanged
        If Len(txt_examenfisico.Text) = 501 Then
            Me.txt_examenfisico.ForeColor = Color.Red
        End If
        If Len(txt_examenfisico.Text) < 500 Then
            Me.txt_examenfisico.ForeColor = Color.Black

        End If
    End Sub

    '***** BEGIN PRESTACIONES REALIZADAS
    Private Sub grilla_result_prestac_realizadas_Click(sender As Object, e As System.EventArgs) Handles grilla_resultprestacrealizadas.Click
        GR_CambiarColorFilaSeleccionada(grilla_resultprestacrealizadas)
    End Sub

    Private Sub agregar_presta_Click(sender As System.Object, e As System.EventArgs) Handles agregar_presta.Click
        If tieneEgreso = "S" Then
            Return
        End If
        If Trim(codigoHospital) = "101" Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo

            If numUsuario = "" Or numUsuario Is Nothing Then
                MsgBox("No tiene código asociado para realizar esta acción, comunicarse con infórmatica")
            Else
                AgregarRegistroPrestacionesValidadas(grilla_resultprestacrealizadas, "2", numUsuario, "U")
            End If
        Else
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            AgregarRegistroPrestacionesValidadas(grilla_resultprestacrealizadas, "2", usuario.obtUsuario, "U")
        End If

        'Actualiza
        controlador.EliminarFilaGrilla(grilla_resultprestacrealizadas)
        cargaGrillaPretacionesRealizadas()

    End Sub
    '
    Private Sub quitar_presta_Click(sender As System.Object, e As System.EventArgs) Handles quitar_presta.Click
        If tieneEgreso = "S" Then
            Return
        End If
        'Actualiza
        AgregarRegistroPrestacionesValidadas(RAU_GrillaPrestacionesRealizadas, "1", "", "D")
        controlador.EliminarFilaGrilla(RAU_GrillaPrestacionesRealizadas)
        '
        cargaGrillaPretacionesRealizadas()
    End Sub
    '
    Private Sub RAU_GrillaPrestacionesRealizadas_Click(sender As Object, e As System.EventArgs) Handles RAU_GrillaPrestacionesRealizadas.Click
        GR_CambiarColorFilaSeleccionada(RAU_GrillaPrestacionesRealizadas)
    End Sub
    '
    Private Sub AgregarRegistroPrestacionesValidadas(grillaResultado As DataGridView, valPresta As String, usuario As String, accion As String)
        'AgregarRegistroPrestacionesValidadas(dgIntervencionesSolicitadas, "2", numeroUsuario, "U")

        Try
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            Dim fechaTratamiento As String = FormatDateTime(tiempo.getFecha, DateFormat.ShortDate)
            Dim tipoIndicacion As String = ""
            If (grillaResultado.Rows.Count > 0) Then
                Dim codPresta As String = grillaResultado.CurrentRow.Cells(0).Value
                Dim tipo As String = grillaResultado.CurrentRow.Cells(1).Value
                Dim fecha As String = grillaResultado.CurrentRow.Cells(2).Value

                If fechaTratamiento <= fecha And accion = "u" Then
                    MsgBox("¡No se puede seleccionar una indicación con una fecha mayor a la fecha actual!", 16, "Realizar Tratamiento") '
                    Return
                End If

                Select Case tipo
                    Case "ENF"
                        tipoIndicacion = "E"
                    Case "TENS"
                        tipoIndicacion = "T"
                    Case "IND"
                        tipoIndicacion = "I"
                End Select

                controlador.actualizarRegistro(numForm, codPresta, valPresta, usuario, tipoIndicacion)

                If (grillaResultado.CurrentRow.Cells(3).Value.ToString().ToUpper().Trim() = "SOS" And accion = "U" And tipoIndicacion <> "") Then
                    controlador.grabaCuidadoEnfermeria(numForm, grillaResultado.CurrentRow.Cells(4).Value.ToString(), fecha, DateTime.Now.ToString("HH:mm:ss"), tipoIndicacion, usuario)
                ElseIf (grillaResultado.CurrentRow.Cells(4).Value.ToString().Contains("(SOS)") And accion = "D") Then
                    Me.eliminarIndicacionMedicaSos(grillaResultado, CLS_Registro.tipoRegistro.tratamiento)
                End If
            Else
                MsgBox("Tabla de intervenciones realizadas está vacía.", MsgBoxStyle.Information)
            End If
        Catch ex As Exception
            ' No se ha seleccionado examen
        End Try
    End Sub
    '
    Private Sub cargaGrillaRegistrosPrestacionesRealizadas(grilla As DataGridView, op As String)
        Dim listaRegistros As List(Of CLS_Registro)
        listaRegistros = controlador.cargaDatosRegistroPrestaciones(dau.obtNumForm, op)
        grilla.DataSource = Nothing
        grilla.Rows.Clear()
        If listaRegistros IsNot Nothing Then
            For i = 0 To listaRegistros.Count - 1
                Dim registro As CLS_Registro = listaRegistros.Item(i)
                grilla.Rows.Add()
                grilla.Item(0, i).Value = registro.obtCorrelativo
                grilla.Item(1, i).Value = registro.obtFecha
                grilla.Item(2, i).Value = registro.obtHora
                grilla.Item(3, i).Value = registro.obtRegistro
                grilla.Item(4, i).Value = registro.obtProfesional
                If op = "2" Then
                    grilla.Rows(i).Cells(5).Value = True
                End If
            Next
            grilla.ClearSelection()
        End If
    End Sub
    Private Sub cargaGrillaPretacionesRealizadas()
        cargaGrillaRegistrosTotalPrestacionesRealizadas(grilla_resultprestacrealizadas, "1", "N", "I")
        cargaGrillaRegistrosTotalPrestacionesRealizadas(RAU_GrillaPrestacionesRealizadas, "2", "N", "I")
    End Sub
    Private Sub cargaGrillaRegistrosTotalPrestacionesRealizadas(grilla As DataGridView, op As String, busqueda As String, tipo As String)
        Dim listaRegistros As List(Of CLS_RegistroTotal)
        'Se valida que dau existe (si no se ha seleccionado paciente)
        If dau IsNot Nothing Then
            listaRegistros = controlador.cargaDatosRegistroTotalPrestaciones(dau.obtNumForm, op, busqueda, tipo)
            grilla.DataSource = Nothing
            grilla.Rows.Clear()
            If listaRegistros IsNot Nothing Then
                For i = 0 To listaRegistros.Count - 1
                    Dim registro As CLS_RegistroTotal = listaRegistros.Item(i)
                    grilla.Rows.Add()
                    grilla.Item(0, i).Value = registro.obtCorrelativo
                    grilla.Item(1, i).Value = registro.obtTipoReg
                    grilla.Item(2, i).Value = registro.obtFecha
                    grilla.Item(3, i).Value = IIf(registro.obtRegistro.Contains("(SOS)") And grilla.Name = "dgIntervencionesSolicitadas", "SOS", registro.obtHora)
                    grilla.Item(4, i).Value = registro.obtRegistro
                    grilla.Item(5, i).Value = registro.obtProfesional
                    grilla.Item(6, i).Value = registro.obtSolicitud

                    If op = "2" Then
                        grilla.Rows(i).Cells(7).Value = True
                        grilla.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
                    End If
                    If (registro.obtNoRealizado = "True") Then
                        grilla.Rows(i).DefaultCellStyle.BackColor = Color.OrangeRed
                    End If

                Next
                grilla.ClearSelection()
            End If
        Else
            MsgBox("Debe seleccionar un ", MsgBoxStyle.Critical)
        End If
    End Sub
    '
    Private Sub Btn_ImprimirTurno_Click(sender As System.Object, e As System.EventArgs)
        controlador.levantarReporteListadoPacientesDau("RPT_ListadoPacientes.rpt", numForm)
    End Sub
    '***** END PRESTACIONES REALIZADAS
    Private Sub cb_sala_DropDown(sender As Object, e As System.EventArgs) Handles cb_sala.DropDown
        Dim clave As String = TAB_BoxText.SelectedValue
        If clave <> "" Then
            controlador.LlenarComboClave(CLS_Combo.tipoCombo.sala, clave, cb_sala, edificio)
        End If
    End Sub

    Private Sub cb_sala_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles cb_sala.SelectionChangeCommitted
        Dim combo As CLS_Combo
        combo = Me.cb_sala.SelectedItem
        _sala = combo.value
        BuscarMapa()

    End Sub
    Private Sub getRefreshMapa()
        Dim combo As CLS_Combo
        Dim tipo_aten As String

        If cb_sala.SelectedItem Is Nothing Then
            _sala = ""
        Else
            combo = Me.cb_sala.SelectedItem
            _sala = combo.value
        End If

        tipo_aten = TAB_BoxText.SelectedValue

        limpiarMapa()

        BuscarCamillas(RTrim(_sala), tipo_aten)
    End Sub

    Private Sub BuscarMapa()
        lb_camDes.Text = "."
        lb_camilla.Text = ":"
        limpiarMapa()
        Dim tipo_aten As String = TAB_BoxText.SelectedValue
        BuscarCamillas(RTrim(_sala), tipo_aten)
    End Sub
    Private Sub limpiarMapa()

        Dim i As Integer
        ' limpiarVariables()
        For i = 0 To Gb_Principal.Controls.Count - 1
            Gb_Principal.Controls.Item(i).Dispose()
        Next i
    End Sub
    Public Sub BuscarCamillas(lugar As String, tipo_aten As String)
        Dim _camas As List(Of CLS_Cama) = controlador.buscarCamas(lugar, tipo_aten)
        If Not _camas Is Nothing Then
            IniciarMapa(_camas)
        End If
    End Sub

    Private Sub IniciarMapa(ListaPabellones As List(Of CLS_Cama))
        Dim i As Integer = 0
        Dim m As Integer = ListaPabellones.Count
        Dim x As Integer = 10
        Dim y As Integer = 15
        ' Dim estado As String

        If m > 0 Then
            Dim MAPA = New System.Windows.Forms.Panel()
            MAPA.AutoScroll = True

            Me.Gb_Principal.Controls.Add(MAPA)
            MAPA.Dock = DockStyle.Fill
            MAPA.Location = New System.Drawing.Point(5, 6)
            '  MAPA.Size = New Size(570, 170)

            For i = 0 To m - 1

                Dim Pabellon = New System.Windows.Forms.GroupBox()
                Me.Gb_Principal.Controls.Add(Pabellon)
                Dim pab As PictureBox = New System.Windows.Forms.PictureBox()
                Pabellon.Location = New System.Drawing.Point(x, y)
                Pabellon.Size = New Size(70, 70)
                Pabellon.Text = ListaPabellones.Item(i).get_descripcion
                pab.Tag = ListaPabellones.Item(i).get_codigo
                pab.Dock = DockStyle.Fill
                pab.Name = "imagenPanel"
                pab.Size = New Size(100, 100)
                'estado = CLS_Interface.Instancia.buscarEstadoMinutoPab(_lugar, ListaPabellones.Item(i).get_codigo)
                Dim etiqueta = New System.Windows.Forms.Label
                etiqueta.Font = New Font("ARIAL", 10, FontStyle.Regular, GraphicsUnit.Pixel) 'Sans Serif; 8,25pt 
                etiqueta.Size = New Size(68, 13)

                Select Case Trim(ListaPabellones.Item(i).get_estado)
                    Case "01"
                        pab.Image = ImageListCamas.Images.Item(0)
                        etiqueta.Text = ""
                    Case "02"
                        etiqueta.Text = ListaPabellones.Item(i).get_folio
                        If ListaPabellones.Item(i).get_folio = RPA_FOR_NumerFormu.Text Then
                            pab.Image = ImageListCamas.Images.Item(1)
                            etiqueta.ForeColor = Color.Blue
                            lb_camDes.Text = ListaPabellones.Item(i).get_descripcion
                            lb_camilla.Text = ListaPabellones.Item(i).get_codigo
                            _camillaSelec = ListaPabellones.Item(i).get_codigo
                        Else
                            If ListaPabellones.Item(i).get_eshosp = "01" Then 'hospitalizado
                                pab.Image = ImageListCamas.Images.Item(3)
                                etiqueta.ForeColor = Color.Maroon
                            ElseIf ListaPabellones.Item(i).get_eshosp = "03" Then 'Observacion
                                pab.Image = ImageListCamas.Images.Item(4)
                                etiqueta.ForeColor = Color.Teal
                            Else

                                If ListaPabellones.Item(i).get_hoursDifference >= 300 And ListaPabellones.Item(i).get_hoursDifference < 360 Then
                                    pab.Image = ImageListCamas.Images.Item(7)
                                    etiqueta.ForeColor = Color.DarkOrange
                                End If
                                If ListaPabellones.Item(i).get_hoursDifference >= 360 Then
                                    pab.Image = ImageListCamas.Images.Item(8)
                                    etiqueta.ForeColor = Color.DarkOrange
                                End If
                                If ListaPabellones.Item(i).get_hoursDifference < 300 Then
                                    pab.Image = ImageListCamas.Images.Item(5)
                                    etiqueta.ForeColor = Color.DarkOrange
                                End If

                            End If
                        End If
                    Case Else
                        etiqueta.Text = "CBloq"
                        'pab.Image = New Bitmap("\\10.6.30.143\Sistemas\Ejecutables\UrgenciaNET\Imagenes\Camilla_Bloq.png")
                        pab.Image = ImageListCamas.Images.Item(2)
                        etiqueta.ForeColor = Color.Gray
                End Select

                MAPA.Controls.Add(Pabellon)
                etiqueta.Location = New System.Drawing.Point(1, 53) '65
                Pabellon.Controls.Add(etiqueta)
                Pabellon.Controls.Add(pab)

                AddHandler DirectCast(pab, PictureBox).Click, AddressOf alHacerClick ' agregar un evento a la imagen
                x = x + 75
                y = y

                If (i + 1) Mod 7 = 0 Then 'solo se pueden colocar 7 camillas por columna
                    x = 10
                    y = y + 75
                End If


            Next i
        End If
    End Sub
    Private Sub alHacerClick(sender As Object, e As System.EventArgs)
        Dim folio As String = controlador.Buscar_FolioEnCama(sender.Tag)
        lb_camDes.Text = controlador.Buscar_DesCama(sender.Tag)
        Dim ocupada As String = controlador.Buscar_SiCamasOcupada(sender.Tag)

        If Trim(folio) = "camBloq" Then
            MsgBox("¡Cama Bloqueada !", 16, "Grabación")
            esBloq.Text = sender.tag
            Exit Sub
        End If

        If ocupada = "S" Then

            Dim Result As String

            Result = "S"

            If Result = "S" Then
                numForm = folio
                EnterNumerForm()
            Else
                If Trim(folio) = RPA_FOR_NumerFormu.Text Then
                    lb_camilla.Text = sender.tag
                    _camillaSelec = sender.Tag
                    esBloq.Text = "esBloq"
                Else
                    If lb_camilla.Text = ":" Then
                        lb_camilla.Text = ":"
                        _camillaSelec = ""
                    Else
                        lb_camilla.Text = ""
                        _camillaSelec = ""
                    End If
                    esBloq.Text = "esBloq"
                    MsgBox("Camilla Ocupada", vbCritical, "Error...")
                End If
            End If
        Else
            lb_camilla.Text = sender.tag
            _camillaSelec = sender.Tag
            esBloq.Text = "esBloq"
        End If
    End Sub

    Private Sub imp_ges_Click(sender As System.Object, e As System.EventArgs) Handles imp_ges.Click
        Dim valor As String = cb_patologiasGes.SelectedValue
        If cb_patologiasGes.Text <> "" Then

            controlador.imprimirGes("RPT_ConstanciaGes.rpt", numForm, valor)
        Else
            MsgBox("Debe Indicar Patología")

        End If
    End Sub

    Private Sub btnEliminarAnamnesis_Click(sender As System.Object, e As System.EventArgs) Handles btnEliminarAnamnesis.Click
        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) <> "101" Then
            eliminarHistorialAnamnesis("MEDICO", "1")
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                If (Not _acceptedUserEvolucionMedico.Contains(tipoUser)) Then
                    MsgBox("Sólo los Médicos pueden eliminar registro anamnesis. ", vbCritical)
                    Exit Sub
                Else
                    Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgvHisotorialAnamnesis.CurrentRow.Cells(2).Value)
                    controlador.eliminarDeHistorialAnamnesis(dgvHisotorialAnamnesis.CurrentRow.Cells(0).Value, dgvHisotorialAnamnesis.CurrentRow.Cells(2).Value, numUsuario, log_evento, "MEDICO", "1")
                    EnterNumerForm()
                    MsgBox("Registro eliminado.")
                End If
            End If

        End If
    End Sub
    Private Sub eliminarHistorialAnamnesis(tipoEvento As String, tipo As String)
        Dim result As Integer = MessageBox.Show("¿Desea eliminar el registro seleccionado?", "ELIMINAR ANAMNESIS", MessageBoxButtons.YesNoCancel)
        If result = DialogResult.No Then
        ElseIf result = DialogResult.Yes Then
            Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgvHisotorialAnamnesis.CurrentRow.Cells(2).Value)
            controlador.eliminarDeHistorialAnamnesis(
                dgvHisotorialAnamnesis.CurrentRow.Cells(0).Value,
                dgvHisotorialAnamnesis.CurrentRow.Cells(2).Value,
                numUsuario, log_evento, tipoEvento, tipo)
            EnterNumerForm()
            MsgBox("Registro eliminado.")
        End If
    End Sub




    Private Sub btnFavorito_Click(sender As System.Object, e As System.EventArgs)
        Dim frmagregar As FRM_AgregarProfesionalConsultor = New FRM_AgregarProfesionalConsultor(controlador, TAB_BoxText.SelectedValue)
        CLS_Controlador.Abrir_Formulario(frmagregar, True)
    End Sub

    Private Sub chequearDatosEgreso()
        Dim _registroFecha As Date
        Dim _EgresoFecha As Date

        If tieneEgreso = "S" Then
            Return
        End If
        If dau?.obtAtencionUrgencia?.obtHoraIngreso Is Nothing Or dau?.obtAtencionUrgencia?.obtHoraIngreso = "" Then 'Hora de ingreso del paciente a urgencia
            MsgBox("¡ Debe grabar los datos del ingreso del paciente !", 16, "Grabación")
            Exit Sub
        End If

        If lbl_FechaAtencion.Text = "" Or lbl_FechaAtencion.Text = "--:--" Or lbl_HoraAtencion.Text = "" Or lbl_HoraAtencion.Text = "--:--" Then
            MsgBox("No puede Cerrar un Caso, si no ha registrado el Ingreso a Box")
            Exit Sub
        End If

        _registroFecha = lbl_FechaAtencion.Text.Substring(0, 10)
        _EgresoFecha = RPA_FDA_FechaEgreso.Text

        If _registroFecha > _EgresoFecha Then
            MsgBox("Fecha de Egreso a BOX , no puede ser menor a fecha de Ingreso al BOX", vbCritical)
            Exit Sub
        Else
            If _registroFecha = _EgresoFecha Then
                If lbl_HoraAtencion.Text > AUX_HoraEgreso.Text Then
                    MsgBox("Hora de Egreso a BOX , no puede ser menor a Hora de Ingreso al BOX", vbCritical)
                    Exit Sub
                End If

            End If
        End If

        If lb_codigo.Text = "" Then
            MsgBox("¡ Debe indicar diagnostico Cie10 !", 16, "Grabación")
            Exit Sub
        End If

        'If patologiaGes = "" Then
        '    MsgBox("¡ Debe indicar si el paciente es GES !", 16, "Grabación")
        '    Exit Sub
        'End If

        'If pGesSi.Checked = True And Me.cb_patologiasGes.Text = "" Then
        '    MsgBox("Debe Indicar Patologia GES")
        '    Exit Sub
        'End If

        If OpPN.Checked = False And OpPS.Checked = False Then
            MsgBox("Debe indicar si es pertinente el Alta", 16, "Grabación")
            Exit Sub
        End If

        If cbxMedAlta.SelectedValue = Nothing Then
            MsgBox("Debe indicar Profesional que da el Alta", 16, "Grabación")
            Exit Sub
        End If

        If TAB_Text_DestinoPac.SelectedValue = Nothing Then
            MsgBox("¡ Debe Indicar el Destino del Paciente !", 16, "Grabación")
            Exit Sub
        End If

        If OpDejarEst.Checked = False And OpDejarCrit.Checked = False And OpDejarInest.Checked = False Then
            MsgBox("¡ Debe indicar el estado en que el paciente deja el Box !", 16, "Grabación")
            Exit Sub
        End If
        If TAB_Text_DestinoPac.SelectedValue.Equals("OH") Then
            If chbIndHospitalizacion.Checked = False Then
                MsgBox("¡ El médico NO ha indicado hospitalización. Ir a registro de Anamnesis, hacer click en Indicar Hospitalización  !", 16, "Grabación")
                Datos_RegistroAtencion.SelectedIndex = 2
                Exit Sub
            End If

            If TAB_Text_DestinoPacHosp.SelectedValue = Nothing Then
                MsgBox("¡ Debe Indicar el Niveles de Cuidado !", 16, "Grabación")
                Exit Sub
            ElseIf cbx_AreasFunc.SelectedValue = Nothing Then
                MsgBox("¡ Debe Indicar Área Funcional !", 16, "Grabación")
                Exit Sub
            ElseIf tieneRechazoHo = "" Then
                MsgBox("¡ No se ha indicado si el paciente acepta Hospitalización !", 16, "Grabación")
                Exit Sub
            End If
        End If
        If TAB_Text_DestinoPac.SelectedValue.Equals("PB") Then
            If chbIndPabellon.Checked = False Then
                MsgBox("¡ El médico NO ha indicado pabellón. Ir a registro de Anamnesis !", 16, "Grabación")
                Datos_RegistroAtencion.SelectedIndex = 2
                Exit Sub
            End If
        End If


        If tieneControl = "" And Not TAB_Text_DestinoPac.SelectedValue.Equals("OH") Then
            If Not TAB_Text_DestinoPac.SelectedValue.Equals("FA") Then
                MsgBox("¡ Debe indicar si tiene Control !", 16, "Grabación")
                Exit Sub
            End If
        ElseIf tieneControl = "si" And controlLugar = "" Then
            MsgBox("¡ Debe indicar Lugar de Control !", 16, "Grabación")
            Exit Sub
        Else
            tieneControl = "no"
        End If

        If lb_codigo.Text = "" Then
            MsgBox("¡ Debe indicar diagnostico de salida Cie10 !", 16, "Grabación")
            Exit Sub
        End If


        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            egresoBoxAdulto()
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                egresoBoxAdulto()
            End If
        End If

    End Sub
    Private Sub egresoBoxAdulto()

        ' se deshabilita por instrucciones de direccion
        ' Caracterización
        Dim caracterizacion As String = ""
        Dim dcie10 As List(Of CLS_Cie10) = New List(Of CLS_Cie10)
        For Each fila As DataGridViewRow In dgvCie10.Rows
            Dim codigocie As String = fila.Cells(0).Value
            Dim descripcioncie As String = fila.Cells(1).Value
            Dim nuevo As CLS_Cie10 = New CLS_Cie10(codigocie, descripcioncie)
            dcie10.Add(nuevo)
        Next

        If TAB_Text_DestinoPac.SelectedValue.Equals("FA") Then 'FALLECIDO
            Dim formTiempos As FRM_IngresoTiempos = New FRM_IngresoTiempos(numForm, controlador, numUsuario, FRM_IngresoTiempos.tipoTiempo.IndFallecimiento)
            CLS_Controlador.Abrir_Formulario(formTiempos, True)
        End If

        'Estado Atención
        Dim estadoAtencion As String = ""
        Select Case True
            Case OpDejarEst.Checked : estadoAtencion = "E"
            Case OpDejarInest.Checked : estadoAtencion = "I"
            Case OpDejarFallec.Checked : estadoAtencion = "F"
            Case OpDejarCrit.Checked : estadoAtencion = "C"
        End Select

        'Pronóstico egreso
        Dim pronostico As String = ""
        Select Case True
            Case OpLE.Checked : pronostico = "LE"
            Case OpMG.Checked : pronostico = "MG"
            Case OpGR.Checked : pronostico = "GR"
            Case OpSL.Checked : pronostico = "SL"
        End Select

        'Pertinencia
        Dim pertinente As String = ""
        Select Case True
            Case OpPS.Checked : pertinente = "Si"
            Case OpPN.Checked : pertinente = "No"
        End Select

        ' Reposo
        Dim reposo As String = ""
        Select Case True
            Case ReposoSi.Checked : reposo = "si"
            Case ReposoNo.Checked : reposo = "no"
        End Select

        ' Observación
        Dim observacion As String = "Sí"
        If ObsNo.Checked = True Then
            observacion = "No"
        End If


        Dim horaEgreso As String = ""
        If controlador.get_Usuario.obtPrivilegio <> "01" Then
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            horaEgreso = tiempo.getHora
        Else
            horaEgreso = Trim(AUX_HoraEgreso.Text)
            If Not controlador.validarHora(horaEgreso) Then
                Exit Sub
            End If
        End If

        Dim fechaEgreso As String
        fechaEgreso = RPA_FDA_FechaEgreso.Text & " " & horaEgreso

        Dim destinOtro As String
        If TAB_Text_DestinoPac.SelectedValue.Equals("OH") Then ' HOSPITALIZADO
            destinOtro = Trim(cbx_AreasFunc.SelectedValue)
        Else
            destinOtro = Trim(RPA_FDA_DestiOtro.Text)
        End If

        Dim txtDiagnosticoEgresoComges11 = ""
        If (rbControlSi.Checked And contr_cons.Checked) Then
            txtDiagnosticoEgresoComges11 = contr_cons.Tag
        End If

        If PAC_CAR_NumerFicha.Text = "0" And Trim(TAB_Text_DestinoPac.SelectedValue) = "OP" Then ' POLI ESPECIALIDAD
            controlador.generarNumeroFicha(numForm)
        End If

        Dim estado As String
        estado = controlador.grabaEgresoRegistroAtencion(numForm, pronostico, Trim(TAB_Text_DestinoPac.SelectedValue), observacion, Trim(destinOtro),
                                                         Trim(RPA_FDA_PronostObs.Text), estadoAtencion, pertinente, fechaEgreso, caracterizacion,
                                                         patologiaGes, Trim(txt_indicacionesAlta.Text), Trim(txt_recetamedicamentos.Text), reposo,
                                                         tieneControl, controlLugar, Trim(txt_controldetalle.Text), Trim(TAB_Text_DestinoPacHosp.SelectedValue),
                                                         lb_codigo.Text, PatGes, dcie10, numUsuario, Trim(cbxMedAlta.SelectedValue), txtDiagnosticoEgresoComges11)
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas en el Registro, Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Registrados !", 48, "Grabación")
                controlador.VBG_SC_SacaPaciList_Exec(numForm)
                guardarRechazoHo(numForm, tieneRechazoHo)
                'ingresarFallecimiento(numForm, f_fallecimiento)
                generarAltaCamilla(numForm)
                BuscarPacientes()
                EnterNumerForm()
            End If
        End If


    End Sub

    Private Sub guardarRechazoHo(numForm As String, tieneRechazoHo As String)
        controlador.guardarRechazoHo(numForm, tieneRechazoHo)
    End Sub

    Private Sub ingresarFallecimiento(numform As String, f_fallecimiento As String)
        controlador.ingresarFallecimiento(numform, f_fallecimiento)
    End Sub

    Private Sub generarAltaCamilla(numForm As String)
        '***************Grabar alta Camilla
        controlador.AltaCamillaXFormulario(numForm)
        Dim _evento As String
        _evento = "Se dió de alta a DAU " & numForm & " de camilla " & lb_camilla.Text 'Cmb_Camilla.SelectedValue
        controlador.SetLogCamilla(lb_camilla.Text, numForm, _evento, "A")
        '*******
        'BuscarMapa()
        If _sala = "" Then
            getRefreshMapa()
        Else
            BuscarMapa()
        End If
    End Sub
    Private Sub dgvCie10_CellDoubleClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCie10.CellDoubleClick
        Dim codCie10 As String = dgvCie10.Item(0, e.RowIndex).Value
        controlador.eliminarCie10(codCie10, numForm)
        dgvCie10.Rows.Remove(dgvCie10.CurrentRow)
        lb_codigo.Text = ""
        lb_descripcion.Text = ""
    End Sub
    Private Sub egresoBoxMaternal()
        Dim dcie10 As List(Of CLS_Cie10) = New List(Of CLS_Cie10)
        If dgvCie10.Rows.Count > 0 Then
            For Each fila As DataGridViewRow In dgvCie10.Rows
                Dim codigocie As String = fila.Cells(0).Value
                Dim descripcioncie As String = fila.Cells(1).Value
                Dim nuevo As CLS_Cie10 = New CLS_Cie10(codigocie, descripcioncie)
                dcie10.Add(nuevo)
            Next
        End If


        Dim estadoAtencion As String = ""
        If OpDejarEst.Checked = True Then
            estadoAtencion = "E"
        End If
        If OpDejarInest.Checked = True Then
            estadoAtencion = "I"
        End If
        If OpDejarFallec.Checked = True Then
            estadoAtencion = "F"
        End If
        If OpDejarCrit.Checked = True Then
            estadoAtencion = "C"
        End If

        ' Pronóstico egreso
        Dim pronostico As String = ""
        If OpLE.Checked = True Then
            pronostico = "LE"
        End If
        If OpMG.Checked = True Then
            pronostico = "MG"
        End If
        If OpGR.Checked = True Then
            pronostico = "GR"
        End If

        If OpSL.Checked = True Then
            pronostico = "SL"
        End If

        'Pertinencia
        Dim pertinente As String = ""
        If OpPS.Checked = True Then
            pertinente = "Si"
        End If

        If OpPN.Checked = True Then
            pertinente = "No"
        End If

        ' se deshabilita por instrucciones direccion
        ' Caracterización
        Dim caracterizacion As String = ""


        'Patología GES
        Dim patologiaGes As String = ""
        If pGesSi.Checked = True Then
            patologiaGes = "si"
        End If
        If PGesNo.Checked = True Then
            patologiaGes = "no"
        End If

        ' Reposo
        Dim reposo As String = ""
        If ReposoSi.Checked = True Then
            reposo = "si"
        End If
        If ReposoNo.Checked = True Then
            reposo = "no"
        End If


        ' Observación
        Dim observacion As String = "Sí"
        If ObsNo.Checked = True Then
            observacion = "No"
        End If

        ' Lugar Control Paciente
        Dim controlLugar As String = ""
        If tieneControl = "si" Then
            If contr_cons.Checked = True Then
                controlLugar = "cons"
            End If
            If contr_polic.Checked = True Then
                controlLugar = "polic"
            End If
            If contr_otros.Checked = True Then
                controlLugar = "otros"
            End If
        End If

        '   Dim diagCie10 As String = Trim(cmb_cie10.SelectedValue)

        Dim horaEgreso As String = ""
        If controlador.get_Usuario.obtPrivilegio <> "01" Then
            Dim tiempo As CLS_Tiempo = controlador.getTiempo
            horaEgreso = tiempo.getHora
        Else
            horaEgreso = Trim(AUX_HoraEgreso.Text)
            If Not controlador.validarHora(horaEgreso) Then
                Exit Sub
            End If
        End If

        Dim fechaEgreso As String


        fechaEgreso = RPA_FDA_FechaEgreso.Text & " " & horaEgreso

        Dim estado As String
        If Trim(TAB_Text_DestinoPac.SelectedValue) <> "" Then
            estado = controlador.grabaEgresoRegistroAtencion(numForm, pronostico, Trim(TAB_Text_DestinoPac.SelectedValue), observacion, Trim(RPA_FDA_DestiOtro.Text),
                                                                             Trim(RPA_FDA_PronostObs.Text), estadoAtencion, pertinente, fechaEgreso, caracterizacion,
                                                                             patologiaGes, Trim(txt_indicacionesAlta.Text), Trim(txt_recetamedicamentos.Text), reposo,
                                                                             tieneControl, controlLugar, Trim(txt_controldetalle.Text), Trim(TAB_Text_DestinoPacHosp.SelectedValue),
                                                                             lb_codigo.Text, PatGes, dcie10, numUsuario, Trim(cbxMedAlta.SelectedValue))
        Else
            MsgBox("¡ Debe Indicar el Destino del Paciente !", 16, "Grabación")
            Exit Sub
        End If
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas en el Registro, Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Registrados !", 48, "Grabación")
                controlador.VBG_SC_SacaPaciList_Exec(numForm)
                BuscarPacientes()
                EnterNumerForm()
            End If
        End If
        '***************Grabar alta Camilla
        controlador.AltaCamillaXFormulario(numForm)
        Dim _evento As String
        _evento = "Se dió de alta a DAU " & numForm & " de camilla " & lb_camilla.Text 'Cmb_Camilla.SelectedValue
        controlador.SetLogCamilla(lb_camilla.Text, numForm, _evento, "A")

        '*******
    End Sub

    Private Sub btnCamilla_Click(sender As System.Object, e As System.EventArgs) Handles btnCamilla.Click
        If Trim(codigoHospital) = "101" Then
            bloquearCamillas()
        End If
    End Sub
    Private Sub bloquearCamillas()
        Dim dato As String
        If lb_camilla.Text = ":" And esBloq.Text = "esBloq" Then
            MsgBox("¡ Verifique selección de cama !", 16, "Bloqueo/Desbloqueo")
            Exit Sub
        Else
            If esBloq.Text <> "esBloq" Then
                dato = esBloq.Text
            Else
                dato = lb_camilla.Text
            End If
            Dim blockcamilla As FRM_BloqueoDesbloqueoCam = New FRM_BloqueoDesbloqueoCam(controlador, dato)
            CLS_Controlador.Abrir_Formulario(blockcamilla, True)
            BuscarMapa()
        End If
    End Sub

    Private Sub op_adulto_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles op_adulto.CheckedChanged

        If op_adulto.Checked = True Then
            _tipoBazalete = "A"
        End If
    End Sub


    Private Sub op_niño_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles op_niño.CheckedChanged

        If op_niño.Checked = True Then
            _tipoBazalete = "N"
        End If
    End Sub

    Private Sub op_bebe_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles op_bebe.CheckedChanged
        If op_bebe.Checked = True Then
            _tipoBazalete = "B"

            If RTrim(codigoHospital) = "101" Then
                Dim Message As String = "El pequeño es NN?"
                Dim Caption As String = "Imprimir Brazalete Bebe"
                Dim Buttons As MessageBoxButtons = MessageBoxButtons.YesNo

                Dim Result As DialogResult

                Result = MessageBox.Show(Message, Caption, Buttons)

                If Result = System.Windows.Forms.DialogResult.Yes Then
                    _tipoBebeNN = "S"
                Else
                    _tipoBebeNN = "N"
                End If
            End If
        End If
    End Sub


    Private Sub chbObs_Click(sender As System.Object, e As System.EventArgs) Handles chbObs.Click
        Select Case chbObs.CheckState
            Case CheckState.Checked
                ingresoObservacion()
            Case CheckState.Unchecked
                egresoObservacion()
            Case CheckState.Indeterminate
                ' Code for indeterminate state.
        End Select
        limpiarMapa()
        BuscarMapa()
    End Sub
    Private Sub ingresoObservacion()
        Dim camillaPac As String = controlador.existeEnCamilla(numForm)
        If Trim(camillaPac) = "No" Then
            MsgBox("¡El paciente debe estar asignado a una camilla !", 16, "Ingreso Observacion")
            chbObs.Checked = False
            Exit Sub
        End If
        lblesH.Text = "03"
        If Trim(codigoHospital) = "101" Then

            Dim usuario As CLS_Usuario = controlador.get_Usuario
            Dim frmobs As FRM_IngresoObservacion = New FRM_IngresoObservacion(numForm, controlador, usuario.obtUsuario, lb_camilla.Text)
            CLS_Controlador.Abrir_Formulario(frmobs, True)
            Dim marca As String = frmobs.marca
            If marca = "no" Then
                chbObs.Checked = False
            End If
        Else
            controlador.actualizarObservacion(numForm, "Sí")
            controlador.AsignarActualizarDauEnCamilla(numForm, lb_camilla.Text, lblesH.Text)
        End If
    End Sub
    Private Sub egresoObservacion()
        Dim camillaPac As String = controlador.existeEnCamilla(numForm)
        If Trim(camillaPac) = "Si" Then
            lblesH.Text = "02"
            controlador.AsignarActualizarDauEnCamilla(numForm, lb_camilla.Text, lblesH.Text)
        End If
    End Sub

    Private Sub cbPacHospi_Click(sender As System.Object, e As System.EventArgs) Handles cbPacHospi.Click
        Select Case cbPacHospi.CheckState
            Case CheckState.Checked
                ingresoHospitalizacion("01")
            Case CheckState.Unchecked
                egresoHospitalizacion()
            Case CheckState.Indeterminate
                ' Code for indeterminate state.
        End Select
        limpiarMapa()
        BuscarMapa()
    End Sub

    Private Sub ingresoHospitalizacion(ByVal tipo As String)
        Dim camillaPac As String = controlador.existeEnCamilla(numForm)
        If Trim(camillaPac) = "No" Then
            MsgBox("¡El paciente debe estar asignado a una camilla !", 16, "Ingreso Observacion")
            cbPacHospi.Checked = False
            Exit Sub
        End If
        '-- lblesH.Text = "01"
        controlador.AsignarActualizarDauEnCamilla(numForm, lb_camilla.Text, tipo)
    End Sub

    Private Sub egresoHospitalizacion()
        Dim camillaPac As String = controlador.existeEnCamilla(numForm)
        If Trim(camillaPac) = "Si" Then
            lblesH.Text = "02"
            controlador.AsignarActualizarDauEnCamilla(numForm, lb_camilla.Text, lblesH.Text)
        End If
    End Sub

    Private Sub btnTimeMed_Click(sender As System.Object, e As System.EventArgs)
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim Formulario As FRM_IngresoTiempos = New FRM_IngresoTiempos(numForm, controlador, usuario.obtUsuario, FRM_IngresoTiempos.tipoTiempo.AtenMedico)
        CLS_Controlador.Abrir_Formulario(Formulario, True)
    End Sub

    Private Sub bt_pabellon_Click(sender As System.Object, e As System.EventArgs)
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim Formulario As FRM_IngresoTiempos = New FRM_IngresoTiempos(numForm, controlador, usuario.obtUsuario, FRM_IngresoTiempos.tipoTiempo.IndPabellon)
        CLS_Controlador.Abrir_Formulario(Formulario, True)
    End Sub


    Private Sub bt_indHospi_Click(sender As System.Object, e As System.EventArgs)
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim Formulario As FRM_IngresoTiempos = New FRM_IngresoTiempos(numForm, controlador, usuario.obtUsuario, FRM_IngresoTiempos.tipoTiempo.IndHospitalizacion)
        CLS_Controlador.Abrir_Formulario(Formulario, True)
    End Sub

    Private Sub bt_indObs_Click(sender As System.Object, e As System.EventArgs)
        Dim usuario As CLS_Usuario = controlador.get_Usuario
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim Formulario As FRM_IngresoTiempos = New FRM_IngresoTiempos(numForm, controlador, usuario.obtUsuario, FRM_IngresoTiempos.tipoTiempo.IndObservacion)
        CLS_Controlador.Abrir_Formulario(Formulario, True)
    End Sub

    Private Sub bt_traslado_Click(sender As System.Object, e As System.EventArgs) Handles bt_traslado.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Return
        End If

        If (Trim(TAB_BoxText.SelectedValue) = "03" And sexoPaciente = "M") Then
            MsgBox("¡Ingreso box maternal sólo pacientes femeninos!", 16, "Grabación del DAU")
            Exit Sub
        End If

        Call grabarCama(_camillaSelec, "T")
        BuscarMapa()


    End Sub

    Private Sub ChA_Click(sender As System.Object, e As System.EventArgs) Handles ChA.Click
        Select Case ChA.CheckState
            Case CheckState.Checked
                TxtGrado.Enabled = True
                btnAlcohol.Enabled = True
                PronosticoEgresoAlcoholemia.Visible = True
            Case CheckState.Unchecked
                btnAlcohol.Enabled = False
                TxtGrado.Enabled = False
                TxtGrado.Text = ""
                If chb_mlegal.Checked = False Then
                    PronosticoEgresoAlcoholemia.Visible = False
                End If
            Case CheckState.Indeterminate
                If chb_mlegal.Checked = False Then
                    PronosticoEgresoAlcoholemia.Visible = False
                End If
        End Select
    End Sub

    Private Sub btnAlcohol_Click(sender As System.Object, e As System.EventArgs) Handles btnAlcohol.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            ChA.Checked = False
            btnAlcohol.Enabled = False
            Exit Sub
        End If

        Dim usuario As CLS_Usuario = controlador.get_Usuario
        Dim frmalcohol As FRM_Alcoholemia = New FRM_Alcoholemia(numForm, controlador, usuario.obtUsuario, PAC_PAC_Nombre.Text)
        CLS_Controlador.Abrir_Formulario(frmalcohol, True)
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As System.Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        enproceso = True
        Dim tmpcontrolador As CLS_Controlador
        tmpcontrolador = New CLS_Controlador
        Dim tiempo As CLS_Tiempo = tmpcontrolador.getTiempo
        listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, Ordenamiento, codbox, criterioPac, codigoHospital, edificio)
    End Sub

    Private Sub pac_espera_Click(sender As System.Object, e As System.EventArgs) Handles pac_espera.Click
        Try
            BuscarPacientes()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pac_atencion_Click(sender As System.Object, e As System.EventArgs) Handles pac_atencion.Click
        Try
            BuscarPacientes()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pac_sincateg_Click(sender As System.Object, e As System.EventArgs) Handles pac_sincateg.Click
        Try
            BuscarPacientes()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button10_Click(sender As System.Object, e As System.EventArgs)
        Process.Start("Http://10.6.30.142/laboratorio")
    End Sub
    Private Sub Button12_Click(sender As System.Object, e As System.EventArgs) Handles Button12.Click
        If (RAU_GrillaTratamientos.Rows.Count > 0) Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
                Return
            End If
            If tipoUser = "0001" Or tipoUser = "0009" Then
                controlador.actualizarUsuarioExamen(numForm, "I", numUsuario)
                cargaGrillaTratamientos()
                cargaDatosIndicaciones(RAU_GrillaTratamientos, "I") ' ERROR POR DESBORDAMIENTO 'The conversion of the varchar value '2508180002' overflowed an int column.'
                'esta grilla ya no se utuliza
                'cargaGrillaPretacionesRealizadas()
            Else
                cargaGrillaTratamientos()
                'cargaDatosIndicaciones(RAU_GrillaTratamientos, "I") ' ERROR POR DESBORDAMIENTO 'The conversion of the varchar value '2508180002' overflowed an int column.'
                MsgBox("Sólo los Médicos o Matronas pueden registrar tratamientos e indicaciones. ", vbCritical)
            End If
        Else
            MsgBox("No hay tratamientos en el listado", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub Bt_HistorialLab_Click(sender As System.Object, e As System.EventArgs)
        Dim historialLab As FRM_HistorialLab = New FRM_HistorialLab(numForm, controlador)
        CLS_Controlador.Abrir_Formulario(historialLab, True)
    End Sub

    Private Sub rbSala_Click(sender As System.Object, e As System.EventArgs)
        salaEspera = "01"
    End Sub

    Private Sub rbContainer_Click(sender As System.Object, e As System.EventArgs)
        salaEspera = "02"
    End Sub

    Private Sub rbAmbulancia_Click(sender As System.Object, e As System.EventArgs)
        salaEspera = "03"
    End Sub

    Private Sub ingresarTiemposIndicacion(tipoIndicacion As String, tipoEvento As String, usuario As String)
        Dim validar As String
        Dim grabo As String
        Dim fechaIngreso As String
        Dim tiempo As CLS_Tiempo = controlador.getTiempo

        fechaIngreso = tiempo.getFecha & " " & tiempo.getHora

        If tipoEvento = "btnGrabar" Then
            validar = "si"
        Else
            validar = controlador.validarFechaT(numForm)
        End If

        If validar = "si" Then

            grabo = controlador.registroTiempo(numForm, fechaIngreso, usuario, tipoIndicacion)

            If grabo = "Si" Then

                Select Case tipoIndicacion
                    Case "02"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lblFechaIndObs.Text = tiempoAtenMedica.obtFechaAtencion
                        lblHoraIndObs.Text = tiempoAtenMedica.obtHoraAtencion
                        lblMedIndObs.Text = tiempoAtenMedica.obtUsuarioDigit
                        chbIndObs.Enabled = False
                        ingresoHospitalizacion("03")
                    Case "04"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lblFechaIndHosp.Text = tiempoAtenMedica.obtFechaAtencion
                        lblHoraIndHosp.Text = tiempoAtenMedica.obtHoraAtencion
                        lblMedIndHosp.Text = tiempoAtenMedica.obtUsuarioDigit
                        'btnIPDGes.Visible = True
                        chbIndHospitalizacion.Enabled = False
                        ingresoHospitalizacion("01")
                    Case "10"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lblDateInicioVent.Text = tiempoAtenMedica.obtFechaAtencion
                        lblHoraInicioVent.Text = tiempoAtenMedica.obtHoraAtencion
                        chbInicioVentilacion.Enabled = False
                    Case "11"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lblDateRetiroVent.Text = tiempoAtenMedica.obtFechaAtencion
                        lblHoraRetiroVent.Text = tiempoAtenMedica.obtHoraAtencion
                        chbRetiroVentilacion.Enabled = False
                    Case "12"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lbl_DateInicioCanula.Text = tiempoAtenMedica.obtFechaAtencion
                        lbl_HoraInicioCanula.Text = tiempoAtenMedica.obtHoraAtencion
                        chbInicioCanula.Enabled = False
                    Case "13"
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lbl_DateRetiroCanula.Text = tiempoAtenMedica.obtFechaAtencion
                        lbl_HoraRetiroCanula.Text = tiempoAtenMedica.obtHoraAtencion
                        chbRetiroCanula.Enabled = False
                    Case Else
                        tiempoAtenMedica = controlador.obtenerTiempos(numForm, tipoIndicacion)
                        lblFechaIndPab.Text = tiempoAtenMedica.obtFechaAtencion
                        lblHoraIndPab.Text = tiempoAtenMedica.obtHoraAtencion
                        lblMedIndPab.Text = tiempoAtenMedica.obtUsuarioDigit
                        chbIndPabellon.Enabled = False
                        ingresoHospitalizacion("01")
                End Select

            Else
                MsgBox("¡Problemas al ingresar la fecha, si persiste el problema llamar a informática!", 16, "Ingreso Tiempos")
                Select Case tipoIndicacion
                    Case "02"
                        chbIndObs.Checked = False
                        chbIndObs.Enabled = True
                    Case "04"
                        'btnIPDGes.Visible = False
                        chbIndHospitalizacion.Checked = False
                        chbIndHospitalizacion.Enabled = True
                    Case "10"
                        chbInicioVentilacion.Checked = False
                        chbInicioVentilacion.Enabled = True
                        lblDateInicioVent.Text = "."
                    Case "11"
                        chbRetiroVentilacion.Checked = False
                        chbRetiroVentilacion.Enabled = True
                        lblDateRetiroVent.Text = "."
                    Case Else
                        chbIndPabellon.Checked = False
                        chbIndPabellon.Enabled = True
                End Select
                Exit Sub
            End If
        Else
            MsgBox("¡La fecha es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Tiempos")
            Exit Sub
        End If
    End Sub

    Private Sub cargarTiemposAtencion()
        Dim tiemposObs As CLS_TiempoAtencionMedica
        Dim tiemposHosp As CLS_TiempoAtencionMedica
        Dim tiemposPab As CLS_TiempoAtencionMedica
        Dim tiemposIniVent As CLS_TiempoAtencionMedica
        Dim tiemposRetVent As CLS_TiempoAtencionMedica
        Dim tiemposIniCanula As CLS_TiempoAtencionMedica
        Dim tiemposRetCanula As CLS_TiempoAtencionMedica


        Dim tieneTObs As String = controlador.existeIngresoTiempos(numForm, "02")
        If Trim(tieneTObs) = "si" Then
            tiemposObs = controlador.obtenerTiempos(numForm, "02")
            lblFechaIndObs.Text = tiemposObs.obtFechaAtencion
            lblHoraIndObs.Text = tiemposObs.obtHoraAtencion
            lblMedIndObs.Text = tiemposObs.obtUsuarioDigit
            chbIndObs.Checked = True
            chbIndObs.Enabled = False
        End If

        Dim tieneTHosp As String = controlador.existeIngresoTiempos(numForm, "04")
        If Trim(tieneTHosp) = "si" Then
            tiemposHosp = controlador.obtenerTiempos(numForm, "04")
            lblFechaIndHosp.Text = tiemposHosp.obtFechaAtencion
            lblHoraIndHosp.Text = tiemposHosp.obtHoraAtencion
            lblMedIndHosp.Text = tiemposHosp.obtUsuarioDigit
            chbIndHospitalizacion.Checked = True
            chbIndHospitalizacion.Enabled = False
            'btnIPDGes.Visible = True

        End If

        Dim tieneTPab As String = controlador.existeIngresoTiempos(numForm, "06")
        If Trim(tieneTPab) = "si" Then
            tiemposPab = controlador.obtenerTiempos(numForm, "06")
            lblFechaIndPab.Text = tiemposPab.obtFechaAtencion
            lblHoraIndPab.Text = tiemposPab.obtHoraAtencion
            lblMedIndPab.Text = tiemposPab.obtUsuarioDigit
            chbIndPabellon.Checked = True
            chbIndPabellon.Enabled = False
        End If
        Dim tieneTInicioVent As String = controlador.existeIngresoTiempos(numForm, "10")
        If Trim(tieneTInicioVent) = "si" Then
            tiemposIniVent = controlador.obtenerTiempos(numForm, "10")
            lblDateInicioVent.Text = tiemposIniVent.obtFechaAtencion
            lblHoraInicioVent.Text = tiemposIniVent.obtHoraAtencion
            'lblMedIndPab.Text = tiemposPab.obtUsuarioDigit
            chbInicioVentilacion.Checked = True
            chbInicioVentilacion.Enabled = False
            tieneVentilacion = "S"
        End If
        Dim tieneTRetiroVent As String = controlador.existeIngresoTiempos(numForm, "11")
        If Trim(tieneTRetiroVent) = "si" Then
            tiemposRetVent = controlador.obtenerTiempos(numForm, "11")
            lblDateRetiroVent.Text = tiemposRetVent.obtFechaAtencion
            lblHoraRetiroVent.Text = tiemposRetVent.obtHoraAtencion
            'lblMedIndPab.Text = tiemposPab.obtUsuarioDigit
            chbRetiroVentilacion.Checked = True
            chbRetiroVentilacion.Enabled = False
        End If
        Dim tieneTInicioCanula As String = controlador.existeIngresoTiempos(numForm, "12")
        If Trim(tieneTInicioCanula) = "si" Then
            tiemposIniCanula = controlador.obtenerTiempos(numForm, "12")
            lbl_DateInicioCanula.Text = tiemposIniCanula.obtFechaAtencion
            lbl_HoraInicioCanula.Text = tiemposIniCanula.obtHoraAtencion
            'lblMedIndPab.Text = tiemposPab.obtUsuarioDigit
            chbInicioCanula.Checked = True
            chbInicioCanula.Enabled = False
        End If
        Dim tieneTRetiroCanula As String = controlador.existeIngresoTiempos(numForm, "13")
        If Trim(tieneTRetiroCanula) = "si" Then
            tiemposRetCanula = controlador.obtenerTiempos(numForm, "13")
            lbl_DateRetiroCanula.Text = tiemposRetCanula.obtFechaAtencion
            lbl_HoraRetiroCanula.Text = tiemposRetCanula.obtHoraAtencion
            'lblMedIndPab.Text = tiemposPab.obtUsuarioDigit
            chbRetiroCanula.Checked = True
            chbRetiroCanula.Enabled = False
        End If
        Dim tieneViaVenosa As String = controlador.existeIngresoTiempos(numForm, "14")
        If Trim(tieneViaVenosa) = "si" Then
            cbViaVenosa.Checked = True
            cbViaVenosa.Enabled = False
        End If

    End Sub



    Private Sub chbIndObs_Click(sender As System.Object, e As System.EventArgs) Handles chbIndObs.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbIndObs.Checked = False
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            chbIndObs.Checked = False
            Exit Sub
        End If

        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser
        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("No tiene código asociado, comunicarse con infórmatica")
            chbIndObs.Checked = False
            Exit Sub
        End If
        If (Not _acceptedUserIndicaciones.Contains(tipoUser)) Then
            MsgBox("Sólo Médicos o Matronas pueden ingresar información. ")
            chbIndObs.Checked = False
            Exit Sub
        End If
        tipoIndicacion = "02"
        ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", numUsuario)
    End Sub

    Private Sub chbIndHospitalizacion_Click(sender As System.Object, e As System.EventArgs) Handles chbIndHospitalizacion.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbIndHospitalizacion.Checked = False
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            chbIndHospitalizacion.Checked = False
            Exit Sub
        End If

        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("No tiene código asociado, comunicarse con infórmatica", vbCritical)
            chbIndHospitalizacion.Checked = False
            Exit Sub
        End If
        If (Not _acceptedUserIndicaciones.Contains(tipoUser)) Then
            MsgBox("Sólo Médicos o Matronas pueden ingresar información. ", vbCritical)
            chbIndHospitalizacion.Checked = False
            Exit Sub
        End If


        Dim validar As String
        validar = controlador.validarFechaT(numForm)
        If validar = "si" Then
            ingresarTipoCamaIndicacionHo(numUsuario, numForm)
        Else
            MsgBox("¡La fecha es menor que la fecha de categorización, favor revisar!", 16, "Ingreso Tiempos")
            chbIndHospitalizacion.Checked = False
            Exit Sub
        End If

    End Sub
    Private Sub chbIndPabellon_Click(sender As System.Object, e As System.EventArgs) Handles chbIndPabellon.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbIndPabellon.Checked = False
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            chbIndPabellon.Checked = False
            Exit Sub
        End If

        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("No tiene código asociado, comunicarse con infórmatica", vbCritical)
            chbIndPabellon.Checked = False
            Exit Sub
        End If
        If (Not _acceptedUserIndicaciones.Contains(tipoUser)) Then
            MsgBox("Sólo Médicos o Matronas pueden ingresar información. ", vbCritical)
            chbIndPabellon.Checked = False
            Exit Sub
        End If

        tipoIndicacion = "06"
        ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", numUsuario)
    End Sub
    Private Sub ingresarTipoCamaIndicacionHo(numUsuario As String, numForm As String)
        Dim mensaje As String
        Dim stipo As FRM_SeleccionTipoCama = New FRM_SeleccionTipoCama(numForm, controlador, numUsuario, PAC_PAC_Nombre.Text, "04")
        CLS_Controlador.Abrir_Formulario(stipo, True)
        mensaje = stipo.mensaje
        If mensaje = "S" Then
            tiempoAtenMedica = controlador.obtenerTiempos(numForm, "04")
            lblFechaIndHosp.Text = tiempoAtenMedica.obtFechaAtencion
            lblHoraIndHosp.Text = tiempoAtenMedica.obtHoraAtencion
            lblMedIndHosp.Text = tiempoAtenMedica.obtUsuarioDigit
            chbIndHospitalizacion.Enabled = False
            'btnIPDGes.Visible = True
            ingresoHospitalizacion("01")
        Else
            'btnIPDGes.Visible = False
            chbIndHospitalizacion.Enabled = True
            chbIndHospitalizacion.Checked = False
        End If
    End Sub

    Public Sub ingresarTipoCamaDesdeFav(numUsuario As String, numForm As String)
        ingresarTipoCamaIndicacionHo(numUsuario, numForm)
    End Sub

    'Private Sub cmb_TipoProf_SelectedIndexChanged(sender As System.Object, e As System.EventArgs)
    '    Try
    '        If cmb_TipoProf.SelectedIndex = -1 Then
    '            Exit Sub
    '        End If
    '        CmbMedicoTratante.DataSource = Nothing
    '        CmbMedicoTratante.Items.Clear()
    '        Dim param As List(Of String) = New List(Of String)
    '        param.Add(cmb_TipoProf.SelectedValue)
    '        controlador.LlenarCombo(CLS_Combo.tipoCombo.profesionalesMedUE, param, CmbMedicoTratante)
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub btnKey_Click(sender As System.Object, e As System.EventArgs) Handles btnKey.Click
        grupo_pacientes.Enabled = False
        'grupo_datospaciente.Enabled = False
        bt_anClinicos.Enabled = False
        Btn_antecedPaciente.Enabled = False
        Datos_RegistroAtencion.Enabled = False
        grupo_usuarios.Enabled = False
        grupo_cambiousuario.Visible = True
        cuser.SelectedIndex = -1
        controlador.get_Usuario = Nothing
        txt_usuario_conectado.Text = "-------------"
        cpassword.Text = ""
        marcaCambioClave = "camclave"
    End Sub


    Private Sub cbxTipoAlta_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cbxTipoAlta.SelectedIndexChanged
        Try
            If cbxTipoAlta.SelectedIndex = -1 Then
                Exit Sub
            End If
            cbxMedAlta.DataSource = Nothing
            cbxMedAlta.Items.Clear()
            Dim param As List(Of String) = New List(Of String)
            param.Add(cbxTipoAlta.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.profesionalesMedUE, param, cbxMedAlta)
        Catch ex As Exception

        End Try
    End Sub





    Private Sub chb_mlegal_Click(sender As System.Object, e As System.EventArgs) Handles chb_mlegal.Click
        Select Case chb_mlegal.CheckState
            Case CheckState.Checked
                TAB_MotUbicacion.Visible = True
                controlador.LlenarCombo(CLS_Combo.tipoCombo.clasificacionConsulta, Nothing, TAB_MotUbicacion)
                PronosticoEgresoAlcoholemia.Visible = True
            Case CheckState.Unchecked
                TAB_MotUbicacion.Visible = False
                TAB_MotUbicacion.SelectedIndex = -1
                If ChA.Checked = False Then
                    PronosticoEgresoAlcoholemia.Visible = False
                End If
            Case CheckState.Indeterminate
                If ChA.Checked = False Then
                    PronosticoEgresoAlcoholemia.Visible = False
                End If
        End Select
    End Sub


    Private Sub btnExcelCat_Click(sender As System.Object, e As System.EventArgs) Handles btnExcelCat.Click
        controlador.levantarReporteCategorizacion()
    End Sub


    Private Sub validatePatientIsDeceased()
        If Not ValidateDestinoPac Then
            Return
        End If
        Dim patientDestiny = TAB_Text_DestinoPac.SelectedValue
        If (patientDestiny IsNot Nothing) Then
            Dim isPatientDeceased As Boolean = TAB_Text_DestinoPac.SelectedValue.Equals("FA")
            If (isPatientDeceased) Then
                Dim validateAction As New DIALOG_CheckAction(
                    formName:="VALIDAR FALLECIMIENTO",
                    title:="¡ATENCIÓN! Esta por marcar un paciente como fallecido",
                    subtitle:="¿Esta seguro que el paciente ha fallecido?",
                    txtButtonOk:="Sí, el paciente ha fallecido",
                    txtButtonCancel:="No, el paciente no ha fallecido"
                )
                Dim modalResponse = validateAction.ShowDialog(Me)
                If (modalResponse <> DialogResult.OK) Then
                    Throw New ArgumentException("No ha confirmado correctamente que el paciente ha fallecido")
                End If
            End If
            Dim isPatientRechazaAtencion As Boolean = TAB_Text_DestinoPac.SelectedValue.Equals("RA")
            If (isPatientRechazaAtencion) Then
                Dim validateAction As New DIALOG_CheckAction(
                    formName:="VALIDAR ALTA VOLUNTARIA",
                    title:="¡ATENCIÓN! Esta por marcar un paciente con alta voluntaria",
                    subtitle:="Paciente se retira contra opinión médica de la unidad asistencial ejerciendo su derecho de autonomía en contexto de la ley 20.584," & vbCrLf & " derecho ejercido en forma libre, voluntaria, expresa e informada adecuada, suficiente y comprensible",
                    txtButtonOk:="Sí",
                    txtButtonCancel:="No"
                )
                Dim modalResponse = validateAction.ShowDialog(Me)
                If (modalResponse <> DialogResult.OK) Then
                    Throw New ArgumentException("No ha confirmado correctamente que el paciente tiene alta voluntaria")
                End If
            End If
            Dim isPatientAltaDisciplinaria As Boolean = TAB_Text_DestinoPac.SelectedValue.Equals("AD")
            If (isPatientAltaDisciplinaria) Then
                Dim validateAction As New DIALOG_CheckAction(
                    formName:="VALIDAR ALTA DISCIPLINARIA",
                    title:="¡ATENCIÓN! Esta por marcar un paciente con alta disciplinaria",
                    subtitle:="Paciente que incurre en maltrato o en actos de violencia," & vbCrLf & "siempre que ello no ponga en riesgo su vida o su salud en contexto de la ley 20.584, artículo 35.",
                    txtButtonOk:="Sí",
                    txtButtonCancel:="No"
                )
                Dim modalResponse = validateAction.ShowDialog(Me)
                If (modalResponse <> DialogResult.OK) Then
                    Throw New ArgumentException("No ha confirmado correctamente que el paciente tiene alta disciplinaria")
                End If
            End If
        End If
    End Sub

    Private Sub TAB_Text_DestinoPac_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles TAB_Text_DestinoPac.SelectedIndexChanged
        Try
            validatePatientIsDeceased()
            If TAB_Text_DestinoPac.SelectedIndex < 0 Then
                Exit Sub
            Else
                TAB_Text_DestinoPacHosp.DataSource = Nothing
                TAB_Text_DestinoPacHosp.Items.Clear()
                If TAB_Text_DestinoPac.SelectedValue.Equals("OH") Then 'HOSPITALIZADO
                    TAB_Text_DestinoPacHosp.Visible = True
                    controlador.LlenarCombo(CLS_Combo.tipoCombo.NivelesCuidados, Nothing, TAB_Text_DestinoPacHosp)
                    cbx_AreasFunc.Visible = True
                    RPA_FDA_DestiOtro.Visible = False
                Else
                    TAB_Text_DestinoPacHosp.Visible = False
                    cbx_AreasFunc.Visible = False
                    RPA_FDA_DestiOtro.Visible = True
                End If
            End If
        Catch ex As ArgumentException
            TAB_Text_DestinoPac.SelectedIndex = -1
            MessageBox.Show(ex.Message)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TAB_Text_DestinoPacHosp_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles TAB_Text_DestinoPacHosp.SelectedIndexChanged
        Try

            cbx_AreasFunc.DataSource = Nothing
            cbx_AreasFunc.Items.Clear()
            Dim param As List(Of String) = New List(Of String)
            param.Add(TAB_Text_DestinoPacHosp.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.areasFuncionales, param, cbx_AreasFunc)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btn_refrescarGrilla_Click(sender As System.Object, e As System.EventArgs) Handles btn_refrescarGrilla.Click
        If Trim(codigoHospital) = "101" Then
            Call BuscarPacientes()
        End If
    End Sub

    Private Sub ConfigurarSolicitudesLab()

        'Me.UcSolicitudLaboratorio1.GatilloInicial = True



        'Me.UcSolicitudMicrobiologico1.Password = controlador.get_Usuario.obtContraseña
        'Me.UcSolicitudMicrobiologico1.Usuario = controlador.get_Usuario.obtUsuario
        'Me.UcSolicitudMicrobiologico1.Servidor = controlador.get_Usuario.obtIpServidor
        'Me.UcSolicitudMicrobiologico1.GatillaConexionBaseDatos = True
        '  Me.UcSolicitudMicrobiologico1.GatilloInicial = True

        'Me.UC_ExamenesCompraServicio1.Password = controlador.get_Usuario.obtContraseña
        'Me.UC_ExamenesCompraServicio1.Usuario = controlador.get_Usuario.obtUsuario
        'Me.UC_ExamenesCompraServicio1.servidor = controlador.get_Usuario.obtIpServidor
        'Me.UC_ExamenesCompraServicio1.gatillaConexionBaseDatos = True
        'Me.UC_ExamenesCompraServicio1.gatilloInicial = True
    End Sub

    Private Sub ConfigurarSolicitudesImagenologia()

    End Sub

    Private Sub ConfigurarSolicitudesBcoSangre()
        'Me.SolicitudBancoSangreAnalitica1.Password = controlador.get_Usuario.obtContraseña
        'Me.SolicitudBancoSangreAnalitica1.Usuario = controlador.get_Usuario.obtUsuario
        'Me.SolicitudBancoSangreAnalitica1.Servidor = controlador.get_Usuario.obtIpServidor
        'Me.SolicitudBancoSangreAnalitica1.GatillaConexionBaseDatos = True
        'Me.SolicitudBancoSangreAnalitica1.GatilloInicial = True
    End Sub

    Private Sub btnCategMater_Click(sender As System.Object, e As System.EventArgs) Handles btnCategMater.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            Return
        End If

        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser
        rutUser = buscarCodigo.rutUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("No tiene código asociado, comunicarse con infórmatica para asignacion de codigo Urgencia")
            Exit Sub
        End If
        If (Not _acceptedUserEvolucionEnf.Contains(tipoUser)) Then
            MsgBox("Sólo Enfermeras o  Matronas pueden categorizar. ")
            Exit Sub
        Else
            registrarCategorizacion()
        End If


    End Sub
    Public Sub registrarCategorizacion()
        Dim existeTiempo As String
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Dim fechaIngreso As String
        Dim grabo As String

        fechaIngreso = tiempo.getFecha & " " & tiempo.getHora
        existeTiempo = controlador.existeIngresoTiempos(numForm, "07")

        If existeTiempo = "no" Then
            grabo = controlador.registroTiempo(numForm, fechaIngreso, numUsuario, "07")
            If grabo = "Si" Then
                MessageBox.Show("Llamado a Categorización grabado correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                    MessageBoxDefaultButton.Button1)
            Else
                MsgBox("Error al registrar llamado a box, si persiste el problema llamar a Informática del Hospital", vbObjectError)
                Exit Sub
            End If
        End If
        cargarPantallaCategorizacion(rutUser)
    End Sub
    Private Sub cargarPantallaCategorizacion(rutUser As String)
        Select Case RTrim(codigoHospital)

            Case 101
                Dim objetoFormulario As FRM_DetCategorizacionMater = New FRM_DetCategorizacionMater(controlador, numForm, rutUser, Me)
                CLS_Controlador.Abrir_Formulario(objetoFormulario, False)
            Case Else
                MsgBox("Esta opción es sólo para el Hospital de Antofagasta", vbObjectError)
                Exit Sub
        End Select
    End Sub
    Private Sub btnDesbloquear_Click(sender As Object, e As EventArgs) Handles btnDesbloquear.Click
        Dim unlockcamilla As FRM_DesbloquearCamillaDau = New FRM_DesbloquearCamillaDau(controlador)
        CLS_Controlador.Abrir_Formulario(unlockcamilla, True)
    End Sub

    Private Sub btnLlamadoCat_Click(sender As Object, e As EventArgs)
        Dim fechaIngreso As String
        Dim grabo As String
        Dim tiempo As CLS_Tiempo = controlador.getTiempo

        fechaIngreso = tiempo.getFecha & " " & tiempo.getHora

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Return
        End If


        grabo = controlador.registroTiempo(numForm, fechaIngreso, numUsuario, "07")
        If grabo = "Si" Then
            MessageBox.Show("Llamado a Categorización grabado correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                MessageBoxDefaultButton.Button1)
            Exit Sub
        End If
    End Sub

    Private Sub btnLLamadoMedico_Click(sender As Object, e As EventArgs) Handles btnLLamadoMedico.Click
        Dim fechaIngreso As String
        Dim grabo As String
        Dim tiempo As CLS_Tiempo = controlador.getTiempo

        fechaIngreso = tiempo.getFecha & " " & tiempo.getHora

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        grabo = controlador.registroTiempo(numForm, fechaIngreso, numUsuario, "08")
        If grabo = "Si" Then
            btnLLamadoMedico.Enabled = False
            Exit Sub
        End If
    End Sub


    Private Sub cargaGrillaLlamadoBox()
        Dim listaProced As List(Of Hashtable)
        Dim tiempo As CLS_Tiempo = controlador.getTiempo
        Dim criterioPac As String = ""
        '  BT_AnularDAU.Enabled = False
        'BT_SacarLlamado.Enabled = False

        'check box de pac_espera muestra listado de pacientes en espera
        'check box de pac_atencion muestra listado de pacientes en Atencion
        'check box de pac_sincateg muestra listado de pacientes sin categorizacion

        'CAMBIOS EN EL PARTADO VISUAL DE LA TABLA DE PACIENTES (A)TENCION CAMBIA LA ESPERA "TIEMPO ATENCIÓN (MIN)"
        'MIENTRAS QUE (E)SPERA Y SIN (C)ATEGORIZACION CAMBIA A "TIEMPO ESPERA (MIN)"
        If pac_atencion.Checked = True Then
            criterioPac = "A" '(A)TENCION
            GR_Pacientes.Columns("gr_llambox_espera").HeaderText = "TIEMPO ATENCIÓN (MIN)"
        Else
            If pac_espera.Checked = True Then
                criterioPac = "E" ' (E)SPERA
            End If
            If pac_sincateg.Checked = True Then
                criterioPac = "C" 'SIN (C)ATEGORIZACION
            End If
            GR_Pacientes.Columns("gr_llambox_espera").HeaderText = "TIEMPO ESPERA (MIN)"
        End If
        ' CONSULTA QUE OBTIENE LOS DATOS DE LAS TABLAS SEA "SIN (C)ATEGORIZACION"
        'tiempo.getFecha (04/07/2025 12:00:00 a. m.) o (04/07/2025)
        'edificio = 2 (ATENCION RESPIRATORIA )
        If criterioPac = "C" Then
            listaProced = controlador.listadoPacientesDemandaEspera(tiempo.getFecha, edificio) '(Fecha y ATENCION RESPIRATORIA (2)) PACIENTES SIN CATEGORIZACION 
        Else
            ' CONSULTA QUE OBTIENE LOS DATOS DE LAS TABLAS SEA (E)SPERA Y (A)TENCION
            ' box_busq= Box de atencion Sector (Adulto (01), Dental (02), Maternal (03), Pediatria (04))
            ' Ordenamiento = "B" NO HAY MOTIVO, AL INICIO SE ESTABLECE COMO "B"
            ' codigoHospital = 101
            ' edificio = es ATENCION NO RESPIRATORIA (3) o ATENCION RESPIRATORIA (2), para CALAMA es 2
            ' criterioPac = es (A)TENCION, (E)SPERA y SIN (C)ATEGORIZACION
            listaProced = controlador.listadoPacientesDemanda(tiempo.getFecha, Ordenamiento, box_busq.SelectedValue, criterioPac, Trim(codigoHospital), edificio)
            ' EJEMPLO CON DATOS FIJOS listadoPacientesDemanda(04/07/2025,B,01,A,101,2)
        End If

        GR_Pacientes.DataSource = Nothing
        GR_Pacientes.Rows.Clear()
        If listaProced IsNot Nothing Then
            For i = 0 To listaProced.Count - 1
                Dim tupla As Hashtable = listaProced.Item(i)
                GR_Pacientes.Rows.Add()
                GR_Pacientes.Item("gr_dau", i).Value = tupla.Item("numerFormu")
                GR_Pacientes.Item("gr_paciente", i).Value = tupla.Item("nombre")
                GR_Pacientes.Item("gr_edad", i).Value = tupla.Item("edad")
                GR_Pacientes.Item("gr_tipoaten", i).Value = tupla.Item("tipoAtencion")
                If tupla.Item("tipoConsulta") = 1 Then
                    GR_Pacientes.Item("gr_motcon", i).Value = tupla.Item("motivoConsulta")
                    GR_Pacientes.Item("gr_detcon", i).Value = tupla.Item("detConsulta")
                Else
                    If tupla.Item("tipoConsulta") = "2" Then
                        GR_Pacientes.Item("gr_motcon", i).Value = ""
                        GR_Pacientes.Item("gr_detcon", i).Value = tupla.Item("tipoAccidente")
                    Else
                        GR_Pacientes.Item("gr_motcon", i).Value = "Accidente"
                        GR_Pacientes.Item("gr_detcon", i).Value = tupla.Item("tipoAccidente")
                    End If

                End If
                GR_Pacientes.Item("gr_motcod", i).Value = tupla.Item("motivoConsultaCod")
                GR_Pacientes.Item("gr_fecha", i).Value = tupla.Item("fecha")
                GR_Pacientes.Item("gr_hora", i).Value = tupla.Item("hora")
                GR_Pacientes.Item("gr_categ", i).Value = tupla.Item("categorizacion")
                GR_Pacientes.Item("gr_llambox_espera", i).Value = tupla.Item("espera")
                GR_Pacientes.Item("tipoDiscapacidad", i).Value = tupla.Item("detdisc")
                If tupla.Item("hespera") >= 6 Then
                    GR_Pacientes.Item("hespera", i).Value = ImageListAlerta.Images.Item(0)
                Else
                    GR_Pacientes.Item("hespera", i).Value = ImageListAlerta.Images.Item(1)
                End If
            Next
            GR_Pacientes.ClearSelection()
        End If
    End Sub

    Private Sub btnGrabarEnfermera_Click(sender As Object, e As EventArgs) Handles btnGrabarEnfermera.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_anamnesisEnf.Text = ""
            Return
        End If
        If tieneCama = "N" Then
            MessageBox.Show("Paciente no Registra ingreso a box, no se puede evolucionar", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim Text As String = txt_anamnesisEnf.Text
        If RTrim(Text) = "" Then
            MsgBox("Campo de datos vacío, debe ingresar detalle de enfermera", vbObjectError)
            Exit Sub
        End If
        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarEvolucionEnfermera(numUsuario, Text, 1)
        Else

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
                Exit Sub
            End If

            If (Not _acceptedUserEvolucionEnf.Contains(tipoUser)) Then
                MsgBox("Sólo Matronas y Enfermeras pueden ingresar evolución. ")
                txt_anamnesisEnf.Text = ""
                Exit Sub
            Else
                guardarEvolucionEnfermera(numUsuario, Text, 1)
            End If

        End If
    End Sub
    Private Sub guardarEvolucionEnfermera(numUsuario As String, evolucion As String, tipo As Integer)
        Dim estado As String = ""
        If Trim(evolucion) <> "" Then
            estado = controlador.grabaEvolucionEnfermera(numForm, Trim(evolucion), numUsuario, tipo)
        Else
            MsgBox("¡ Debe escribir la evolución del paciente !", 16, "Grabación")
            Exit Sub
        End If
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                EnterNumerForm()
            End If
        End If
    End Sub

    Private Sub btnEliminarEnfermera_Click(sender As Object, e As EventArgs) Handles btnEliminarEnfermera.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) <> "101" Then
            eliminarHistorialAnamnesis("ENFERMERA", "0")
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                If (Not _acceptedUserEvolucionEnf.Contains(tipoUser)) Then
                    MsgBox("Sólo las Enfermeras / Matronas  pueden eliminar evolución. ", vbCritical)
                    Exit Sub
                Else
                    Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgvEvolucionEnfermera.CurrentRow.Cells(2).Value)
                    controlador.eliminarDeHistorialAnamnesis(dgvEvolucionEnfermera.CurrentRow.Cells(0).Value, dgvEvolucionEnfermera.CurrentRow.Cells(2).Value, numUsuario, log_evento, "ENFERMERA", "0")
                    EnterNumerForm()
                    MsgBox("Registro eliminado.")
                End If
            End If

        End If
    End Sub
    Private Sub guardarEvolucionTens(numUsuario As String)
        Dim estado As String = ""

        If Trim(txt_evtens.Text) <> "" Then
            estado = controlador.grabaEvolucionEnfermera(numForm, Trim(txt_evtens.Text), numUsuario, 2)
        Else
            MsgBox("¡ Debe escribir la evolución del paciente !", 16, "Grabación")
            Exit Sub
        End If
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabación")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                EnterNumerForm()
            End If
        End If
    End Sub

    Private Sub btnGuardarExFisico_Click(sender As Object, e As EventArgs) Handles btnGuardarExFisico.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtExamenFisico.Text = ""
            Return
        End If
        If tieneCama = "N" Then
            MessageBox.Show("Paciente no Registra ingreso a box, no se puede evolucionar", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim text = txtExamenFisico.Text
        If RTrim(text) = "" Then
            MsgBox("Campo de datos vacío, debe ingresar detalle de examen físico", vbObjectError)
            Exit Sub
        End If

        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarAnamnesis(numUsuario, "2", text)
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If numUsuario = "" Or numUsuario Is Nothing Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con área de informática", vbCritical)
                Exit Sub
            ElseIf (Not _acceptedUserEvolucionKine.Contains(tipoUser)) Then
                MsgBox("Sólo Kinesiólogos pueden ingresar información. ", vbCritical)
                Exit Sub
            Else
                guardarAnamnesis(numUsuario, "2", text)
            End If

        End If
    End Sub

    Private Sub btnEliminarExFisico_Click(sender As Object, e As EventArgs) Handles btnEliminarExFisico.Click
        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) <> "101" Then
            eliminarHistorialAnamnesis("MEDICO", "2")
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                If tipoUser = "0025" Then
                    Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgvExamenFisico.CurrentRow.Cells(2).Value)
                    controlador.eliminarDeHistorialAnamnesis(dgvExamenFisico.CurrentRow.Cells(0).Value, dgvExamenFisico.CurrentRow.Cells(2).Value, numUsuario, log_evento, "MEDICO", "2")
                    EnterNumerForm()
                    MsgBox("Registro eliminado.")
                Else
                    MsgBox("Sólo Kinesiólogos pueden eliminar registro. ", vbCritical)
                    Exit Sub
                End If
            End If

        End If
    End Sub


    Private Sub btnInterconsulta_Click(sender As Object, e As EventArgs) Handles btnInterconsulta.Click
        If (Not CanIUseRequest()) Then
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente no registra Categorización, favor valide antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        Dim camilla As String = controlador.buscarCamillaDau(numForm)

        Dim formularioInterConsulta As New FRM_SolInterconsulta(controlador,
                                                                controlador.get_Usuario.obtUsuario,
                                                                controlador.get_Usuario.obtContraseña,
                                                                controlador.get_Usuario.obtIpServidor,
                                                                numForm,
                                                                dau.obtPaciente.obtNumPaciente,
                                                                diagnostico,
                                                                camilla)
        CLS_Controlador.Abrir_Formulario(formularioInterConsulta, False)

    End Sub

    Private Sub btnGenerarConsentimiento_Click(sender As Object, e As EventArgs) Handles btnGenerarConsentimiento.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Try
            'Dim formulario As New FRM_ConsentimientoInformado(controlador, controlador.get_Usuario.obtRut, dau.obtNumForm, "04")
            'formulario.ShowDialog(Me)

            Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
            Dim camilla As String = controlador.buscarCamillaDau(numForm)

            Dim [next] As New Nucleo.Presentacion.Registro_Atencion.InformedConsentRequest(
                controlador,
                controlador.get_Usuario.obtUsuario,
                controlador.get_Usuario.obtContraseña,
                controlador.get_Usuario.obtIpServidor,
                numForm,
                dau.obtPaciente.obtNumPaciente,
                diagnostico,
                camilla
                )
            [next].ShowDialog(Me)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnAntClinDiag_Click(sender As Object, e As EventArgs) Handles btnAntClinDiag.Click
        Process.Start("https://cpockets.com/cie10")
    End Sub

    Private Function CanIUseRequest() As Boolean
        If (RPA_FOR_NumerFormu.Text = "") Then
            MsgBox("Debe seleccionar el paciente")
            Return False
        End If

        Return True
    End Function

    Private Sub btnIrLaboratorio_Click(sender As Object, e As EventArgs) Handles btnIrLaboratorio.Click
        If (Not CanIUseRequest()) Then
            Return
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim camilla As String = controlador.buscarCamillaDau(numForm)
        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.SolicitudLaboratorio(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
        )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrMicro_Click(sender As Object, e As EventArgs) Handles btnIrMicro.Click
        If (Not CanIUseRequest()) Then
            Return
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim camilla As String = controlador.buscarCamillaDau(numForm)
        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.MicrobiologyRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrCompraServiciosLab_Click(sender As Object, e As EventArgs) Handles btnIrCompraServiciosLab.Click
        If (Not CanIUseRequest()) Then
            Return
        End If
        If tieneEgreso = "S" Then
            Return
        End If
        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim camilla As String = controlador.buscarCamillaDau(numForm)

        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.PurchaseOfServiceLaboratoryRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrRayos_Click(sender As Object, e As EventArgs) Handles btnIrRayos.Click
        If (Not CanIUseRequest()) Then
            Return
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim camilla As String = controlador.buscarCamillaDau(numForm)
        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.ImagingRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrBcoSangre_Click(sender As Object, e As EventArgs) Handles btnIrBcoSangre.Click
        If (Not CanIUseRequest()) Then
            Return
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim camilla As String = controlador.buscarCamillaDau(numForm)

        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.BloodBankExamRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrHemocomponente_Click(sender As Object, e As EventArgs) Handles btnIrHemocomponente.Click
        If (Not CanIUseRequest()) Then
            Return
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        Dim diagnostico As String = controlador.buscarDiagnosticoInter(numForm)
        If diagnostico = "" Then
            MessageBox.Show("Paciente No Registra Diagnostico !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim camilla As String = controlador.buscarCamillaDau(numForm)

        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.HemocomponentRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            numForm,
            dau.obtPaciente.obtNumPaciente,
            diagnostico,
            camilla
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnIrReceta_Click(sender As Object, e As EventArgs) Handles btnIrReceta.Click
        If (Not CanIUseRequest()) Then
            Return
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim [next] As New Nucleo.Presentacion.Registro_Atencion.PharmacyRequest(
            controlador,
            controlador.get_Usuario.obtUsuario,
            controlador.get_Usuario.obtContraseña,
            controlador.get_Usuario.obtIpServidor,
            dau.obtPaciente.obtNumPaciente,
            lb_camilla.Text,
            atc_num_estadia
            )
        [next].ShowDialog(Me)
    End Sub

    Private Sub btnPabellon_Click(sender As Object, e As EventArgs) Handles btnPabellon.Click
        If (Not CanIUseRequest()) Then
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim formularioSolPabellon As New FRM_SolPabellon(controlador,
                                                         controlador.get_Usuario.obtUsuario,
                                                         controlador.get_Usuario.obtContraseña,
                                                         controlador.get_Usuario.obtIpServidor,
                                                         numForm,
                                                         dau.obtPaciente.obtNumPaciente)
        CLS_Controlador.Abrir_Formulario(formularioSolPabellon, False)

    End Sub

    Private Sub btnEnferNotGlosa_Click(sender As Object, e As EventArgs) Handles btnEnferNotGlosa.Click
        If tieneEgreso = "S" Then
            Return
        Else
            controlador.guardarEnferNotGlosa(numForm, TAB_EnferNotGlosa2.SelectedValue)
        End If
    End Sub

    Private Sub rbControlSi_Click(sender As Object, e As EventArgs) Handles rbControlSi.Click
        tieneControl = "si"
        pan_control.Enabled = True
    End Sub

    Private Sub rbControlNo_Click(sender As Object, e As EventArgs) Handles rbControlNo.Click
        tieneControl = "no"
        pan_control.Enabled = False
        lblPacPercapita.Visible = False
        lblPacPercapita.Text = ""
        contr_cons.Checked = False
        contr_polic.Checked = False
        contr_otros.Checked = False
    End Sub

    Private Sub contr_cons_Click(sender As Object, e As EventArgs) Handles contr_cons.Click

        Dim options As List(Of String) = controlador.getDiagnosticosCOMGES11
        Dim selector As New DIALOG_OptionSelector("Seleccione el diagnostico de envio a Policlínico", options)
        Dim response As DialogResult = selector.ShowDialog(Me)
        If (response <> DialogResult.OK) Then
            controlLugar = ""
            contr_cons.Checked = False
            contr_cons.Tag = ""
            lblDiagnosticoConsultorio.Visible = False
            lblPacPercapita.Visible = False
            Return
        End If

        lblPacPercapita.Visible = False
        contr_cons.Tag = selector.selectedOption
        lblDiagnosticoConsultorio.Text = selector.selectedOption
        contr_polic.Checked = False
        controlLugar = ""

        Dim namePercapita As String

        controlLugar = "cons"

        namePercapita = controlador.ObtenerPercapitaPaciente(numForm)

        If namePercapita <> "" Then
            lblPacPercapita.Text = namePercapita
            lblPacPercapita.Visible = True
        Else
            'Dim percapita As FRM_Percapita = New FRM_Percapita(RTrim(PAC_NUM.Text), controlador)
            'CLS_Controlador.Abrir_Formulario(percapita, True)
            'lblPacPercapita.Text = percapita.nombrePercapita
            lblPacPercapita.Text = ""
            lblPacPercapita.Visible = False
        End If
    End Sub

    Private Sub contr_polic_Click(sender As Object, e As EventArgs) Handles contr_polic.Click
        controlLugar = "polic"
        lblPacPercapita.Visible = False
    End Sub

    Private Sub contr_otros_Click(sender As Object, e As EventArgs) Handles contr_otros.Click
        controlLugar = "otros"
        lblPacPercapita.Visible = False

    End Sub

    Private Sub chbInicioVentilacion_Click(sender As Object, e As EventArgs) Handles chbInicioVentilacion.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbInicioVentilacion.Checked = False
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            chbInicioVentilacion.Checked = False
            Return
        Else
            tieneVentilacion = "S"
            tipoIndicacion = "10"
            ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", "")
        End If
    End Sub

    Private Sub chbRetiroVentilacion_Click(sender As Object, e As EventArgs) Handles chbRetiroVentilacion.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbRetiroVentilacion.Checked = False
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            chbRetiroVentilacion.Checked = False
            Return
        Else
            If tieneVentilacion = "S" Then
                tipoIndicacion = "11"
                ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", "")
            Else
                MsgBox("Debe haber iniciado ventilacion", vbObjectError)
                chbRetiroVentilacion.Checked = False
                Exit Sub
            End If

        End If
    End Sub

    Private Sub rbHoAcepta_Click(sender As Object, e As EventArgs) Handles rbHoAcepta.Click
        tieneRechazoHo = "S"
    End Sub

    Private Sub rbHoRechazo_Click(sender As Object, e As EventArgs) Handles rbHoRechazo.Click
        tieneRechazoHo = "N"
    End Sub

    Private Sub btnIndicador_Click(sender As Object, e As EventArgs) Handles btnIndicador.Click

        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            Console.WriteLine(numUsuario)

            MsgBox("No tiene código asociado, comunicarse con infórmatica", vbCritical)
            Exit Sub
        End If

        If (Not _acceptedUserProfession.Contains(tipoUser)) Then
            MsgBox("No cuenta con el privilegio de generar esta solicitud", vbCritical)
            Exit Sub
        Else
            Dim indicadoresFrm As FRM_Indicadores = New FRM_Indicadores(controlador, numUsuario, tipoUser)
            CLS_Controlador.Abrir_Formulario(indicadoresFrm, True)
        End If
    End Sub

    Private Sub btnDadorOrgano_Click(sender As Object, e As EventArgs) Handles btnDadorOrgano.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbRetiroVentilacion.Checked = False
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            chbRetiroVentilacion.Checked = False
            Return
        Else
            Dim mensaje As String
            mensaje = controlador.guardarFuturoDonante(PAC_NUM.Text, RPA_FOR_NumerFormu.Text)
            If mensaje = "si" Then
                MessageBox.Show("Información ingresada correctamente.", "Unidad de Procuramiento", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                   MessageBoxDefaultButton.Button1)
            Else
                MessageBox.Show("Paciente ya cuenta con ingreso previo.", "Unidad de Procuramiento", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                   MessageBoxDefaultButton.Button1)
            End If

        End If



    End Sub

    Private Sub dgvHisotorialAnamnesis_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHisotorialAnamnesis.CellContentClick
        If tieneEgreso = "S" Then
            Return
        End If

        If e.ColumnIndex = Me.dgvHisotorialAnamnesis.Columns.Item("check").Index Then
            Dim chkCell As DataGridViewCheckBoxCell = Me.dgvHisotorialAnamnesis.Rows(e.RowIndex).Cells("check")
            chkCell.Value = Not chkCell.Value
            controlador.cambiarEstadoEditable(numForm, dgvHisotorialAnamnesis.CurrentRow.Cells(2).Value, "1", chkCell.Value)
        End If
        If e.ColumnIndex = Me.dgvHisotorialAnamnesis.Columns.Item("dgvHisotorialAnamnesisAnamnesis").Index Then
            If dgvHisotorialAnamnesis.CurrentCellAddress.X >= 0 Then
                Dim mensaje As String = dgvHisotorialAnamnesis.CurrentRow.Cells(7).Value
                MessageBox.Show(mensaje, "Registro Médico, Unidad Emergencia")
            End If


        End If
    End Sub

    Private Sub dgvExamenFisico_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvExamenFisico.CellContentClick
        If e.ColumnIndex = Me.dgvExamenFisico.Columns.Item("checkF").Index Then
            Dim chkCell As DataGridViewCheckBoxCell = Me.dgvExamenFisico.Rows(e.RowIndex).Cells("checkF")
            chkCell.Value = Not chkCell.Value
            controlador.cambiarEstadoEditable(numForm, dgvExamenFisico.CurrentRow.Cells(2).Value, "2", chkCell.Value)
        End If
        If e.ColumnIndex = Me.dgvExamenFisico.Columns.Item("dgvK_EvCorta").Index Then
            If dgvExamenFisico.CurrentCellAddress.X >= 0 Then
                Dim mensaje As String = dgvExamenFisico.CurrentRow.Cells(7).Value
                MessageBox.Show(mensaje, "Registro Evolución Kinesiólogo, Unidad Emergencia")
            End If


        End If
    End Sub

    Private Sub chbInicioCanula_Click(sender As Object, e As EventArgs) Handles chbInicioCanula.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbInicioCanula.Checked = False
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            chbInicioCanula.Checked = False
            Return
        Else
            tieneCanula = "S"
            tipoIndicacion = "12"
            ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", "")
        End If
    End Sub

    Private Sub chbRetiroCanula_Click(sender As Object, e As EventArgs) Handles chbRetiroCanula.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbRetiroCanula.Checked = False
            Exit Sub
        ElseIf tieneEgreso = "S" Then
            chbRetiroCanula.Checked = False
            Return
        Else
            If tieneCanula = "S" Then
                tipoIndicacion = "13"
                ingresarTiemposIndicacion(tipoIndicacion, "checkBoxIndicacion", "")
            Else
                MsgBox("Debe haber iniciado ventilacion", vbObjectError)
                chbRetiroCanula.Checked = False
                Exit Sub
            End If

        End If
    End Sub

    Private Sub btnIPDGes_Click(sender As Object, e As EventArgs)
        generarIPD(dau.obtNumForm, dau.obtPaciente.obtNumPaciente)
    End Sub

    Private Sub cbViaVenosa_Click(sender As Object, e As EventArgs) Handles cbViaVenosa.Click
        Dim codProced As String = "0307011"
        Dim graboBien As String = controlador.valorizarPrestacionProced(numForm, dau.obtModalidad, dau.obtPrevisionCodigo, dau.obtTipoPrevisionCodigo, dau.obtTipoAtencion, dau.obtPaciente.obtNumPaciente,
        codProced, 1, 0, "I", 0)
        If graboBien = "si" Then
            cargaGrillaProcedEnfermeria()
            txt_cantproc.Text = 1
            cbViaVenosa.Enabled = False
            controlador.ingresarTiempoViaVenosa(numForm, dau.obtAtencionUrgencia.obtFechaIngreso)
            actualizarForm()
        End If


    End Sub
    Public Sub actualizarForm()
        numForm = Trim(RPA_FOR_NumerFormu.Text)
        EnterNumerForm()
    End Sub

    Private Sub FRM_RegistroAtencion_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F8 Then
            Dim obj = New FRM_AccesoListaFavorito(controlador, "varfavoritos")
            obj.Show()
        End If

        If e.KeyCode = Keys.F7 Then
            Dim obj = New FRM_AccesoListaFavorito(controlador, "vardiag")
            obj.Show()
        End If

    End Sub



    Private Sub btnAnamIngresarDiagCIE10_Click(sender As Object, e As EventArgs) Handles btnAnamIngresarDiagCIE10.Click
        Dim ingresarCIE10 As FRM_IngresarDiagnosticoCIE10 = New FRM_IngresarDiagnosticoCIE10(controlador, RPA_FOR_NumerFormu.Text)

        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            chbRetiroCanula.Checked = False
            Exit Sub
        End If

        ingresarCIE10.cbDiagCIE10.DataSource = Nothing
        ingresarCIE10.cbDiagCIE10.DataSource = New BindingSource(controlador.obtenerDiagnosticosCIE10, Nothing)
        ingresarCIE10.cbDiagCIE10.DisplayMember = "Value"
        ingresarCIE10.cbDiagCIE10.ValueMember = "Key"
        ingresarCIE10.cbDiagCIE10.SelectedIndex = 0
        Me._diagCIE10 = Me.obtenerDiagnosticoCIE10Ingresado
        If Me._diagCIE10 <> "" Then
            ingresarCIE10.lblDiagnosticoCIE10Ingresado.Text = _diagCIE10
            ingresarCIE10.cbDiagCIE10.Text = Me._diagCIE10
        End If
        ingresarCIE10.Activate()
        ingresarCIE10.BringToFront()
        ingresarCIE10.ShowDialog()

        Me._diagCIE10 = Me.obtenerDiagnosticoCIE10Ingresado

    End Sub

    Private Sub dgvEvolucionEnfermera_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEvolucionEnfermera.CellContentClick
        If tieneEgreso = "S" Then
            Return
        End If

        If e.ColumnIndex = Me.dgvEvolucionEnfermera.Columns.Item("chbDauVisible").Index Then
            Dim chkCell As DataGridViewCheckBoxCell = Me.dgvEvolucionEnfermera.Rows(e.RowIndex).Cells("chbDauVisible")
            chkCell.Value = Not chkCell.Value
            controlador.cambiarEstadoEditableEvolucion(numForm, dgvEvolucionEnfermera.CurrentRow.Cells(2).Value, chkCell.Value, 1)
        End If
        If e.ColumnIndex = Me.dgvEvolucionEnfermera.Columns.Item("dgvAnamnesis").Index Then
            If dgvEvolucionEnfermera.CurrentCellAddress.X >= 0 Then
                Dim mensaje As String = dgvEvolucionEnfermera.CurrentRow.Cells(7).Value
                MessageBox.Show(mensaje, "Registro Enfermería / Matronería , Unidad Emergencia")
            End If


        End If
    End Sub

    Private Function obtenerDiagnosticoCIE10Ingresado() As String
        obtenerDiagnosticoCIE10Ingresado = controlador.obtenerDiagnosticoCIE10Ingresado(RPA_FOR_NumerFormu.Text)
    End Function

    Private Sub contr_cons_CheckedChanged(sender As Object, e As EventArgs) Handles contr_cons.CheckedChanged
        If Not contr_cons.Checked Then
            contr_cons.Tag = ""
        End If
    End Sub

    Private Sub lblPacPercapita_VisibleChanged(sender As Object, e As EventArgs) Handles lblPacPercapita.VisibleChanged
        lblDiagnosticoConsultorio.Visible = lblPacPercapita.Visible
    End Sub

    Private Sub btnAsistente_Click(sender As Object, e As EventArgs) Handles btnAsistente.Click
        If tieneEgreso = "S" Then
            Return
        End If

        Dim estado As String = ""
        If Trim(txt_reg_asistente.Text) <> "" Then
            estado = controlador.grabaRegAsistenteSocial(numForm, Trim(txt_reg_asistente.Text))
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
            End If
        Else
            MsgBox("¡ No puede enviar el campo vacío !", 16, "Grabación")
            Exit Sub
        End If
    End Sub

    Private Sub lb_alergico_Click(sender As Object, e As EventArgs) Handles lb_alergico.Click
        Dim str_alergia As String
        str_alergia = controlador.obtenerAlergia(RPA_FOR_NumerFormu.Text)

        MessageBox.Show(str_alergia, "PACIENTE ALERGICO A:")
    End Sub

    Private Sub btGrabar_Tens_Click(sender As Object, e As EventArgs) Handles btGrabar_Tens.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_evtens.Text = ""
            Return
        End If
        If tieneCama = "N" Then
            MessageBox.Show("Paciente no Registra ingreso a box, no se puede evolucionar", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim Text As String = txt_evtens.Text
        If RTrim(Text) = "" Then
            MsgBox("Campo de datos vacío, debe ingresar detalle de enfermera", vbObjectError)
            Exit Sub
        End If
        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarEvolucionEnfermera(numUsuario, Text, 2)
        Else

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
                Exit Sub
            End If

            If (Not _acceptedUserTens.Contains(tipoUser)) Then
                MsgBox("Sólo los Paramédicos pueden ingresar evolución. ")
                txt_evtens.Text = ""
                Exit Sub
            Else
                guardarEvolucionEnfermera(numUsuario, Text, 2)
            End If

        End If
    End Sub

    Private Sub btEliminar_Tens_Click(sender As Object, e As EventArgs) Handles btEliminar_Tens.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) <> "101" Then
            eliminarHistorialAnamnesis("TENS", "0")
        Else
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                If tipoUser = "0008" Or tipoUser = "0012" Then
                    Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgv_Tens.CurrentRow.Cells(2).Value)
                    controlador.eliminarDeHistorialAnamnesis(dgv_Tens.CurrentRow.Cells(0).Value, dgv_Tens.CurrentRow.Cells(2).Value, numUsuario, log_evento, "TENS", "0")
                    EnterNumerForm()
                    MsgBox("Registro eliminado.")
                Else
                    MsgBox("Sólo Tens pueden eliminar evolución. ", vbCritical)
                    Exit Sub
                End If
            End If

        End If
    End Sub

    Private Sub dgv_Tens_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Tens.CellContentClick
        If tieneEgreso = "S" Then
            Return
        End If

        If e.ColumnIndex = Me.dgv_Tens.Columns.Item("dgvT_check").Index Then
            Dim chkCell As DataGridViewCheckBoxCell = Me.dgv_Tens.Rows(e.RowIndex).Cells("dgvT_check")
            chkCell.Value = Not chkCell.Value
            controlador.cambiarEstadoEditableEvolucion(numForm, dgv_Tens.CurrentRow.Cells(2).Value, chkCell.Value, 2)
        End If
        If e.ColumnIndex = Me.dgv_Tens.Columns.Item("dgvT_EvCorta").Index Then
            If dgv_Tens.CurrentCellAddress.X >= 0 Then
                Dim mensaje As String = dgv_Tens.CurrentRow.Cells(7).Value
                MessageBox.Show(mensaje, "Registro Tens, Unidad Emergencia")
            End If


        End If
    End Sub

    Private Sub btn_patchaOtros_Click(sender As Object, e As EventArgs) Handles btn_patchaOtros.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado de Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_regotrosprof.Text = ""
            Return
        End If

        Dim Text As String = txt_regotrosprof.Text
        If RTrim(Text) = "" Then
            MsgBox("Campo de datos vacío, debe ingresar detalle", vbObjectError)
            Exit Sub
        End If
        If Trim(codigoHospital) <> "101" Then
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            numUsuario = usuario.obtUsuario
            guardarEvolucionEnfermera(numUsuario, Text, 3)
        Else

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            Dim acceptedUser As String = controlador.GetAcceptedUser(tipoUser)

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado de Urgencias, comunicarse con infórmatica")
                Return
            End If

            ' Verificar privilegios del usuario.
            If acceptedUser = "N" Then
                MsgBox("No cuenta con el privilegio para registrar.", MsgBoxStyle.Critical, "Privilegios Insuficientes")
                txt_regotrosprof.Text = String.Empty
                Return
            End If
            guardarEvolucionEnfermera(numUsuario, Text, 3)

        End If
    End Sub
    Private Sub dgv_otrosProf_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_otrosProf.CellContentClick
        If tieneEgreso = "S" Then
            Return
        End If

        If e.ColumnIndex = Me.dgv_otrosProf.Columns.Item("dgvOp_check").Index Then
            Dim chkCell As DataGridViewCheckBoxCell = Me.dgv_otrosProf.Rows(e.RowIndex).Cells("dgvOp_check")
            chkCell.Value = Not chkCell.Value
            controlador.cambiarEstadoEditableEvolucion(numForm, dgv_otrosProf.CurrentRow.Cells(2).Value, chkCell.Value, 2)
        End If
        If e.ColumnIndex = Me.dgv_otrosProf.Columns.Item("dgvOp_EvCorta").Index Then
            If dgv_otrosProf.CurrentCellAddress.X >= 0 Then
                Dim mensaje As String = dgv_otrosProf.CurrentRow.Cells(7).Value
                MessageBox.Show(mensaje, "Registro Profesional, Unidad Emergencia")
            End If


        End If
    End Sub

    Private Sub btn_deleteOtros_Click(sender As Object, e As EventArgs) Handles btn_deleteOtros.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Return
        End If

        If tieneEgreso = "S" Then
            Return
        End If

        If Trim(codigoHospital) <> "101" Then
            eliminarHistorialAnamnesis("OTROS", "0")
        Else

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            buscarCodigo.Activate()
            buscarCodigo.BringToFront()
            buscarCodigo.ShowDialog()

            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("Código invalido")
                Return
            End If

            If (Not _acceptedUserOtrosProfesionales.Contains(tipoUser)) Then
                MsgBox("No cuenta con el privilegio para eliminar registro")
                Return
            Else
                Dim log_evento As String = "Elimina:Se elimina correlativo " + CStr(dgv_otrosProf.CurrentRow.Cells(2).Value)
                controlador.eliminarDeHistorialAnamnesis(dgv_otrosProf.CurrentRow.Cells(0).Value, dgv_otrosProf.CurrentRow.Cells(2).Value, numUsuario, log_evento, "OTROS", "0")
                EnterNumerForm()
                MsgBox("Registro eliminado.")
            End If

        End If
    End Sub

    Private Sub rbGesSi_Click(sender As Object, e As EventArgs) Handles rbGesSi.Click
        If (Not CanIUseRequest()) Then
            rbGesSi.Checked = False
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            rbGesSi.Checked = False
            Return
        End If

        If marcaGes = "S" Then
            mostrarOpcionGes()
        Else
            solicitarCodigo()
        End If
    End Sub

    Private Sub rbGesNo_Click(sender As Object, e As EventArgs) Handles rbGesNo.Click
        If (Not CanIUseRequest()) Then
            rbGesNo.Checked = False
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            rbGesNo.Checked = False
            Return
        End If
        'Dim existe As String = controlador.GetExisteGes(numForm)
        'If existe = "S" Then
        '    MessageBox.Show("Paciente ya registra indicacion Ges!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    rbGesNo.Checked = False
        '    rbGesSi.Checked = True
        '    Return
        'Else
        '    rbGesNo.Checked = True
        '    patologiaGes = "no"
        'End If
        rbGesNo.Checked = True
        patologiaGes = "no"
        controlador.actualizarGesNo(numForm, patologiaGes)
    End Sub
    Private Sub solicitarCodigo()
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("Código invalido")
            rbGesSi.Checked = False
            Return
        End If

        If (Not _acceptedUserEvolucionMedico.Contains(tipoUser)) Then
            MsgBox("No cuenta con el privilegio para indicar paciente GES")
            rbGesSi.Checked = False
            Return
        Else
            mostrarOpcionGes()
        End If
    End Sub
    Private Sub mostrarOpcionGes()
        patologiaGes = "si"
        Dim options As List(Of String) = controlador.getExcluyenteGes
        Dim selector As New DIALOG_OptionSelector("Seleccione Proceso GES", options)
        Dim response As DialogResult = selector.ShowDialog(Me)
        If (response <> DialogResult.OK) Then
            rbGesSi.Checked = False
            Return
        End If
        Dim codges As Integer

        Select Case selector.selectedOption
            Case "CONFIRMACION DIAGNOSTICA"
                codges = 1
            Case "TRATAMIENTO"
                codges = 2
            Case "SEGUIMIENTO"
                codges = 3
            Case "DESCARTE"
                codges = 4
            Case "ETAPIFICACIÓN"
                codges = 5
                'Case "DIAGNOSTICO"
                'codges = 1
                'Case "PATOLOGIA ONCOLOGICA"
                'codges = 9
                'Case "PATOLOGIA NO ONCOLOGICA"
                'codges = 10
            Case Else
                codges = 6
        End Select

        generarGes(dau.obtNumForm, dau.obtPaciente.obtNumPaciente, codges, numUsuario)
    End Sub

    Private Sub rbtLPP_Si_Click(sender As Object, e As EventArgs) Handles rbtLPP_Si.Click
        solicitarCodigoLPP(rbtLPP_Si)
    End Sub

    Private Sub rbtLPP_No_Click(sender As Object, e As EventArgs) Handles rbtLPP_No.Click
        solicitarCodigoLPP(rbtLPP_No)
    End Sub
    Public Sub solicitarCodigoLPP(rb As RadioButton)
        If (Not CanIUseRequest()) Then
            rb.Checked = False
            Return
        End If
        Dim mensaje As String = controlador.validarCategorizacion(numForm)
        If mensaje = "N" Then
            MessageBox.Show("Paciente No Registra Categorización, Valide Antes de Continuar !!!", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            rb.Checked = False
            Return
        End If
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If tipoUser <> "0010" And tipoUser <> "0009" Then
            MsgBox("Sólo enfermeras(os) y matronas(es) pueden registrar LPP")
            rb.Checked = False
            Return

        End If

        If rb.Text = "No" Then
            var_LPP = "N"
        Else
            var_LPP = "S"
        End If

        controlador.actualizarLPP(numForm, var_LPP)

    End Sub

    Private Sub btnBacteriasResistentes_Click(sender As Object, e As EventArgs) Handles btnBacteriasResistentes.Click
        Dim activarBacterias As Integer = controlador.GetItemFromDictionary(59)
        Dim bacteriasResistentes As List(Of CLS_BacteriaResistente) = controlador.getListaBacteriasResistentes(dau.obtPaciente.obtNumPaciente)

        If bacteriasResistentes.Count > 0 And activarBacterias = 1 Then
            'If bacteriasResistentes.Count > 0 Then
            Dim FRM_BacteriasResistentes As New FRM_BacteriasResistentes
            FRM_BacteriasResistentes.cargaInfo(bacteriasResistentes)
            FRM_BacteriasResistentes.Show()
        End If
    End Sub

    Private Sub btnIndicacionesRealizadas_Click(sender As Object, e As EventArgs) Handles btnIndicacionesRealizadas.Click
        cargaGrillaRegistrosTotalPrestacionesRealizadas(RAU_GrillaPrestacionesRealizadas, "2", "A", "I")
    End Sub

    Private Sub btn_reloaded_Click(sender As Object, e As EventArgs) Handles btn_reloaded.Click
        cargaGrillaRegistrosTotalPrestacionesRealizadas(RAU_GrillaPrestacionesRealizadas, "2", "N", "I")
    End Sub
    Protected Friend Sub cargarGrillaTratamientos()
        cargaGrillaRegistros(RAU_GrillaTratamientos, CLS_Registro.tipoRegistro.tratamiento)
        'cargaDatosIndicaciones(RAU_GrillaTratamientos, "I") --ESTABA ESTE POR DEFECTO, DESCOMENTAR SI SE QUIERE DEJAR COMO ESTABA
    End Sub
    Protected Friend Sub cargarGrillaIntervenciones()
        'Se reutiliza el siguiente metodo para cargar las intervenciones que estan en la misma tabla indicaciones de la db'
        'el argumento 'PE ' hace referencia a la pestaña procedimiento enfermeria, que puede tipo E (enfermeria) o T (tecnico paramedico) I (intervencion tratamiento)'
        Dim seleccion As Integer = cbbTipoIntervencion.SelectedIndex
        Dim tipo As String = "PE"
        If (seleccion = 1) Then
            tipo = "E"
        ElseIf (seleccion = 2) Then
            tipo = "T"
        ElseIf (seleccion = 3) Then
            tipo = "I"
        End If
        cargaGrillaRegistrosTotalPrestacionesRealizadas(dgIntervencionesSolicitadas, "1", "N", tipo)
    End Sub

    Private Sub cargarGrillaIntervencionesRealizadas()
        'grilla intervenciones realizadas'
        cargaGrillaRegistrosTotalPrestacionesRealizadas(dgIntervencionesRealizadas, "2", "N", "CE")
    End Sub

    Private Sub cbbTipoIntervencion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbbTipoIntervencion.SelectedIndexChanged
        cargarGrillaIntervenciones()
    End Sub

    Private Sub dgIntervencionesSalicitadas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgIntervencionesSolicitadas.CellContentClick
        GR_CambiarColorFilaSeleccionada(dgIntervencionesSolicitadas)
    End Sub

    Private Sub btnAgregarIntervencion_Click(sender As Object, e As EventArgs) Handles btnAgregarIntervencion.Click
        If tieneEgreso = "S" Then
            Return
        Else
            If (Trim(codigoHospital) = "101") Then
                If (dgIntervencionesSolicitadas.SelectedCells.Count > 0) Then
                    Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
                    CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
                    Dim numeroUsuario As String = buscarCodigo.numCodigo
                    If (numeroUsuario = "" Or numeroUsuario Is Nothing) Then
                        MsgBox("No tiene código asociado, comunicarse con infórmatica")
                        Return
                    Else
                        Dim tieneCredenciales As Boolean = False
                        If (dgIntervencionesSolicitadas.CurrentRow.Cells(1).Value.ToString().Trim() = "ENF") Then
                            If (buscarCodigo.tipoUser = "0010") Then ' ENFERMERA
                                tieneCredenciales = True
                            Else
                                MsgBox("Debe ingresar código asociado a Enfermera", MsgBoxStyle.Information)
                            End If
                        ElseIf (dgIntervencionesSolicitadas.CurrentRow.Cells(1).Value.ToString().Trim() = "TENS") Then
                            If (buscarCodigo.tipoUser = "0012" Or buscarCodigo.tipoUser = "0034") Then
                                tieneCredenciales = True
                            Else
                                MsgBox("Debe ingresar código asociado a TENS", MsgBoxStyle.Information)
                            End If
                        ElseIf (dgIntervencionesSolicitadas.CurrentRow.Cells(1).Value.ToString().Trim() = "IND") Then
                            tieneCredenciales = True
                        Else
                            MsgBox("No es válido el tipo de indicación, favor de conactarse con informática", MsgBoxStyle.Information)
                        End If

                        If (tieneCredenciales) Then
                            AgregarRegistroPrestacionesValidadas(dgIntervencionesSolicitadas, "2", numeroUsuario, "U")
                            controlador.EliminarFilaGrilla(dgIntervencionesSolicitadas) ' ELIMINA FILA DE INTERVENCION REALIZADA
                            cargarGrillaIntervenciones() ' INTERVENCIONES POR REALIZAR
                            cargarGrillaIntervencionesRealizadas() 'INTERVENCIONES REALIZADAS
                        End If

                    End If
                Else
                    MsgBox("Debe seleccionar una indicación", MsgBoxStyle.Information)
                End If
            Else
                Dim usuario As CLS_Usuario = controlador.get_Usuario
                AgregarRegistroPrestacionesValidadas(dgIntervencionesSolicitadas, "2", usuario.obtUsuario, "U")
                controlador.EliminarFilaGrilla(dgIntervencionesSolicitadas)
                cargarGrillaIntervencionesRealizadas()
                cargarGrillaIntervenciones()
            End If
        End If
    End Sub
    ' BUSCAR INTERVENCION
    Private Sub dgIntervencionesRealizadas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgIntervencionesRealizadas.CellContentClick
        GR_CambiarColorFilaSeleccionadaInterv(dgIntervencionesRealizadas)
    End Sub

    Private Sub btnQuitarIntervencion_Click(sender As Object, e As EventArgs) Handles btnQuitarIntervencion.Click
        If (tieneEgreso = "S") Then
            Return
        Else
            AgregarRegistroPrestacionesValidadas(dgIntervencionesRealizadas, "1", "", "D")
            controlador.EliminarFilaGrilla(dgIntervencionesRealizadas)
            cargarGrillaIntervencionesRealizadas()
            cargarGrillaIntervenciones()
        End If
    End Sub

    Private Sub btnIngresoIntervencion_Click(sender As Object, e As EventArgs) Handles btnIngresoIntervencion.Click
        If numForm <> "" Then
            Dim frmElegirInternvencion As FRM_ElegirIntervencion = New FRM_ElegirIntervencion(Me, controlador, numForm)
            CLS_Controlador.Abrir_Formulario(CType(frmElegirInternvencion, Form), CBool(True))
        Else
            MsgBox("Debe seleccionar un paciente", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub btnCargarDgIntervencionRealizadas_Click(sender As Object, e As EventArgs) Handles btnCargarDgIntervencionRealizadas.Click
        cargaGrillaRegistrosTotalPrestacionesRealizadas(dgIntervencionesRealizadas, "2", "N", "CE")
    End Sub

    Private Sub btnTotalRegistroIntervencionesRealizadas_Click(sender As Object, e As EventArgs) Handles btnTotalRegistroIntervencionesRealizadas.Click
        cargaGrillaRegistrosTotalPrestacionesRealizadas(dgIntervencionesRealizadas, "2", "A", "CE")
    End Sub

    Private Sub btnProgramacionIntervencion_Click(sender As Object, e As EventArgs) Handles btnProgramacionIntervencion.Click
        If (numForm) <> "" Then
            If (listaIndicacionesSeleccionados.Count > 0) Then
                Dim indicacionesTienenCodigo As Boolean = True
                For i = 1 To listaIndicacionesSeleccionados.Count
                    If (listaIndicacionesSeleccionados(i - 1).Cells(4).Value <> "") Then
                        If (listaIndicacionesSeleccionados(i - 1).Cells(5).Value <> "") Then
                            MsgBox($"{listaIndicacionesSeleccionados(i - 1).Cells(3).Value.ToString().Trim()} ya fue programado", MsgBoxStyle.Information)
                            indicacionesTienenCodigo = False
                            Exit For
                        End If
                    Else
                        MsgBox($"{listaIndicacionesSeleccionados(i - 1).Cells(3).Value.ToString().Trim()} debe ser validado por médico", MsgBoxStyle.Information)
                        indicacionesTienenCodigo = False
                        Exit For
                    End If
                Next
                If (indicacionesTienenCodigo) Then
                    Dim frm_programacionIntervencion As FRM_ProgramacionIndicacion = New FRM_ProgramacionIndicacion(Me, listaIndicacionesSeleccionados, numForm, controlador)
                    CLS_Controlador.Abrir_Formulario(CType(frm_programacionIntervencion, Form), CBool(True))
                End If
            Else
                MsgBox("Debe seleccionar una indicación/tratamiento", MsgBoxStyle.Information)
            End If
        Else
            MsgBox("Debe seleccionar un paciente", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub RAU_GrillaTratamientos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles RAU_GrillaTratamientos.CellContentClick
        Dim yaExiste As Boolean = False
        Dim indice As String = 0
        If (listaIndicacionesSeleccionados.Count > 0) Then
            For i = 1 To listaIndicacionesSeleccionados.Count
                indice = i - 1
                If listaIndicacionesSeleccionados(indice).Cells(0).Value = RAU_GrillaTratamientos.CurrentRow.Cells(0).Value Then
                    yaExiste = True
                    RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.BackColor = Color.White
                    RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.White
                    Exit For
                End If
            Next
            If yaExiste Then
                listaIndicacionesSeleccionados.RemoveAt(indice)
            Else
                listaIndicacionesSeleccionados.Add(RAU_GrillaTratamientos.CurrentRow)
                RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
                RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
                RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.Black

            End If
        Else
            listaIndicacionesSeleccionados.Add(RAU_GrillaTratamientos.CurrentRow)
            RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.BackColor = Color.Yellow
            RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.SelectionBackColor = Color.Yellow
            RAU_GrillaTratamientos.CurrentRow.DefaultCellStyle.SelectionForeColor = Color.Black

        End If
    End Sub

    Private Sub btnVerIndicacionPacienteSinProgramacion_Click(sender As Object, e As EventArgs) Handles btnVerIndicacionPacienteSinProgramacion.Click
        Dim frmPacientesConIndicacionesSinProgramar As FRM_PacientesConIndicacionesSinProgramar = New FRM_PacientesConIndicacionesSinProgramar(controlador)
        CLS_Controlador.Abrir_Formulario(CType(frmPacientesConIndicacionesSinProgramar, Form), CBool(True))
        'Dim frmPacientesSini
        'Dim frmElegirInternvencion As FRM_ElegirIntervencion = New FRM_ElegirIntervencion(Me, controlador, numForm)
        'CLS_Controlador.Abrir_Formulario(CType(frmElegirInternvencion, Form), CBool(True))
    End Sub


    Private Sub btnAlimentacionPaciente_Click(sender As Object, e As EventArgs) Handles btnAlimentacionPaciente.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        End If
        If tieneEgreso = "S" Then
            MessageBox.Show("Paciente Egresado Urgencias, no se puede seguir evolucionando", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_anamnesisEnf.Text = ""
            Return
        End If
        If tieneCama = "N" Then
            MessageBox.Show("Paciente no Registra ingreso a box, no se puede evolucionar", "Sistema Urgencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If (Not (chbIndHospitalizacion.Checked) And Not (chbIndObs.Checked)) Then
            MsgBox("Debe indicar hospitalización u observacion a paciente antes de iniciar alimentación", MsgBoxStyle.Critical)
            Return
        End If

        If Trim(codigoHospital) Like "101" Then

            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            tipoUser = buscarCodigo.tipoUser

            If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
                MsgBox("No tiene código asociado, comunicarse con infórmatica")
                Exit Sub
            End If

            If (Not _acceptedUserEvolucionEnf.Contains(tipoUser)) Then
                MsgBox("Sólo Matronas y Enfermeras pueden ingresar evolución. ")
                txt_anamnesisEnf.Text = ""
                Exit Sub
            Else
                If Not VerificacionAlimentacion() Then
                    'agregar a la grilla 
                    guardarEvolucionEnfermera(numUsuario, "Indica entrega de Alimentación al paciente", 1)
                    DeschequearAlimentacionDau()
                    dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)

                    'enviar mensaje "[URG_EnviarMensageDietTool]"
                    controlador.EnviarMensajeDietTool(dau.obtPaciente.obtNumPaciente, RPA_FOR_NumerFormu.Text)
                Else
                    MsgBox("Ya se le ha otorgado alimentación al paciente")
                End If
            End If
        End If
    End Sub

    Private Sub DeschequearAlimentacionDau()
        For Each Fila As DataGridViewRow In dgvEvolucionEnfermera.Rows
            If Fila.Cells(7).Value.ToString() = "Indica entrega de Alimentación al paciente" Then
                Dim chkCell As DataGridViewCheckBoxCell = Me.dgvEvolucionEnfermera.Rows(Fila.Index).Cells(8)
                chkCell.Value = Not chkCell.Value
                controlador.cambiarEstadoEditableEvolucion(numForm, dgvEvolucionEnfermera.Rows(Fila.Index).Cells(2).Value, chkCell.Value, 1)
            End If
        Next
    End Sub

    Private Function VerificacionAlimentacion() As Boolean
        For Each Fila As DataGridViewRow In dgvEvolucionEnfermera.Rows
            If Fila.Cells(7).Value.ToString() = "Indica entrega de Alimentación al paciente" Then
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub DesactivarBotonAlimentacion()
        Dim activarAlimentacion As Integer = controlador.GetItemFromDictionary(61)
        If activarAlimentacion = 0 Then
            btnAlimentacionPaciente.Visible = False
            btnAlimentacionPaciente.Enabled = False
        Else
            If tieneEgreso = "S" Then
                btnAlimentacionPaciente.Visible = False
                btnAlimentacionPaciente.Enabled = False
            Else
                btnAlimentacionPaciente.Visible = True
                btnAlimentacionPaciente.Enabled = True
            End If
        End If
    End Sub

    Private Sub BtnDejarCuidadoNoRealizado_Click(sender As Object, e As EventArgs) Handles btnDejarCuidadoNoRealizado.Click
        If (tieneEgreso = "S") Then
            Return
        End If
        If (numForm = "") Then
            MsgBox("Debe seleccionar a paciente", MsgBoxStyle.Information)
            Return
        End If
        setCuidadoNoRealizado(dgIntervencionesSolicitadas)
    End Sub

    Private Sub setCuidadoNoRealizado(lista As DataGridView)
        If (dgIntervencionesSolicitadas.Rows.Count > 0) Then
            If (lista.CurrentRow.Cells(0).Value.ToString().Trim() <> "") Then
                If (dgIntervencionesSolicitadas.CurrentRow.Cells(1).Value.ToString().Trim() = "IND") Then
                    MsgBox("No se puede dejar en NO REALIZADO la Indicación/Tratamiento", MsgBoxStyle.Information)
                Else
                    Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
                    CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
                    Dim numeroUsuario As String = buscarCodigo.numCodigo
                    If (numeroUsuario = "" Or numeroUsuario Is Nothing) Then
                        MsgBox("No tiene código asociado, comunicarse con infórmatica", MsgBoxStyle.Exclamation)
                        Return
                    Else
                        If (buscarCodigo.tipoUser = "0010") Then
                            Dim correlativo As String = lista.CurrentRow.Cells(0).Value.ToString().Trim()
                            controlador.SetCuidadoNoRealizado(numForm, correlativo, numeroUsuario)
                        Else
                            MsgBox("Debe ingresar código con privilegios de enfermería", MsgBoxStyle.Information)
                        End If
                    End If
                End If
            Else
                MsgBox("No hay cuidados seleccionados", MsgBoxStyle.Information)
            End If
        Else
            MsgBox("No hay cuidado de enfermería solicitados", MsgBoxStyle.Information)
        End If
        cargarGrillaIntervenciones()
        cargarGrillaIntervencionesRealizadas()
    End Sub

    Private Function DesactivarBotonLPP() As Integer
        Dim activarBotonLPP As Integer = controlador.GetItemFromDictionary(62)
        If activarBotonLPP = 0 Then
            BotonLPP.Visible = False
            BotonLPP.Enabled = False
            GroupBox41.Visible = False
            Return 1
        Else
            GroupBox41.Visible = True
            BotonLPP.Visible = True
            BotonLPP.Enabled = True
            Return 0
        End If

    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BotonLPP.Click
        Dim activado = DesactivarBotonLPP()
        'verifica que el boton este activado por base de datos
        If activado = 1 Then
            Return
        End If

        Dim passwordForm As New PasswordForm()
        If passwordForm.ShowDialog() = DialogResult.OK Then
            Dim contrasenia = passwordForm.GetPassword()
            Dim usuario = passwordForm.GetUser()
            Dim numeroPaciente = dau.obtPaciente.obtNumPaciente
            Dim numeroDau = dau.obtNumForm

            'verificamos si la persona es enfermeras(os) y matronas(es)
            Dim tipoUsuario = controlador.getCodigoTipoUsuario(usuario)
            If Not (tipoUsuario = "0010" Or tipoUsuario = "0009") Then
                MsgBox("Sólo enfermeras(os) y matronas(es) pueden registrar LPP")
                Return
            End If

            Try
                Dim urlServidor = controlador.GetItemFromDictionary(63)
                Dim formSistemaEmbebidoRegistrosEnfermeria = New CLS_FormSistemaWebEmbebidoRegistrosEnfermeria(usuario, contrasenia, numeroPaciente, numeroDau, urlServidor)
                formSistemaEmbebidoRegistrosEnfermeria.ShowDialog()
            Catch ex As Exception
                MsgBox("No se pudo conectar al sistema")
            End Try
        Else
            Return
        End If
    End Sub

End Class
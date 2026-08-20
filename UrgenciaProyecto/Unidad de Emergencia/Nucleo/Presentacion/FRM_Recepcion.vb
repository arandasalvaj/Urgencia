Imports System.IO
Public Class FRM_Recepcion
    Public WithEvents msg As Comunicacion.CMensaje 'Esto en los dos ejecutables
    Private numPaciente As Integer
    Private numForm As String
    Private generaDau As String
    Private consultaGraba As Integer
    Private salaEspera As String

    Private controlador As CLS_Controlador
    Private paciente As CLS_Paciente
    Private codigoHospital As String
    Private ruta_ejecutable As String
    Private miApli As CLS_Api
    Private edificio As String
    Private PacDiscapacidad As String = ""
    Private sexoPaciente As String = ""
    Private cargaFonasa As String = ""
    Private clasificacionConsulta As String = ""
    Private existeConexion As Boolean
    Private existeArchivo As String
    Private pacienteCI As CLS_Carnet
    Private ftpArchivos As CLS_Ftp = Nothing
    Sub New(_controlador As CLS_Controlador, _edificio As String)

        InitializeComponent()
        controlador = _controlador
        edificio = _edificio

        '----------------------------------------------------------
        ' codigo de prueba para verificar el registro del paciente
        Try
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            'Dim miApli As CLS_Api = New CLS_Api("URG", usuario)
            miApli = New CLS_Api("URG", usuario)

        Catch ex As Exception

        End Try
        '---------------------------------------------------------
    End Sub

    Private Sub FRM_Recepcion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        msg = New Comunicacion.CMensaje
        PAC_PAC_Rut.Select()
        generaDau = "1" 'controlador.readini()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.discapacidad, Nothing, cbDiscapacidad)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.estadoCancelacion, Nothing, TAB_EstadCanceGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoAtencionAdmision, Nothing, TAB_TipoUrgenciaGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.busquedamotivoConsulta, Nothing, TAB_MotConGlosa)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.transporte, Nothing, TAB_Text)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.procedencia, Nothing, SER_PRO_Descripcio)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.formaPago, Nothing, TAB_FormaPagoGlosa)
        'btnSubirPDF.Visible = False

        txt_admisor_conectado.Text = controlador.BuscarUsuario(Trim(controlador.get_Usuario.obtUsuario))

        If edificio = "3" Then
            lblLugarAtencion.Text = "ATENCION NO RESPIRATORIA"
        ElseIf edificio = "2" Then
            lblLugarAtencion.Text = "ATENCION RESPIRATORIA"
        End If
        'fechaSolic = CLS_Fachada.Instancia.VBG_SC_VB_URG_TraeFecha_Exec()

        BuscarHospital()
        BuscarRutaIndicePaciente()
        existeConexionFonasa()
        Inicializar()
    End Sub
    Private Sub BuscarRutaIndicePaciente()
        ruta_ejecutable = controlador.ObtrutaIndPac()
    End Sub
    Private Sub existeConexionFonasa()
        existeConexion = controlador.buscarConexionFonasa()
    End Sub
    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub

    Public Sub mnu_lim_click()
        LimpiarDAU()
        Inicializar()
    End Sub

    Public Sub LimpiarDAU()
        generaDau = "1"

        SER_DER_Descripcio.SelectedIndex = -1
        CbACC_ClaseAccGlosa.SelectedIndex = -1
        TAB_MotConGlosa.SelectedIndex = -1
        TAB_MotUbicacion.SelectedIndex = -1
        TAB_FormaPagoGlosa.SelectedIndex = -1
        TAB_TipoPrevGlosa.SelectedIndex = -1
        cbDiscapacidad.SelectedIndex = -1
        SER_PRO_Descripcio.SelectedIndex = -1
        PAC_PAC_Rut.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""
        PAC_PAC_ApellMater.Text = ""
        TAB_FormaPagoGlosa1.Text = ""
        TAB_TipoPrevGlosa1.Text = ""
        paciente_icono.Image = Nothing
        Saldo.Text = ""
        Institucional.Checked = False
        libre_eleccion.Checked = False
        RPA_FDA_EnferText.Text = ""
        RPA_FDA_NombAcomp.Text = ""
        RPA_FDA_RutAcomp.Text = ""
        RPA_FDA_TelAcomp.Text = ""
        PacDiscapacidad = ""
        cargaFonasa = ""
        clasificacionConsulta = ""
        TAB_TipoPrevGlosa.Visible = False
        TAB_TipoPrevGlosa1.Visible = False
        Llb_Benef.Visible = False
        Llb_Benef2.Visible = False
        Cmd_Imprimir.Enabled = False
        CmdPreImpreso2.Enabled = False
        btnSubirPDF.Enabled = False
        Med_Tra.Text = ""
        ChkAtencionDirecta.Checked = False
        Chck_SinRut.Checked = False
        Chck_FolioManual.Checked = False
        rbSala.Checked = False
        rbContainer.Checked = False
        sexoPaciente = ""

    End Sub

    Public Sub Inicializar()
        numPaciente = 0
        Dim fechaSolic As String = controlador.VBG_SC_VB_URG_TraeFecha_Exec()

        Cmd_VerDetalle.Enabled = False
        TAB_EstadCanceGlosa.Text = "Cancelado"
        TAB_TipoUrgenciaGlosa.Text = "Adulto"

        ' TAB_Text.Text = ""
        TAB_Text.SelectedIndex = -1
        Group_Acc.Visible = False
        OpcEnfer.Checked = True
        ClickOpcionEnfer()
        Cmd_Accidente.Image = My.Resources.FirstAidKit
        SER_PRO_Descripcio.Text = ""
        RPA_FOR_FechaSolic.Text = RTrim(fechaSolic)
        RPA_FDA_NumerAmbu.Text = ""
        RPA_FOR_NumerFormu.Text = ""
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_ApellPater.Text = ""
        RPA_FDA_NumerAmbu.Visible = False
        Lbl_NroAmbu.Visible = False
        Cmd_Accidente.Enabled = False
        Cmd_Imprimir.Enabled = False
        CmdPreImpreso2.Enabled = False
        CmdBuscaFoliosPorPaciente.Enabled = True
        Cmd_Paciente.Enabled = True
        Cmd_Grabar.Enabled = True
        'mnu_imp.Enabled = False
        mnu_ver.Enabled = False
        mnu_danu.Visible = False
        mnu_anu.Visible = False
        mnu_grb.Enabled = True
        mnu_busca.Enabled = True
        mnu_ver.Visible = False
        Frame_MotivoAtencion.Visible = True
        GrupoAccion.Enabled = True
        'foto.Image = My.Resources.foto_pac
    End Sub


    Private Sub PAC_PAC_Rut_GotFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_Rut.GotFocus
        PAC_PAC_Rut.BackColor = Color.Yellow
    End Sub

    Private Sub PAC_PAC_Rut_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_Rut.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            numPaciente = 0
            Dim rut As String
            PAC_PAC_Rut.Text = controlador.agregaCeros(PAC_PAC_Rut.Text)


            If LTrim(PAC_PAC_Rut.Text) <> "" Then
                rut = UCase(PAC_PAC_Rut.Text)
                If generaDau = 1 Then Call mnu_lim_click()
                PAC_PAC_Rut.Text = rut

                If controlador.verificarRut(rut) Then
                    Try

                        '-----------------------------------
                        '-- AGREGADO PARA VERIFICAR PACIENTE POR API MINSAL
                        Try
                            Dim Cadena As String = rut
                            Dim ArrCadena As String() = Cadena.Split("-")
                            miApli.BasicoPorRut(ArrCadena(0), ArrCadena(1))
                            'miApli.BasicoPorRut("15159954", "0")
                        Catch ex As Exception

                        End Try
                        '-----------------------------------
                        paciente = controlador.buscaPacientePorRut(rut)

                        If paciente Is Nothing Then
                            rut = controlador.completaRut(rut)
                            paciente = controlador.buscaPacientePorRut(rut)
                        End If
                        despliegaDatosPaciente()
                    Catch ex As Exception
                        Dim respuesta As DialogResult = MessageBox.Show("No existe Paciente con el Rut ingresado...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
                        If respuesta = Windows.Forms.DialogResult.OK Then
                            PAC_PAC_Rut.Text = ""
                            Exit Sub
                        End If
                    End Try
                Else
                    MsgBox("Rut Incorrecto", vbInformation + vbOKOnly, "Sistema de Urgencia")
                    PAC_PAC_Rut.Select()
                End If

            End If

        Else
            If InStr(1, "0123456789-kK" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If


        
    End Sub

    Private Sub despliegaDatosPaciente()
        Dim tipoDiscapacidad As String

        tipoDiscapacidad = controlador.buscarTipoDiscapacidad(paciente.obtNumPaciente)

        numPaciente = paciente.obtNumPaciente

        existeArchivo = controlador.existeArchivoCI(paciente.obtNumPaciente)

        PAC_PAC_Rut.Text = paciente.obtRut
        If PAC_PAC_Rut.Text = "00000000-0" Then
            Chck_SinRut.Checked = True
        Else
            Chck_SinRut.Checked = False
        End If
        'If cargaFonasa = "" Then
        '    Fonasa_Click(Nothing, Nothing)
        'End If
        PAC_PAC_ApellPater.Text = paciente.obtApPaterno
        PAC_PAC_ApellMater.Text = paciente.obtApMaterno
        PAC_PAC_Nombre.Text = paciente.obtNombre
        PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
        PAC_Unidad.Text = paciente.obtUnidadEdad
        PAC_Edad.Text = paciente.obtEdad

        sexoPaciente = paciente.obtSexo
        If paciente.obtEdad <= 14 Then
            TAB_TipoUrgenciaGlosa.Text = "Pediatrico"
        End If
        If paciente.obtEdad >= 15 And paciente.obtEdad <= 19 Then
            TAB_TipoUrgenciaGlosa.Text = "Adolescente"
        End If
        If paciente.obtEdad >= 20 Then
            TAB_TipoUrgenciaGlosa.Text = "Adulto"
        End If
        If (paciente.obtEdad >= 65 And paciente.obtSexo = "M") Or (paciente.obtEdad >= 60 And paciente.obtSexo = "F") Then
            TAB_TipoUrgenciaGlosa.Text = "Adulto Mayor"
        End If
        If paciente.obtSexo = "M" Then
            paciente_icono.Image = My.Resources.PatientMale
        Else
            paciente_icono.Image = My.Resources.PatientFemale
        End If
        If Trim(tipoDiscapacidad) <> "" Then
            cbDiscapacidad.SelectedValue = RTrim(tipoDiscapacidad)
        End If

        ' Call cargaFoto()
        Call cargarPrevisionPaciente()

    End Sub

    'Private Sub cargaFoto()
    '    Try
    '        Dim bytBLOBData() As Byte = controlador.cargarFotografia(paciente.obtNumPaciente)
    '        If bytBLOBData IsNot DBNull.Value Then
    '            Dim stmBLOBData As New IO.MemoryStream(bytBLOBData)
    '            foto.Image = System.Drawing.Image.FromStream(stmBLOBData)
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub cargarPrevisionPaciente()
        TAB_FormaPagoGlosa1.Text = paciente.obtPrevision 'Isapre,Fonasa, Convenio o Particul

        TAB_FormaPagoGlosa.SelectedValue = paciente.obtPrevisionCodigo

        Llb_Benef.Visible = True
        Llb_Benef2.Visible = True
        TAB_TipoPrevGlosa1.Visible = True
        TAB_TipoPrevGlosa.Visible = True
        libre_eleccion.Checked = True
        If RTrim(paciente.obtPrevisionCodigo) = "F" Then
            Institucional.Checked = True
        Else
            libre_eleccion.Checked = True
        End If
        TAB_TipoPrevGlosa1.Text = paciente.obtTipoPrevision 'A,B,C y D
        TAB_TipoPrevGlosa.SelectedValue = paciente.obtTipoPrevisionCodigo   'A,B,C y D
    End Sub

    'Private Sub PAC_PAC_Rut_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PAC_PAC_Rut.LostFocus
    '    PAC_PAC_Rut.BackColor = Color.LightSteelBlue
    'End Sub

    Private Sub PAC_CAR_NumerFicha_GotFocus(sender As Object, e As System.EventArgs) Handles PAC_CAR_NumerFicha.GotFocus
        PAC_CAR_NumerFicha.BackColor = Color.Yellow
    End Sub

    Private Sub PAC_CAR_NumerFicha_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_CAR_NumerFicha.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            Dim nFicha As Integer = Val(PAC_CAR_NumerFicha.Text)
            If generaDau = 1 Then Call mnu_lim_click()
            PAC_CAR_NumerFicha.Text = nFicha

            If LTrim(PAC_CAR_NumerFicha.Text) <> "" Then
                paciente = controlador.buscaPacientePorNumFicha(nFicha)
                numPaciente = paciente.obtNumPaciente
                If numPaciente <> 0 Then
                    despliegaDatosPaciente()
                End If
            End If

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If


      
    End Sub

    Private Sub PAC_CAR_NumerFicha_LostFocus(sender As Object, e As System.EventArgs) Handles PAC_CAR_NumerFicha.LostFocus
        PAC_CAR_NumerFicha.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub PAC_PAC_Nombre_GotFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_Nombre.GotFocus
        PAC_PAC_Nombre.BackColor = Color.Yellow
    End Sub

    Private Sub PAC_PAC_Nombre_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_Nombre.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            numPaciente = 0
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub PAC_PAC_Nombre_LostFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_Nombre.LostFocus
        PAC_PAC_Nombre.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub PAC_PAC_ApellPater_GotFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_ApellPater.GotFocus
        PAC_PAC_ApellPater.BackColor = Color.Yellow
    End Sub

    Private Sub PAC_PAC_ApellPater_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_ApellPater.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            numPaciente = 0
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub PAC_PAC_ApellPater_LostFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_ApellPater.LostFocus
        PAC_PAC_ApellPater.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub PAC_PAC_ApellMater_GotFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_ApellMater.GotFocus
        PAC_PAC_ApellMater.BackColor = Color.Yellow
    End Sub

    Private Sub PAC_PAC_ApellMater_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles PAC_PAC_ApellMater.KeyPress
        If e.KeyChar = Convert.ToChar(Keys.Return) Then
            numPaciente = 0
            Call Cmd_Paciente_Click(e, e)
        End If
    End Sub

    Private Sub PAC_PAC_ApellMater_LostFocus(sender As Object, e As System.EventArgs) Handles PAC_PAC_ApellMater.LostFocus
        PAC_PAC_ApellMater.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub TAB_MotConGlosa_GotFocus(sender As Object, e As System.EventArgs) Handles TAB_MotConGlosa.GotFocus
        TAB_MotConGlosa.BackColor = Color.Yellow
    End Sub

    Private Sub TAB_MotConGlosa_LostFocus(sender As Object, e As System.EventArgs) Handles TAB_MotConGlosa.LostFocus
        TAB_MotConGlosa.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub RPA_FOR_NumerFormu_GotFocus(sender As Object, e As System.EventArgs) Handles RPA_FOR_NumerFormu.GotFocus
        RPA_FOR_NumerFormu.BackColor = Color.Yellow
    End Sub

    Private Sub RPA_FOR_NumerFormu_LostFocus(sender As Object, e As System.EventArgs) Handles RPA_FOR_NumerFormu.LostFocus
        RPA_FOR_NumerFormu.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        Call mnu_lim_Click()
        PAC_PAC_Rut.Select()
    End Sub

    Private Sub NuevoToolStripButton_Click(sender As System.Object, e As System.EventArgs) Handles mnu_lim.Click
        Call mnu_lim_Click()
    End Sub

    Private Sub msg_ComunicacionChange() Handles msg.ComunicacionChange
        If Not numPaciente = msg.Comunicacion Then
            numPaciente = msg.Comunicacion
        End If
    End Sub

    Private Sub mnu_salir_Click(sender As System.Object, e As System.EventArgs) Handles mnu_salir.Click
        controlador.Cerrar_Formulario(Me)
    End Sub

    Private Sub mnu_grb_Click(sender As System.Object, e As System.EventArgs) Handles mnu_grb.Click
        Call Cmd_Grabar_Click(e, e)
    End Sub

    Private Sub Cmd_Paciente_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Paciente.Click
        Dim cargando As FRM_Cargando = New FRM_Cargando
        cargando.Show()
        ToolStrip1.Enabled = False
        Grupo_Recepcion.Enabled = False
        Dim programa As String
        Cmd_Paciente.Enabled = False

        PAC_PAC_Rut.Select()
        'msg = New Comunicacion.CMensaje
        programa = ruta_ejecutable

        Dim objProcess As System.Diagnostics.Process = New System.Diagnostics.Process()
        Dim output As String = 0
        Try
            objProcess.StartInfo.FileName = programa
            Dim usuario As CLS_Usuario = controlador.get_Usuario
            objProcess.StartInfo.Arguments = " " & usuario.obtUsuario & "#" & usuario.obtContraseña & "#" & usuario.obtServidor & "#" & UCase(Trim(PAC_PAC_Nombre.Text)) &
                "#" & UCase(Trim(PAC_PAC_ApellPater.Text)) & "#" & UCase(Trim(PAC_PAC_ApellMater.Text)) & "#" & Str(numPaciente) & "#"
            objProcess.StartInfo.RedirectStandardInput = True
            objProcess.StartInfo.UseShellExecute = False
            objProcess.StartInfo.CreateNoWindow = True
            'MsgBox(objProcess.StartInfo.FileName)
            objProcess.Start()
            objProcess.WaitForExit()
            objProcess.Close()

        Catch
            MessageBox.Show("Could not start process ", "Error")
        End Try

        paciente = controlador.buscaPacientePorNumPac(numPaciente)
        'cargaFonasa = "S"
        despliegaDatosPaciente()

        cargando.Dispose()
        ToolStrip1.Enabled = True
        Grupo_Recepcion.Enabled = True
        Cmd_Paciente.Enabled = True
    End Sub

    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress

        If e.KeyChar = ChrW(Keys.Enter) Then
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            NumerFormu_Enter()

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub CmdBuscaFoliosPorPaciente_Click(sender As System.Object, e As System.EventArgs) Handles CmdBuscaFoliosPorPaciente.Click
        'If numPaciente = 0 Then
        'Call mnu_lim_click()
        'Else
        'dau.obtPaciente.obtRut = PAC_PAC_Rut.Text
        'dau.obtPaciente.obtNombre = PAC_PAC_Nombre.Text
        'dau.obtPaciente.obtApPaterno = PAC_PAC_ApellPater.Text
        'dau.obtPaciente.obtApMaterno = PAC_PAC_ApellMater.Text
        'dau.obtPaciente.obtNFicha = PAC_CAR_NumerFicha.Text
        'End If
        Dim buscaFoliosPaciente As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(numPaciente, controlador)
        CLS_Controlador.Abrir_Formulario(buscaFoliosPaciente, True)
        If buscaFoliosPaciente.numForm <> "" Then
            numForm = buscaFoliosPaciente.numForm
            consultaGraba = 1
            Call NumerFormu_Enter()
        End If
    End Sub


    Private Sub Cmd_VerDetalle_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_VerDetalle.Click
        Dim detalle As FRM_DetalleFormulario = New FRM_DetalleFormulario(numForm, controlador)
        CLS_Controlador.Abrir_Formulario(detalle, True)
    End Sub

    Private Sub Cmd_Accidente_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Accidente.Click
        If numForm = "" Then
            MsgBox("Debe Grabar DAU...")
            Exit Sub
        End If
        If RTrim(controlador.getDau.obtClaseAccCodigo) = "03" Then
            Dim accEsco As FRM_AccEsco = New FRM_AccEsco(numPaciente, numForm, controlador) ' ACCIDENTE ESCOLAR
            CLS_Controlador.Abrir_Formulario(accEsco, True)
        End If
        If RTrim(controlador.getDau.obtClaseAccCodigo) = "01" Then
            Dim accTran As FRM_AccTran = New FRM_AccTran(numPaciente, numForm, controlador) ' ACCIDENTE TRANSITO
            CLS_Controlador.Abrir_Formulario(accTran, True)
        End If
        If RTrim(controlador.getDau.obtClaseAccCodigo) = "02" Then
            Dim accTrab As FRM_AccTrab = New FRM_AccTrab(numPaciente, numForm, controlador, RPA_FDA_EnferText.Text) ' ACCIDENTE TRABAJO
            CLS_Controlador.Abrir_Formulario(accTrab, True)
        End If
        If RTrim(controlador.getDau.obtClaseAccCodigo) = "08" Then
            Dim accHog As FRM_AccHog = New FRM_AccHog(numPaciente, numForm, controlador) ' ACCIDENTE HOGAR
            CLS_Controlador.Abrir_Formulario(accHog, True)
        End If
    End Sub

    Private Sub mnu_anu_Click(sender As System.Object, e As System.EventArgs) Handles mnu_anu.Click
        If lblCategorizacion.Text = "" Then
            Dim estadoformulario As String = "01"
            Dim camilla As String = lblcamilla.Text
            Dim anulardau As FRM_AnularRecepcion = New FRM_AnularRecepcion(camilla, estadoformulario, numForm, paciente.obtNombreCompleto, controlador, "recepcion")
            CLS_Controlador.Abrir_Formulario(anulardau, True)
            Call mnu_lim_click()
            If numForm <> "" Then
                RPA_FOR_NumerFormu.Text = numForm
                consultaGraba = 1
                Call NumerFormu_Enter()
            End If
            Grupo_Recepcion.Enabled = True
            ToolStrip1.Enabled = True
        Else
            MsgBox("Paciente ha sido Categorizado, no se puede anular.", vbInformation + vbOKOnly, "Sistema de Urgencia")
            Exit Sub

        End If

    End Sub

    Private Sub mnu_danu_Click(sender As System.Object, e As System.EventArgs) Handles mnu_danu.Click
        'Dim camilla As String = lblcamilla.Text
        'Dim estadoFormulario As String = "02"
        'Dim anularDAU As FRM_AnularRecepcion = New FRM_AnularRecepcion(camilla, estadoFormulario, numForm, paciente.obtNombreCompleto, controlador, "recepcion")
        'CLS_Controlador.Abrir_Formulario(anularDAU, True)
        'Call mnu_lim_click()
        'If numForm <> "" Then
        '    RPA_FOR_NumerFormu.Text = numForm
        '    consultaGraba = 1
        '    Call NumerFormu_Enter()
        'End If
        'Grupo_Recepcion.Enabled = True
        'ToolStrip1.Enabled = True
    End Sub

    Private Sub mnu_ver_Click(sender As System.Object, e As System.EventArgs) Handles mnu_ver.Click
        Dim verEstadosDAU As FRM_EstadosDAU = New FRM_EstadosDAU(numForm, controlador)
        CLS_Controlador.Abrir_Formulario(verEstadosDAU, True)
    End Sub

    Private Sub mnu_busca_Click(sender As System.Object, e As System.EventArgs) Handles mnu_busca.Click
        Call CmdBuscaFoliosPorPaciente_Click(e, e)
    End Sub

    'EVENTOS SELECTED INDEX CHANGED
    Private Sub TAB_FormaPagoGlosa_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_FormaPagoGlosa.SelectedIndexChanged
        Try
            If TAB_FormaPagoGlosa.SelectedValue <> "F" Then
                Dim param As List(Of String) = New List(Of String)
                param.Add(TAB_FormaPagoGlosa.SelectedValue)
                controlador.LlenarCombo(CLS_Combo.tipoCombo.institucional, param, TAB_TipoPrevGlosa)
            Else
                controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoBeneficio, Nothing, TAB_TipoPrevGlosa)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TAB_Text_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_Text.SelectedIndexChanged
        Try
            RPA_FDA_NumerAmbu.Text = ""
            If Trim(TAB_Text.SelectedValue) = "11" Then
                RPA_FDA_NumerAmbu.Visible = True
                Lbl_NroAmbu.Visible = True
            Else
                If Trim(TAB_Text.SelectedValue) = "02" Or Trim(TAB_Text.SelectedValue) = "24" Or Trim(TAB_Text.SelectedValue) = "25" Then
                    RPA_FDA_NumerAmbu.Visible = True
                    Lbl_NroAmbu.Visible = True
                    lblQTC.Visible = True
                    txtQTC.Text = ""
                    txtQTC.Visible = True
                Else
                    RPA_FDA_NumerAmbu.Visible = False
                    Lbl_NroAmbu.Visible = False
                    txtQTC.Visible = False
                    lblQTC.Visible = False
                End If

            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub SER_PRO_Descripcio_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles SER_PRO_Descripcio.SelectedIndexChanged
        SER_DER_Descripcio.DataSource = Nothing
        Try
            Dim param As List(Of String) = New List(Of String)
            param.Add(SER_PRO_Descripcio.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.derivador, param, SER_DER_Descripcio)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub TAB_MotConGlosa_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles TAB_MotConGlosa.SelectedIndexChanged
        TAB_MotUbicacion.DataSource = Nothing
        Try
            'Dim param As List(Of String) = New List(Of String)
            'param.Add(TAB_MotConGlosa.SelectedValue)
            'controlador.LlenarCombo(CLS_Combo.tipoCombo.motivoUbicacion, param, TAB_MotUbicacion)
            If TAB_MotConGlosa.SelectedValue = 11 Then
                TAB_MotUbicacion.Visible = True
                controlador.LlenarCombo(CLS_Combo.tipoCombo.clasificacionConsulta, Nothing, TAB_MotUbicacion)
            Else
                TAB_MotUbicacion.Visible = False
            End If
        Catch ex As Exception
        End Try
    End Sub

    'METODOS

    Private Sub Cmd_Grabar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Grabar.Click

        Dim usuario As CLS_Usuario
        Dim tienePermisoDau As String

        usuario = controlador.get_Usuario

        tienePermisoDau = controlador.getTienePermisoDau(usuario.obtUsuario)

        If tienePermisoDau = "N" Then
            MsgBox("¡No tiene Privilegios Para Generar Atencion de Urgencia!", 16, "Grabación del DAU")
            Exit Sub
        ElseIf usuario.obtPrivilegio = "04" Then
            MsgBox("¡No tiene Privilegios Para Generar Atencion de Urgencia!", 16, "Grabación del DAU")
            Exit Sub
        Else
            generarNumeroDau()
        End If

    End Sub
    Public Sub generarNumeroDau()
        Dim modalidad As String
        Dim motivConsu As Integer
        Dim pacSinRut As String
        Dim tipoAtencionCodigo As String = "A"
        Dim codigoLug As String
        Dim codigoDetalle As String

        If Chck_SinRut.Checked Then
            pacSinRut = "SI"
        Else
            pacSinRut = "NO"
        End If

        If Trim(sexoPaciente) = "" Then
            MsgBox("Debe Indicar Sexo del paciente, favor de actualizar en Índice de Pacientes", 16, "Grabación del DAU")
            Exit Sub
        End If

        If SER_PRO_Descripcio.Text = "" Then
            MsgBox("Debe Indicar Procedencia", 16, "Grabación del DAU")
            Exit Sub
        Else
            If SER_DER_Descripcio.Text = "" Then
                MsgBox("Debe Indicar Derivador", 16, "Grabación del DAU")
                Exit Sub
            End If
        End If

        If TAB_FormaPagoGlosa.Text = "F" And TAB_TipoPrevGlosa.Text = "" Then
            MsgBox("Debe Indicar Tramo", 16, "Grabación del DAU")
            Exit Sub
        End If
        If PacDiscapacidad = "" Then
            MsgBox("Debe Indicar Tipo de Discapacidad", 16, "Grabación del DAU")
            Exit Sub
        End If

        If numPaciente = 0 Then
            MsgBox("¡Debe Ingresar Paciente!", 16, "Grabación del DAU")
            Exit Sub
        End If

        'If (Trim(TAB_EstadCanceGlosa.Text) = "") Then
        '    MsgBox("¡Debe Ingresar Estado de Cancelación!", 16, "Grabación del DAU")
        '    Exit Sub
        'End If
        If PAC_PAC_Rut.Text = "" Or PAC_PAC_Rut.Text = "00000000-0" Or PAC_PAC_Rut.Text = "1-9" Or PAC_PAC_Rut.Text = "00000000-1" Then
            'If GBL_Valida_Rut = "S" Then
            If pacSinRut <> "SI" Then
                MsgBox("¡Debe Ingresar el Rut valido del Paciente!", 16, "Grabación del DAU")
                Exit Sub
            End If
            'End If
        End If
        If (Trim(TAB_FormaPagoGlosa.Text) = "") Then
            MsgBox("¡Debe Ingresar Forma de Pago!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If (Trim(TAB_TipoUrgenciaGlosa.Text) = "") Then
            MsgBox("¡Debe Ingresar Tipo de Atención!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If (Trim(TAB_TipoUrgenciaGlosa.SelectedValue) = "04" And sexoPaciente <> "F") Then
            MsgBox("¡Para atencion maternal, sólo pacientes femeninos!", 16, "Grabación del DAU")
            Exit Sub
        End If

        Dim edadPac As Integer = CInt(RTrim(PAC_Edad.Text))

        If (Trim(TAB_TipoUrgenciaGlosa.SelectedValue) = "02" And edadPac > 17) Then
            MsgBox("¡Para atencion pediatrica, sólo pacientes menores de 17 años!", 16, "Grabación del DAU")
            Exit Sub
        End If
        If (Trim(TAB_TipoUrgenciaGlosa.SelectedValue) = "01" And edadPac < 18) Then
            MsgBox("¡Para atencion adulto, sólo pacientes mayor ó igual a  18 años!", 16, "Grabación del DAU")
            Exit Sub
        End If

        If OpcAccid.Checked Then
            motivConsu = 0
            If (Trim(CbACC_ClaseAccGlosa.Text) = "") Then
                MsgBox("¡Debe Ingresar Clase de Accidente!", 16, "Grabación del DAU")
                Exit Sub
            End If
            Cmd_Accidente.Enabled = True
            If (Trim(txt_lugaracc.Text) = "") Then
                MsgBox("¡Debe Indicar Lugar de Accidente!", 16, "Grabación del DAU")
                Exit Sub
            End If

            If RTrim(CbACC_ClaseAccGlosa.SelectedValue) = "03" Then
                Cmd_Accidente.Image = My.Resources.acc_escolar

            End If
            If RTrim(CbACC_ClaseAccGlosa.SelectedValue) = "01" Then
                Cmd_Accidente.Image = My.Resources.acc_trafico
            End If
            If RTrim(CbACC_ClaseAccGlosa.SelectedValue) = "08" Then
                Cmd_Accidente.Image = My.Resources.acc_casa
            End If
            If RTrim(CbACC_ClaseAccGlosa.SelectedValue) = "02" Then
                Cmd_Accidente.Image = My.Resources.acc_trabajo
            End If
        ElseIf OpcEnfer.Checked Then

            motivConsu = 1
            If (Trim(TAB_MotConGlosa.Text) = "") Then
                MsgBox("¡Debe Ingresar Motivo de Atención!", 16, "Grabación del DAU")
                Exit Sub
            End If
            If (Trim(TAB_MotConGlosa.SelectedValue) = "7" And sexoPaciente <> "F") Then
                MsgBox("¡Motivo de atención Gineco-Obstetra, sólo pacientes femeninos!", 16, "Grabación del DAU")
                Exit Sub
            End If
            If (Trim(TAB_MotConGlosa.SelectedValue) = "11" And clasificacionConsulta = "") Then
                MsgBox("¡Debe indicar clasificación de la consulta!", 16, "Grabación del DAU")
                Me.TAB_MotUbicacion.Focus()
                Me.TAB_MotUbicacion.BackColor = Color.Yellow
                Exit Sub
            End If
            codigoLug = ""
            codigoDetalle = ""
        End If



        Select Case TAB_Text.SelectedValue
            Case "02", "24", "25"
                If RPA_FDA_NumerAmbu.Text = "" Then
                    MsgBox("¡Debe Ingresar N° Ambulancia SAMU!", 16, "Grabación del DAU")
                    Exit Sub
                End If
                If txtQTC.Text = "" Then
                    MsgBox("¡Debe Ingresar QTC SAMU!", 16, "Grabación del DAU")
                    Exit Sub
                End If
        End Select


        'Cambiar Prevision en el Indice de Paciente en forma automática
        Dim cambiaPrevision As Boolean = False
        If cambiaPrevision Then
            Dim respuesta As DialogResult = MessageBox.Show("¿Desea Modificar Prevision en Indice de Paciente?", "Indice de Pacientes", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            If respuesta = Windows.Forms.DialogResult.Yes Then
                Dim cambioPrevision As String = controlador.VBG_SC_URG_CambiarPrevision_Exec(paciente.obtNumPaciente, TAB_FormaPagoGlosa.SelectedValue, TAB_TipoPrevGlosa.SelectedValue)
                If cambioPrevision = "NO" Then
                    MessageBox.Show("No se pudo cambiar la previsión...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
                End If
            End If
        End If

        If Chck_FolioManual.Checked Then
            generaDau = 2
        End If

        salaEspera = "01"
        numForm = RPA_FOR_NumerFormu.Text
        'MsgBox("El DAU que existe actualmente en el campo es este: " & numForm)
        Dim existeDau As String
        existeDau = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)  'GLB_RPA_FOR_NumerFormu
        'MsgBox("Validando existencia de DAU:" & existeDau)
        Dim corrInsPre As Integer
        Dim corrSocio As Integer
        If existeDau = "no" Then
            'MsgBox("Entro en DAU (NO EXISTE), existencia de dau: " & existeDau)
            corrInsPre = 0 'GLB_ATE_CorrInsPre = DefV_ATE_CorrInsPre
            corrSocio = 0 'GLB_ATE_CorrSocio = DefV_ATE_CorrSocio

            If generaDau = 2 Then
                'MsgBox("Entro en generar dau 2 (Folio Manual): " & generaDau)
                '*****
                If IsNumeric(RPA_FOR_NumerFormu.Text) And (Trim(RPA_FOR_NumerFormu.Text) >= "0") And (Trim(RPA_FOR_NumerFormu.Text) <> "") Then
                    ' MsgBox("paso la verificacion de folio numerico, folio mayor a 0 y folio distinto de vacio ('')")
                    If Len(Trim(RPA_FOR_NumerFormu.Text)) > 6 Then
                        MsgBox("El Número de DAU Ingresado No es Válido, Máximo 6 Dígitos", 48, "Grabación DAU")
                        RPA_FOR_NumerFormu.Select()
                        Exit Sub
                    End If
                    If Len(Trim(RPA_FOR_NumerFormu.Text)) < 6 Then
                        MsgBox("El Número de DAU Ingresado No es Válido, Requiere 6 Dígitos", 48, "Grabación DAU")
                        RPA_FOR_NumerFormu.Select()
                        Exit Sub
                    End If
                    numForm = controlador.VBG_SC_URG_GeneraCorrelaSemi_Exec()
                    'MsgBox("Genera un correlativo de DAU: " & numForm)
                    RPA_FOR_NumerFormu.Text = Trim(numForm) & Trim(RPA_FOR_NumerFormu.Text)
                    'MsgBox("Junta el correlativo + lo ingresado en el campo del Folio: " & RPA_FOR_NumerFormu.Text)
                    numForm = RPA_FOR_NumerFormu.Text
                    'MsgBox("Guarda el correlativo juntado en la misma variable que el correlativo:" & numForm)
                    existeDau = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
                    ' MsgBox("Verifica si el correlativo creado a mano Existe: " & existeDau)
                    If existeDau = "si" Then
                        MsgBox("El Número Ingresado ya existe", 48, "Grabación DAU")
                        Call mnu_lim_click()
                        Exit Sub
                    End If
                    If Len(numForm) <> 10 Then
                        MsgBox("Error en la creacion del Correlativo", 48, "Grabación DAU")
                        Call mnu_lim_click()
                        Exit Sub
                    End If
                Else '*****
                    MsgBox("El Número de DAU Ingresado No es Válido", 48, "Grabación DAU")
                    RPA_FOR_NumerFormu.Select()
                    Exit Sub
                End If
            Else
                If generaDau = 1 Then

                    numForm = controlador.VBG_SC_URG_GeneraCorrelaDia_Exec()
                    RPA_FOR_NumerFormu.Text = numForm
                    ' MsgBox("Entro en generar dau 2 (Folio Automaticamente), el correlativo generado es este: " & numForm)

                Else
                    If Len(numForm) <> 10 Then
                        MsgBox("Error en la creacion del Correlativo", 48, "Grabación DAU")
                        Call mnu_lim_click()
                        Exit Sub
                    Else
                        existeDau = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
                        If existeDau = "si" Then
                            MsgBox("El Número Ingresado ya existe", 48, "Grabación DAU")
                            Call mnu_lim_click()
                            Exit Sub
                        End If
                    End If

                End If
            End If
        Else
            Dim respuesta As DialogResult = MessageBox.Show("¡ Desea Modificar DAU !", "Grabación DAU", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
            If respuesta = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If
        End If

        If TAB_FormaPagoGlosa.SelectedValue = "F" Then
            modalidad = "I"
        Else
            modalidad = "L"
        End If

        Dim folioManual As String
        If Chck_FolioManual.Checked Then
            folioManual = 1
        Else
            folioManual = 0
        End If

        Dim impresoraLocal As String
        If Chck_impresoraLocal.Checked Then
            impresoraLocal = "SI"
        Else
            impresoraLocal = "NO"
        End If

        Dim atencionDirecta As String
        If ChkAtencionDirecta.Checked Then
            atencionDirecta = "SI"
        Else
            atencionDirecta = "NO"
        End If

        Dim qtc As Integer
        If txtQTC.Text = "" Then
            qtc = 0
        Else
            qtc = CInt(Trim(txtQTC.Text))
        End If

        Dim graboBien As String = controlador.VBG_SC_URG_GrabaForm_Exec(numForm, RPA_FOR_FechaSolic.Text, SER_PRO_Descripcio.SelectedValue, SER_DER_Descripcio.SelectedValue,
         "C", TAB_TipoPrevGlosa.SelectedValue, TAB_FormaPagoGlosa.SelectedValue,
        TAB_TipoUrgenciaGlosa.SelectedValue, motivConsu, CbACC_ClaseAccGlosa.SelectedValue, RPA_FDA_EnferText.Text,
        TAB_Text.SelectedValue, RPA_FDA_NumerAmbu.Text, TAB_MotConGlosa.SelectedValue, clasificacionConsulta,
        RPA_FDA_NombAcomp.Text, RPA_FDA_RutAcomp.Text, RPA_FDA_TelAcomp.Text, modalidad,
        numPaciente, paciente.obtEdad, "01", qtc, edificio, 0, PacDiscapacidad, txt_lugaracc.Text)
        If atencionDirecta = "SI" Then
            controlador.EjecutarAtencionDirecta(numForm)
        End If
        controlador.MarcaAtencionDirecta(numForm, atencionDirecta)

        Dim tipoLlamada As Integer = 1
        If graboBien = "no" Then
            MsgBox("¡ Problemas al Grabar !", 16, "Grabación DAU")
            Exit Sub
        Else
            MessageBox.Show("Formulario Grabado Correctamente...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
        End If
        If existeDau = "no" Then
            graboBien = controlador.valorizarPrestacion(numForm, TAB_TipoUrgenciaGlosa.SelectedValue, modalidad, TAB_Text.SelectedValue, TAB_FormaPagoGlosa.SelectedValue, TAB_TipoPrevGlosa.SelectedValue, tipoLlamada, tipoAtencionCodigo, numPaciente)
        Else
            graboBien = controlador.VBG_SC_RECAUD_CambiarProgramaAmb_Exec(numForm, paciente.obtPrevisionCodigo, TAB_FormaPagoGlosa.SelectedValue, TAB_TipoPrevGlosa.SelectedValue)  'Revaloriza y cambia prevision
        End If

        If graboBien = "no" Then
            MsgBox("¡ Problemas al Grabar Prestaciones!", 16, "Grabación DAU")
            Exit Sub
        End If
        'Habilitar Botones y Menu
        Cmd_Imprimir.Enabled = True
        CmdPreImpreso2.Enabled = True
        mnu_anu.Visible = True
        mnu_ver.Enabled = True
        'btnSubirPDF.Enabled = True
        '---------------PERCAPITA-----------------
        If TAB_FormaPagoGlosa1.Text = "Fonasa" Then
            Dim percapita As FRM_Percapita = New FRM_Percapita(numPaciente, controlador)
            CLS_Controlador.Abrir_Formulario(percapita, True)
        End If
        '---------------PERCAPITA-----------------
        If pacSinRut = "SI" Then
            Dim sinRut As FRM_MotivoDauSinRut = New FRM_MotivoDauSinRut(paciente.obtNombreCompleto, numForm, controlador)
            CLS_Controlador.Abrir_Formulario(sinRut, True)
        End If
        'limpio las variables
        'busco los datos a traves del dau generado
        consultaGraba = 0
        Call NumerFormu_Enter()
        pacSinRut = ""
    End Sub
    Public Sub NumerFormu_Enter()
        Dim consultaDau As String = ""
        mnu_lim_click()
        If RPA_FOR_NumerFormu.Text = "" Then RPA_FOR_NumerFormu.Text = numForm
        If Trim(RPA_FOR_NumerFormu.Text) <> "" Then
            If consultaGraba = 0 Then
                consultaDau = ""
            Else
                consultaDau = "S"
            End If
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
            If existeDau = "si" Then
                Call HabilitarBotones()

                lblcamilla.Text = controlador.buscarCamillaDau(numForm)
                lblCategorizacion.Text = controlador.buscarCategorizacionDAU(numForm)
                Dim dau As CLS_Dau = controlador.cargaRecepcion(numForm)
                paciente = dau.obtPaciente

                'cargaFonasa = "S"
                despliegaDatosPaciente()

                If Trim(dau.obtPrevisionCodigo) <> "" Then
                    TAB_FormaPagoGlosa.SelectedValue = RTrim(dau.obtPrevisionCodigo)
                End If

                If Trim(dau.obtTipoPrevisionCodigo) <> "" Then
                    TAB_TipoPrevGlosa.SelectedValue = RTrim(dau.obtTipoPrevisionCodigo)
                End If

                Llb_Benef.Visible = True
                Llb_Benef2.Visible = True
                TAB_TipoPrevGlosa.Visible = True

                libre_eleccion.Checked = True
                If RTrim(dau.obtPrevisionCodigo) = "F" Then
                    Institucional.Checked = True
                Else
                    libre_eleccion.Checked = True
                End If

                If PAC_PAC_Rut.Text = "00000000-0" Then
                    Chck_SinRut.Checked = True
                Else
                    Chck_SinRut.Checked = False
                End If
                Saldo.Text = Format(dau.obtValorPagar, "$###,###")
                If Saldo.Text = "$" Then Saldo.Text = "$0"
                If RTrim(dau.obtModalidad) = "I" Then
                    Institucional.Checked = True
                Else
                    libre_eleccion.Checked = True
                End If
                Med_Tra.Text = dau.obtGlosaMedTratante
                RPA_FOR_FechaSolic.Text = dau.obtFechaSolic
                RPA_FDA_NombAcomp.Text = dau.obtNombAcomp
                RPA_FDA_RutAcomp.Text = dau.obtRutAcomp
                RPA_FDA_TelAcomp.Text = dau.obtTelAcomp
                If dau.obtMotivConsu = 0 Then
                    OpcAccid.Checked = True
                    ClickOpcionAccidente()
                    If Trim(dau.obtClaseAccCodigo) <> "" Then
                        CbACC_ClaseAccGlosa.SelectedValue = dau.obtClaseAccCodigo
                    End If
                Else
                    If dau.obtMotivConsu = 1 Then
                        OpcEnfer.Checked = True
                        ClickOpcionEnfer()
                    Else
                        OpcEnfer.Checked = False
                        OpcAccid.Checked = False
                    End If
                    
                End If
                RPA_FDA_EnferText.Text = dau.obtEnferText
                'Cargar las combo box Motivo de Consulta
                If Trim(dau.obtMotConCodigo) <> "" Then
                    TAB_MotConGlosa.SelectedValue = RTrim(dau.obtMotConCodigo)
                    If RTrim(dau.obtMotConCodigo) = "11" Then
                        controlador.LlenarCombo(CLS_Combo.tipoCombo.clasificacionConsulta, Nothing, TAB_MotUbicacion)
                        TAB_MotUbicacion.Visible = True
                        TAB_MotUbicacion.SelectedValue = dau.obtMotUbicacionCodigo

                    End If
                End If
                Dim param As List(Of String) = New List(Of String)
                'param.Add(TAB_MotConGlosa.SelectedValue)
                'controlador.LlenarCombo(CLS_Combo.tipoCombo.motivoUbicacion, param, TAB_MotUbicacion)
                'If Trim(dau.obtMotUbicacionCodigo) <> "" Then
                '    TAB_MotUbicacion.SelectedValue = RTrim(dau.obtMotUbicacionCodigo)
                'End If
                'Cargar la combo box Tipo de Atencion Adulto, etc
                If Trim(dau.obtTipoAtencion) <> "" Then
                    TAB_TipoUrgenciaGlosa.SelectedValue = RTrim(dau.obtTipoAtencion)
                End If
                'Cargar la combo box Estado de Cancelacion TAB_EstadCanceGlosa
                If Trim(dau.obtEstadCanceCodigo) <> "" Then
                    TAB_EstadCanceGlosa.SelectedValue = RTrim(dau.obtEstadCanceCodigo)
                End If
                'Cargar la combo box Medio de trasporte
                If Trim(dau.obtMedioTransCodigo) <> "" Then
                    TAB_Text.SelectedValue = RTrim(dau.obtMedioTransCodigo)
                    Select Case RTrim(dau.obtMedioTransCodigo)
                        Case "02"
                            If Trim(dau.obtQtc) = "0" Then
                                txtQTC.Text = ""
                            Else
                                txtQTC.Text = dau.obtQtc
                            End If
                        Case "24"
                            If Trim(dau.obtQtc) = "0" Then
                                txtQTC.Text = ""
                            Else
                                txtQTC.Text = dau.obtQtc
                            End If
                        Case "25"
                            If Trim(dau.obtQtc) = "0" Then
                                txtQTC.Text = ""
                            Else
                                txtQTC.Text = dau.obtQtc
                            End If
                    End Select
                End If
                'Cargar la combo box Procedencia y derivacion
                If Trim(dau.obtCodProcedencia) <> "" Then
                    SER_PRO_Descripcio.SelectedValue = RTrim(dau.obtCodProcedencia)
                End If
                RPA_FDA_NumerAmbu.Text = RTrim(dau.obtNumerAmbu)
                param = New List(Of String)
                param.Add(SER_PRO_Descripcio.SelectedValue)
                controlador.LlenarCombo(CLS_Combo.tipoCombo.derivador, param, SER_DER_Descripcio)

                Select Case dau.obtSalaEspera
                    Case "01"
                        rbSala.Checked = True
                        rbContainer.Checked = False
                        salaEspera = "01"
                    Case "02"
                        rbSala.Checked = False
                        rbContainer.Checked = True
                        salaEspera = "02"
                    Case Else
                        rbSala.Checked = False
                        rbContainer.Checked = False
                        salaEspera = ""
                End Select

                'GLB_SER_DER_Codigo = GLB_SER_DER_Codigo2 'Recupera el de la busqueda por folio
                If Trim(dau.obtCodDerivador) <> "" Then
                    SER_DER_Descripcio.SelectedValue = RTrim(dau.obtCodDerivador)
                End If
                If dau.obtMotivConsu = 0 Then
                    Cmd_Accidente.Enabled = True
                    txt_lugaracc.Enabled = True
                    txt_lugaracc.Text = dau.obtLugarAcc
                    If RTrim(dau.obtClaseAccCodigo) = "03" Then
                        Cmd_Accidente.Image = My.Resources.acc_escolar
                    End If
                    If RTrim(dau.obtClaseAccCodigo) = "01" Then
                        Cmd_Accidente.Image = My.Resources.acc_trafico
                    End If
                    If RTrim(dau.obtClaseAccCodigo) = "08" Then
                        Cmd_Accidente.Image = My.Resources.acc_casa
                    End If
                    If RTrim(dau.obtClaseAccCodigo) = "02" Then
                        Cmd_Accidente.Image = My.Resources.acc_trabajo
                    End If
                End If
                'Daus Nulos
                If dau.obtVigencia = "N" Then
                    MsgBox("DAU no Vigente o anulado", 16, "Vigencia")
                    'Numero Correlativo no Vigente 2507240002
                    Call DeshabilitarBotones()
                End If

                'Call ObtieneAtencionDirecta()
                'If dau.obtAtencionDirecta = "1" Then
                'objRecepcion.ChkAtencionDirecta.Checked = True
                'Else
                'objRecepcion.ChkAtencionDirecta.Checked = False
                'End If

            Else
                Dim respuesta As DialogResult = MessageBox.Show("No existe DAU...", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.OK Then
                    mnu_lim_click()
                    RPA_FOR_NumerFormu.Select()
                    Exit Sub
                End If
            End If
        End If
    End Sub

    Private Sub ColocarPrevision()
        Llb_Benef.Visible = True
        Llb_Benef2.Visible = True
        TAB_TipoPrevGlosa1.Visible = True
    End Sub

    Private Sub HabilitarBotones()
        mnu_anu.Visible = True
        mnu_ver.Visible = True
        mnu_ver.Enabled = True
        'mnu_imp.Enabled = True
        'btnSubirPDF.Enabled = True

        mnu_busca.Enabled = True
        mnu_danu.Visible = False
        Cmd_VerDetalle.Enabled = True
        CmdPreImpreso2.Enabled = True
        Cmd_Paciente.Enabled = True
        Cmd_Imprimir.Enabled = True
        Cmd_Grabar.Enabled = True
        CmdBuscaFoliosPorPaciente.Enabled = True
    End Sub

    Public Sub DeshabilitarBotones()
        CmdBuscaFoliosPorPaciente.Enabled = False
        Cmd_Paciente.Enabled = False
        Cmd_Imprimir.Enabled = False
        CmdPreImpreso2.Enabled = False
        Cmd_Grabar.Enabled = False
        Cmd_Accidente.Enabled = False
        'mnu_imp.Enabled = False
        mnu_grb.Enabled = False
        mnu_busca.Enabled = False
        mnu_anu.Visible = False
        mnu_danu.Visible = False
        GrupoAccion.Enabled = False
    End Sub

    Private Sub OpcAccid_Click(sender As Object, e As System.EventArgs) Handles OpcAccid.Click
        ClickOpcionAccidente()
    End Sub

    Private Sub OpcEnfer_Click(sender As Object, e As System.EventArgs) Handles OpcEnfer.Click
        ClickOpcionEnfer()
    End Sub

    Public Sub ClickOpcionEnfer()
        Group_Acc.Visible = False
        TAB_MotConGlosa.Visible = True
        TAB_MotUbicacion.Visible = False
        Frame_MotivoAtencion.Visible = True
        Lbl_Accidente.Visible = False
        CbACC_ClaseAccGlosa.SelectedIndex = -1
        lbl_lugaracc.Visible = False
        txt_lugaracc.Visible = False
        txt_lugaracc.Text = ""
        txt_lugaracc.Enabled = False
    End Sub

    Public Sub ClickOpcionAccidente()
        'Cmd_Accidente.Enabled = True
        Group_Acc.Visible = True
        TAB_MotConGlosa.Visible = False
        TAB_MotUbicacion.Visible = False
        Frame_MotivoAtencion.Visible = False
        Lbl_Accidente.Visible = True
        CbACC_ClaseAccGlosa.DataSource = Nothing
        controlador.LlenarCombo(CLS_Combo.tipoCombo.claseAccidente, Nothing, CbACC_ClaseAccGlosa)
        TAB_MotConGlosa.SelectedIndex = -1
        lbl_lugaracc.Visible = True
        txt_lugaracc.Visible = True

    End Sub

    Private Sub RPA_FDA_RutAcomp_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FDA_RutAcomp.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "0123456789-kK" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub RPA_FDA_RutAcomp_LostFocus(sender As Object, e As System.EventArgs) Handles RPA_FDA_RutAcomp.LostFocus
        Dim rut As String
        If LTrim(RPA_FDA_RutAcomp.Text) <> "" Then
            rut = UCase(RPA_FDA_RutAcomp.Text)
            RPA_FDA_RutAcomp.Text = rut
            If Not controlador.verificarRut(rut) Then
                MsgBox("Rut del Acompañante Incorrecto", vbInformation + vbOKOnly, "Sistema de Urgencia")
                RPA_FDA_RutAcomp.Select()
            End If
        End If
    End Sub

    Private Sub Cmd_Imprimir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Imprimir.Click
        'controlador.levantarReporteDau("ticket_ingreso.rpt", numForm) 
        Select Case Trim(codigoHospital)
            Case "103", "350", "102", "104"
                controlador.levantarReporteDau("DauImpTaltal.rpt", numForm)
                'Case "104"
                '    controlador.levantarReporteDau("DauImpMejillones.rpt", numForm)
            Case Else
                controlador.levantarReporteDau("DauImp.rpt", numForm)
        End Select
    End Sub

 
    Private Sub CmdPreImpreso2_Click(sender As System.Object, e As System.EventArgs) Handles CmdPreImpreso2.Click
        'Select Case Trim(codigoHospital)
        '    Case "103", "350", "102", "104"
        '        controlador.levantarReporteDau("DauPImpTaltal.rpt", numForm)
        '    Case "101"
        '        controlador.levantarReporteDauTotal("DauPImp.rpt", numForm, 1)
        '        ' controlador.levantarReporteDau("DauPImp.rpt", numForm)
        '        'Case "104"
        '        '    controlador.levantarReporteDau("DauPImpMejillones.rpt", numForm)
        '    Case Else
        '        'controlador.levantarReporteDau("DauPImp.rpt", numForm)
        '        controlador.levantarReporteDauTotal("DauPImp.rpt", numForm, 1)
        'End Select
        controlador.levantarReporteDauTotal("DauRegional.rpt", numForm, 1, " ")
    End Sub

    Private Sub CertFonasa(NumPaciente)
        Dim cargando As FRM_Cargando = New FRM_Cargando
        cargando.Show()
        'ToolStrip1.Enabled = False
        'Grupo_Recepcion.Enabled = False
        Dim programa As String
        'Cmd_Paciente.Enabled = False

        'PAC_PAC_Rut.Select()
        msg = New Comunicacion.CMensaje
        'programa = "\\10.6.30.143\Sistemas\Ejecutables\CertificadorFonasa\Certificador.exe"
        'programa = "\\10.8.87.250\Sistemas\CertificadorFonasa\Certificador.exe"
        programa = "\\192.168.21.65\Sistemas\Ejecutables\CertificadorFonasa\Certificador.exe"



        Dim objProcess As System.Diagnostics.Process = New System.Diagnostics.Process()
        Dim output As String = 0
        Try
            objProcess.StartInfo.FileName = programa
            Dim usuario As CLS_Usuario = controlador.get_Usuario


            objProcess.StartInfo.Arguments = " " & "#" & Str(NumPaciente) & "#" & usuario.obtServidor & "#" & usuario.obtUsuario & "#" & usuario.obtContraseña & "#"
            objProcess.StartInfo.RedirectStandardInput = True
            objProcess.StartInfo.UseShellExecute = False
            objProcess.StartInfo.CreateNoWindow = True
            objProcess.Start()
            objProcess.WaitForExit()
            objProcess.Close()
            'usuario.obtServidor
        Catch
            MessageBox.Show("Could not start process ", "Error")
        End Try
        cargando.Dispose()
        'cargaFonasa = "S"
        paciente = controlador.buscaPacientePorNumPac(NumPaciente)
        despliegaDatosPaciente()
    End Sub



    Private Sub Fonasa_Click(sender As System.Object, e As System.EventArgs) Handles Fonasa.Click
        If paciente Is Nothing Then
            MsgBox("Debe Buscar Un Paciente", vbCritical, "ERROR...")
            Exit Sub
        End If
        If paciente.obtNumPaciente = 0 Or paciente.obtRut = "" Then
            MsgBox("Solo se puede verificar Pacientes con Rut", vbCritical, "VERIFICADOR FONASA")
            Exit Sub
        ElseIf IsNumeric(paciente.obtNumPaciente) Then

            Dim valorDiccionario As Integer = controlador.getValorDiccionario()

            If valorDiccionario = 1 Then
                Dim objGeneraPlanilla As FRM_CertificadorFonasa = New FRM_CertificadorFonasa(controlador, paciente)
                CLS_Controlador.Abrir_Formulario(objGeneraPlanilla, False)
            Else
                MsgBox("SIN CONEXION A FONASA", vbCritical, "VERIFICADOR FONASA")
                Exit Sub
            End If

        End If

    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub


    Private Sub RPA_FDA_TelAcomp_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FDA_TelAcomp.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub rbSala_Click(sender As System.Object, e As System.EventArgs) Handles rbSala.Click
        salaEspera = "01"
    End Sub

    Private Sub rbContainer_Click(sender As System.Object, e As System.EventArgs) Handles rbContainer.Click
        salaEspera = "02"
    End Sub

   
    Private Sub FRM_Recepcion_FormClosed(sender As System.Object, e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        msg = Nothing
    End Sub

    Private Sub cbDiscapacidad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbDiscapacidad.SelectedIndexChanged
        Try
            If cbDiscapacidad.SelectedIndex < 0 Then
                Exit Sub
            Else
                PacDiscapacidad = cbDiscapacidad.SelectedValue
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSubirPDF_Click(sender As Object, e As EventArgs) Handles btnSubirPDF.Click
        If existeArchivo = "S" Then
            visualizarDocumento()
        Else
            FormSubidaPdf.lblMedico.Text = ""
            FormSubidaPdf.lblServicio.Text = "0022-002"
            FormSubidaPdf.lblNumPac.Text = numPaciente
            FormSubidaPdf.lblTipoArchivo.Text = "carnetIdentidad"
            FormSubidaPdf.lblNumFormulario.Text = RTrim(PAC_PAC_Rut.Text)
            FormSubidaPdf.lblFechaAdmision.Text = ""
            FormSubidaPdf.lblFechaEgreso.Text = ""
            FormSubidaPdf.Show()
        End If

    End Sub

    Private Sub visualizarDocumento()
        Dim respuesta As DialogResult = MessageBox.Show("Ya cuenta con registro de CI, ¿Desea ver documento?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
        If respuesta = Windows.Forms.DialogResult.Yes Then
            pacienteCI = controlador.obtenerDatosCI(paciente.obtNumPaciente)
            Dim ruta As String = "Carnet/" + pacienteCI.obtArchivo
            Me.ftpArchivos = New CLS_Ftp("ftp://" + ConexionesFtp("urgencia").Direccion, ConexionesFtp("urgencia").Usuario, ConexionesFtp("urgencia").Contrasenia)
            ftpArchivos.rutaArchivo = ruta

            Dim a As Byte() = ftpArchivos.getFile()
            Dim f As New MemoryStream(a)

            Dim viewForm As Form = New FRM_PDFReader(f, pacienteCI.obtNombre)
            viewForm.ShowDialog()

        Else
            Return
        End If

    End Sub

    Private Sub TAB_MotUbicacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TAB_MotUbicacion.SelectedIndexChanged
        Try
            If TAB_MotUbicacion.Text <> "" Then
                clasificacionConsulta = TAB_MotUbicacion.SelectedValue
            End If


        Catch ex As Exception

        End Try
    End Sub

    Private Sub CbACC_ClaseAccGlosa_Click(sender As Object, e As EventArgs) Handles CbACC_ClaseAccGlosa.Click
        txt_lugaracc.Enabled = True
    End Sub


End Class
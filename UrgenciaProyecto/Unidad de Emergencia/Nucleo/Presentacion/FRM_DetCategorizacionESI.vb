Public Class FRM_DetCategorizacionESI

    Private controlador As CLS_Controlador
    Dim obj_Registro As FRM_Categorizacion
    Private dau As CLS_Dau
    Private numForm As String
    Private codigoHospital As String

    Private estado As String

    Private presion As String
    Private pulso As String
    Private respiracion As String
    Private temperatura As String
    Private glasgow As String
    Private tempRectal As String
    Private hgt As String
    Private sat02 As String
    Private eva As String
    Private numero As Integer
    Private fecha As String
    Private hora As String
    Private profesional As String

    '--Variables consultas
    Private consulta1 As String
    Private consulta2 As String
    Private consulta3 As String
    Private consulta4 As String
    Private varibleAVDI As String
    Private varDistresado As String
    Private varDolorEva As String

    '--Datos Paciente
    Private numPaciente As Integer
    Private generaDau As String
    Private paciente As CLS_Paciente
    Private fechaSolic As String
    Private usuarioESI As String
    Private edad As Integer
    Private tipoAtencion As String
    Private edificio As String
    Private salaEspera As String
    Private edadCateg As Integer
    Private edadAtencion As Integer
    Private esquemaInmuni As String
    Private origenFiebre As String
    Private existeC2 As String

    '--variable filtro 
    Private marcaRut As String = ""
    Private marcaSRut As String = ""
    Private sexo As String
    Private rut As String
    Private detalle As String

    Sub New(_controlador As CLS_Controlador, _edificio As String)
        InitializeComponent()
        controlador = _controlador
        edificio = _edificio
    End Sub
    Private Sub FRM_DetCategorizacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        BuscarHospital()
        controlador.LlenarCombo(CLS_Combo.tipoCombo.atencionPaciente, Nothing, cbxAtencionPaciente)
        numPaciente = 0
        fechaSolic = controlador.VBG_SC_VB_URG_TraeFecha_Exec()
        usuarioESI = controlador.get_Usuario.obtUsuario
    End Sub

    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub
    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        
        'Call obj_Registro.buscarPacientesCategorizar()
        Me.Dispose()
    End Sub

    Private Sub Btn_antecedPaciente_Click(sender As System.Object, e As System.EventArgs)
        Dim antecedentes As FRM_AntecedentesPac = New FRM_AntecedentesPac(controlador)
        CLS_Controlador.Abrir_Formulario(antecedentes, True)
    End Sub

    Private Sub Agregar_SignosVitales_Click(sender As System.Object, e As System.EventArgs)
        AgregarSignosVitales("add", Nothing)
    End Sub

    Public Sub AgregarSignosVitales(modo As String, grilla As DataGridView)
        Dim agregarSignosVitales As FRM_AgregarSignosVitales = New FRM_AgregarSignosVitales(numForm, modo, grilla, controlador)
        CLS_Controlador.Abrir_Formulario(agregarSignosVitales, True)
        cargaGrillaSignosVitales()
    End Sub

    Private Sub btn_grabarCateg_Click(sender As System.Object, e As System.EventArgs) Handles btn_grabarCateg.Click
        Dim quienCategroriza As String

        quienCategroriza = controlador.get_Usuario.obtRut
        lblCategbtnCategVisual.Visible = True


        Dim categorizacion As String = ""
        If OpC1.Checked = True Then
            categorizacion = "C1"
            lblCategbtnCategVisual.Text = "E1"
            lblCategbtnCategVisual.BackColor = Color.Red
        End If
        If OpC2.Checked = True Then
            categorizacion = "C2"
            lblCategbtnCategVisual.Text = "E2"
            lblCategbtnCategVisual.BackColor = Color.Orange
        End If
        If OpC3.Checked = True Then
            categorizacion = "C3"
            lblCategbtnCategVisual.Text = "E3"
            lblCategbtnCategVisual.BackColor = Color.Yellow
        End If
        If OpC4.Checked = True Then
            categorizacion = "C4"
            lblCategbtnCategVisual.Text = "E4"
            lblCategbtnCategVisual.BackColor = Color.Green
        End If
        If OpC5.Checked = True Then
            categorizacion = "C5"
            lblCategbtnCategVisual.Text = "E5"
            lblCategbtnCategVisual.BackColor = Color.Cyan
        End If


        estado = controlador.grabaCategorizacionESI(categorizacion, numForm, txt_detalleCateg.Text, quienCategroriza, salaEspera, _
                                                               consulta1, consulta2, consulta3, consulta4, varibleAVDI, varDistresado, varDolorEva)
        If estado = "no" Then
            MessageBox.Show("No se encontró DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, _
                                MessageBoxDefaultButton.Button1)
        Else
            lb_QuienCategoriza.Text = controlador.get_Usuario.obtNombre
            MessageBox.Show("Categorización grabada correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information, _
                                MessageBoxDefaultButton.Button1)
        End If
    End Sub
    Private Sub cargaGrillaSignosVitales()
        cargaGrillaRegistros(CLS_Registro.tipoRegistro.signosvitales)
    End Sub
    Private Sub cargaGrillaRegistros(tipoRegistro As CLS_Registro.tipoRegistro)
        Dim listaRegistros As List(Of CLS_Registro)
        listaRegistros = controlador.cargaDatosRegistro(dau.obtNumForm, tipoRegistro)
        If listaRegistros IsNot Nothing Then
            numero = CInt(listaRegistros.Count)
        Else
            numero = -1
        End If
    End Sub

    Private Sub txt_detalleCateg_TextChanged(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub Btn_ImprimirDato100_Click(sender As System.Object, e As System.EventArgs)

        Select Case Trim(codigoHospital)
            Case "103", "103", "350", "102", "104"
                controlador.levantarReporteDau("DauPImpTaltal.rpt", numForm)

            Case "101"
                controlador.levantarReporteDau("DauPImp.rpt", numForm)
            Case Else
                controlador.levantarReporteDau("DauPImp.rpt", numForm)
        End Select

    End Sub

    Private Sub Btn_ImprimirDato_Click(sender As System.Object, e As System.EventArgs)

        Select Case Trim(codigoHospital)
            Case "103", "103", "350", "102", "104"
                controlador.levantarReporteDau("DauImpTaltal.rpt", numForm)

            Case "101"
                controlador.levantarReporteDau("DauImp.rpt", numForm)
            Case Else
                controlador.levantarReporteDau("DauImp.rpt", numForm)
        End Select

    End Sub


   

   

    Private Sub habilitarPreguntaB()
        gbxDistresado.Enabled = True
        gbAVDI.Enabled = True
        grbDolor.Enabled = True
        habilitarAVDI()
        habilitarDolor()
    End Sub
    Private Sub habilitarAVDI()
        rbAlerta.Checked = False
        rbRespuestaVerbal.Checked = False
        rbRespondeDolor.Checked = False
        rbInconsciente.Checked = False
        rbAlerta.Enabled = True
        rbRespuestaVerbal.Enabled = True
        rbRespondeDolor.Enabled = True
        rbInconsciente.Enabled = True
    End Sub
    Private Sub habilitarDolor()
        rbDolorMayor.Checked = False
        rbDolorMenor.Checked = False
        rbDolorMayor.Enabled = True
        rbDolorMenor.Enabled = True
    End Sub
   

    Private Sub limparBtnCategorizacion()
        OpC1.Checked = False
        OpC2.Checked = False
        OpC3.Checked = False
        OpC4.Checked = False
        OpC5.Checked = False
        OpC1.Enabled = False
        OpC2.Enabled = False
        OpC3.Enabled = False
        OpC4.Enabled = False
        OpC5.Enabled = False
    End Sub


    
    Private Sub limpiarAVDI()
        rbAlerta.Checked = False
        rbRespuestaVerbal.Checked = False
        rbRespondeDolor.Checked = False
        rbInconsciente.Checked = False
    End Sub

    Private Sub limpiarGBDistresado()
        rbSi_Distresado.Checked = False
        rbNo_Distresado.Checked = False
    End Sub
    Private Sub limpiarGBDolor()
        rbDolorMayor.Checked = False
        rbDolorMenor.Checked = False
    End Sub
  
    Private Sub limpiarConsultaA()
        grbA.Enabled = False
        rbAsi.Checked = False
        rbAno.Checked = False
    End Sub
   
    Private Sub limpiarConsultaC()
        grbC.Enabled = False
        rbCninguno.Checked = False
        rbCuno.Checked = False
        rbCvarios.Checked = False
    End Sub
    Private Sub limpiarConsultaD()
        grbD.Enabled = False
        rbDsi.Checked = False
        rbDno.Checked = False
    End Sub

    Private Sub limpiarConsultas()
        limpiarConsultaB()
        limpiarConsultaC()
        limpiarConsultaD()
       
    End Sub
    Private Sub limpiarConsultaB()
        gbxPreguntaB.Enabled = False
        limpiarGBDolor()
        limpiarGBDistresado()
        limpiarAVDI()
    End Sub



    Private Sub habilitarIngresoSignosVitales(varBool As Boolean)
        txt_sat02.Enabled = varBool
        txt_fc.Enabled = varBool
        txt_fr.Enabled = varBool
        txt_temp.Enabled = varBool
        txt_hgt.Enabled = varBool
        txt_pa.Enabled = varBool
        txt_sat02.Text = ""
        txt_fc.Text = ""
        txt_fr.Text = ""
        txt_temp.Text = ""
        txt_hgt.Text = ""
        txt_pa.Text = ""
        'txt_eva.Enabled = varBool
        'txt_glasgow.Enabled = varBool
        'txt_temprec.Enabled = varBool

    End Sub

    Private Function obtenerResultadoFrecuenciaRespiratoria(fCardiaca As String, edad As Integer) As Boolean
        Dim fc As Integer = CInt(Trim(fCardiaca))

        Select Case edad
            Case Is < 3
                If fc < 51 Then
                    Return False
                Else
                    Return True
                End If
            Case 3 To 36
                If fc < 41 Then
                    Return False
                Else
                    Return True
                End If
            Case 37 To 96
                If fc < 31 Then
                    Return False
                Else
                    Return True
                End If
            Case Is > 96
                If fc < 21 Then
                    Return False
                Else
                    Return True
                End If
            Case Else
                Return False
        End Select
    End Function

    Private Function obtenerResultadoFrecuenciaCardiaca(fRespiratoria As String, edad As Integer) As Boolean

        Dim fr As Integer = CInt(Trim(fRespiratoria))

        Select Case edad
            Case Is < 3
                If fr < 181 Then
                    Return False
                Else
                    Return True
                End If
            Case 3 To 36
                If fr < 161 Then
                    Return False
                Else
                    Return True
                End If
            Case 37 To 96
                If fr < 141 Then
                    Return False
                Else
                    Return True
                End If
            Case Is > 96
                If fr < 101 Then
                    Return False
                Else
                    Return True
                End If
            Case Else
                Return False
        End Select
    End Function
    Private Function obtenerResultadoTPediatrica(temperatura As String, edad As Integer) As String
        Dim temp As Integer = CInt(Trim(temperatura))

        Select Case edad
            Case Is < 4
                If temp > 38 Then
                    Return "C2"
                Else
                    Return ""
                End If
            Case 4 To 36
                If temp > 39 Then
                    Return "C3"
                Else
                    Return ""
                End If
            Case Else
                Return ""
        End Select
    End Function
    Private Sub limpiarCategorizacion()
        OpC1.Checked = False
        OpC1.Enabled = False
        OpC2.Checked = False
        OpC2.Enabled = False
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub
    Private Sub limpiarVariables()
        consulta1 = ""
        consulta2 = ""
        varDistresado = ""
        varibleAVDI = ""
        varDolorEva = ""
        consulta3 = ""
        consulta4 = ""
        tipoAtencion = ""
        numPaciente = 0
        marcaRut = ""
        marcaSRut = ""
        sexo = ""
        rut = ""
        detalle = ""
        existeC2 = ""
        esquemaInmuni = ""
        origenFiebre = ""
    End Sub



    Private Sub txtRut_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtRut.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            numPaciente = 0
            Dim rut As String
            PAC_PAC_Rut.Text = controlador.agregaCeros(txtRut.Text)


            If LTrim(PAC_PAC_Rut.Text) <> "" Then
                rut = UCase(PAC_PAC_Rut.Text)
                If generaDau = 1 Then Call mnu_lim_click()
                PAC_PAC_Rut.Text = rut

                If controlador.verificarRut(rut) Then
                    Try

                        '-----------------------------------
                        '-- AGREGADO PARA VERIFICAR PACIENTE POR API MINSAL
                        'Try
                        '    Dim Cadena As String = rut
                        '    Dim ArrCadena As String() = Cadena.Split("-")
                        '    miApli.BasicoPorRut(ArrCadena(0), ArrCadena(1))
                        '    'miApli.BasicoPorRut("15159954", "0")
                        'Catch ex As Exception

                        'End Try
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
                            txtRut.Text = PAC_PAC_Rut.Text
                            habilitarcbxAtencionPaciente()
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
        PAC_PAC_Rut.Text = paciente.obtRut
        PAC_PAC_Nombre.Text = paciente.obtNombreCompleto
        PAC_NUM.Text = paciente.obtNumPaciente
        PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
        PAC_Edad.Text = paciente.obtEdad
        PAC_Unidad.Text = paciente.obtUnidadEdad
        edadAtencion = Val(PAC_Edad.Text)

        numPaciente = paciente.obtNumPaciente

        buscarAntecedentesClinicos(paciente.obtNumPaciente)

    End Sub

    Private Sub mnu_lim_click()
        generaDau = "1"
        limpiarFormularioESI("BtnLimpiar")
    End Sub

    Private Sub chbSI_Click(sender As System.Object, e As System.EventArgs) Handles chbSI.Click
        Select Case chbSI.CheckState
            Case CheckState.Checked
                chbNO.Checked = False
                gbRut.Enabled = True
                txtRut.Text = ""
                cbxAtencionPaciente.Enabled = False
                cbxAtencionPaciente.SelectedIndex = -1
                limpiarDatosPaciente()
                marcaRut = "Si"
            Case CheckState.Unchecked
                chbNO.Checked = False
                gbRut.Enabled = False
                txtRut.Text = ""
                marcaRut = ""
            Case CheckState.Indeterminate
                ' Code for indeterminate state.
        End Select
    End Sub

    Private Sub chbNO_Click(sender As System.Object, e As System.EventArgs) Handles chbNO.Click
        Select Case chbNO.CheckState
            Case CheckState.Checked
                chbSI.Checked = False
                gbRut.Enabled = False
                txtRut.Text = ""
                marcaSRut = "Si"
                cbxAtencionPaciente.Enabled = True
                limpiarDatosPaciente()
            Case CheckState.Unchecked
                cbxAtencionPaciente.Enabled = False
                cbxAtencionPaciente.SelectedIndex = -1
                chbSI.Checked = False
                marcaSRut = ""
            Case CheckState.Indeterminate
                ' Code for indeterminate state.
        End Select
    End Sub



    Private Sub btnGenerarFormulario_Click(sender As System.Object, e As System.EventArgs) Handles btnGenerarFormulario.Click
        Dim existeDau As String
        Dim graboBien As String
        Dim admision As Integer = 1

        If marcaSRut = "Si" Then
            numPaciente = controlador.crearPacienteNuevo(rut, detalle, sexo)
        End If


        If numPaciente = 0 Then
            MsgBox("No ha ingresado datos del paciente", vbInformation + vbOKOnly, "Sistema de Urgencia")
            Exit Sub
        End If
        If tipoAtencion = "" Then
            MsgBox("Debe seleccionar tipo de atencion", vbInformation + vbOKOnly, "Sistema de Urgencia")
            Exit Sub
        End If

        numForm = controlador.VBG_SC_URG_GeneraCorrelaDia_Exec()
        RPA_FOR_NumerFormu.Text = numForm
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
            Else
                graboBien = controlador.generarTablasDauESI(numForm, numPaciente, fechaSolic, usuarioESI, edad, tipoAtencion, edificio, admision)
                gbESI.Enabled = True
                grbA.Enabled = True
                CalcularEdadMes()
                CalcularEdad()
            End If
        End If
        'usuario

    End Sub
    Private Sub CalcularEdadMes()
        edadCateg = controlador.calcularEdadMeses(numForm)
    End Sub
    Private Sub CalcularEdad()
        edad = buscarEdadPaciente(numPaciente)
    End Sub

    Private Sub cbxAtencionPaciente_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cbxAtencionPaciente.SelectedIndexChanged
        Try
            If cbxAtencionPaciente.SelectedIndex > -1 Then
                Select Case cbxAtencionPaciente.SelectedIndex
                    Case 0
                        detalle = "ADULTO FEMENINO (SEXO F > 15 AÑOS)"
                        sexo = "F"
                        edadAtencion = 20
                    Case 1
                        detalle = "ADULTO MASCULINO (SEXO M > 15 AÑOS)"
                        sexo = "M"
                        edadAtencion = 20
                    Case 2
                        detalle = "PEDIATRICO FEMENINO ( SEXO F < 15 años)"
                        sexo = "F"
                        edadAtencion = 14
                    Case 3
                        detalle = "PEDIATRICO MASCULINO ( SEXO M < 15 años)"
                        sexo = "M"
                        edadAtencion = 14
                    Case 4
                        detalle = "GINECO OBSTETRICO (SEXO F)"
                        sexo = "F"
                        edadAtencion = 20
                End Select

                If RTrim(txtRut.Text) = "" Then
                    rut = "00000000-0"
                Else
                    rut = txtRut.Text
                End If

            End If

        Catch ex As Exception

        End Try

    End Sub
    Private Sub limpiarFormulario()
        gbESI.Enabled = False

        gbSignosVitales.Enabled = False
        habilitarIngresoSignosVitales(False)
        limpiarConsultaA()
        limpiarConsultas()
        limpiarVariables()
        OpC1.Checked = False
        OpC1.Enabled = False
        OpC2.Checked = False
        OpC2.Enabled = False
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub
    Private Sub rbAsi_Click(sender As System.Object, e As System.EventArgs) Handles rbAsi.Click
        consulta1 = "S"
        OpC1.Checked = True
        OpC1.Enabled = True
        gbSignosVitales.Enabled = False
        habilitarIngresoSignosVitales(False)
        limpiarConsultas()
        limpiarVariables()
        OpC2.Checked = False
        OpC2.Enabled = False
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False

        

    End Sub


    Private Sub rbAno_Click(sender As System.Object, e As System.EventArgs) Handles rbAno.Click
        consulta1 = "N"
        gbxPreguntaB.Enabled = True
        OpC1.Checked = False
        OpC1.Enabled = False
        OpC2.Checked = False
        OpC3.Checked = False
        OpC4.Checked = False
        OpC5.Checked = False
    End Sub


    

    Private Sub rbSi_Distresado_Click(sender As System.Object, e As System.EventArgs) Handles rbSi_Distresado.Click
        varDistresado = "S"
        OpC1.Checked = False
        OpC1.Enabled = True
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False

        gbSignosVitales.Enabled = False
        habilitarIngresoSignosVitales(False)

        If varDolorEva = "" Then
            limpiarGBDolor()
        End If
        If varibleAVDI = "" Then
            limpiarAVDI()
        End If

        limpiarConsultaC()
    End Sub

    Private Sub rbNo_Distresado_Click(sender As System.Object, e As System.EventArgs) Handles rbNo_Distresado.Click
        varDistresado = "N"
        grbDolor.Enabled = True
        If varDolorEva = "" Then
            limpiarGBDolor()
        Else
            grbC.Enabled = True
        End If
        If varibleAVDI = "" Then
            limpiarAVDI()
        End If
        limparBtnCategorizacion()
    End Sub

    Private Sub rbAlerta_Click(sender As System.Object, e As System.EventArgs) Handles rbAlerta.Click
        varibleAVDI = "A"
        If varDolorEva = "ME" And varDistresado = "N" Then
            grbC.Enabled = True
            limparBtnCategorizacion()
        Else
            If varDolorEva = "" And varDistresado = "N" Then
                limparBtnCategorizacion()
                Exit Sub
            End If
            If varDistresado = "" Then
                Exit Sub
            End If
            grbC.Enabled = False
            limpiarConsultaC()
            OpC1.Checked = False
            OpC1.Enabled = True
            OpC2.Checked = True
            OpC2.Enabled = True
            OpC3.Checked = False
            OpC3.Enabled = False
            OpC4.Checked = False
            OpC4.Enabled = False
            OpC5.Checked = False
            OpC5.Enabled = False
        End If
    End Sub

    Private Sub rbRespuestaVerbal_Click(sender As System.Object, e As System.EventArgs) Handles rbRespuestaVerbal.Click
        varibleAVDI = "V"
        limpiarConsultaC()
        limpiarConsultaD()

        OpC1.Checked = False
        OpC1.Enabled = True
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

    Private Sub rbRespondeDolor_Click(sender As System.Object, e As System.EventArgs) Handles rbRespondeDolor.Click
        varibleAVDI = "D"
        limpiarConsultaC()
        limpiarConsultaD()

        OpC1.Checked = False
        OpC1.Enabled = True
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

    Private Sub rbInconsciente_Click(sender As System.Object, e As System.EventArgs) Handles rbInconsciente.Click
        varibleAVDI = "I"
        limpiarConsultaC()
        limpiarConsultaD()

        OpC1.Checked = False
        OpC1.Enabled = True
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

   
    Private Sub rbDolorMayor_Click(sender As System.Object, e As System.EventArgs) Handles rbDolorMayor.Click
        varDolorEva = "MA"
        grbC.Enabled = False
        OpC1.Checked = False
        OpC1.Enabled = True
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
        limpiarConsultaC()
    End Sub

    Private Sub rbDolorMenor_Click(sender As System.Object, e As System.EventArgs) Handles rbDolorMenor.Click
        varDolorEva = "ME"
        If varibleAVDI = "A" And varDistresado = "N" Then
            grbC.Enabled = True
            limparBtnCategorizacion()
        Else
            grbC.Enabled = False
            limpiarConsultaC()
            OpC1.Checked = False
            OpC1.Enabled = True
            OpC2.Checked = True
            OpC2.Enabled = True
            OpC3.Checked = False
            OpC3.Enabled = False
            OpC4.Checked = False
            OpC4.Enabled = False
            OpC5.Checked = False
            OpC5.Enabled = False
        End If
    End Sub

   

    Private Sub rbCuno_Click(sender As System.Object, e As System.EventArgs) Handles rbCuno.Click
        consulta3 = "U"
        If edadCateg < 4 Then
            gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(False)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(True)
        ElseIf edadCateg > 36 Then
            gbSignosVitales.Enabled = False
            habilitarIngresoSignosVitales(False)
            habilitarAntecedentesEpidemia(False)
            OpC1.Enabled = True
            OpC2.Enabled = True
            OpC3.Enabled = True
            OpC4.Checked = True
            OpC4.Enabled = True
            OpC5.Checked = False
            OpC5.Enabled = False
        End If
    End Sub

    Private Sub rbCvarios_Click(sender As System.Object, e As System.EventArgs) Handles rbCvarios.Click
        consulta3 = "V"
        gbSignosVitales.Enabled = True
        habilitarIngresoSignosVitales(True)
        limpiarCategorizacion()
        If edadCateg < 4 Then
            habilitarAntecedentesEpidemia(False)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            habilitarAntecedentesEpidemia(True)
        ElseIf edadCateg > 36 Then
            habilitarAntecedentesEpidemia(False)
        End If
    End Sub

    Private Sub rbCninguno_Click(sender As System.Object, e As System.EventArgs) Handles rbCninguno.Click
        consulta3 = "N"
        If edadCateg < 4 Then
            gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(False)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(True)
        ElseIf edadCateg > 36 Then
            gbSignosVitales.Enabled = False
            habilitarIngresoSignosVitales(False)
            habilitarAntecedentesEpidemia(False)
            OpC3.Checked = False
            OpC2.Checked = False
            OpC1.Checked = False
            OpC4.Checked = False
            OpC5.Checked = True
            OpC5.Enabled = True
        End If
    End Sub


    Private Sub btnSignosVitales_Click(sender As System.Object, e As System.EventArgs) Handles btnSignosVitales.Click

        Dim fCardiaca As Boolean
        Dim fRespiratoria As Boolean
        Dim temPediatrica As String


        Dim usuario As CLS_Usuario = controlador.get_Usuario
        profesional = usuario.obtUsuario


        If Trim(txt_sat02.Text) = "" Then
            MsgBox("¡Es importante que ingrese la medición de saturometria del Paciente!", 16, "Categorización ESI")
            Exit Sub
        End If
        If Trim(txt_fc.Text) = "" Then
            MsgBox("¡Es importante que ingrese la medición de frecuencia cardiaca del Paciente!", 16, "Categorización ESI")
            Exit Sub
        End If
        If Trim(txt_fr.Text) = "" Then
            MsgBox("¡Es importante que ingrese la medición de frecuencia respiratoria del Paciente!", 16, "Categorización ESI")
            Exit Sub
        End If

        If Trim(txt_temp.Text) = "" And edadCateg < 180 Then
            MsgBox("¡Es importante que ingrese la temperatura del Paciente!", 16, "Categorización ESI")
            Exit Sub
        End If

        If edadCateg > 4 And edadCateg < 37 Then
            If origenFiebre = "" Then
                MsgBox("¡Es importante que ingrese esquema de inmunizaciones!", 16, "Categorización ESI")
                Exit Sub
            End If
            If esquemaInmuni = "" Then
                MsgBox("¡Es importante que ingrese si tiene fiebre de origen de origen no evidente a la evaluación!", 16, "Categorización ESI")
                Exit Sub
            End If
        End If

        fCardiaca = obtenerResultadoFrecuenciaCardiaca(Trim(txt_fc.Text), edadCateg)
        fRespiratoria = obtenerResultadoFrecuenciaRespiratoria(Trim(txt_fr.Text), edadCateg)

        If edadCateg < 180 Then
            temPediatrica = obtenerResultadoTPediatrica(Trim(txt_temp.Text), edadCateg)
        Else
            temPediatrica = ""
        End If


        presion = Trim(txt_pa.Text)
        pulso = Trim(txt_fc.Text)
        respiracion = Trim(txt_fr.Text)
        temperatura = Trim(txt_temp.Text)
        glasgow = "" 'Trim(txt_glasgow.Text)
        tempRectal = "" 'Trim(txt_temprec.Text)
        hgt = Trim(txt_hgt.Text)
        sat02 = Trim(txt_sat02.Text)
        eva = "" 'Trim(txt_eva.Text)



        controlador.guardarRegistroSignosVitalesESI(numForm, presion, pulso, respiracion, temperatura, tempRectal, hgt, glasgow, sat02, eva, fecha, hora,
                                                profesional, CLS_Registro.tipoRegistro.signosvitales)

        If edadCateg < 4 Then
            existeC2 = calcularEsiCasoA(fCardiaca, fRespiratoria, sat02, temPediatrica)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            existeC2 = calcularEsiCasoB(fCardiaca, fRespiratoria, sat02, temPediatrica, origenFiebre, esquemaInmuni)
        ElseIf edadCateg > 36 And edadCateg < 97 Then
            existeC2 = calcularEsiCasoC(fCardiaca, fRespiratoria, sat02)
        ElseIf edadCateg > 96 Then
            existeC2 = calcularEsiCasoD(fCardiaca, fRespiratoria, sat02)
        End If

        grbD.Enabled = True
        If existeC2 = "C2" Then
            rbDsi_Click(e, e)
        Else
            rbDno_Click(e, e)
        End If
    End Sub
    Private Function calcularEsiCasoA(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String, temPediatrica As String) As String
        Dim siVariablesTrue As String = ""
        Dim valorCategorizador As String = ""
        Dim satInteger As Integer

        satInteger = CInt(sat02)

        If satInteger < 92 Then
            siVariablesTrue = "S"
        End If
        If fCardiaca Then
            siVariablesTrue = "S"
        End If
        If fRespiratoria Then
            siVariablesTrue = "S"
        End If
        If temPediatrica = "C2" Then
            siVariablesTrue = "S"
        End If

        If siVariablesTrue = "" Then
            valorCategorizador = "C3"
        Else
            valorCategorizador = "C2"
        End If

        Return valorCategorizador
    End Function
    Private Function calcularEsiCasoB(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String, _
                                 temPediatrica As String, origenFiebre As String, esquemaInmuni As String) As String

        Dim siVariablesTrue As String = ""
        Dim valorCategorizador As String = ""
        Dim satInteger As Integer

        satInteger = CInt(sat02)



        If satInteger < 91 Then
            siVariablesTrue = "S"
        End If
        If fCardiaca Then
            siVariablesTrue = "S"
        End If
        If fRespiratoria Then
            siVariablesTrue = "S"
        End If
        If temPediatrica = "C2" Then
            siVariablesTrue = "S"
        End If

        If siVariablesTrue = "" Then
            If satInteger >= 92 Then
                If temPediatrica = "" Then
                    If origenFiebre = "SI" And esquemaInmuni = "SI" Then
                        valorCategorizador = "C3"
                    Else
                        Select Case consulta3
                            Case "N"
                                valorCategorizador = "C5"
                            Case "U"
                                valorCategorizador = "C4"
                            Case Else
                                valorCategorizador = "C4"
                        End Select
                    End If
                Else
                    Select Case consulta3
                        Case "N"
                            valorCategorizador = "C5"
                        Case "U"
                            valorCategorizador = "C4"
                        Case Else
                            valorCategorizador = "C4"
                    End Select
                End If
            End If
        Else
            valorCategorizador = "C2"
        End If
        Return valorCategorizador
    End Function
    Private Function calcularEsiCasoC(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String) As String
        Dim siVariablesTrue As String = ""
        Dim valorCategorizador As String = ""
        Dim satInteger As Integer

        satInteger = CInt(sat02)

        If satInteger < 92 Then
            siVariablesTrue = "S"
        End If
        If fCardiaca Then
            siVariablesTrue = "S"
        End If
        If fRespiratoria Then
            siVariablesTrue = "S"
        End If


        If siVariablesTrue = "" Then
            valorCategorizador = "C3"
        Else
            valorCategorizador = "C2"
        End If

        Return valorCategorizador

    End Function
    Private Function calcularEsiCasoD(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String) As String
        Dim siVariablesTrue As String = ""
        Dim valorCategorizador As String = ""
        Dim satInteger As Integer

        satInteger = CInt(sat02)
        If satInteger < 92 Then
            siVariablesTrue = "S"
        End If
        If fCardiaca Then
            siVariablesTrue = "S"
        End If
        If fRespiratoria Then
            siVariablesTrue = "S"
        End If


        If siVariablesTrue = "" Then
            valorCategorizador = "C3"
        Else
            valorCategorizador = "C2"
        End If

        Return valorCategorizador
    End Function

    Private Sub rbDsi_Click(sender As System.Object, e As System.EventArgs) Handles rbDsi.Click
        consulta4 = "S"
        rbDno.Checked = False
        rbDsi.Checked = True
        OpC1.Enabled = True
        OpC1.Checked = False
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC4.Checked = False
        OpC5.Checked = False
    End Sub

    Private Sub rbDno_Click(sender As System.Object, e As System.EventArgs) Handles rbDno.Click
        consulta4 = "N"
        rbDno.Checked = True
        rbDsi.Checked = False
        If existeC2 = "C2" Then
            habilitarCateg3()
        End If
        If existeC2 = "C3" Then
            habilitarCateg3()
        End If
        If existeC2 = "C4" Then
            habilitarCateg4()
        End If
        If existeC2 = "C5" Then
            habilitarCateg5()
        End If
        If existeC2 = "" Then
            habilitarCategoriasEsi()
        End If
    End Sub

    Private Sub bt_anClinicos_Click(sender As System.Object, e As System.EventArgs) Handles bt_anClinicos.Click
        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(paciente.obtNumPaciente, controlador, Me)
        CLS_Controlador.Abrir_Formulario(antClinicos, True)
        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(paciente.obtNumPaciente)
        If antecedClinicos IsNot Nothing Then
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

    Private Sub rbAdulto_Click(sender As System.Object, e As System.EventArgs) Handles rbAdulto.Click
        tipoAtencion = "01"
    End Sub

    Private Sub rbPediatrico_Click(sender As System.Object, e As System.EventArgs) Handles rbPediatrico.Click
        tipoAtencion = "02"
    End Sub

    Private Sub rbMaternal_Click(sender As System.Object, e As System.EventArgs) Handles rbMaternal.Click
        tipoAtencion = "03"
    End Sub

    Private Sub rbDental_Click(sender As System.Object, e As System.EventArgs) Handles rbDental.Click
        tipoAtencion = "05"
    End Sub

    Private Sub limpiarDatosPaciente()
        PAC_PAC_Rut.Text = "Label5"
        PAC_PAC_Nombre.Text = "Label5"
        PAC_NUM.Text = "Label13"
        PAC_CAR_NumerFicha.Text = "Label5"
        PAC_Edad.Text = "Label5"
        PAC_Unidad.Text = "Label7"
        numPaciente = 0

        Me.lb_diabetico.Visible = False
        Me.lb_alergico.Visible = False
        Me.lb_hipertenso.Visible = False
        
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        limpiarFormularioESI("BtnLimpiar")
    End Sub
    Private Sub limpiarFormularioESI(marca As String)
        limpiarDatosPaciente()
        limparTipoAtencion()
        limpiarEspera()
        limpiarConsultas()
        limpiarConsultaA()
        limpiarVariables()
        limparBtnCategorizacion()
        If marca = "BtnLimpiar" Then
            RPA_FOR_NumerFormu.Text = ""
        End If
        lb_QuienCategoriza.Text = "------------------"
        lblCategbtnCategVisual.Text = "."
        chbNO.Checked = False
        cbxAtencionPaciente.Enabled = False
        cbxAtencionPaciente.SelectedIndex = -1
        chbSI.Checked = False
        gbRut.Enabled = False
        txtRut.Text = ""
        lblCategbtnCategVisual.BackColor = SystemColors.Control
        gbESI.Enabled = False
        gbCategAnterior.Visible = False
        lblCat.Text = "."
        txt_detalleCateg.Text = ""
        gbSignosVitales.Enabled = False
        habilitarIngresoSignosVitales(False)
        habilitarAntecedentesEpidemia(False)
        chbNO.Enabled = True
    End Sub
    Private Sub limparTipoAtencion()
        rbAdulto.Checked = False
        rbPediatrico.Checked = False
        rbMaternal.Checked = False
        rbDental.Checked = False
    End Sub
    Private Sub limpiarEspera()
        rbSala.Checked = False
        rbAmbulancia.Checked = False
    End Sub


    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            EnterNumerForm()

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub EnterNumerForm()
        Dim existeCategorizacion As String
        Dim existeDau As String

        limpiarFormularioESI("EnterNumerForm")

        existeDau = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
        If existeDau = "si" Then
            existeCategorizacion = controlador.validaExisteCategorizacion(numForm)
            If existeCategorizacion = "si" Then
                buscarDatosSinIdentificacion(numForm)
            Else
                buscarDatosConIdentificacion(numForm)
            End If
        Else
            MsgBox("No existe DAU...", vbOKOnly, "Aviso de Atención")
            RPA_FOR_NumerFormu.Select()
            limpiarFormularioESI("BtnLimpiar")
            Exit Sub
        End If
    End Sub

    Private Sub buscarDatosSinIdentificacion(numForm As String)
        Dim datos As CLS_DatosPacEsiSinRut
        datos = controlador.buscarDatosSinIdentificacion(numForm)

        If Not datos Is Nothing Then
            chbNO.Checked = True
            cbxAtencionPaciente.Enabled = True

            cbxAtencionPaciente.SelectedValue = RTrim(datos.obtNumPaciente)
            numPaciente = datos.obtNumPaciente
           
            Select Case RTrim(datos.obtBoxAtencion)
                Case "01"
                    rbAdulto.Checked = True
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = False
                    rbDental.Checked = False
                Case "02"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = True
                    rbMaternal.Checked = False
                    rbDental.Checked = False
                Case "03"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = True
                    rbDental.Checked = False
                Case "05"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = True
                    rbDental.Checked = True
            End Select

            If datos.obtCategorizacion <> "" Then
                lblCat.Text = datos.obtCategorizacion
                desplegarColorCategorizacion(datos.obtCategorizacion)
            Else
                lblCat.Text = "S/I"
                lblCat.ForeColor = Color.Black
            End If
            gbCategAnterior.Visible = True
            gbESI.Enabled = True
            grbA.Enabled = True
        End If
    End Sub

    Private Sub buscarDatosConIdentificacion(numForm As String)
        Dim datosEsi As CLS_DatosPacienteEsi
        datosEsi = controlador.buscarDatosConIdentificacion(numForm)

        If Not datosEsi Is Nothing Then
            chbSI.Checked = True
            txtRut.Text = datosEsi.obtRut
            gbRut.Enabled = True

            PAC_PAC_Rut.Text = datosEsi.obtRut
            PAC_PAC_Nombre.Text = datosEsi.obtNombreCompleto
            PAC_NUM.Text = datosEsi.obtNumPaciente
            PAC_CAR_NumerFicha.Text = datosEsi.obtNumFicha
            PAC_Edad.Text = datosEsi.obtEdad
            PAC_Unidad.Text = datosEsi.obtUnidadEdad
            edad = Val(PAC_Edad.Text)
            numPaciente = datosEsi.obtNumPaciente
            buscarAntecedentesClinicos(datosEsi.obtNumPaciente)


            Select Case RTrim(datosEsi.obtBoxAtencion)
                Case "01"
                    rbAdulto.Checked = True
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = False
                    rbDental.Checked = False
                Case "02"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = True
                    rbMaternal.Checked = False
                    rbDental.Checked = False
                Case "03"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = True
                    rbDental.Checked = False
                Case "05"
                    rbAdulto.Checked = False
                    rbPediatrico.Checked = False
                    rbMaternal.Checked = True
                    rbDental.Checked = True
            End Select


            If datosEsi.obtCategorizacion <> "" Then
                lblCat.Text = datosEsi.obtCategorizacion
                desplegarColorCategorizacion(datosEsi.obtCategorizacion)
            Else
                lblCat.Text = "S/I"
                lblCat.ForeColor = Color.Black
            End If

            gbCategAnterior.Visible = True
            gbESI.Enabled = True
            grbA.Enabled = True

        End If

    End Sub
    Private Sub buscarAntecedentesClinicos(numPaciente As Integer)
        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(numPaciente)
        If antecedClinicos IsNot Nothing Then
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

    Private Sub desplegarColorCategorizacion(categorizacion As String)
        Select Case RTrim(categorizacion)
            Case "C1"
                lblCat.ForeColor = Color.Red
            Case "C2"
                lblCat.ForeColor = Color.Orange
            Case "C3"
                lblCat.ForeColor = Color.Yellow
            Case "C4"
                lblCat.ForeColor = Color.Green
            Case "C5"
                lblCat.ForeColor = Color.Cyan
        End Select

    End Sub

    Private Function buscarEdadPaciente(numPaciente As Integer) As Integer
        buscarEdadPaciente = controlador.buscarEdad(numPaciente)
    End Function

    Private Sub rbSala_Click(sender As System.Object, e As System.EventArgs) Handles rbSala.Click
        salaEspera = "01"
    End Sub

    Private Sub rbAmbulancia_Click(sender As System.Object, e As System.EventArgs) Handles rbAmbulancia.Click
        salaEspera = "03"
    End Sub

    Private Sub btnExcelCat_Click(sender As System.Object, e As System.EventArgs) Handles btnExcelCat.Click
        controlador.levantarReporteCategorizacion()
    End Sub

    Private Sub habilitarcbxAtencionPaciente()
        marcaSRut = "Si"
        chbNO.Enabled = False
        cbxAtencionPaciente.Enabled = True
    End Sub

    Private Sub rbEI_SI_Click(sender As System.Object, e As System.EventArgs) Handles rbEI_SI.Click
        esquemaInmuni = "SI"
    End Sub

    Private Sub rbEI_NO_Click(sender As System.Object, e As System.EventArgs) Handles rbEI_NO.Click
        esquemaInmuni = "NO"
    End Sub

    Private Sub rb_FiebreSI_Click(sender As System.Object, e As System.EventArgs) Handles rb_FiebreSI.Click
        origenFiebre = "SI"
    End Sub

    Private Sub rb_FiebreNO_Click(sender As System.Object, e As System.EventArgs) Handles rb_FiebreNO.Click
        origenFiebre = "NO"
    End Sub
    Private Sub habilitarCateg3()
        OpC1.Enabled = True
        OpC2.Enabled = True
        OpC3.Checked = True
        OpC3.Enabled = True
        OpC4.Enabled = False
        OpC4.Checked = False
        OpC5.Enabled = False
        OpC5.Checked = False
    End Sub
    Private Sub habilitarCateg4()
        OpC1.Enabled = True
        OpC2.Enabled = True
        OpC3.Enabled = True
        OpC4.Checked = True
        OpC4.Enabled = True
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

    Private Sub habilitarCateg5()
        OpC1.Enabled = True
        OpC2.Enabled = True
        OpC3.Enabled = True
        OpC4.Enabled = True
        OpC5.Checked = True
        OpC5.Enabled = True
    End Sub

    Private Sub habilitarAntecedentesEpidemia(varBool As Boolean)
        gb_AntEpidemia.Enabled = varBool
        rbEI_SI.Checked = False
        rbEI_NO.Checked = False
        rb_FiebreSI.Checked = False
        rb_FiebreNO.Checked = False
    End Sub
    Private Sub habilitarCategoriasEsi()
        OpC1.Enabled = True
        OpC2.Enabled = True
        OpC3.Enabled = True
        OpC4.Enabled = True
        OpC5.Enabled = True
    End Sub
End Class
Public Class FRM_DetCategorizacionMater

    Private controlador As CLS_Controlador
    Dim obj_Registro As FRM_RegistroAtencion
    Private dau As CLS_Dau
    Public numForm As String
    Private codigoHospital As String

    Private estado As String

    Private consulta1 As String
    Private consulta2 As String
    Private consulta3 As String
    Private consulta4 As String
    Private varibleAVDI As String
    Private varDistresado As String
    Private varDolorEva As String
    Private varSignosVitales As String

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
    Private salaEspera As String
    Private esquemaInmuni As String
    Private origenFiebre As String
    Private numUsuario As String
    Private existeC2 As String
    '--Datos Paciente
    Private numPaciente As Integer
    Private edad As Integer
    Private edadCateg As Integer

    '--Contador de tiempo
    Private tspn As New TimeSpan()
    Private _inicioCategorizacion As DateTime
    Private _tiempoCountDown As String

    '--Usuario categoriza
    Private userRutCategoriza As String

    Sub New(_controlador As CLS_Controlador, numero As Double, rutUser As String, obj_Formulario As Form)
        InitializeComponent()
        obj_Registro = obj_Formulario
        controlador = _controlador
        numForm = numero
        userRutCategoriza = rutUser
    End Sub
    Private Sub FRM_DetCategorizacion_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        generarTimerCountDown()
        BuscarHospital()
        EnterNumerForm()
        limpiarFormularioESI()
        CalcularEdad()
        CalcularEdadMes()
    End Sub

    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
    End Sub
    Private Sub CalcularEdadMes()
        edadCateg = controlador.calcularEdadMeses(numForm)
    End Sub
    Private Sub CalcularEdad()
        edad = buscarEdadPaciente(numPaciente)
    End Sub
    Private Sub EnterNumerForm()

        dau = controlador.cargaRegAtencionUrgencia(numForm)
        lb_QuienCategoriza.Text = dau.obtAtencionUrgencia.obtNombreCategorizador

        If dau.obtMotivConsu = 0 Then
            lbl_motivoAtencion.Text = "Accidente"
            lbl_motivoAtencionUbic.Text = dau.obtClaseAccGlosa

        Else
            lbl_motivoAtencion.Text = dau.obtMotConGlosa
            lbl_motivoAtencionUbic.Text = dau.obtMotUbicacionGlosa
        End If
        Me.lb_observacion.Text = dau.obtEnferText '         enferTextBD()


        dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)
        Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " _
            & dau.obtPaciente.obtApMaterno & " [Registro de Atención]"
        PAC_PAC_Rut.Text = dau.obtPaciente.obtRut
        PAC_PAC_Nombre.Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " & dau.obtPaciente.obtApMaterno 'obtNumPaciente
        PAC_NUM.Text = dau.obtPaciente.obtNumPaciente
        PAC_CAR_NumerFicha.Text = dau.obtPaciente.obtNumFicha
        PAC_Edad.Text = dau.obtPaciente.obtEdad
        PAC_Unidad.Text = dau.obtPaciente.obtUnidadEdad
        numPaciente = dau.obtPaciente.obtNumPaciente


        RPA_FOR_NumerFormu.Text = numForm
        habilitarFormularioESI()
        cargarDiscapacidadPaciente()

        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dau.obtPaciente.obtNumPaciente)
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
    Private Sub bt_anClinicos_Click(sender As System.Object, e As System.EventArgs) Handles bt_anClinicos.Click
        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(dau.obtPaciente.obtNumPaciente, controlador, obj_Registro)
        CLS_Controlador.Abrir_Formulario(antClinicos, True)
        Dim antecedClinicos As CLS_AntecedentesClinicos
        antecedClinicos = controlador.buscarAntecedentesClinicos(dau.obtPaciente.obtNumPaciente)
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

    Private Sub habilitarFormularioESI()
        gbESI.Enabled = True
        grbA.Enabled = True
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

    Private Sub limpiarConsultas()
        limpiarConsultaB()
        limpiarConsultaC()
        limpiarConsultaD()
    End Sub
    Private Sub limpiarVariables()
        consulta1 = ""
        consulta2 = ""
        varDistresado = ""
        varibleAVDI = ""
        varDolorEva = ""
        consulta3 = ""
        consulta4 = ""
        existeC2 = ""
        esquemaInmuni = ""
        origenFiebre = ""
        varSignosVitales = ""
    End Sub
    Private Sub limpiarConsultaB()
        gbxPreguntaB.Enabled = False
        limpiarGBDolor()
        limpiarGBDistresado()
        limpiarAVDI()
    End Sub
    Private Sub limpiarConsultaC()
        grbC.Enabled = False
        rbCninguno.Checked = False
        rbCuno.Checked = False
        rbCvarios.Checked = False
    End Sub
    Private Sub limpiarConsultaD()
        gbSignosVitales.Enabled = False
        gbT.Visible = False
        txt_temp.Text = ""
        gb_AntEpidemia.Visible = False
        limpiarValoresAntEpidemia()
        habilitarIngresoSignosVitales(False)

        'rbDsi.Checked = False
        'rbDno.Checked = False
    End Sub
    Private Sub limpiarValoresAntEpidemia()
        rbEI_SI.Checked = False
        rbEI_NO.Checked = False
        rb_FiebreSI.Checked = False
        rb_FiebreNO.Checked = False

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

    Private Sub rbSi_Distresado_Click(sender As System.Object, e As System.EventArgs) Handles rbSi_Distresado.Click
        varDistresado = "S"
        OpC1.Checked = False
        OpC1.Enabled = False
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
        habilitarTemperatura(False)
        habilitarAntecedentesEpidemia(False)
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
        If varibleAVDI = "A" And varDolorEva <> "MA" Then
            limparBtnCategorizacion()
            habilitarPreguntaC()
        End If
        'grbDolor.Enabled = True
        'If varDolorEva = "" Then
        '    limpiarGBDolor()
        'Else
        '    grbC.Enabled = True
        'End If
        'If varibleAVDI = "" Then
        '    limpiarAVDI()
        'End If
        'limparBtnCategorizacion()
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

    Private Sub rbAlerta_Click(sender As System.Object, e As System.EventArgs) Handles rbAlerta.Click
        varibleAVDI = "A"
        If varDolorEva = "ME" And varDistresado <> "S" Then
            If varDistresado = "" Then
                grbC.Enabled = False
            Else
                habilitarPreguntaC()
            End If
            limparBtnCategorizacion()
        Else
            If varDolorEva = "" And varDistresado = "N" Then
                limparBtnCategorizacion()
                Exit Sub
            End If
            If varDolorEva = "" And varDistresado = "" Then
                limparBtnCategorizacion()
                Exit Sub
            End If
            If varDistresado = "" Then
                Exit Sub
            End If
            grbC.Enabled = False
            limpiarConsultaC()
            OpC1.Enabled = False
            OpC2.Checked = True
            OpC2.Enabled = True
            OpC3.Enabled = False
            OpC4.Enabled = False
            OpC5.Enabled = False
        End If

    End Sub

    Private Sub rbRespuestaVerbal_Click(sender As System.Object, e As System.EventArgs) Handles rbRespuestaVerbal.Click
        varibleAVDI = "V"
        limpiarConsultaC()
        limpiarConsultaD()

        OpC1.Enabled = False
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Enabled = False
        OpC4.Enabled = False
        OpC5.Enabled = False
    End Sub

    Private Sub rbRespondeDolor_Click(sender As System.Object, e As System.EventArgs) Handles rbRespondeDolor.Click
        varibleAVDI = "D"
        limpiarConsultaC()
        limpiarConsultaD()

        OpC1.Checked = False
        OpC1.Enabled = False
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
        OpC1.Enabled = False
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub



    Private Sub rbCninguno_Click(sender As System.Object, e As System.EventArgs) Handles rbCninguno.Click
        consulta3 = "N"
        If varSignosVitales = "S" Then
            Exit Sub
        End If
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
            OpC1.Enabled = False
            OpC2.Enabled = False
            OpC3.Enabled = False
            OpC4.Enabled = False
            OpC5.Checked = True
            OpC5.Enabled = True
        End If
    End Sub

    Private Sub rbCuno_Click(sender As System.Object, e As System.EventArgs) Handles rbCuno.Click
        consulta3 = "U"
        If varSignosVitales = "S" Then
            Exit Sub
        End If
        If edadCateg < 4 Then
            ' gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(False)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            ' gbSignosVitales.Enabled = True
            habilitarIngresoSignosVitales(True)
            limpiarCategorizacion()
            habilitarAntecedentesEpidemia(True)
        ElseIf edadCateg > 36 Then
            gbSignosVitales.Enabled = False
            habilitarIngresoSignosVitales(False)
            habilitarAntecedentesEpidemia(False)
            OpC1.Enabled = False
            OpC2.Enabled = False
            OpC3.Enabled = False
            OpC4.Checked = True
            OpC4.Enabled = True
            OpC5.Enabled = False
        End If

    End Sub

    Private Sub rbCvarios_Click(sender As System.Object, e As System.EventArgs) Handles rbCvarios.Click
        consulta3 = "V"
        If varSignosVitales = "S" Then
            Exit Sub
        End If
        limpiarCategorizacion()
        habilitarConsultaEdad()

        'If edadCateg < 4 Then
        '    habilitarAntecedentesEpidemia(False)
        'ElseIf edadCateg > 3 And edadCateg < 37 Then
        '    habilitarAntecedentesEpidemia(True)
        'ElseIf edadCateg > 36 Then
        '    habilitarAntecedentesEpidemia(False)
        'End If
    End Sub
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

    'Private Sub rbDsi_Click(sender As System.Object, e As System.EventArgs)
    '    consulta4 = "S"
    '    rbDno.Checked = False
    '    rbDsi.Checked = True
    '    OpC1.Enabled = True
    '    OpC2.Checked = True
    '    OpC2.Enabled = True
    '    OpC3.Checked = False
    '    OpC4.Checked = False
    '    OpC5.Checked = False
    'End Sub

    'Private Sub rbDno_Click(sender As System.Object, e As System.EventArgs)
    '    consulta4 = "N"
    '    'rbDno.Checked = True
    '    'rbDsi.Checked = False
    '    If existeC2 = "C2" Then
    '        habilitarCateg3()
    '    End If
    '    If existeC2 = "C3" Then
    '        habilitarCateg3()
    '    End If
    '    If existeC2 = "C4" Then
    '        habilitarCateg4()
    '    End If
    '    If existeC2 = "C5" Then
    '        habilitarCateg5()
    '    End If
    '    If existeC2 = "" Then
    '        habilitarCategoriasEsi()
    '    End If
    'End Sub

    Private Sub btnSignosVitales_Click(sender As System.Object, e As System.EventArgs) Handles btnSignosVitales.Click
        Dim fCardiaca As Boolean
        Dim fRespiratoria As Boolean
        Dim temPediatrica As Boolean
        Dim tipoCaso As String = "N"

        varSignosVitales = "S"
        lblCategbtnCategVisual.Text = ""

        Dim usuario As CLS_Usuario = controlador.get_Usuario
        profesional = usuario.obtUsuario

        If consulta3 = "" Then
            MsgBox("¡Es que conteste cuantos recursos se necesitan!", 16, "Categorización ESI")
            Exit Sub
        End If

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

        If Trim(txt_temp.Text) = "" And edadCateg < 37 Then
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

        If edadCateg < 37 Then
            temPediatrica = obtenerResultadoTPediatrica(Trim(txt_temp.Text), edadCateg)
        Else
            temPediatrica = False
        End If


        presion = "" 'Trim(txt_pa.Text)
        glasgow = "" 'Trim(txt_glasgow.Text)
        tempRectal = "" 'Trim(txt_temprec.Text)
        hgt = "" 'Trim(txt_hgt.Text)
        eva = "" 'Trim(txt_eva.Text)
        sat02 = Trim(txt_sat02.Text)
        pulso = Trim(txt_fc.Text)
        respiracion = Trim(txt_fr.Text)
        temperatura = Trim(txt_temp.Text)


        controlador.guardarRegistroSignosVitalesESI(numForm, presion, pulso, respiracion, temperatura, tempRectal, hgt, glasgow, sat02, eva, fecha, hora,
                                                    profesional, CLS_Registro.tipoRegistro.signosvitales)


        If edadCateg < 4 Then
            existeC2 = calcularEsiCasoA(fCardiaca, fRespiratoria, sat02, temPediatrica)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            existeC2 = calcularEsiCasoB(fCardiaca, fRespiratoria, sat02, temPediatrica, origenFiebre, esquemaInmuni)
            tipoCaso = "S"
        ElseIf edadCateg > 36 And edadCateg < 97 Then
            existeC2 = calcularEsiCasoC(fCardiaca, fRespiratoria, sat02)
        ElseIf edadCateg > 96 Then
            calcularEsiCasoD(Trim(txt_fc.Text), Trim(txt_fr.Text), sat02)
            Exit Sub
        End If

        gbSignosVitales.Enabled = True
        If existeC2 = "C2" Then
            habilitarcateg2()
        Else
            If tipoCaso = "N" Then
                habilitarCateg3()
            Else
                Select Case existeC2
                    Case "C4"
                        habilitarCateg4()
                    Case "C5"
                        habilitarCateg5()
                    Case Else
                        habilitarCategoriaCasoB()
                End Select
            End If
        End If
    End Sub
    Private Function calcularEsiCasoA(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String, temPediatrica As Boolean) As String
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
        If temPediatrica Then
            siVariablesTrue = "S"
        End If

        If siVariablesTrue = "" Then
            valorCategorizador = "C3"
        Else
            valorCategorizador = "C2"
        End If

        Return valorCategorizador
    End Function
    Private Function calcularEsiCasoB(fCardiaca As Boolean, fRespiratoria As Boolean, sat02 As String,
                                 temPediatrica As Boolean, origenFiebre As String, esquemaInmuni As String) As String

        Dim siVarCardiaca As String = ""
        Dim siVarRespiratoria As String = ""
        Dim siVarSaturometria As String = ""
        Dim siVarTemperatura As String = ""
        Dim valorCategorizador As String = ""
        Dim satInteger As Integer

        satInteger = CInt(sat02)

        If satInteger < 92 Then
            siVarSaturometria = "S"
        End If
        If fCardiaca Then
            siVarCardiaca = "S"
        End If
        If fRespiratoria Then
            siVarRespiratoria = "S"
        End If
        If temPediatrica Then
            siVarTemperatura = "S"
        End If

        If siVarSaturometria = "S" Or siVarCardiaca = "S" Or siVarRespiratoria = "S" Then
            valorCategorizador = "C2"
        ElseIf siVarSaturometria = "" And siVarCardiaca = "" And siVarRespiratoria = "" Then
            If siVarTemperatura = "S" Then
                valorCategorizador = "C3"
            Else
                If origenFiebre = "NO" And esquemaInmuni = "NO" And consulta3 = "U" Then
                    valorCategorizador = "C4"
                ElseIf origenFiebre = "NO" And esquemaInmuni = "NO" And consulta3 = "N" Then
                    valorCategorizador = "C5"
                ElseIf origenFiebre = "SI" And esquemaInmuni = "SI" Then
                    valorCategorizador = "C3"
                Else
                    valorCategorizador = "C4"
                End If
            End If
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
    Private Sub calcularEsiCasoD(fCardiaca As String, fRespiratoria As String, sat02 As String)
        Dim siVariablesTrue As String = ""
        Dim variableN1 As String = ""
        Dim variableN2 As String = ""
        Dim variableN3 As String = ""
        Dim variableD1 As String = ""
        Dim variableD2 As String = ""
        Dim variableD3 As String = ""
        Dim variableA1 As String = ""
        Dim variableA2 As String = ""
        Dim variableA3 As String = ""

        Dim valorCategorizador As String = ""
        Dim satInteger As Integer
        Dim cardiaca As Integer
        Dim respiratoria As Integer


        satInteger = CInt(sat02)
        cardiaca = CInt(fCardiaca)
        respiratoria = CInt(fRespiratoria)

        Select Case satInteger
            Case Is >= 92
                variableN1 = "N"
            Case Is < 88
                variableA1 = "A"
            Case Else
                variableD1 = "D"
        End Select

        Select Case respiratoria
            Case Is < 20
                variableN2 = "N"
            Case Is >= 25
                variableA2 = "A"
            Case Else
                variableD2 = "D"
        End Select

        Select Case cardiaca
            Case Is < 100
                variableN3 = "N"
            Case Is >= 120
                variableA3 = "A"
            Case Else
                variableD3 = "D"
        End Select


        If variableA1 = "A" Or variableA2 = "A" Or variableA3 = "A" Then
            valorCategorizador = "C2"
        End If

        If variableN1 = "N" And variableN2 = "N" And variableN3 = "N" Then
            valorCategorizador = "C3"
        ElseIf variableN1 = "N" And variableN2 = "" And variableN3 = "" Then
            If variableD2 = "D" And variableD3 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        ElseIf variableN1 = "N" And variableN2 = "N" And variableN3 = "" Then
            If variableD3 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        ElseIf variableN1 = "N" And variableN2 = "" And variableN3 = "N" Then
            If variableD2 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        ElseIf variableN1 = "" And variableN2 = "N" And variableN3 = "N" Then
            If variableD1 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        ElseIf variableN1 = "" And variableN2 = "" And variableN3 = "N" Then
            If variableD1 = "D" And variableD2 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        ElseIf variableN1 = "" And variableN2 = "N" And variableN3 = "" Then
            If variableD1 = "D" And variableD3 = "D" Then
                valorCategorizador = "C3"
                siVariablesTrue = "S"
            End If
        End If

        If variableD1 = "D" And variableD2 = "D" And variableD3 = "D" Then
            valorCategorizador = "C2"
        End If

        If valorCategorizador = "C2" And siVariablesTrue = "" Then
            habilitarcateg2()
        End If
        If valorCategorizador = "C3" And siVariablesTrue = "" Then
            habilitarCateg3()
        End If
        If valorCategorizador = "C3" And siVariablesTrue = "S" Then
            habilitarCateg3CasoD
        End If
    End Sub


    Private Function obtenerResultadoFrecuenciaRespiratoria(fCardiaca As String, edad As Integer) As Boolean
        Dim fc As Integer = CInt(Trim(fCardiaca))

        Select Case edad
            Case Is < 3
                If fc < 50 Then
                    Return False
                Else
                    Return True
                End If
            Case 3 To 36
                If fc < 40 Then
                    Return False
                Else
                    Return True
                End If
            Case 37 To 96
                If fc < 30 Then
                    Return False
                Else
                    Return True
                End If
            Case Is > 96
                If fc < 20 Then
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
                If fr < 180 Then
                    Return False
                Else
                    Return True
                End If
            Case 3 To 36
                If fr < 160 Then
                    Return False
                Else
                    Return True
                End If
            Case 37 To 96
                If fr < 140 Then
                    Return False
                Else
                    Return True
                End If
            Case Is > 96
                If fr < 100 Then
                    Return False
                Else
                    Return True
                End If
            Case Else
                Return False
        End Select
    End Function
    Private Function obtenerResultadoTPediatrica(temperatura As String, edad As Integer) As Boolean

        Dim temp As Double = CDbl(Val(temperatura))

        Select Case edad
            Case Is < 3
                If temp < 38 Then
                    Return False
                Else
                    Return True
                End If
            Case 3 To 36
                If temp < 39 Then
                    Return False
                Else
                    Return True
                End If
            Case Else
                Return False
        End Select
    End Function
    Private Function buscarEdadPaciente(numPaciente As Integer) As Integer
        buscarEdadPaciente = controlador.buscarEdad(numPaciente)
    End Function
    Private Sub limpiarFormularioESI()
        limpiarConsultas()
        limpiarVariables()
        limparBtnCategorizacion()
        lb_QuienCategoriza.Text = "------------------"
        lblCategbtnCategVisual.Text = "."
        lblCategbtnCategVisual.BackColor = SystemColors.Control
        'gbSignosVitales.Enabled = False
        habilitarIngresoSignosVitales(False)
        gb_AntEpidemia.Enabled = False
        'txt_detalleCateg.Text = ""
        rbAsi.Checked = False
        rbAno.Checked = False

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

    Private Sub btn_grabarCateg_Click(sender As System.Object, e As System.EventArgs) Handles btn_grabarCateg.Click

        Dim detalleCategorizacion As String

        lblCategbtnCategVisual.Visible = True

        If userRutCategoriza = "1-9" Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            numUsuario = buscarCodigo.numCodigo
            If numUsuario = "" Then
                MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
                Exit Sub
            Else
                userRutCategoriza = buscarCodigo.rutUser
            End If
        End If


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

        salaEspera = "01"
        detalleCategorizacion = Trim("")

        estado = controlador.grabaCategorizacionESI(categorizacion, numForm, detalleCategorizacion, userRutCategoriza, salaEspera,
                                                    consulta1, consulta2, consulta3, consulta4, varibleAVDI, varDistresado, varDolorEva)
        If estado = "no" Then
            MessageBox.Show("No se encontró DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
            Exit Sub
        Else
            Timer1.Stop()
            If _tiempoCountDown.Length = 6 Then
                _tiempoCountDown = "0 :" + _tiempoCountDown
            End If
            numForm = RTrim(RPA_FOR_NumerFormu.Text)
            lb_QuienCategoriza.Text = controlador.buscarNombreCategorizador(userRutCategoriza)
            controlador.ingresarCountDown(numForm, LBL_TimerCountDown.Text, _tiempoCountDown)
            MessageBox.Show("Categorización grabada correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
        End If
    End Sub

    Private Sub Cmd_Salir_Click_1(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Call obj_Registro.buscarNumerForm()
        Me.Dispose()
    End Sub

    Private Sub FRM_DetCategorizacionMater_FormClosing(sender As System.Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Call obj_Registro.buscarNumerForm()
        Me.Dispose()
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
    Private Sub habilitarcateg2()
        OpC1.Enabled = False
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Enabled = False
        OpC4.Enabled = False
        OpC5.Enabled = False
    End Sub
    Private Sub habilitarCateg3()
        OpC1.Enabled = False
        OpC2.Enabled = False
        OpC3.Checked = True
        OpC3.Enabled = True
        OpC4.Enabled = False
        OpC5.Enabled = False
    End Sub
    Private Sub habilitarCateg3CasoD()
        OpC1.Enabled = False
        OpC2.Enabled = True
        OpC3.Checked = True
        OpC3.Enabled = True
        OpC4.Enabled = False
        OpC5.Enabled = False
    End Sub
    Private Sub habilitarCateg4()
        OpC1.Enabled = False
        OpC2.Enabled = False
        OpC3.Enabled = False
        OpC4.Checked = True
        OpC4.Enabled = True
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

    Private Sub habilitarCateg5()
        OpC1.Enabled = False
        OpC2.Enabled = False
        OpC3.Enabled = False
        OpC4.Enabled = False
        OpC5.Checked = True
        OpC5.Enabled = True
    End Sub
    Private Sub habilitarCategoriaCasoB()
        OpC1.Enabled = False
        OpC2.Enabled = False
        OpC3.Enabled = True
        OpC3.Checked = True
        OpC4.Enabled = True
        OpC5.Enabled = True
    End Sub
    Private Sub habilitarAntecedentesEpidemia(varBool As Boolean)
        If varBool Then
            gb_AntEpidemia.Visible = True
        Else
            gb_AntEpidemia.Visible = False
        End If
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

    Private Sub cargarDiscapacidadPaciente()
        Dim discapacidad As String

        discapacidad = controlador.buscarDetalleDiscapacidad(dau.obtPaciente.obtNumPaciente)
        If discapacidad = "" Then
            lbldiscapacidad.Text = "Ninguna"
        Else
            lbldiscapacidad.Text = discapacidad
        End If
        lbldiscapacidad.Visible = True
    End Sub
    Private Sub habilitarPreguntaC()
        grbC.Enabled = True
        If edadCateg < 37 Then
            habilitarConsultaEdad()
        End If

    End Sub
    Private Sub habilitarConsultaEdad()
        gbSignosVitales.Enabled = True
        habilitarIngresoSignosVitales(True)
        If edadCateg < 4 Then
            habilitarAntecedentesEpidemia(False)
            habilitarTemperatura(True)
        ElseIf edadCateg > 3 And edadCateg < 37 Then
            habilitarAntecedentesEpidemia(True)
            habilitarTemperatura(True)
        ElseIf edadCateg >= 37 Then
            habilitarAntecedentesEpidemia(False)
            habilitarTemperatura(False)
        End If
    End Sub
    Private Sub habilitarIngresoSignosVitales(varbool As Boolean)
        gbFC.Enabled = varbool
        gbFR.Enabled = varbool
        gbSat.Enabled = varbool
        txt_fc.Text = ""
        txt_fr.Text = ""
        txt_sat02.Text = ""
    End Sub


    Private Sub habilitarTemperatura(varbool As Boolean)
        gbT.Visible = varbool
        gbT.Enabled = varbool
        txt_temp.Text = ""
    End Sub

    Private Sub txt_sat02_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_sat02.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_fr_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_fr.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_fc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_fc.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub


    Private Sub rbDolorMayor_Click(sender As Object, e As EventArgs) Handles rbDolorMayor.Click
        varDolorEva = "MA"
        If Me.varibleAVDI = "A" And Me.varDistresado <> "S" Then
            grbC.Enabled = False
            limpiarConsultaC()
            habilitarAntecedentesEpidemia(False)
            habilitarIngresoSignosVitales(False)
            habilitarTemperatura(False)
        End If
        OpC1.Checked = False
        OpC1.Enabled = False
        OpC2.Checked = True
        OpC2.Enabled = True
        OpC3.Checked = False
        OpC3.Enabled = False
        OpC4.Checked = False
        OpC4.Enabled = False
        OpC5.Checked = False
        OpC5.Enabled = False
    End Sub

    Private Sub rbDolorMenor_Click(sender As Object, e As EventArgs) Handles rbDolorMenor.Click
        varDolorEva = "ME"
        If Me.varibleAVDI = "A" Then
            If Me.varDistresado = "S" Then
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
            Else
                If varDistresado = "N" Then
                    habilitarPreguntaC()
                End If
                limparBtnCategorizacion()
            End If
        End If
    End Sub
    Public Sub NumerosyDecimal(ByVal CajaTexto As Windows.Forms.TextBox, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf e.KeyChar = "." And Not CajaTexto.Text.IndexOf(".") Then
            e.Handled = True
        ElseIf e.KeyChar = "." Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txt_temp_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_temp.KeyPress
        NumerosyDecimal(txt_temp, e)
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        'tspn = tspn.Add(New TimeSpan(0, 0, 1))
        tspn = controlador.getTiempo.getFeCompleta - _inicioCategorizacion
        LBL_TimerCountDown.Text = String.Format(" {0} Mins : {1} Secs", tspn.Minutes, tspn.Seconds)
        _tiempoCountDown = String.Format("{0} : {1} ", tspn.Minutes, tspn.Seconds)

    End Sub
    Private Sub generarTimerCountDown()
        ' tspn = New TimeSpan(0, CInt(0), 0)
        _inicioCategorizacion = controlador.getTiempo.getFeCompleta
        Timer1.Enabled = True
    End Sub

    Private Sub Btn_antecedPaciente_Click(sender As Object, e As EventArgs) Handles Btn_antecedPaciente.Click
        Dim antecedentes As FRM_AntecedentesPac = New FRM_AntecedentesPac(controlador)
        CLS_Controlador.Abrir_Formulario(antecedentes, True)
    End Sub
End Class
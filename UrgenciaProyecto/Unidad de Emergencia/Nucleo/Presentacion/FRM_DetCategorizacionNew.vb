Public Class FRM_DetCategorizacionNew

    Private controlador As CLS_Controlador
    Dim obj_Registro As FRM_Categorizacion
    Private dau As CLS_Dau
    Private numForm As String
    Private codigoHospital As String
    Sub New(ByVal _controlador As CLS_Controlador, ByVal numero As Double, ByVal obj_Formulario As Form)
        InitializeComponent()
        obj_Registro = obj_Formulario
        controlador = _controlador
        numForm = numero
    End Sub
    Private Sub FRM_DetCategorizacion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BuscarHospital()
        EnterNumerForm()
        cargaGrillaSignosVitales()
    End Sub

    Private Sub BuscarHospital()
        codigoHospital = controlador.ObtCodigoHospital()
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

        txt_registro_enfermeria.Text = dau.obtAtencionUrgencia.obtRegistroEnfermeria
        txt_detalleCateg.Text = dau.obtAtencionUrgencia.obtCategManual


        If dau.obtAtencionUrgencia.obtCategorizacion = "C1" Then
            OpC1.Checked = True
        End If
        If dau.obtAtencionUrgencia.obtCategorizacion = "C2" Then
            OpC2.Checked = True
        End If
        If dau.obtAtencionUrgencia.obtCategorizacion = "C3" Then
            OpC3.Checked = True
        End If
        If dau.obtAtencionUrgencia.obtCategorizacion = "C4" Then
            OpC4.Checked = True
        End If
        If dau.obtAtencionUrgencia.obtCategorizacion = "C5" Then
            OpC5.Checked = True
        End If


    End Sub
    Private Sub Cmd_Salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmd_Salir.Click
        Call obj_Registro.buscarPacientesCategorizar()
        ' Call obj_Registro.buscarPacientesRECategorizar()
        Me.Dispose()
    End Sub



    Private Sub bt_anClinicos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bt_anClinicos.Click
        Dim antClinicos As FRM_AntecedentesClinicos = New FRM_AntecedentesClinicos(dau.obtPaciente.obtNumPaciente, controlador)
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

    Private Sub Btn_antecedPaciente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_antecedPaciente.Click
        Dim antecedentes As FRM_AntecedentesPac = New FRM_AntecedentesPac(controlador)
        CLS_Controlador.Abrir_Formulario(antecedentes, True)
    End Sub


    Private Sub Agregar_SignosVitales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Agregar_SignosVitales.Click
        AgregarSignosVitales("add", Nothing)
    End Sub
    Public Sub AgregarSignosVitales(ByVal modo As String, ByVal grilla As DataGridView)
        Dim agregarSignosVitales As FRM_AgregarSignosVitales = New FRM_AgregarSignosVitales(numForm, modo, grilla, controlador)
        CLS_Controlador.Abrir_Formulario(agregarSignosVitales, True)
        cargaGrillaSignosVitales()
    End Sub


    Private Sub Quitar_SignosVitales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Quitar_SignosVitales.Click
        EliminarRegistro(RAU_GrillaSignosVitales, CLS_Registro.tipoRegistro.signosvitales)
    End Sub
    Private Sub EliminarRegistro(ByVal grilla As DataGridView, ByVal tipoRegistro As CLS_Registro.tipoRegistro)
        If grilla.SelectedCells.Count > 0 Then
            If grilla.CurrentRow.Cells(0).Value IsNot Nothing Then
                Dim respuesta As DialogResult = MessageBox.Show("¿Realmente desea eliminar el registro seleccionado?", "Aviso de Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)
                If respuesta = Windows.Forms.DialogResult.Yes Then
                    controlador.eliminarRegistro(numForm, grilla.CurrentRow.Cells(0).Value)
                    cargaGrillaRegistros(grilla, tipoRegistro)

                End If
            End If
        End If
    End Sub
    Private Sub cargaGrillaPretacionesRealizadas()

    End Sub

    Private Sub btn_grRegEnfermeria_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_grRegEnfermeria.Click
        Dim estado As String = ""
        If Trim(txt_registro_enfermeria.Text) <> "" Then
            estado = controlador.grabaRegEnfermeriaRegistroAtencion(numForm, Trim(txt_registro_enfermeria.Text))

        Else
            MsgBox("¡ No puede enviar el campo vacío !", 16, "Grabacion")
            Exit Sub
        End If
        If Trim(estado) = "no" Then
            MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "Grabacion")
            Exit Sub
        Else
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabacion")
                EnterNumerForm()
            End If
        End If
    End Sub

    Private Sub btn_grabarCateg_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_grabarCateg.Click
        Dim quienCategroriza As String

        quienCategroriza = controlador.get_Usuario.obtRut

        Dim categorizacion As String = ""
        If OpC1.Checked = True Then
            categorizacion = "C1"
        End If
        If OpC2.Checked = True Then
            categorizacion = "C2"
        End If
        If OpC3.Checked = True Then
            categorizacion = "C3"
        End If
        If OpC4.Checked = True Then
            categorizacion = "C4"
        End If
        If OpC5.Checked = True Then
            categorizacion = "C5"
        End If


        Dim estado As String = controlador.grabaCategorizacion(categorizacion, numForm, txt_detalleCateg.Text, quienCategroriza, "02")
        If estado = "no" Then
            MessageBox.Show("No se encontró DAU", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Error, _
                                MessageBoxDefaultButton.Button1)
        Else

            MessageBox.Show("Categorización grabada correctamente.", "Aviso de Atención", MessageBoxButtons.OK, MessageBoxIcon.Information, _
                                MessageBoxDefaultButton.Button1)
        End If
    End Sub
    Private Sub cargaGrillaSignosVitales()
        cargaGrillaRegistros(RAU_GrillaSignosVitales, CLS_Registro.tipoRegistro.signosvitales)
    End Sub
    Private Sub cargaGrillaRegistros(ByVal grilla As DataGridView, ByVal tipoRegistro As CLS_Registro.tipoRegistro)
        Dim listaRegistros As List(Of CLS_Registro)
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
                If tipoRegistro = CLS_Registro.tipoRegistro.signosvitales Then
                    Dim signosVitales As CLS_SignosVitales = registro
                    grilla.Item(5, i).Value = signosVitales.obtPresion
                    grilla.Item(6, i).Value = signosVitales.obtPulso
                    grilla.Item(7, i).Value = signosVitales.obtRespiracion
                    grilla.Item(8, i).Value = signosVitales.obtTemperatura
                    grilla.Item(9, i).Value = signosVitales.obtGlasgow
                    grilla.Item(10, i).Value = signosVitales.obtTempRectal
                    grilla.Item(11, i).Value = signosVitales.obtTempGlicemia
                    grilla.Item(12, i).Value = signosVitales.obtsat02
                    grilla.Item(13, i).Value = signosVitales.obteva
                End If

            Next
            grilla.ClearSelection()
        End If
    End Sub

    Private Sub txt_detalleCateg_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_detalleCateg.TextChanged

    End Sub

    Private Sub Btn_ImprimirDato100_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_ImprimirDato100.Click

        Select Case Trim(codigoHospital)
            Case "103", "103", "350", "102", "104"
                controlador.levantarReporteDau("DauPImpTaltal.rpt", numForm)

            Case "101"
                controlador.levantarReporteDau("DauPImp.rpt", numForm)
            Case Else
                controlador.levantarReporteDau("DauPImp.rpt", numForm)
        End Select

    End Sub

    Private Sub Btn_ImprimirDato_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_ImprimirDato.Click

        Select Case Trim(codigoHospital)
            Case "103", "103", "350", "102", "104"
                controlador.levantarReporteDau("DauImpTaltal.rpt", numForm)

            Case "101"
                controlador.levantarReporteDau("DauImp.rpt", numForm)
            Case Else
                controlador.levantarReporteDau("DauImp.rpt", numForm)
        End Select

    End Sub
End Class
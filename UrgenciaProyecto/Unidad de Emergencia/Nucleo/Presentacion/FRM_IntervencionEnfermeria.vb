Imports System.Text.RegularExpressions
Imports System.Windows.Forms.KeyPressEventArgs
Public Class FRM_IntervencionEnfermeria

    Private controlador As CLS_Controlador
    Private numForm As String
    'listado global que permita almacenar los cuidados de intervencion de enfermeria seleccionados
    Private listaCuidados As List(Of Tuple(Of String, String))
    Private listaRadioUnaVez As List(Of Boolean)
    Private listaRadioPeriodicamente As List(Of Boolean)
    Private ReadOnly frmRegistroAtencion As FRM_RegistroAtencion
    Private frmElegirIntervencion As FRM_ElegirIntervencion

    Private Sub FRM_IntervencionEnfermeria_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cambiarFormatoDateTimePicker(dtpFechaInicioMonitorizacion)
        cambiarFormatoDateTimePicker(dtpFechaInicioControlGlasgow)
        cambiarFormatoDateTimePicker(dtpFechaInicioAspiracionSecreciones)
        cambiarFormatoDateTimePicker(dtpFechaInicioVerificarFijacion)
        cambiarFormatoDateTimePicker(dtpFechaInicioVigilancia)
        cambiarFormatoDateTimePicker(dtpFechaInicioRevisionBrazalete)
        cambiarFormatoDateTimePicker(dtpFechaInicioValoracionInspeccion)
        cambiarFormatoDateTimePicker(dtpFechaInicioVvpPermeable)
        cambiarFormatoDateTimePicker(dtpFechaInicioAplicacionEscalaCaida)
        cambiarFormatoDateTimePicker(dtpFechaInicioAplicacionEscalaLpp)
        cambiarFormatoDateTimePicker(dtpFechaInicioEducacionApoyo)
        cambiarFormatoDateTimePicker(dtpFechaInicioBajadaMedicamento)
        cambiarFormatoDateTimePicker(dtpFechaInicioHoraCuracion)
        cambiarFormatoDateTimePicker(dtpFechaInicioValoracionPiel)
        expandirModalIntervencionEnfermeria()
        If frmRegistroAtencion.dgIntervencionesSolicitadas.Rows.Count > 0 Then
            For Each row As DataGridViewRow In invertirListaIntervencion(frmRegistroAtencion.dgIntervencionesSolicitadas)
                Dim cuidado As String = row.Cells(4).Value.ToString().Trim().ToLower()
                Select Case cuidado.Replace("(sos)", "").ToLower().Trim()
                    Case chkMonitorizacion.Text.ToLower()
                        pnlUltimaintervencionMonitorizacion.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaintervencionMonitorizacion, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkControlGlasgow.Text.ToLower()
                        pnlUltimaIntervencionControlGlasgow.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionControlGlasgow, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkAspiracionSecreciones.Text.ToLower()
                        pnlUltimaIntervencionAspiracionSecreciones.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionAspiracionSecreciones, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkVerificarFijacion.Text.ToLower()
                        pnlUltimaIntervencionVerificarFijacion.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionVerificarFijacion, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkVigilancia.Text.ToLower()
                        pnlUltimaIntervencionVigilancia.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionVigilancia, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkRevisionBrazalete.Text.ToLower()
                        pnlUltimaIntervencionRevisionBrazalete.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionRevisionBrazalete, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkValoracionInspeccion.Text.ToLower()
                        pnlUltimaIntervencionValoracionInspeccion.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionValoracionInspeccion, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkVvpPermeable.Text.ToLower()
                        pnlUltimaIntervencionVvpPermeable.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionVvpPermeable, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkHoraCuracion.Text.ToLower()
                        pnlUltimaIntervencionHoraCuracion.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionHoraCuracion, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkAplicacionEscalaCaida.Text.ToLower()
                        pnlUltimaIntervencionBajadaMedicamento.Location = New Point(198, 461)
                        pnlUltimaIntervencionBajadaMedicamento.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionBajadaMedicamento, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkAplicacionEscalaLpp.Text.ToLower()
                        pnlUltimaIntervencionAplicacionEscalaLpp.Visible = True
                        pnlUltimaIntervencionAplicacionEscalaLpp.Location = New Point(187, 386)
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionAplicacionEscalaLpp, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkEducacionApoyo.Text.ToLower()
                        pnlUltimaIntervencionEducacion.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionEducacion, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkBajadaMedicamento.Text.ToLower()
                        pnlUltimaIntervencionBajadaMedicamento.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionBajadaMedicamento, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkValoracionPiel.Text.ToLower()
                        pnlUltimaIntervencionValoracionPiel.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionValoracionPiel, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                End Select
            Next
        End If
    End Sub

    Sub New(_numForm As String, _controlador As CLS_Controlador, _frmRegistroAtencion As FRM_RegistroAtencion, _frmElegirIntervencion As FRM_ElegirIntervencion)
        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        controlador = _controlador
        numForm = _numForm
        listaCuidados = New List(Of Tuple(Of String, String))
        listaRadioUnaVez = New List(Of Boolean)
        listaRadioPeriodicamente = New List(Of Boolean)
        frmRegistroAtencion = _frmRegistroAtencion
        frmElegirIntervencion = _frmElegirIntervencion
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
    End Sub
    Private Sub btnCancelarIntervencionEnfermeria_Click(sender As Object, e As EventArgs) Handles btnCancelarIntervencionEnfermeria.Click
        Me.Dispose()
    End Sub
    Private Sub checkMonitorizacion_CheckedChanged(sender As Object, e As EventArgs) Handles chkMonitorizacion.CheckedChanged
        If chkMonitorizacion.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkMonitorizacion.Name, chkMonitorizacion.Text))
            pnlMonitorizacion.Enabled = True
        Else
            hideInputsMonitorizacion()
            If listaCuidados.Count > 0 Then
                Dim indice As Integer
                For i As Integer = 1 To listaCuidados.Count
                    indice = i - 1
                    Dim cuidado As String = listaCuidados(indice).Item1
                    If (cuidado = chkMonitorizacion.Name) Then
                        listaCuidados.RemoveAt(indice)
                        Exit For
                    End If
                Next
            End If
            expandirModalIntervencionEnfermeria()
            pnlMonitorizacion.Enabled = False
        End If
    End Sub

    Private Sub radioMonitorizacionHoraFija_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezMonitorizacion.CheckedChanged
        If radioUnaVezMonitorizacion.Checked Then
            lblHoraInicioMonitorizacion.Visible = True
            txtHoraMonitorizacion.Text = ""
            txtHoraMonitorizacion.Visible = True
            lblCadaMonitorizacion.Visible = False
            txtCadaMonitorizacion.Visible = False
            lblCadaMonitorizacion.Visible = False
            lblNumeroDiasMonitorizacion.Visible = False
            txtNumeroDiasMonitorizacion.Visible = False
            lblFechaInicioMonitorizacion.Visible = True
            dtpFechaInicioMonitorizacion.Visible = True
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioMonitorizacionMasHoras_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteMonitorizacion.CheckedChanged
        If radioPeriodicamenteMonitorizacion.Checked Then
            lblHoraInicioMonitorizacion.Visible = True
            txtHoraMonitorizacion.Text = ""
            txtCadaMonitorizacion.Text = ""
            txtCadaMonitorizacion.Visible = True
            txtHoraMonitorizacion.Visible = True
            lblCadaMonitorizacion.Visible = True
            lblNumeroDiasMonitorizacion.Visible = True
            txtNumeroDiasMonitorizacion.Visible = True
            txtNumeroDiasMonitorizacion.Text = ""
            lblFechaInicioMonitorizacion.Visible = True
            dtpFechaInicioMonitorizacion.Visible = True
            txtNumeroDiasMonitorizacion.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub btnGuardarIntervencionEnfermeria_Click(sender As Object, e As EventArgs) Handles btnGuardarIntervencionEnfermeria.Click
        Try
            guardarIntervencionTecnicoParamedico(listaCuidados)
        Catch ex As Exception

        End Try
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

    Private Sub txtPeridicidadMonitorizacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtCadaMonitorizacion.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 49 Or Asc(e.KeyChar) > 57 Then
                MsgBox("Debe ingresar valor numérico mayor a cero")
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub txtTurnoMonitorizacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasMonitorizacion.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoControlGlasgow_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasControlGlasgow.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub

    Private Sub txtTurnoAspiracionSecreciones_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasAspiracionSecreciones.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoVerificarFijacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasVerificarFijacion.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoVigilancia_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasVigilancia.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoRevisionBrazalete_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasRevisionBrazalete.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoCuracion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasValoracionInspeccion.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoRevisionContencion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasVvpPermeable.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoAplicacionEscalaCaida_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasAplicacionEscalaCaida.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoAplicacionEscalaLpp_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasAplicacionEscalaLpp.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoEducacionApoyo_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasEducacionApoyo.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoEntregaInformacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasBajadaMedicamento.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub

    Private Sub bloquearLetrasyCeroTxtNumeroDias(e As KeyPressEventArgs)
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 49 Or Asc(e.KeyChar) > 57 Then
                MsgBox("Debe ingresar valor numérico mayor a cero")
                e.Handled = True
            End If
        End If
    End Sub
    Private Function ValidateDatosIngresoIntervencion(hora As MaskedTextBox, periodicidad As String, cuidado As String, turno As String, fechaInicio As DateTime, tipo As String) As Boolean
        Dim result As Boolean = False
        Dim hoy As DateTime = DateTime.Now
        If (tipo = "una sola vez") Then
            If Not (IsMaskedTextBoxEmpty(hora)) Then
                If (IsValidTimeFormat(hora.Text)) Then
                    Dim horaMinutos As String() = hora.Text.Split(":")
                    Dim horarioAtencion As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                    If (horarioAtencion >= hoy) Then
                        result = True
                    ElseIf (chkHabilitarFechaHoraAnterior.Checked) Then
                        result = True
                    Else
                        result = False
                        MsgBox($"Para ingresar fecha/hora anterior a la actual debe habilitar la opción en {cuidado}", MsgBoxStyle.Exclamation)
                    End If
                Else
                    result = False
                    MsgBox($"Debe seleccionar hora para la {cuidado}", MsgBoxStyle.Exclamation)
                End If
            Else
                MsgBox($"Debe ingresar hora {cuidado}", MsgBoxStyle.Exclamation)
            End If
        ElseIf (tipo = "periodicamente") Then
            If (periodicidad <> "" And Not (IsMaskedTextBoxEmpty(hora)) And turno <> "") Then
                result = False
                If (Integer.Parse(periodicidad) > 0 Or Integer.Parse(turno) > 0) Then
                    If (Integer.Parse(periodicidad) <= 24) Then
                        If (Integer.Parse(turno) <= 5) Then
                            Dim horaMinutos As String() = hora.Text.Split(":")
                            Dim horarioAtencion As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                            If (horarioAtencion >= hoy) Then
                                result = True
                            ElseIf (chkHabilitarFechaHoraAnterior.Checked) Then
                                result = True
                            Else
                                result = False
                                MsgBox($"Para ingresar fecha/hora anterior a la actual debe habilitar la opción en {cuidado}", MsgBoxStyle.Exclamation)
                            End If
                        Else
                            result = False
                            MsgBox($"Número de días debe ser mínimo 1 y máximo 5 en {cuidado}", MsgBoxStyle.Exclamation)
                        End If
                    Else
                        result = False
                        MsgBox($"Debe ingresar una periodicidad máximo 24 horas en {cuidado}", MsgBoxStyle.Exclamation)
                    End If
                Else
                    result = False
                    MsgBox($"Periodidicad y/o numero de días deben ser mayor a 0 en {cuidado}", MsgBoxStyle.Exclamation)
                End If
            Else
                result = False
                MsgBox($"Debe ingresar hora, periodicidad y/o cantidad de días en {cuidado}", MsgBoxStyle.Exclamation)
            End If
        ElseIf (tipo = "SOS") Then
        End If
        Return result
    End Function

    Private Sub hideInputsMonitorizacion()
        lblFechaInicioMonitorizacion.Visible = False
        dtpFechaInicioMonitorizacion.Visible = False
        lblHoraInicioMonitorizacion.Visible = False
        dtpFechaInicioMonitorizacion.Visible = False
        lblHoraInicioMonitorizacion.Visible = False
        txtHoraMonitorizacion.Visible = False
        lblCadaMonitorizacion.Visible = False
        txtCadaMonitorizacion.Visible = False
        lblNumeroDiasMonitorizacion.Visible = False
        txtNumeroDiasMonitorizacion.Visible = False
        radioPeriodicamenteMonitorizacion.Checked = False
        radioUnaVezMonitorizacion.Checked = False
        chkMonitorizacion.Checked = False
    End Sub

    Private Sub radioUnaVezControlGlasgow_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezControlGlasgow.CheckedChanged
        If radioUnaVezControlGlasgow.Checked Then
            lblFechaInicioControlGlasgow.Visible = True
            dtpFechaInicioControlGlasgow.Visible = True
            lblHoraControlGlasgow.Visible = True
            txtHoraControlGlasgow.Visible = True
            lblCadaControlGlasgow.Visible = False
            txtCadaControlGlasgow.Visible = False
            lblNumeroDiasControlGlasgow.Visible = False
            txtNumeroDiasControlGlasgow.Visible = False
            txtHoraControlGlasgow.Text = ""
            txtCadaControlGlasgow.Text = ""
            txtNumeroDiasControlGlasgow.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteControlGlasgow_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteControlGlasgow.CheckedChanged
        If radioPeriodicamenteControlGlasgow.Checked Then
            lblFechaInicioControlGlasgow.Visible = True
            dtpFechaInicioControlGlasgow.Visible = True
            lblHoraControlGlasgow.Visible = True
            txtHoraControlGlasgow.Visible = True
            lblCadaControlGlasgow.Visible = True
            txtCadaControlGlasgow.Visible = True
            lblNumeroDiasControlGlasgow.Visible = True
            txtNumeroDiasControlGlasgow.Visible = True
            txtHoraControlGlasgow.Text = ""
            txtCadaControlGlasgow.Text = ""
            txtNumeroDiasControlGlasgow.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub checkControlGlasgow_CheckedChanged(sender As Object, e As EventArgs) Handles chkControlGlasgow.CheckedChanged
        If chkControlGlasgow.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkControlGlasgow.Name, chkControlGlasgow.Text))
            pnlControlGlasglow.Enabled = True
        Else
            hideInputsControlGlasgow()
            If listaCuidados.Count > 0 Then
                Dim indice As Integer
                Dim cuidado As String
                For i As Integer = 1 To listaCuidados.Count
                    indice = i - 1
                    cuidado = listaCuidados(indice).Item1
                    If cuidado = chkControlGlasgow.Name Then
                        listaCuidados.RemoveAt(indice)
                        Exit For
                    End If
                Next
            End If
            expandirModalIntervencionEnfermeria()
            pnlControlGlasglow.Enabled = False
        End If
    End Sub

    Private Sub hideInputsControlGlasgow()
        lblFechaInicioControlGlasgow.Visible = False
        dtpFechaInicioControlGlasgow.Visible = False
        lblHoraControlGlasgow.Visible = False
        txtHoraControlGlasgow.Visible = False
        lblCadaControlGlasgow.Visible = False
        txtCadaControlGlasgow.Visible = False
        lblNumeroDiasControlGlasgow.Visible = False
        txtNumeroDiasControlGlasgow.Visible = False
        radioPeriodicamenteControlGlasgow.Checked = False
        radioUnaVezControlGlasgow.Checked = False
        chkControlGlasgow.Checked = False
    End Sub

    Sub guardarIntervencionTecnicoParamedico(listaCuidados As List(Of Tuple(Of String, String)))
        Try
            If listaCuidados.Count > 0 Then
                Dim usuario As CLS_Usuario = controlador.get_Usuario
                Dim estanTodosLosCamposValidados As Boolean = True
                Dim hoy As DateTime = DateTime.Now
                Dim tipo As String = ""
                'se valida que todos los campos esten ingresados para los cuidados seleccionados
                For Each cuidado As Tuple(Of String, String) In listaCuidados
                    'Se quita tildes de string para poder compararlos
                    'Dim strgSinAcentos As String = System.Text.RegularExpressions.Regex.Replace(cuidado.Item2.Normalize(System.Text.NormalizationForm.FormD), "['\u0301]+", "")
                    'Dim textoCuidado = strgSinAcentos.Trim()
                    Select Case cuidado.Item1.ToLower()
                    'se evuala string en case, sin tildes y letras en minusculas
                        Case chkMonitorizacion.Name.ToLower()
                            Dim fechaInicio As DateTime = dtpFechaInicioMonitorizacion.Value.Date
                            Dim hora As MaskedTextBox = txtHoraMonitorizacion
                            If (radioUnaVezMonitorizacion.Checked) Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteMonitorizacion.Checked) Then
                                Dim turno As String = txtNumeroDiasMonitorizacion.Text
                                Dim periodicidad As String = txtCadaMonitorizacion.Text
                                tipo = "periodicamente"
                                If Not (ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        'llamamos a cargaGrillaTratamientos desde la inyeccion de dependencias que hay con la clase FRM_RegistroAtencion'
                        Case chkControlGlasgow.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraControlGlasgow
                            Dim fechaInicio As DateTime = dtpFechaInicioControlGlasgow.Value.Date
                            If radioUnaVezControlGlasgow.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf radioPeriodicamenteControlGlasgow.Checked Then
                                tipo = "periodicamente"
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasControlGlasgow.Text
                                Dim periodicidad As String = txtCadaControlGlasgow.Text
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Information)
                                Exit For
                            End If
                        Case chkAspiracionSecreciones.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraAspiracionSecreciones
                            Dim fechaInicio As DateTime = dtpFechaInicioAspiracionSecreciones.Value.Date
                            If radioUnaVezAspiracionSecreciones.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf radioPeriodicamenteAspiracionSecreciones.Checked Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasAspiracionSecreciones.Text
                                Dim periodicidad As String = txtCadaAspiracionSecreciones.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf Not radioSosAspiracionSecreciones.Checked Then
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkVerificarFijacion.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraVerificarFijacion
                            Dim fechaInicio As DateTime = dtpFechaInicioVerificarFijacion.Value.Date
                            If radioUnaVezVerificarFijacion.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteVerificarFijacion.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasVerificarFijacion.Text
                                Dim periodicidad As String = txtCadaVerificarFijacion.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf Not radioSosVerificarFijacion.Checked Then
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkVigilancia.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraVigilancia
                            Dim fechaInicio As DateTime = dtpFechaInicioVigilancia.Value.Date
                            If radioUnaVezVigilancia.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf radioPeriodicamenteVigilancia.Checked Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasVigilancia.Text
                                Dim periodicidad As String = txtCadaVigilancia.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkRevisionBrazalete.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraRevisionBrazalete
                            Dim fechaInicio As DateTime = dtpFechaInicioRevisionBrazalete.Value.Date
                            If radioUnaVezRevisionBrazalete.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteRevisionBrazalete.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasRevisionBrazalete.Text
                                Dim periodicidad As String = txtCadaRevisionBrazalete.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkValoracionInspeccion.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraValoracionInspeccion
                            Dim fechaInicio As DateTime = dtpFechaInicioValoracionInspeccion.Value.Date
                            If radioUnaVezValoracionInspeccion.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteValoracionInspeccion.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasValoracionInspeccion.Text
                                Dim periodicidad As String = txtCadaValoracionInspeccion.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkVvpPermeable.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraVvpPermeable
                            Dim fechaInicio As DateTime = dtpFechaInicioVvpPermeable.Value.Date
                            If radioUnaVezVvpPermeable.Checked Then
                                tipo = "una sola vez"
                                If Not IsValidTimeFormat(hora.Text) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteVvpPermeable.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasVvpPermeable.Text
                                Dim periodicidad As String = txtCadaVvpPermeable.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkBajadaMedicamento.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraBajadaMedicamento
                            Dim fechaInicio As DateTime = dtpFechaInicioBajadaMedicamento.Value.Date
                            If radioUnaVezBajadaMedicamento.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteBajadaMedicamento.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasBajadaMedicamento.Text
                                Dim periodicidad As String = txtCadaBajadaMedicamento.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkHoraCuracion.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraHoraCuracion
                            Dim fechaInicio As DateTime = dtpFechaInicioHoraCuracion.Value.Date
                            If radioUnaVezHoraCuracion.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteHoraCuracion.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasHoraCuracion.Text
                                Dim periodicidad As String = txtCadaHoraCuracion.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkAplicacionEscalaLpp.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraAplicacionEscalaLpp
                            Dim fechaInicio As DateTime = dtpFechaInicioAplicacionEscalaLpp.Value.Date
                            'If Not (cbbNivelEscalaRiesgoLpp.SelectedIndex > 0) Then
                            '    MsgBox($"Debe seleccionar un nivel en {cuidado.Item2}", MsgBoxStyle.Information)
                            '    estanTodosLosCamposValidados = False
                            '    Exit For
                            'End If
                            If radioUnaVezAplicacionEscalaLpp.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteAplicacionEscalaLpp.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasAplicacionEscalaLpp.Text
                                Dim periodicidad As String = txtCadaAplicacionEscalaLpp.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkValoracionPiel.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraValoracionPiel
                            Dim fechaInicio As DateTime = dtpFechaInicioValoracionPiel.Value.Date
                            If radioUnaVezValoracionPiel.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteValoracionPiel.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasValoracionPiel.Text
                                Dim periodicidad As String = txtCadaValoracionPiel.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkAplicacionEscalaCaida.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraAplicacionEscalaCaida
                            Dim fechaInicio As DateTime = dtpFechaInicioAplicacionEscalaCaida.Value.Date
                            If Not cbbNivelAplicacionEscalaCaida.SelectedIndex > 0 Then
                                MsgBox($"Debe seleccionar un nivel en {cuidado.Item2}", MsgBoxStyle.Information)
                                estanTodosLosCamposValidados = False
                                Exit For
                            End If
                            If radioUnaVezAplicacionEscalaCaida.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteAplicacionEscalaCaida.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasAplicacionEscalaCaida.Text
                                Dim periodicidad As String = txtCadaAplicacionEscalaCaida.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkEducacionApoyo.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraEducacionApoyo
                            Dim fechaInicio As DateTime = dtpFechaInicioEducacionApoyo.Value.Date
                            If radioUnaVezEducacionApoyo.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteEducacionApoyo.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasEducacionApoyo.Text
                                Dim periodicidad As String = txtCadaEducacionApoyo.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            Else
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case Else
                            estanTodosLosCamposValidados = False
                    End Select
                Next
                'si estan todos los campos validados de intervencion de enfermeria seleccionados, se guardan en la db
                If estanTodosLosCamposValidados Then
                    Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
                    CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
                    Dim numeroUsuario As String = buscarCodigo.numCodigo
                    If numeroUsuario = "" Or numeroUsuario Is Nothing Then
                        MsgBox("No tiene código asociado, comunicarse con informática")
                    Else
                        If buscarCodigo.tipoUser = "0010" Then ' Enfermera
                            Dim lista_cuidados_aux As List(Of Tuple(Of String, String)) = listaCuidados.Select(Function(cuidado) cuidado).ToList()
                            For Each cuidado As Tuple(Of String, String) In listaCuidados
                                'Dim strgSinAcentos As String = System.Text.RegularExpressions.Regex.Replace(cuidado.Normalize(System.Text.NormalizationForm.FormD), "['\u0301]+", "")
                                'cuidado = strgSinAcentos.ToLower().Trim()
                                Select Case cuidado.Item1.ToLower()
                                    Case chkMonitorizacion.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraMonitorizacion
                                        Dim fechaInicio As DateTime = dtpFechaInicioMonitorizacion.Value.Date
                                        Dim turno As String = txtNumeroDiasMonitorizacion.Text
                                        If radioUnaVezMonitorizacion.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsMonitorizacion()
                                        ElseIf radioPeriodicamenteMonitorizacion.Checked Then
                                            estanTodosLosCamposValidados = False
                                            Dim horaMinutos = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            Dim periodicidad As String = txtCadaMonitorizacion.Text
                                            Dim esFinTurno As Boolean = True
                                            While esFinTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'ingreso por cada intervalo de acuerdo al periodo'
                                                'mientras periodicidad se mantenga dentrol del turno (07 AM), sigue el bucle iterando
                                            End While
                                            'hideInputsMonitorizacion()
                                        End If
                                    Case chkControlGlasgow.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraControlGlasgow
                                        Dim fechaInicio As DateTime = dtpFechaInicioControlGlasgow.Value.Date
                                        If radioUnaVezControlGlasgow.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsControlGlasgow()
                                        ElseIf radioPeriodicamenteControlGlasgow.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasControlGlasgow.Text
                                            Dim periodicidad As String = txtCadaControlGlasgow.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                            'hideInputsControlGlasgow()
                                        End If
                                    Case chkAspiracionSecreciones.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraAspiracionSecreciones
                                        Dim fechaInicio As DateTime = dtpFechaInicioAspiracionSecreciones.Value.Date
                                        If radioUnaVezAspiracionSecreciones.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsAspiracionSecreciones()
                                        ElseIf radioPeriodicamenteAspiracionSecreciones.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasAspiracionSecreciones.Text
                                            Dim periodicidad As String = txtCadaAspiracionSecreciones.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsAspiracionSecreciones()
                                            End While

                                        ElseIf radioSosAspiracionSecreciones.Checked Then
                                            Dim fechaHoraActual As DateTime = DateTime.Now
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} (SOS)", fechaHoraActual.ToString("dd-MM-yyyy"), fechaHoraActual.ToString("HH:mm:ss"), "E", numeroUsuario)
                                        End If
                                    Case chkVerificarFijacion.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraVerificarFijacion
                                        Dim fechaInicio As DateTime = dtpFechaInicioVerificarFijacion.Value.Date
                                        If radioUnaVezVerificarFijacion.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            ' hideInputsVerificarFijacion()
                                        ElseIf radioPeriodicamenteVerificarFijacion.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasVerificarFijacion.Text
                                            Dim periodicidad As String = txtCadaVerificarFijacion.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsVerificarFijacion()
                                            End While
                                        ElseIf radioSosVerificarFijacion.Checked Then
                                            Dim fechaHoraActual As DateTime = DateTime.Now
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} (SOS)", fechaHoraActual.ToString("dd-MM-yyyy"), fechaHoraActual.ToString("HH:mm:ss"), "E", numeroUsuario)
                                        End If
                                    Case chkVigilancia.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraVigilancia
                                        Dim fechaInicio As DateTime = dtpFechaInicioVigilancia.Value.Date
                                        If radioUnaVezVigilancia.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsVigilancia()
                                        ElseIf radioPeriodicamenteVigilancia.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasVigilancia.Text
                                            Dim periodicidad As String = txtCadaVigilancia.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsVigilancia()
                                            End While
                                        End If
                                    Case chkRevisionBrazalete.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraRevisionBrazalete
                                        Dim fechaInicio As DateTime = dtpFechaInicioRevisionBrazalete.Value.Date
                                        If radioUnaVezRevisionBrazalete.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsRevisionBrazalete()
                                        ElseIf radioPeriodicamenteRevisionBrazalete.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasRevisionBrazalete.Text
                                            Dim periodicidad As String = txtCadaRevisionBrazalete.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsRevisionBrazalete()
                                            End While
                                        End If
                                    Case chkValoracionInspeccion.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraValoracionInspeccion
                                        Dim fechaInicio As DateTime = dtpFechaInicioValoracionInspeccion.Value.Date
                                        If radioUnaVezValoracionInspeccion.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                            'hideInputsCuracion()
                                        ElseIf radioPeriodicamenteValoracionInspeccion.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasValoracionInspeccion.Text
                                            Dim periodicidad As String = txtCadaValoracionInspeccion.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsCuracion()
                                            End While
                                        End If
                                    Case chkVvpPermeable.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraVvpPermeable
                                        Dim fechaInicio As DateTime = dtpFechaInicioVvpPermeable.Value.Date
                                        If radioUnaVezVvpPermeable.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsRevisionContencion()
                                        ElseIf radioPeriodicamenteVvpPermeable.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasVvpPermeable.Text
                                            Dim periodicidad As String = txtCadaVvpPermeable.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsRevisionContencion()
                                            End While
                                        End If
                                    Case chkBajadaMedicamento.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraBajadaMedicamento
                                        Dim fechaInicio As DateTime = dtpFechaInicioBajadaMedicamento.Value.Date
                                        If radioUnaVezBajadaMedicamento.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsRevisionContencion()
                                        ElseIf radioPeriodicamenteBajadaMedicamento.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasBajadaMedicamento.Text
                                            Dim periodicidad As String = txtCadaBajadaMedicamento.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsRevisionContencion()
                                            End While
                                        End If
                                    Case chkHoraCuracion.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraHoraCuracion
                                        Dim fechaInicio As DateTime = dtpFechaInicioHoraCuracion.Value.Date
                                        If radioUnaVezHoraCuracion.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsRevisionContencion()
                                        ElseIf radioPeriodicamenteHoraCuracion.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasHoraCuracion.Text
                                            Dim periodicidad As String = txtCadaHoraCuracion.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsRevisionContencion()
                                            End While
                                        End If
                                    Case chkAplicacionEscalaLpp.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraAplicacionEscalaLpp
                                        Dim fechaInicio As DateTime = dtpFechaInicioAplicacionEscalaLpp.Value.Date
                                        'Dim nivelAplicacionEscalaCaidaRiesgoLpp As String = IIf(cbbNivelEscalaRiesgoLpp.SelectedIndex > 0, cbbNivelEscalaRiesgoLpp.Text, "")
                                        If radioUnaVezAplicacionEscalaLpp.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2}", fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                            'hideInputsAplicacionEscalaLpp()
                                        ElseIf radioPeriodicamenteAplicacionEscalaLpp.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasAplicacionEscalaLpp.Text
                                            Dim periodicidad As String = txtCadaAplicacionEscalaLpp.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2})", fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsAplicacionEscalaLpp()
                                            End While
                                        End If
                                    Case chkValoracionPiel.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraValoracionPiel
                                        Dim fechaInicio As DateTime = dtpFechaInicioValoracionPiel.Value.Date
                                        If radioUnaVezValoracionPiel.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsEntregaInformacion()
                                        ElseIf radioPeriodicamenteValoracionPiel.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasValoracionPiel.Text
                                            Dim periodicidad As String = txtCadaValoracionPiel.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsEntregaInformacion()
                                            End While
                                        End If
                                    Case chkAplicacionEscalaCaida.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraAplicacionEscalaCaida
                                        Dim fechaInicio As DateTime = dtpFechaInicioAplicacionEscalaCaida.Value.Date
                                        Dim nivelAplicacionEscalaRiesgoCaida As String = IIf(cbbNivelAplicacionEscalaCaida.SelectedIndex > 0, cbbNivelAplicacionEscalaCaida.Text, "")
                                        If radioUnaVezAplicacionEscalaCaida.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} ({nivelAplicacionEscalaRiesgoCaida.ToUpper()})", fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "E", numeroUsuario)
                                            'hideInputsAplicacionEscalaCaidas()
                                        ElseIf radioPeriodicamenteAplicacionEscalaCaida.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasAplicacionEscalaCaida.Text
                                            Dim periodicidad As String = txtCadaAplicacionEscalaCaida.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} ({nivelAplicacionEscalaRiesgoCaida.ToUpper()})", fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsAplicacionEscalaCaidas()
                                            End While
                                        End If
                                    Case chkEducacionApoyo.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraEducacionApoyo
                                        Dim fechaInicio As DateTime = dtpFechaInicioEducacionApoyo.Value.Date
                                        If radioUnaVezEducacionApoyo.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd-MM-yyyy"), hora.Text, "E", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                            'hideInputsEducacionApoyo()
                                        ElseIf radioPeriodicamenteEducacionApoyo.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasEducacionApoyo.Text
                                            Dim periodicidad As String = txtCadaEducacionApoyo.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd-MM-yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "E", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'hideInputsEducacionApoyo()
                                            End While
                                        End If
                                End Select
                            Next
                            cleanFrmIntervencionEnfermeria()
                            frmRegistroAtencion.cargarGrillaIntervenciones()
                            frmElegirIntervencion.Dispose()
                            Me.Dispose()
                        Else
                            MsgBox("Sólo puede hacer el ingreso con privilegios como enfermero(a)", MsgBoxStyle.Information)
                        End If
                    End If
                End If
            Else
                MsgBox("Debe seleccionar un cuidado de enfermería", MsgBoxStyle.Information)
            End If
        Catch ex As Exception
            Debug.Print(ex.Message)
        End Try
    End Sub

    Private Sub chkAspiracionSecreciones_CheckedChanged(sender As Object, e As EventArgs) Handles chkAspiracionSecreciones.CheckedChanged
        If chkAspiracionSecreciones.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkAspiracionSecreciones.Name, chkAspiracionSecreciones.Text))
            pnlAspiracionSecreciones.Enabled = True
        Else
            hideInputsAspiracionSecreciones()
            If listaCuidados.Count > 0 Then
                Dim indice As Integer
                Dim cuidado As String
                For i As Integer = 1 To listaCuidados.Count
                    indice = i - 1
                    cuidado = listaCuidados(indice).Item1
                    If cuidado = chkAspiracionSecreciones.Name Then
                        listaCuidados.RemoveAt(indice)
                        Exit For
                    End If
                Next
            End If
            expandirModalIntervencionEnfermeria()
            pnlAspiracionSecreciones.Enabled = False
        End If
    End Sub

    Private Sub hideInputsAspiracionSecreciones()
        lblFechaInicioAspiracionSecreciones.Visible = False
        dtpFechaInicioAspiracionSecreciones.Visible = False
        lblHoraAspiracionSecreciones.Visible = False
        txtHoraAspiracionSecreciones.Visible = False
        lblCadaAspiracionSecreciones.Visible = False
        txtCadaAspiracionSecreciones.Visible = False
        lblNumeroDiasAspiracionSecreciones.Visible = False
        txtNumeroDiasAspiracionSecreciones.Visible = False
        radioPeriodicamenteAspiracionSecreciones.Checked = False
        radioUnaVezAspiracionSecreciones.Checked = False
        radioSosAspiracionSecreciones.Checked = False
        chkAspiracionSecreciones.Checked = False
    End Sub

    Private Sub radioUnaVezAspiracionSecreciones_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezAspiracionSecreciones.CheckedChanged
        If radioUnaVezAspiracionSecreciones.Checked Then
            lblFechaInicioAspiracionSecreciones.Visible = True
            dtpFechaInicioAspiracionSecreciones.Visible = True
            lblHoraAspiracionSecreciones.Visible = True
            txtHoraAspiracionSecreciones.Visible = True
            lblCadaAspiracionSecreciones.Visible = False
            txtCadaAspiracionSecreciones.Visible = False
            lblNumeroDiasAspiracionSecreciones.Visible = False
            txtNumeroDiasAspiracionSecreciones.Visible = False
            txtHoraAspiracionSecreciones.Text = ""
            txtCadaAspiracionSecreciones.Text = ""
            txtNumeroDiasAspiracionSecreciones.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAspiracionSecreciones_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteAspiracionSecreciones.CheckedChanged
        If radioPeriodicamenteAspiracionSecreciones.Checked Then
            lblFechaInicioAspiracionSecreciones.Visible = True
            dtpFechaInicioAspiracionSecreciones.Visible = True
            lblHoraAspiracionSecreciones.Visible = True
            txtHoraAspiracionSecreciones.Visible = True
            lblCadaAspiracionSecreciones.Visible = True
            txtCadaAspiracionSecreciones.Visible = True
            lblNumeroDiasAspiracionSecreciones.Visible = True
            txtNumeroDiasAspiracionSecreciones.Visible = True
            txtHoraAspiracionSecreciones.Text = ""
            txtCadaAspiracionSecreciones.Text = ""
            txtNumeroDiasAspiracionSecreciones.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles chkVerificarFijacion.CheckedChanged
        If chkVerificarFijacion.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkVerificarFijacion.Name, chkVerificarFijacion.Text))
            pnlVerificarFijacion.Enabled = True
        Else
            hideInputsVerificarFijacion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkVerificarFijacion.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlVerificarFijacion.Enabled = False
        End If
    End Sub

    Private Sub hideInputsVerificarFijacion()
        lblFechaInicioVerificarFijiacion.Visible = False
        dtpFechaInicioVerificarFijacion.Visible = False
        lblHoraVerificarFijacion.Visible = False
        txtHoraVerificarFijacion.Visible = False
        lblCadaVerificarFijacion.Visible = False
        txtCadaVerificarFijacion.Visible = False
        lblNumeroDiasVerificarFijacion.Visible = False
        txtNumeroDiasVerificarFijacion.Visible = False
        radioPeriodicamenteVerificarFijacion.Checked = False
        radioUnaVezVerificarFijacion.Checked = False
        radioSosVerificarFijacion.Checked = False
        chkVerificarFijacion.Checked = False
    End Sub

    Private Sub radioUnaVezVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezVerificarFijacion.CheckedChanged
        If radioUnaVezVerificarFijacion.Checked Then
            lblFechaInicioVerificarFijiacion.Visible = True
            dtpFechaInicioVerificarFijacion.Visible = True
            lblHoraVerificarFijacion.Visible = True
            txtHoraVerificarFijacion.Visible = True
            lblCadaVerificarFijacion.Visible = False
            txtCadaVerificarFijacion.Visible = False
            lblNumeroDiasVerificarFijacion.Visible = False
            txtNumeroDiasVerificarFijacion.Visible = False
            txtHoraVerificarFijacion.Text = ""
            txtCadaVerificarFijacion.Text = ""
            txtNumeroDiasVerificarFijacion.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteVerificarFijacion.CheckedChanged
        If radioPeriodicamenteVerificarFijacion.Checked Then
            lblFechaInicioVerificarFijiacion.Visible = True
            dtpFechaInicioVerificarFijacion.Visible = True
            lblHoraVerificarFijacion.Visible = True
            txtHoraVerificarFijacion.Visible = True
            lblCadaVerificarFijacion.Visible = True
            txtCadaVerificarFijacion.Visible = True
            lblNumeroDiasVerificarFijacion.Visible = True
            txtNumeroDiasVerificarFijacion.Visible = True
            txtHoraVerificarFijacion.Text = ""
            txtCadaVerificarFijacion.Text = ""
            txtNumeroDiasVerificarFijacion.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chckVigilancia_CheckedChanged(sender As Object, e As EventArgs) Handles chkVigilancia.CheckedChanged
        If chkVigilancia.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkVigilancia.Name, chkVigilancia.Text))
            pnlVigilancia.Enabled = True
        Else
            hideInputsVigilancia()
            Dim indice As Integer
            Dim cuidado As String
            For I As Integer = 1 To listaCuidados.Count
                indice = I - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkVigilancia.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlVigilancia.Enabled = False
        End If
    End Sub
    Private Sub hideInputsVigilancia()
        lblFechaInicioVigilancia.Visible = False
        dtpFechaInicioVigilancia.Visible = False
        lblHoraVigilancia.Visible = False
        txtHoraVigilancia.Visible = False
        lblCadaVigilancia.Visible = False
        txtCadaVigilancia.Visible = False
        lblNumeroDiasVigilancia.Visible = False
        txtNumeroDiasVigilancia.Visible = False
        radioPeriodicamenteVigilancia.Checked = False
        radioUnaVezVigilancia.Checked = False
        chkVigilancia.Checked = False
    End Sub

    Private Sub radioUnaVezVigilancia_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezVigilancia.CheckedChanged
        If radioUnaVezVigilancia.Checked Then
            lblFechaInicioVigilancia.Visible = True
            dtpFechaInicioVigilancia.Visible = True
            lblHoraVigilancia.Visible = True
            txtHoraVigilancia.Visible = True
            lblCadaVigilancia.Visible = False
            txtCadaVigilancia.Visible = False
            lblNumeroDiasVigilancia.Visible = False
            txtNumeroDiasVigilancia.Visible = False
            txtHoraVigilancia.Text = ""
            txtCadaVigilancia.Text = ""
            txtNumeroDiasVigilancia.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteVigilancia_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteVigilancia.CheckedChanged
        If radioPeriodicamenteVigilancia.Checked Then
            lblFechaInicioVigilancia.Visible = True
            dtpFechaInicioVigilancia.Visible = True
            lblHoraVigilancia.Visible = True
            txtHoraVigilancia.Visible = True
            lblCadaVigilancia.Visible = True
            txtCadaVigilancia.Visible = True
            lblNumeroDiasVigilancia.Visible = True
            txtNumeroDiasVigilancia.Visible = True
            txtHoraVigilancia.Text = ""
            txtCadaVigilancia.Text = ""
            txtNumeroDiasVigilancia.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub


    Private Sub hideInputsRevisionBrazalete()
        lblFechaInicioRevisionBrazalete.Visible = False
        dtpFechaInicioRevisionBrazalete.Visible = False
        lblHoraRevisionBrazalete.Visible = False
        txtHoraRevisionBrazalete.Visible = False
        lblCadaRevisionBrazalete.Visible = False
        txtCadaRevisionBrazalete.Visible = False
        lblNumeroDiasRevisionBrazalete.Visible = False
        txtNumeroDiasRevisionBrazalete.Visible = False
        radioPeriodicamenteRevisionBrazalete.Checked = False
        radioUnaVezRevisionBrazalete.Checked = False
        chkRevisionBrazalete.Checked = False
    End Sub

    Private Sub chkRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles chkRevisionBrazalete.CheckedChanged
        If chkRevisionBrazalete.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkRevisionBrazalete.Name, chkRevisionBrazalete.Text))
            pnlRevisionBrazalete.Enabled = True
        Else
            hideInputsRevisionBrazalete()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkRevisionBrazalete.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlRevisionBrazalete.Enabled = False
        End If
    End Sub

    Private Sub radioUnaVezRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezRevisionBrazalete.CheckedChanged
        If radioUnaVezRevisionBrazalete.Checked Then
            lblFechaInicioRevisionBrazalete.Visible = True
            dtpFechaInicioRevisionBrazalete.Visible = True
            lblHoraRevisionBrazalete.Visible = True
            txtHoraRevisionBrazalete.Visible = True
            lblCadaRevisionBrazalete.Visible = False
            txtCadaRevisionBrazalete.Visible = False
            lblNumeroDiasRevisionBrazalete.Visible = False
            txtNumeroDiasRevisionBrazalete.Visible = False
            txtHoraRevisionBrazalete.Text = ""
            txtCadaRevisionBrazalete.Text = ""
            txtNumeroDiasRevisionBrazalete.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteRevisionBrazalete.CheckedChanged
        If radioPeriodicamenteRevisionBrazalete.Checked Then
            lblFechaInicioRevisionBrazalete.Visible = True
            dtpFechaInicioRevisionBrazalete.Visible = True
            lblHoraRevisionBrazalete.Visible = True
            txtHoraRevisionBrazalete.Visible = True
            lblCadaRevisionBrazalete.Visible = True
            txtCadaRevisionBrazalete.Visible = True
            lblNumeroDiasRevisionBrazalete.Visible = True
            txtNumeroDiasRevisionBrazalete.Visible = True
            txtHoraRevisionBrazalete.Text = ""
            txtCadaRevisionBrazalete.Text = ""
            txtNumeroDiasRevisionBrazalete.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkValoraionCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles chkValoracionInspeccion.CheckedChanged
        If chkValoracionInspeccion.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkValoracionInspeccion.Name, chkValoracionInspeccion.Text))
            pnlValoracionInspeccion.Enabled = True
        Else
            hideInputsValoracionInspeccion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkValoracionInspeccion.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlValoracionInspeccion.Enabled = False
        End If
    End Sub

    Private Sub hideInputsCuracion()
        lblFechaInicioHoraCuracion.Visible = False
        dtpFechaInicioHoraCuracion.Visible = False
        lblHoraHoraCuracion.Visible = False
        txtHoraHoraCuracion.Visible = False
        lblCadaHoraCuracion.Visible = False
        txtCadaHoraCuracion.Visible = False
        lblNumeroDiasHoraCuracion.Visible = False
        txtNumeroDiasHoraCuracion.Visible = False
        radioPeriodicamenteHoraCuracion.Checked = False
        radioUnaVezHoraCuracion.Checked = False
        chkHoraCuracion.Checked = False
    End Sub
    Private Sub hideInputsValoracionInspeccion()
        lblFechaInicioValoracionInspeccion.Visible = False
        dtpFechaInicioValoracionInspeccion.Visible = False
        lblHoraValoracionInspeccion.Visible = False
        txtHoraValoracionInspeccion.Visible = False
        lblCadaValoracionInspeccion.Visible = False
        txtCadaValoracionInspeccion.Visible = False
        lblNumeroDiasValoracionInspeccion.Visible = False
        txtNumeroDiasValoracionInspeccion.Visible = False
        radioPeriodicamenteValoracionInspeccion.Checked = False
        radioUnaVezValoracionInspeccion.Checked = False
        chkValoracionInspeccion.Checked = False
    End Sub

    Private Sub radioUnaVezCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezValoracionInspeccion.CheckedChanged
        If radioUnaVezValoracionInspeccion.Checked Then
            lblFechaInicioValoracionInspeccion.Visible = True
            dtpFechaInicioValoracionInspeccion.Visible = True
            lblHoraValoracionInspeccion.Visible = True
            txtHoraValoracionInspeccion.Visible = True
            lblCadaValoracionInspeccion.Visible = False
            txtCadaValoracionInspeccion.Visible = False
            lblNumeroDiasValoracionInspeccion.Visible = False
            txtNumeroDiasValoracionInspeccion.Visible = False
            txtHoraValoracionInspeccion.Text = ""
            txtCadaValoracionInspeccion.Text = ""
            txtNumeroDiasValoracionInspeccion.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteValoracionInspeccion.CheckedChanged
        If radioPeriodicamenteValoracionInspeccion.Checked Then
            lblFechaInicioValoracionInspeccion.Visible = True
            dtpFechaInicioValoracionInspeccion.Visible = True
            lblHoraValoracionInspeccion.Visible = True
            txtHoraValoracionInspeccion.Visible = True
            lblCadaValoracionInspeccion.Visible = True
            txtCadaValoracionInspeccion.Visible = True
            lblNumeroDiasValoracionInspeccion.Visible = True
            txtNumeroDiasValoracionInspeccion.Visible = True
            txtHoraValoracionInspeccion.Text = ""
            txtCadaValoracionInspeccion.Text = ""
            txtNumeroDiasValoracionInspeccion.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles chkVvpPermeable.CheckedChanged
        If chkVvpPermeable.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkVvpPermeable.Name, chkVvpPermeable.Text))
            pnlVvpPermeable.Enabled = True
        Else
            hideInputsRevisionContencion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkVvpPermeable.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlVvpPermeable.Enabled = False
        End If
    End Sub

    Private Sub hideInputsRevisionContencion()
        lblFechaInicioVvpPermeable.Visible = False
        dtpFechaInicioVvpPermeable.Visible = False
        lblHoraVvpPermeable.Visible = False
        txtHoraVvpPermeable.Visible = False
        lblCadaVvpPermeable.Visible = False
        txtCadaVvpPermeable.Visible = False
        lblNumeroDiasVvpPermeable.Visible = False
        txtNumeroDiasVvpPermeable.Visible = False
        radioPeriodicamenteVvpPermeable.Checked = False
        radioUnaVezVvpPermeable.Checked = False
        chkVvpPermeable.Checked = False
    End Sub

    Private Sub radioUnaVezRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezVvpPermeable.CheckedChanged
        If radioUnaVezVvpPermeable.Checked Then
            lblFechaInicioVvpPermeable.Visible = True
            dtpFechaInicioVvpPermeable.Visible = True
            lblHoraVvpPermeable.Visible = True
            txtHoraVvpPermeable.Visible = True
            lblCadaVvpPermeable.Visible = False
            txtCadaVvpPermeable.Visible = False
            lblNumeroDiasVvpPermeable.Visible = False
            txtNumeroDiasVvpPermeable.Visible = False
            txtHoraVvpPermeable.Text = ""
            txtCadaVvpPermeable.Text = ""
            txtNumeroDiasVvpPermeable.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteVvpPermeable.CheckedChanged
        If radioPeriodicamenteVvpPermeable.Checked Then
            lblFechaInicioVvpPermeable.Visible = True
            dtpFechaInicioVvpPermeable.Visible = True
            lblHoraVvpPermeable.Visible = True
            txtHoraVvpPermeable.Visible = True
            lblCadaVvpPermeable.Visible = True
            txtCadaVvpPermeable.Visible = True
            lblNumeroDiasVvpPermeable.Visible = True
            txtNumeroDiasVvpPermeable.Visible = True
            txtHoraVvpPermeable.Text = ""
            txtCadaVvpPermeable.Text = ""
            txtNumeroDiasVvpPermeable.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles chkAplicacionEscalaCaida.CheckedChanged
        If chkAplicacionEscalaCaida.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkAplicacionEscalaCaida.Name, chkAplicacionEscalaCaida.Text))
            'pnlAplicacionEscalaCaida.Enabled = True
            cbbNivelAplicacionEscalaCaida.Visible = True
            If pnlUltimaIntervencionBajadaMedicamento.Visible Then
                pnlUltimaIntervencionBajadaMedicamento.Location = New Point(262, 461)
            End If
        Else
            hideInputsAplicacionEscalaCaidas()
            pnlUltimaIntervencionBajadaMedicamento.Location = New Point(198, 461)
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkAplicacionEscalaCaida.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlAplicacionEscalaCaida.Enabled = False
        End If
    End Sub

    Private Sub hideInputsAplicacionEscalaCaidas()
        lblFechaInicioAplicacionEscalaCaida.Visible = False
        dtpFechaInicioAplicacionEscalaCaida.Visible = False
        lblHoraAplicacionEscalaCaida.Visible = False
        txtHoraAplicacionEscalaCaida.Visible = False
        lblCadaAplicacionEscalaCaida.Visible = False
        txtCadaAplicacionEscalaCaida.Visible = False
        lblNumeroDiasAplicacionEscalaCaida.Visible = False
        txtNumeroDiasAplicacionEscalaCaida.Visible = False
        radioPeriodicamenteAplicacionEscalaCaida.Checked = False
        radioUnaVezAplicacionEscalaCaida.Checked = False
        chkAplicacionEscalaCaida.Checked = False
        cbbNivelAplicacionEscalaCaida.Visible = False
        cbbNivelAplicacionEscalaCaida.SelectedIndex = 0
    End Sub

    Private Sub radioUnaVezAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezAplicacionEscalaCaida.CheckedChanged
        If radioUnaVezAplicacionEscalaCaida.Checked Then
            lblFechaInicioAplicacionEscalaCaida.Visible = True
            dtpFechaInicioAplicacionEscalaCaida.Visible = True
            lblHoraAplicacionEscalaCaida.Visible = True
            txtHoraAplicacionEscalaCaida.Visible = True
            lblCadaAplicacionEscalaCaida.Visible = False
            txtCadaAplicacionEscalaCaida.Visible = False
            lblNumeroDiasAplicacionEscalaCaida.Visible = False
            txtNumeroDiasAplicacionEscalaCaida.Visible = False
            txtHoraAplicacionEscalaCaida.Text = ""
            txtCadaAplicacionEscalaCaida.Text = ""
            txtNumeroDiasAplicacionEscalaCaida.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteAplicacionEscalaCaida.CheckedChanged
        If radioPeriodicamenteAplicacionEscalaCaida.Checked Then
            lblFechaInicioAplicacionEscalaCaida.Visible = True
            dtpFechaInicioAplicacionEscalaCaida.Visible = True
            lblHoraAplicacionEscalaCaida.Visible = True
            txtHoraAplicacionEscalaCaida.Visible = True
            lblCadaAplicacionEscalaCaida.Visible = True
            txtCadaAplicacionEscalaCaida.Visible = True
            lblNumeroDiasAplicacionEscalaCaida.Visible = True
            txtNumeroDiasAplicacionEscalaCaida.Visible = True
            txtHoraAplicacionEscalaCaida.Text = ""
            txtCadaAplicacionEscalaCaida.Text = ""
            txtNumeroDiasAplicacionEscalaCaida.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkAplicacionEscalaLpp_CheckedChanged(sender As Object, e As EventArgs) Handles chkAplicacionEscalaLpp.CheckedChanged
        If chkAplicacionEscalaLpp.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkAplicacionEscalaLpp.Name, chkAplicacionEscalaLpp.Text))
            pnlAplicacionEscalaLpp.Enabled = True
            radioPeriodicamenteAplicacionEscalaLpp.Visible = False
            'cbbNivelEscalaRiesgoLpp.Visible = True
            'cbbRiesgoEscalaRiesgoLpp.Visible = True
            'If pnlUltimaIntervencionAplicacionEscalaLpp.Visible Then
            '    pnlUltimaIntervencionAplicacionEscalaLpp.Location = New Point(240, 386)
            'End If
        Else
            'pnlUltimaIntervencionAplicacionEscalaLpp.Location = New Point(187, 386)
            'cbbNivelEscalaRiesgoLpp.Visible = False
            hideInputsAplicacionEscalaLpp()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkAplicacionEscalaLpp.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlAplicacionEscalaLpp.Enabled = False
        End If
    End Sub

    Private Sub hideInputsAplicacionEscalaLpp()
        lblFechaInicioAplicacionEscalaLpp.Visible = False
        dtpFechaInicioAplicacionEscalaLpp.Visible = False
        lblHoraAplicacionEscalaLpp.Visible = False
        txtHoraAplicacionEscalaLpp.Visible = False
        lblCadaAplicacionEscalaLpp.Visible = False
        txtCadaAplicacionEscalaLpp.Visible = False
        lblNumeroDiasAplicacionEscalaLpp.Visible = False
        txtNumeroDiasAplicacionEscalaLpp.Visible = False
        radioPeriodicamenteAplicacionEscalaLpp.Checked = False
        radioUnaVezAplicacionEscalaLpp.Checked = False
        chkAplicacionEscalaLpp.Checked = False
    End Sub

    Private Sub radioUnaVezAplicacionEscalaLpp_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezAplicacionEscalaLpp.CheckedChanged
        If radioUnaVezAplicacionEscalaLpp.Checked Then
            lblFechaInicioAplicacionEscalaLpp.Visible = True
            dtpFechaInicioAplicacionEscalaLpp.Visible = True
            lblHoraAplicacionEscalaLpp.Visible = True
            txtHoraAplicacionEscalaLpp.Visible = True
            lblCadaAplicacionEscalaLpp.Visible = False
            txtCadaAplicacionEscalaLpp.Visible = False
            lblNumeroDiasAplicacionEscalaLpp.Visible = False
            txtNumeroDiasAplicacionEscalaLpp.Visible = False
            txtHoraAplicacionEscalaLpp.Text = ""
            txtCadaAplicacionEscalaLpp.Text = ""
            txtNumeroDiasAplicacionEscalaLpp.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAplicacionEscalaLpp_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteAplicacionEscalaLpp.CheckedChanged
        If radioPeriodicamenteAplicacionEscalaLpp.Checked Then
            lblFechaInicioAplicacionEscalaLpp.Visible = True
            dtpFechaInicioAplicacionEscalaLpp.Visible = True
            lblHoraAplicacionEscalaLpp.Visible = True
            txtHoraAplicacionEscalaLpp.Visible = True
            lblCadaAplicacionEscalaLpp.Visible = True
            txtCadaAplicacionEscalaLpp.Visible = True
            lblNumeroDiasAplicacionEscalaLpp.Visible = True
            txtNumeroDiasAplicacionEscalaLpp.Visible = True
            txtHoraAplicacionEscalaLpp.Text = ""
            txtCadaAplicacionEscalaLpp.Text = ""
            txtNumeroDiasAplicacionEscalaLpp.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkEducacionApoyo_CheckedChanged(sender As Object, e As EventArgs) Handles chkEducacionApoyo.CheckedChanged
        If chkEducacionApoyo.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkEducacionApoyo.Name, chkEducacionApoyo.Text))
            pnlEducacionApoyo.Enabled = True
        Else
            hideInputsEducacionApoyo()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkEducacionApoyo.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlEducacionApoyo.Enabled = False
        End If
    End Sub

    Private Sub hideInputsEducacionApoyo()
        lblFechaInicioEducacionApoyo.Visible = False
        dtpFechaInicioEducacionApoyo.Visible = False
        lblHoraEducacionApoyo.Visible = False
        txtHoraEducacionApoyo.Visible = False
        lblCadaEducacionApoyo.Visible = False
        txtCadaEducacionApoyo.Visible = False
        lblNumeroDiasEducacionApoyo.Visible = False
        txtNumeroDiasEducacionApoyo.Visible = False
        radioPeriodicamenteEducacionApoyo.Checked = False
        radioUnaVezEducacionApoyo.Checked = False
        chkEducacionApoyo.Checked = False
    End Sub

    Private Sub radioUnaVezEducacionApoyo_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezEducacionApoyo.CheckedChanged
        If radioUnaVezEducacionApoyo.Checked Then
            lblFechaInicioEducacionApoyo.Visible = True
            dtpFechaInicioEducacionApoyo.Visible = True
            lblHoraEducacionApoyo.Visible = True
            txtHoraEducacionApoyo.Visible = True
            lblCadaEducacionApoyo.Visible = False
            txtCadaEducacionApoyo.Visible = False
            lblNumeroDiasEducacionApoyo.Visible = False
            txtNumeroDiasEducacionApoyo.Visible = False
            txtHoraEducacionApoyo.Text = ""
            txtCadaEducacionApoyo.Text = ""
            txtNumeroDiasEducacionApoyo.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteEducacionApoyo_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteEducacionApoyo.CheckedChanged
        If radioPeriodicamenteEducacionApoyo.Checked Then
            lblFechaInicioEducacionApoyo.Visible = True
            dtpFechaInicioEducacionApoyo.Visible = True
            lblHoraEducacionApoyo.Visible = True
            txtHoraEducacionApoyo.Visible = True
            lblCadaEducacionApoyo.Visible = True
            txtCadaEducacionApoyo.Visible = True
            lblNumeroDiasEducacionApoyo.Visible = True
            txtNumeroDiasEducacionApoyo.Visible = True
            txtHoraEducacionApoyo.Text = ""
            txtCadaEducacionApoyo.Text = ""
            txtNumeroDiasEducacionApoyo.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkEntregaInformacion_CheckedChanged(sender As Object, e As EventArgs) Handles chkBajadaMedicamento.CheckedChanged
        If chkBajadaMedicamento.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkBajadaMedicamento.Name, chkBajadaMedicamento.Text))
            pnlBajadaMedicamento.Enabled = True
        Else
            hideInputsEntregaInformacion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkBajadaMedicamento.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlBajadaMedicamento.Enabled = False
        End If
    End Sub
    Private Sub hideInputsEntregaInformacion()
        lblFechaInicioBajadaMedicamento.Visible = False
        dtpFechaInicioBajadaMedicamento.Visible = False
        lblHoraBajadaMedicamento.Visible = False
        txtHoraBajadaMedicamento.Visible = False
        lblCadaBajadaMedicamento.Visible = False
        txtCadaBajadaMedicamento.Visible = False
        lblNumeroDiasBajadaMedicamento.Visible = False
        txtNumeroDiasBajadaMedicamento.Visible = False
        radioPeriodicamenteBajadaMedicamento.Checked = False
        radioUnaVezBajadaMedicamento.Checked = False
        chkBajadaMedicamento.Checked = False
    End Sub

    Private Sub radioUnaVezEntregaInformacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezBajadaMedicamento.CheckedChanged
        If radioUnaVezBajadaMedicamento.Checked Then
            lblFechaInicioBajadaMedicamento.Visible = True
            dtpFechaInicioBajadaMedicamento.Visible = True
            lblHoraBajadaMedicamento.Visible = True
            txtHoraBajadaMedicamento.Visible = True
            lblCadaBajadaMedicamento.Visible = False
            txtCadaBajadaMedicamento.Visible = False
            lblNumeroDiasBajadaMedicamento.Visible = False
            txtNumeroDiasBajadaMedicamento.Visible = False
            txtHoraBajadaMedicamento.Text = ""
            txtCadaBajadaMedicamento.Text = ""
            txtNumeroDiasBajadaMedicamento.Text = ""
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteEntregaInformacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteBajadaMedicamento.CheckedChanged
        If radioPeriodicamenteBajadaMedicamento.Checked Then
            lblFechaInicioBajadaMedicamento.Visible = True
            dtpFechaInicioBajadaMedicamento.Visible = True
            lblHoraBajadaMedicamento.Visible = True
            txtHoraBajadaMedicamento.Visible = True
            lblCadaBajadaMedicamento.Visible = True
            txtCadaBajadaMedicamento.Visible = True
            lblNumeroDiasBajadaMedicamento.Visible = True
            txtNumeroDiasBajadaMedicamento.Visible = True
            txtHoraBajadaMedicamento.Text = ""
            txtCadaBajadaMedicamento.Text = ""
            txtNumeroDiasBajadaMedicamento.Text = ""
            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub cleanFrmIntervencionEnfermeria()
        hideInputsMonitorizacion()
        hideInputsControlGlasgow()
        hideInputsAspiracionSecreciones()
        hideInputsVerificarFijacion()
        hideInputsVigilancia()
        hideInputsRevisionBrazalete()
        hideInputsCuracion()
        hideInputsRevisionContencion()
        hideInputsAplicacionEscalaCaidas()
        hideInputsAplicacionEscalaLpp()
        hideInputsEducacionApoyo()
        hideInputsEntregaInformacion()
    End Sub

    Private Sub expandirModalIntervencionEnfermeria()
        If listaRadioPeriodicamente.Count > 0 Then
            Me.Width = 1151
            btnGuardarIntervencionEnfermeria.Location = New Point(915, 543)
            btnCancelarIntervencionEnfermeria.Location = New Point(1023, 543)
        ElseIf listaRadioUnaVez.Count > 0 Then
            Me.Width = 941
            btnGuardarIntervencionEnfermeria.Location = New Point(695, 543)
            btnCancelarIntervencionEnfermeria.Location = New Point(809, 543)
        Else
            Me.Width = 703
            btnGuardarIntervencionEnfermeria.Location = New Point(466, 543)
            btnCancelarIntervencionEnfermeria.Location = New Point(574, 543)
        End If
    End Sub

    Private Sub addItemListaUnaVez()
        listaRadioUnaVez.Add(True)
    End Sub

    Private Sub removeItemListUnaVez()
        If listaRadioUnaVez.Count > 0 Then
            listaRadioUnaVez.RemoveAt(0)
        End If
    End Sub

    Private Sub addItemListaPeriodicamente()
        listaRadioPeriodicamente.Add(True)
    End Sub

    Private Sub removeItemListaPeriodicamente()
        If listaRadioPeriodicamente.Count > 0 Then
            listaRadioPeriodicamente.RemoveAt(0)
        End If
    End Sub
    Private Function invertirListaIntervencion(lista As DataGridView)
        Dim listaIntervencion As List(Of DataGridViewRow) = New List(Of DataGridViewRow)
        If lista.Rows.Count > 0 Then
            For Each row As DataGridViewRow In lista.Rows
                If row.Cells(1).Value = "ENF" Then
                    If row.Cells(4).Value.ToString().ToLower().Contains("aplicación escala riesgo") Then
                        row.Cells(4).Value = row.Cells(4).Value.ToString.Split("(")(0).Trim()
                    End If
                    listaIntervencion.Add(row)
                End If
            Next
            listaIntervencion.Reverse()
        End If
        Return listaIntervencion
    End Function
    Private Sub cambiarFormatoDateTimePicker(dtp As DateTimePicker)
        dtp.Format = DateTimePickerFormat.Custom
        dtp.CustomFormat = "dd/MM/yyyy"
        dtp.Value = DateTime.Now
        dtp.MinDate = dtp.Value
    End Sub

    Private Sub chkSeleccionaFechaHoraAnterior_CheckedChanged(sender As Object, e As EventArgs) Handles chkHabilitarFechaHoraAnterior.CheckedChanged
        If (chkHabilitarFechaHoraAnterior.Checked) Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, 1)
            Dim numeroUsuario As String = buscarCodigo.numCodigo
            If (numeroUsuario = "" Or numeroUsuario Is Nothing) Then
                chkHabilitarFechaHoraAnterior.Checked = False
                MsgBox("No tiene código asociado, comunicarse con informática")
            Else
                Dim MesAnterior As DateTime = DateTime.Now
                MesAnterior = MesAnterior.AddMonths(-1)
                dtpFechaInicioMonitorizacion.MinDate = MesAnterior
                dtpFechaInicioControlGlasgow.MinDate = MesAnterior
                dtpFechaInicioAspiracionSecreciones.MinDate = MesAnterior
                dtpFechaInicioVerificarFijacion.MinDate = MesAnterior
                dtpFechaInicioVigilancia.MinDate = MesAnterior
                dtpFechaInicioRevisionBrazalete.MinDate = MesAnterior
                dtpFechaInicioValoracionInspeccion.MinDate = MesAnterior
                dtpFechaInicioVvpPermeable.MinDate = MesAnterior
                dtpFechaInicioAplicacionEscalaCaida.MinDate = MesAnterior
                dtpFechaInicioAplicacionEscalaLpp.MinDate = MesAnterior
                dtpFechaInicioEducacionApoyo.MinDate = MesAnterior
                dtpFechaInicioBajadaMedicamento.MinDate = MesAnterior
            End If
        Else
            dtpFechaInicioMonitorizacion.MinDate = DateTime.Now
            dtpFechaInicioControlGlasgow.MinDate = DateTime.Now
            dtpFechaInicioAspiracionSecreciones.MinDate = DateTime.Now
            dtpFechaInicioVerificarFijacion.MinDate = DateTime.Now
            dtpFechaInicioVigilancia.MinDate = DateTime.Now
            dtpFechaInicioRevisionBrazalete.MinDate = DateTime.Now
            dtpFechaInicioValoracionInspeccion.MinDate = DateTime.Now
            dtpFechaInicioVvpPermeable.MinDate = DateTime.Now
            dtpFechaInicioAplicacionEscalaCaida.MinDate = DateTime.Now
            dtpFechaInicioAplicacionEscalaLpp.MinDate = DateTime.Now
            dtpFechaInicioEducacionApoyo.MinDate = DateTime.Now
            dtpFechaInicioBajadaMedicamento.MinDate = DateTime.Now
        End If
    End Sub

    Sub addFrmElegirIntervencion(_frmElegirIntervencion As FRM_ElegirIntervencion)
        Me.frmElegirIntervencion = _frmElegirIntervencion
    End Sub

    Private Sub cbbNivelAplicacionEscalaCaida_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbbNivelAplicacionEscalaCaida.SelectedIndexChanged
        pnlAplicacionEscalaCaida.Enabled = IIf(cbbNivelAplicacionEscalaCaida.SelectedIndex > 0 And chkAplicacionEscalaCaida.Checked, True, False)
    End Sub

    'Private Sub cbbNivelEscalaRiesgoLpp_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    pnlAplicacionEscalaLpp.Enabled = IIf(cbbNivelEscalaRiesgoLpp.SelectedIndex > 0 And chkAplicacionEscalaLpp.Checked, True, False)
    '    If cbbNivelEscalaRiesgoLpp.SelectedIndex = 1 Then
    '        txtNumeroDiasAplicacionEscalaLpp.Text = 1

    '    ElseIf (cbbNivelEscalaRiesgoLpp.SelectedIndex = 2) Then
    '        txtNumeroDiasAplicacionEscalaLpp.Text = 3
    '    ElseIf (cbbNivelEscalaRiesgoLpp.SelectedIndex = 3) Then
    '        txtNumeroDiasAplicacionEscalaLpp.Text = 7
    '    Else
    '        txtNumeroDiasAplicacionEscalaLpp.Text = ""
    '    End If
    'End Sub

    'Private Sub cbbRiesgoEscalaRiesgoLpp_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    If (cbbRiesgoEscalaRiesgoLpp.SelectedIndex = 1) Then
    '        txtCadaAplicacionEscalaLpp.Text = 3
    '    ElseIf (cbbRiesgoEscalaRiesgoLpp.SelectedIndex = 2) Then
    '        txtCadaAplicacionEscalaLpp.Text = 4
    '    ElseIf (cbbRiesgoEscalaRiesgoLpp.SelectedIndex = 3) Then
    '        txtCadaAplicacionEscalaLpp.Text = 2
    '    Else
    '        txtCadaAplicacionEscalaLpp.Text = ""
    '    End If
    'End Sub

    Private Sub chkHoraCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles chkHoraCuracion.CheckedChanged
        If (chkHoraCuracion.Checked) Then
            listaCuidados.Add(New Tuple(Of String, String)(chkHoraCuracion.Name, chkHoraCuracion.Text))
            pnlHoraCuracion.Enabled = True
        Else
            hideInputsCuracion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If (cuidado = chkHoraCuracion.Name) Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionEnfermeria()
            pnlHoraCuracion.Enabled = False
        End If
    End Sub

    Private Sub radioUnaVezHoraCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezHoraCuracion.CheckedChanged
        If (radioUnaVezHoraCuracion.Checked) Then
            lblFechaInicioHoraCuracion.Visible = True
            dtpFechaInicioHoraCuracion.Visible = True
            lblHoraHoraCuracion.Visible = True
            txtHoraHoraCuracion.Visible = True
            txtHoraHoraCuracion.Text = ""
            lblCadaHoraCuracion.Visible = False
            txtCadaHoraCuracion.Visible = False
            lblNumeroDiasHoraCuracion.Visible = False
            txtNumeroDiasHoraCuracion.Visible = False
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteHoraCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteHoraCuracion.CheckedChanged
        If (radioPeriodicamenteHoraCuracion.Checked) Then
            lblFechaInicioHoraCuracion.Visible = True
            dtpFechaInicioHoraCuracion.Visible = True
            lblHoraHoraCuracion.Visible = True
            txtHoraHoraCuracion.Visible = True
            lblCadaHoraCuracion.Visible = True
            txtCadaHoraCuracion.Visible = True
            lblNumeroDiasHoraCuracion.Visible = True
            txtNumeroDiasHoraCuracion.Visible = True

            txtHoraHoraCuracion.Text = ""
            txtCadaHoraCuracion.Text = ""
            txtNumeroDiasHoraCuracion.Text = ""

            AddItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            RemoveItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkValoracionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles chkValoracionPiel.CheckedChanged
        If (chkValoracionPiel.Checked) Then
            listaCuidados.Add(New Tuple(Of String, String)(chkValoracionPiel.Name, chkValoracionPiel.Text))
            pnlValoracionPiel.Enabled = True
        Else
            hideInputsValoracionPiel()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If (cuidado = chkValoracionPiel.Name) Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            pnlValoracionPiel.Enabled = False
        End If
    End Sub

    Sub hideInputsValoracionPiel()
        lblFechaInicioValoracionPiel.Visible = False
        dtpFechaInicioValoracionPiel.Visible = False
        lblHoraValoracionPiel.Visible = False
        txtHoraValoracionPiel.Visible = False
        lblCadaValoracionPiel.Visible = False
        txtCadaValoracionPiel.Visible = False
        lblNumeroDiasValoracionPiel.Visible = False
        txtNumeroDiasValoracionPiel.Visible = False
        radioUnaVezValoracionPiel.Checked = False
        radioPeriodicamenteValoracionPiel.Checked = False
        chkValoracionPiel.Checked = False
    End Sub

    Private Sub radioUnaVezValoracionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezValoracionPiel.CheckedChanged
        If (radioUnaVezValoracionPiel.Checked) Then
            lblFechaInicioValoracionPiel.Visible = True
            dtpFechaInicioValoracionPiel.Visible = True
            lblHoraValoracionPiel.Visible = True
            txtHoraValoracionPiel.Visible = True
            txtHoraValoracionPiel.Text = ""
            lblCadaValoracionPiel.Visible = False
            txtCadaValoracionPiel.Visible = False
            lblNumeroDiasValoracionPiel.Visible = False
            txtNumeroDiasValoracionPiel.Visible = False
            addItemListaUnaVez()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteValoracionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteValoracionPiel.CheckedChanged
        If (radioPeriodicamenteValoracionPiel.Checked) Then
            lblFechaInicioValoracionPiel.Visible = True
            dtpFechaInicioValoracionPiel.Visible = True
            lblHoraValoracionPiel.Visible = True
            txtHoraValoracionPiel.Visible = True
            txtHoraValoracionPiel.Text = ""
            lblCadaValoracionPiel.Visible = True
            txtCadaValoracionPiel.Visible = True
            txtCadaValoracionPiel.Text = ""
            lblNumeroDiasValoracionPiel.Visible = True
            txtNumeroDiasValoracionPiel.Visible = True
            txtNumeroDiasValoracionPiel.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionEnfermeria()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub radioSosAspiracionSecreciones_CheckedChanged(sender As Object, e As EventArgs) Handles radioSosAspiracionSecreciones.CheckedChanged
        If (radioSosAspiracionSecreciones.Checked) Then
            lblFechaInicioAspiracionSecreciones.Visible = False
            dtpFechaInicioAspiracionSecreciones.Visible = False
            lblHoraAspiracionSecreciones.Visible = False
            txtHoraAspiracionSecreciones.Visible = False
            lblCadaAspiracionSecreciones.Visible = False
            txtCadaAspiracionSecreciones.Visible = False
            lblNumeroDiasAspiracionSecreciones.Visible = False
            txtNumeroDiasAspiracionSecreciones.Visible = False
            expandirModalIntervencionEnfermeria()
        End If
    End Sub

    Private Sub radioSosVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioSosVerificarFijacion.CheckedChanged
        If (radioSosVerificarFijacion.Checked) Then
            lblFechaInicioVerificarFijiacion.Visible = False
            dtpFechaInicioVerificarFijacion.Visible = False
            lblHoraVerificarFijacion.Visible = False
            txtHoraVerificarFijacion.Visible = False
            lblCadaVerificarFijacion.Visible = False
            txtCadaVerificarFijacion.Visible = False
            lblNumeroDiasVerificarFijacion.Visible = False
            txtNumeroDiasVerificarFijacion.Visible = False
            expandirModalIntervencionEnfermeria()
        End If
    End Sub
End Class
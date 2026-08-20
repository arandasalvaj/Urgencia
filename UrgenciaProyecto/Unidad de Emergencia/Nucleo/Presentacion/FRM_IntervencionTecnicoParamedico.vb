Imports System.Text.RegularExpressions
Imports System.Windows.Forms.KeyPressEventArgs
Public Class FRM_IntervencionTecnicoParamedico

    Private controlador As CLS_Controlador
    Private numForm As String
    'listado global que permita almacenar los cuidados de intervencion de enfermeria seleccionados
    Private listaCuidados As List(Of Tuple(Of String, String))
    Private listaRadioUnaVez As List(Of Boolean)
    Private listaRadioPeriodicamente As List(Of Boolean)
    Private ReadOnly frmRegistroAtencion As FRM_RegistroAtencion
    Private frmElegirIntervencion As FRM_ElegirIntervencion

    Private Sub FRM_IntervencionTecnicoParamedico_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cambiarFormatoDateTimePicker(dtpFechaInicioControlSignosVitales)
        cambiarFormatoDateTimePicker(dtpFechaInicioRotacionOximetro)
        cambiarFormatoDateTimePicker(dtpFechaInicioCambioPañal)
        cambiarFormatoDateTimePicker(dtpFechaInicioAseoConfort)
        cambiarFormatoDateTimePicker(dtpFechaInicioCambioRopa)
        cambiarFormatoDateTimePicker(dtpFechaInicioHoraDisposicion)
        cambiarFormatoDateTimePicker(dtpFechaInicioRevisionRotacionSng)
        cambiarFormatoDateTimePicker(dtpFechaInicioRevisionRotacionCup)
        cambiarFormatoDateTimePicker(dtpFechaInicioVerificacionBaranda)
        cambiarFormatoDateTimePicker(dtpFechaInicioAseoCavidades)
        cambiarFormatoDateTimePicker(dtpFechaInicioLubricacionPiel)
        cambiarFormatoDateTimePicker(dtpFechaInicioProteccionProminencias)
        expandirModalIntervencionTecnicoParamedico()
        If frmRegistroAtencion.dgIntervencionesSolicitadas.Rows.Count > 0 Then
            For Each row As DataGridViewRow In invertirListaIntervencion(frmRegistroAtencion.dgIntervencionesSolicitadas)
                Dim cuidado As String = row.Cells(4).Value.ToString().Trim().ToLower()
                Select Case cuidado.Replace("(sos)", "").ToLower().Trim()
                    Case chkControlSignosVitales.Text.ToLower()
                        pnlUltimaintervencionControlSignosVitales.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaintervencionControlSignosVitales, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkAseoCavidades.Text.ToLower()
                        pnlUltimaIntervencionAseoCavidad.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionAseoCavidad, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkLubricacionPiel.Text.ToLower()
                        pnlUltimaIntervencionLubricacionPiel.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionLubricacionPiel, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkProteccionProminencias.Text.ToLower()
                        pnlUltimaIntervencionProteccionProminencias.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionProteccionProminencias, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkCambioPañal.Text.ToLower()
                        pnlUltimaIntervencionCambioPañal.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionCambioPañal, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkAseoConfort.Text.ToLower()
                        pnlUltimaIntervencionAseoConfort.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionAseoConfort, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkCambioRopa.Text.ToLower()
                        pnlUltimaIntervencionCambioRopa.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionCambioRopa, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkHoraDeposicion.Text.ToLower()
                        pnlUltimaIntervencionAlimentacionAsistida.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionAlimentacionAsistida, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkVerificacionBaranda.Text.ToLower()
                        pnlUltimaIntervencionVerificacionBaranda.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionVerificacionBaranda, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkRevisionRotacionSng.Text.ToLower()
                        pnlUltimaIntervencionRevisionRotacionSng.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionRevisionRotacionSng, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkRevisionRotacionCup.Text.ToLower()
                        pnlUltimaIntervencionRevisionRotacionCup.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionRevisionRotacionCup, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
                    Case chkRotacionOximetro.Text.ToLower()
                        pnlUltimaIntervencionRotacionOximetro.Visible = True
                        ttpUltimaIntervencionEnfermeria.SetToolTip(pnlUltimaIntervencionRotacionOximetro, $"{row.Cells(2).Value.ToString().Trim()} {row.Cells(3).Value.ToString().Trim()}")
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
    Private Sub btnCancelarIntervencionEnfermeria_Click(sender As Object, e As EventArgs) Handles btnCancelarIntervencionTecnicoParamedico.Click
        Me.Dispose()
    End Sub
    Private Sub checkControlSignosVitales_CheckedChanged(sender As Object, e As EventArgs) Handles chkControlSignosVitales.CheckedChanged
        If chkControlSignosVitales.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkControlSignosVitales.Name, chkControlSignosVitales.Text))
            pnlControlSignosVitales.Enabled = True
        Else
            hideInputsControlSignosVitales()
            If listaCuidados.Count > 0 Then
                Dim indice As Integer
                For i As Integer = 1 To listaCuidados.Count
                    indice = i - 1
                    Dim cuidado As String = listaCuidados(indice).Item1
                    If (cuidado = chkControlSignosVitales.Name) Then
                        listaCuidados.RemoveAt(indice)
                        Exit For
                    End If
                Next
            End If
            expandirModalIntervencionTecnicoParamedico()
            pnlControlSignosVitales.Enabled = False
        End If
    End Sub

    Private Sub radioMonitorizacionHoraFija_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezControlSignosVitales.CheckedChanged
        If radioUnaVezControlSignosVitales.Checked Then
            lblHoraInicioControlSignosVitales.Visible = True
            txtHoraControlSignosVitales.Text = ""
            txtHoraControlSignosVitales.Visible = True
            lblCadaControlSignosVitales.Visible = False
            txtCadaControlSignosVitales.Visible = False
            lblCadaControlSignosVitales.Visible = False
            lblNumeroDiasControlSignosVitales.Visible = False
            txtNumeroDiasControlSignosVitales.Visible = False
            lblFechaInicioControlSignosVitales.Visible = True
            dtpFechaInicioControlSignosVitales.Visible = True
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioMonitorizacionMasHoras_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteControlSignosVitales.CheckedChanged
        If radioPeriodicamenteControlSignosVitales.Checked Then
            lblHoraInicioControlSignosVitales.Visible = True
            txtHoraControlSignosVitales.Text = ""
            txtCadaControlSignosVitales.Text = ""
            txtCadaControlSignosVitales.Visible = True
            txtHoraControlSignosVitales.Visible = True
            lblCadaControlSignosVitales.Visible = True
            lblNumeroDiasControlSignosVitales.Visible = True
            txtNumeroDiasControlSignosVitales.Visible = True
            txtNumeroDiasControlSignosVitales.Text = ""
            lblFechaInicioControlSignosVitales.Visible = True
            dtpFechaInicioControlSignosVitales.Visible = True
            txtNumeroDiasControlSignosVitales.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub btnGuardarIntervencionEnfermeria_Click(sender As Object, e As EventArgs) Handles btnGuardarIntervencionTecnicoParamedico.Click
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

    Private Sub txtPeridicidadMonitorizacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtCadaControlSignosVitales.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 49 Or Asc(e.KeyChar) > 57 Then
                MsgBox("Debe ingresar valor numérico mayor a cero")
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub txtTurnoMonitorizacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasControlSignosVitales.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoControlGlasgow_KeyPress(ByVal sender As Object, e As KeyPressEventArgs)
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub

    Private Sub txtTurnoAspiracionSecreciones_KeyPress(ByVal sender As Object, e As KeyPressEventArgs)
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoVerificarFijacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasRotacionOximetro.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoVigilancia_KeyPress(ByVal sender As Object, e As KeyPressEventArgs)
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoRevisionBrazalete_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasCambioPañal.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoCuracion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasAseoConfort.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoRevisionContencion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasCambioRopa.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoAplicacionEscalaCaida_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasHoraDisposicion.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoAplicacionEscalaLpp_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasRevisionRotacionSng.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoEducacionApoyo_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasRevisionRotacionCup.KeyPress
        bloquearLetrasyCeroTxtNumeroDias(e)
    End Sub
    Private Sub txtTurnoEntregaInformacion_KeyPress(ByVal sender As Object, e As KeyPressEventArgs) Handles txtNumeroDiasVerificacionBaranda.KeyPress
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
        End If
        Return result
    End Function
    Private Sub hideInputsControlSignosVitales()
        lblFechaInicioControlSignosVitales.Visible = False
        dtpFechaInicioControlSignosVitales.Visible = False
        lblHoraInicioControlSignosVitales.Visible = False
        dtpFechaInicioControlSignosVitales.Visible = False
        lblHoraInicioControlSignosVitales.Visible = False
        txtHoraControlSignosVitales.Visible = False
        lblCadaControlSignosVitales.Visible = False
        txtCadaControlSignosVitales.Visible = False
        lblNumeroDiasControlSignosVitales.Visible = False
        txtNumeroDiasControlSignosVitales.Visible = False
        radioPeriodicamenteControlSignosVitales.Checked = False
        radioUnaVezControlSignosVitales.Checked = False
        chkControlSignosVitales.Checked = False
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
                        Case chkControlSignosVitales.Name.ToLower()
                            Dim fechaInicio As DateTime = dtpFechaInicioControlSignosVitales.Value.Date
                            Dim hora As MaskedTextBox = txtHoraControlSignosVitales
                            If (radioUnaVezControlSignosVitales.Checked) Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit Select
                                End If
                            ElseIf (radioPeriodicamenteControlSignosVitales.Checked) Then
                                Dim turno As String = txtNumeroDiasControlSignosVitales.Text
                                Dim periodicidad As String = txtCadaControlSignosVitales.Text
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
                        Case chkAseoCavidades.Name.ToLower()
                            Dim fechaInicio As DateTime = dtpFechaInicioAseoCavidades.Value.Date
                            Dim hora As MaskedTextBox = txtHoraAseoCavidades
                            If (radioUnaVezAseoCavidades.Checked) Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit Select
                                End If
                            ElseIf (radioPeriodicamenteAseoCavidades.Checked) Then
                                Dim turno As String = txtNumeroDiasAseoCavidades.Text
                                Dim periodicidad As String = txtCadaAseoCavidades.Text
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
                        Case chkLubricacionPiel.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraLubricacionPiel
                            Dim fechaInicio As DateTime = dtpFechaInicioLubricacionPiel.Value.Date
                            If radioUnaVezLubricacionPiel.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteLubricacionPiel.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasLubricacionPiel.Text
                                Dim periodicidad As String = txtCadaLubricacionPiel.Text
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
                        Case chkProteccionProminencias.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraProteccionProminencias
                            Dim fechaInicio As DateTime = dtpFechaInicioProteccionProminencias.Value.Date
                            If radioUnaVezProteccionProminencias.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteProteccionProminencias.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasProteccionProminencias.Text
                                Dim periodicidad As String = txtCadaProteccionProminencias.Text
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
                        Case chkCambioPañal.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraCambioPañal
                            Dim fechaInicio As DateTime = dtpFechaInicioCambioPañal.Value.Date
                            If radioUnaVezCambioPañal.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteCambioPañal.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasCambioPañal.Text
                                Dim periodicidad As String = txtCadaCambioPañal.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf Not (radioSosCambioPañal.Checked) Then
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkAseoConfort.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraAseoConfort
                            Dim fechaInicio As DateTime = dtpFechaInicioAseoConfort.Value.Date
                            If radioUnaVezAseoConfort.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteAseoConfort.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasAseoConfort.Text
                                Dim periodicidad As String = txtCadaAseoConfort.Text
                                tipo = "periodicamente"
                                If Not ValidateDatosIngresoIntervencion(hora, periodicidad, cuidado.Item2, turno, fechaInicio, tipo) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf Not (radioSosAseoConfort.Checked) Then
                                estanTodosLosCamposValidados = False
                                MsgBox($"Debe seleccionar una opción para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                Exit For
                            End If
                        Case chkCambioRopa.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraCambioRopa
                            Dim fechaInicio As DateTime = dtpFechaInicioCambioRopa.Value.Date
                            tipo = "una sola vez"
                            If radioUnaVezCambioRopa.Checked Then
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    MsgBox($"Debe seleccionar hora para {cuidado.Item2}", MsgBoxStyle.Exclamation)
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteCambioRopa.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasCambioRopa.Text
                                Dim periodicidad As String = txtCadaCambioRopa.Text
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
                        Case chkHoraDeposicion.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraHoraDisposicion
                            Dim fechaInicio As DateTime = dtpFechaInicioHoraDisposicion.Value.Date
                            If radioUnaVezHoraDisposicion.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteHoraDisposicion.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasHoraDisposicion.Text
                                Dim periodicidad As String = txtCadaHoraDisposicion.Text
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
                        Case chkVerificacionBaranda.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraVerificacionBaranda
                            Dim fechaInicio As DateTime = dtpFechaInicioVerificacionBaranda.Value.Date
                            If radioUnaVezVerificacionBaranda.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteVerificacionBaranda.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasVerificacionBaranda.Text
                                Dim periodicidad As String = txtCadaVerificacionBaranda.Text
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
                        Case chkRevisionRotacionSng.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraRevisionRotacionSng
                            Dim fechaInicio As DateTime = dtpFechaInicioRevisionRotacionSng.Value.Date
                            If radioUnaVezRevisionRotacionSng.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteRevisionRotacionSng.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasRevisionRotacionSng.Text
                                Dim periodicidad As String = txtCadaRevisionRotacionSng.Text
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
                        Case chkRevisionRotacionCup.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraRevisionRotacionCup
                            Dim fechaInicio As DateTime = dtpFechaInicioRevisionRotacionCup.Value.Date
                            If radioUnaVezRevisionRotacionCup.Checked Then
                                tipo = "una sola vez"
                                If Not IsValidTimeFormat(hora.Text) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteRevisionRotacionCup.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasRevisionRotacionCup.Text
                                Dim periodicidad As String = txtCadaRevisionRotacionCup.Text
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
                        Case chkRotacionOximetro.Name.ToLower()
                            Dim hora As MaskedTextBox = txtHoraRotacionOximetro
                            Dim fechaInicio As DateTime = dtpFechaInicioRotacionOximetro.Value.Date
                            If radioUnaVezRotacionOximetro.Checked Then
                                tipo = "una sola vez"
                                If Not (ValidateDatosIngresoIntervencion(hora, Nothing, cuidado.Item2, Nothing, fechaInicio, tipo)) Then
                                    estanTodosLosCamposValidados = False
                                    Exit For
                                End If
                            ElseIf (radioPeriodicamenteRotacionOximetro.Checked) Then
                                Dim esHoraTurno As Boolean = True
                                Dim turno As String = txtNumeroDiasRotacionOximetro.Text
                                Dim periodicidad As String = txtCadaRotacionOximetro.Text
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
                        If (buscarCodigo.tipoUser = "0010") Then
                            Dim lista_cuidados_aux As List(Of Tuple(Of String, String)) = listaCuidados.Select(Function(cuidado) cuidado).ToList()
                            For Each cuidado As Tuple(Of String, String) In listaCuidados
                                'Dim strgSinAcentos As String = System.Text.RegularExpressions.Regex.Replace(cuidado.Normalize(System.Text.NormalizationForm.FormD), "['\u0301]+", "")
                                'cuidado = strgSinAcentos.ToLower().Trim()
                                Select Case cuidado.Item1.ToLower()
                                    Case chkControlSignosVitales.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraControlSignosVitales
                                        Dim fechaInicio As DateTime = dtpFechaInicioControlSignosVitales.Value.Date
                                        Dim turno As String = txtNumeroDiasControlSignosVitales.Text
                                        If radioUnaVezControlSignosVitales.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteControlSignosVitales.Checked Then
                                            estanTodosLosCamposValidados = False
                                            Dim horaMinutos = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            Dim periodicidad As String = txtCadaControlSignosVitales.Text
                                            Dim esFinTurno As Boolean = True
                                            While esFinTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'ingreso por cada intervalo de acuerdo al periodo'
                                                'mientras periodicidad se mantenga dentrol del turno (07 AM), sigue el bucle iterando
                                            End While
                                        End If
                                    Case chkAseoCavidades.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraAseoCavidades
                                        Dim fechaInicio As DateTime = dtpFechaInicioAseoCavidades.Value.Date
                                        Dim turno As String = txtNumeroDiasAseoCavidades.Text
                                        If radioUnaVezAseoCavidades.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteAseoCavidades.Checked Then
                                            estanTodosLosCamposValidados = False
                                            Dim horaMinutos = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            Dim periodicidad As String = txtCadaAseoCavidades.Text
                                            Dim esFinTurno As Boolean = True
                                            While esFinTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                                'ingreso por cada intervalo de acuerdo al periodo'
                                                'mientras periodicidad se mantenga dentrol del turno (07 AM), sigue el bucle iterando
                                            End While
                                        End If
                                    Case chkRotacionOximetro.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraRotacionOximetro
                                        Dim fechaInicio As DateTime = dtpFechaInicioRotacionOximetro.Value.Date
                                        If radioUnaVezRotacionOximetro.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteRotacionOximetro.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasRotacionOximetro.Text
                                            Dim periodicidad As String = txtCadaRotacionOximetro.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkProteccionProminencias.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraProteccionProminencias
                                        Dim fechaInicio As DateTime = dtpFechaInicioProteccionProminencias.Value.Date
                                        If radioUnaVezProteccionProminencias.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteProteccionProminencias.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasProteccionProminencias.Text
                                            Dim periodicidad As String = txtCadaProteccionProminencias.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkCambioPañal.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraCambioPañal
                                        Dim fechaInicio As DateTime = dtpFechaInicioCambioPañal.Value.Date
                                        If radioUnaVezCambioPañal.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteCambioPañal.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasCambioPañal.Text
                                            Dim periodicidad As String = txtCadaCambioPañal.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            turno -= 1
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day + 1, 7, 59, 0)
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        ElseIf (radioSosCambioPañal.Checked) Then
                                            Dim fechaHoraActual As DateTime = DateTime.Now
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} (SOS)", fechaHoraActual.ToString("dd/MM/yyyy"), fechaHoraActual.ToString("HH:mm:ss"), "T", numeroUsuario)
                                        End If
                                    Case chkAseoConfort.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraAseoConfort
                                        Dim fechaInicio As DateTime = dtpFechaInicioAseoConfort.Value.Date
                                        If radioUnaVezAseoConfort.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                        ElseIf (radioPeriodicamenteAseoConfort.Checked) Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasAseoConfort.Text
                                            Dim periodicidad As String = txtCadaAseoConfort.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        ElseIf (radioSosAseoConfort.Checked) Then
                                            Dim fechaHoraActual As DateTime = DateTime.Now
                                            controlador.grabaCuidadoEnfermeria(numForm, $"{cuidado.Item2} (SOS)", fechaHoraActual.ToString("dd/MM/yyyy"), fechaHoraActual.ToString("HH:mm:ss"), "T", numeroUsuario)
                                        End If
                                    Case chkLubricacionPiel.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraLubricacionPiel
                                        Dim fechaInicio As DateTime = dtpFechaInicioLubricacionPiel.Value.Date
                                        If radioUnaVezLubricacionPiel.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteLubricacionPiel.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasLubricacionPiel.Text
                                            Dim periodicidad As String = txtCadaLubricacionPiel.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkCambioRopa.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraCambioRopa
                                        Dim fechaInicio As DateTime = dtpFechaInicioCambioRopa.Value.Date
                                        If radioUnaVezCambioRopa.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteCambioRopa.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasCambioRopa.Text
                                            Dim periodicidad As String = txtCadaCambioRopa.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkHoraDeposicion.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraHoraDisposicion
                                        Dim fechaInicio As DateTime = dtpFechaInicioHoraDisposicion.Value.Date
                                        If radioUnaVezHoraDisposicion.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteHoraDisposicion.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasHoraDisposicion.Text
                                            Dim periodicidad As String = txtCadaHoraDisposicion.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkRevisionRotacionSng.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraRevisionRotacionSng
                                        Dim fechaInicio As DateTime = dtpFechaInicioRevisionRotacionSng.Value.Date
                                        If radioUnaVezRevisionRotacionSng.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                        ElseIf radioPeriodicamenteRevisionRotacionSng.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasRevisionRotacionSng.Text
                                            Dim periodicidad As String = txtCadaRevisionRotacionSng.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkRevisionRotacionCup.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraRevisionRotacionCup
                                        Dim fechaInicio As DateTime = dtpFechaInicioRevisionRotacionCup.Value.Date
                                        If radioUnaVezRevisionRotacionCup.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                            frmRegistroAtencion.cargarGrillaIntervenciones()
                                        ElseIf radioPeriodicamenteRevisionRotacionCup.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasRevisionRotacionCup.Text
                                            Dim periodicidad As String = txtCadaRevisionRotacionCup.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                    Case chkVerificacionBaranda.Name.ToLower()
                                        Dim hora As MaskedTextBox = txtHoraVerificacionBaranda
                                        Dim fechaInicio As DateTime = dtpFechaInicioVerificacionBaranda.Value.Date
                                        If radioUnaVezVerificacionBaranda.Checked Then
                                            controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaInicio.ToString("dd/MM/yyyy"), hora.Text, "T", numeroUsuario)
                                        ElseIf radioPeriodicamenteVerificacionBaranda.Checked Then
                                            Dim esHoraTurno As Boolean = True
                                            Dim turno As String = txtNumeroDiasVerificacionBaranda.Text
                                            Dim periodicidad As String = txtCadaVerificacionBaranda.Text
                                            Dim horaMinutos As String() = hora.Text.Split(":")
                                            Dim fechaPeriodicidad As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, horaMinutos(0), horaMinutos(1), 0)
                                            fechaInicio = fechaInicio.AddDays(1)
                                            Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 7, 59, 0)
                                            turno -= 1
                                            horaLimite = horaLimite.AddDays(turno)
                                            While esHoraTurno
                                                If fechaPeriodicidad < horaLimite Then
                                                    controlador.grabaCuidadoEnfermeria(numForm, cuidado.Item2, fechaPeriodicidad.ToString("dd/MM/yyyy"), fechaPeriodicidad.ToString("HH:mm:ss"), "T", numeroUsuario)
                                                    fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                                                Else
                                                    Exit While
                                                End If
                                            End While
                                        End If
                                End Select
                            Next
                            cleanFrmIntervencionTecnicoParamedico()
                            frmRegistroAtencion.cargarGrillaIntervenciones()
                            Me.frmElegirIntervencion.Dispose()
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
    Private Sub chkRotacionOximetro_CheckedChanged(sender As Object, e As EventArgs) Handles chkRotacionOximetro.CheckedChanged
        If chkRotacionOximetro.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkRotacionOximetro.Name, chkRotacionOximetro.Text))
            pnlRotacionOximetro.Enabled = True
        Else
            hideInputsRotacionOximetro()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkRotacionOximetro.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlRotacionOximetro.Enabled = False
        End If
    End Sub

    Private Sub hideInputsRotacionOximetro()
        lblFechaInicioRotacionOximetro.Visible = False
        dtpFechaInicioRotacionOximetro.Visible = False
        lblHoraRotacionOximetro.Visible = False
        txtHoraRotacionOximetro.Visible = False
        lblCadaRotacionOximetro.Visible = False
        txtCadaRotacionOximetro.Visible = False
        lblNumeroDiasRotacionOximetro.Visible = False
        txtNumeroDiasRotacionOximetro.Visible = False
        radioPeriodicamenteRotacionOximetro.Checked = False
        radioUnaVezRotacionOximetro.Checked = False
        chkRotacionOximetro.Checked = False
    End Sub

    Private Sub radioUnaVezVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezRotacionOximetro.CheckedChanged
        If radioUnaVezRotacionOximetro.Checked Then
            lblFechaInicioRotacionOximetro.Visible = True
            dtpFechaInicioRotacionOximetro.Visible = True
            lblHoraRotacionOximetro.Visible = True
            txtHoraRotacionOximetro.Visible = True
            lblCadaRotacionOximetro.Visible = False
            txtCadaRotacionOximetro.Visible = False
            lblNumeroDiasRotacionOximetro.Visible = False
            txtNumeroDiasRotacionOximetro.Visible = False
            txtHoraRotacionOximetro.Text = ""
            txtCadaRotacionOximetro.Text = ""
            txtNumeroDiasRotacionOximetro.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteVerificarFijacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteRotacionOximetro.CheckedChanged
        If radioPeriodicamenteRotacionOximetro.Checked Then
            lblFechaInicioRotacionOximetro.Visible = True
            dtpFechaInicioRotacionOximetro.Visible = True
            lblHoraRotacionOximetro.Visible = True
            txtHoraRotacionOximetro.Visible = True
            lblCadaRotacionOximetro.Visible = True
            txtCadaRotacionOximetro.Visible = True
            lblNumeroDiasRotacionOximetro.Visible = True
            txtNumeroDiasRotacionOximetro.Visible = True
            txtHoraRotacionOximetro.Text = ""
            txtCadaRotacionOximetro.Text = ""
            txtNumeroDiasRotacionOximetro.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub
    Private Sub hideInputsCambioPañal()
        lblFechaInicioCambioPañal.Visible = False
        dtpFechaInicioCambioPañal.Visible = False
        lblHoraCambioPañal.Visible = False
        txtHoraCambioPañal.Visible = False
        lblCadaCambioPañal.Visible = False
        txtCadaCambioPañal.Visible = False
        lblNumeroDiasCambioPañal.Visible = False
        txtNumeroDiasCambioPañal.Visible = False
        radioPeriodicamenteCambioPañal.Checked = False
        radioUnaVezCambioPañal.Checked = False
        radioSosCambioPañal.Checked = False
        chkCambioPañal.Checked = False
    End Sub

    Private Sub chkRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles chkCambioPañal.CheckedChanged
        If chkCambioPañal.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkCambioPañal.Name, chkCambioPañal.Text))
            pnlCambioPañal.Enabled = True
        Else
            hideInputsCambioPañal()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkCambioPañal.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlCambioPañal.Enabled = False
        End If
    End Sub

    Private Sub radioUnaVezRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezCambioPañal.CheckedChanged
        If radioUnaVezCambioPañal.Checked Then
            lblFechaInicioCambioPañal.Visible = True
            dtpFechaInicioCambioPañal.Visible = True
            lblHoraCambioPañal.Visible = True
            txtHoraCambioPañal.Visible = True
            lblCadaCambioPañal.Visible = False
            txtCadaCambioPañal.Visible = False
            lblNumeroDiasCambioPañal.Visible = False
            txtNumeroDiasCambioPañal.Visible = False
            txtHoraCambioPañal.Text = ""
            txtCadaCambioPañal.Text = ""
            txtNumeroDiasCambioPañal.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteRevisionBrazalete_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteCambioPañal.CheckedChanged
        If radioPeriodicamenteCambioPañal.Checked Then
            lblFechaInicioCambioPañal.Visible = True
            dtpFechaInicioCambioPañal.Visible = True
            lblHoraCambioPañal.Visible = True
            txtHoraCambioPañal.Visible = True
            lblCadaCambioPañal.Visible = True
            txtCadaCambioPañal.Visible = True
            lblNumeroDiasCambioPañal.Visible = True
            txtNumeroDiasCambioPañal.Visible = True
            txtHoraCambioPañal.Text = ""
            txtCadaCambioPañal.Text = ""
            txtNumeroDiasCambioPañal.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles chkAseoConfort.CheckedChanged
        If chkAseoConfort.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkAseoConfort.Name, chkAseoConfort.Text))
            pnlAseoConfort.Enabled = True
        Else
            hideInputsAseoConfort()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkAseoConfort.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlAseoConfort.Enabled = False
        End If
    End Sub

    Private Sub hideInputsAseoConfort()
        lblFechaInicioAseoConfort.Visible = False
        dtpFechaInicioAseoConfort.Visible = False
        lblHoraAseoConfort.Visible = False
        txtHoraAseoConfort.Visible = False
        lblCadaAseoConfort.Visible = False
        txtCadaAseoConfort.Visible = False
        lblNumeroDiasAseoConfort.Visible = False
        txtNumeroDiasAseoConfort.Visible = False
        radioPeriodicamenteAseoConfort.Checked = False
        radioUnaVezAseoConfort.Checked = False
        radioSosAseoConfort.Checked = False
        chkAseoConfort.Checked = False
    End Sub

    Private Sub radioUnaVezCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezAseoConfort.CheckedChanged
        If radioUnaVezAseoConfort.Checked Then
            lblFechaInicioAseoConfort.Visible = True
            dtpFechaInicioAseoConfort.Visible = True
            lblHoraAseoConfort.Visible = True
            txtHoraAseoConfort.Visible = True
            lblCadaAseoConfort.Visible = False
            txtCadaAseoConfort.Visible = False
            lblNumeroDiasAseoConfort.Visible = False
            txtNumeroDiasAseoConfort.Visible = False
            txtHoraAseoConfort.Text = ""
            txtCadaAseoConfort.Text = ""
            txtNumeroDiasAseoConfort.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteCuracion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteAseoConfort.CheckedChanged
        If radioPeriodicamenteAseoConfort.Checked Then
            lblFechaInicioAseoConfort.Visible = True
            dtpFechaInicioAseoConfort.Visible = True
            lblHoraAseoConfort.Visible = True
            txtHoraAseoConfort.Visible = True
            lblCadaAseoConfort.Visible = True
            txtCadaAseoConfort.Visible = True
            lblNumeroDiasAseoConfort.Visible = True
            txtNumeroDiasAseoConfort.Visible = True
            txtHoraAseoConfort.Text = ""
            txtCadaAseoConfort.Text = ""
            txtNumeroDiasAseoConfort.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles chkCambioRopa.CheckedChanged
        If chkCambioRopa.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkCambioRopa.Name, chkCambioRopa.Text))
            pnlCambioRopa.Enabled = True
        Else
            hideInputsCambioRopa()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkCambioRopa.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlCambioRopa.Enabled = False
        End If
    End Sub

    Private Sub hideInputsCambioRopa()
        lblFechaInicioCambioRopa.Visible = False
        dtpFechaInicioCambioRopa.Visible = False
        lblHoraCambioRopa.Visible = False
        txtHoraCambioRopa.Visible = False
        lblCadaCambioRopa.Visible = False
        txtCadaCambioRopa.Visible = False
        lblNumeroDiasCambioRopa.Visible = False
        txtNumeroDiasCambioRopa.Visible = False
        radioPeriodicamenteCambioRopa.Checked = False
        radioUnaVezCambioRopa.Checked = False
        chkCambioRopa.Checked = False
    End Sub

    Private Sub radioUnaVezRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezCambioRopa.CheckedChanged
        If radioUnaVezCambioRopa.Checked Then
            lblFechaInicioCambioRopa.Visible = True
            dtpFechaInicioCambioRopa.Visible = True
            lblHoraCambioRopa.Visible = True
            txtHoraCambioRopa.Visible = True
            lblCadaCambioRopa.Visible = False
            txtCadaCambioRopa.Visible = False
            lblNumeroDiasCambioRopa.Visible = False
            txtNumeroDiasCambioRopa.Visible = False
            txtHoraCambioRopa.Text = ""
            txtCadaCambioRopa.Text = ""
            txtNumeroDiasCambioRopa.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteRevisionContencion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteCambioRopa.CheckedChanged
        If radioPeriodicamenteCambioRopa.Checked Then
            lblFechaInicioCambioRopa.Visible = True
            dtpFechaInicioCambioRopa.Visible = True
            lblHoraCambioRopa.Visible = True
            txtHoraCambioRopa.Visible = True
            lblCadaCambioRopa.Visible = True
            txtCadaCambioRopa.Visible = True
            lblNumeroDiasCambioRopa.Visible = True
            txtNumeroDiasCambioRopa.Visible = True
            txtHoraCambioRopa.Text = ""
            txtCadaCambioRopa.Text = ""
            txtNumeroDiasCambioRopa.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles chkHoraDeposicion.CheckedChanged
        If chkHoraDeposicion.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkHoraDeposicion.Name, chkHoraDeposicion.Text))
            pnlHoraDisposicion.Enabled = True
        Else
            hideInputsHoraDisposicion()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkHoraDeposicion.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlHoraDisposicion.Enabled = False
        End If
    End Sub

    Private Sub hideInputsHoraDisposicion()
        lblFechaHoraDisposicion.Visible = False
        dtpFechaInicioHoraDisposicion.Visible = False
        lblHoraHoraDisposicion.Visible = False
        txtHoraHoraDisposicion.Visible = False
        lblCadaHoraDisposicion.Visible = False
        txtCadaHoraDisposicion.Visible = False
        lblNumeroDiasHoraDisposicion.Visible = False
        txtNumeroDiasHoraDisposicion.Visible = False
        radioPeriodicamenteHoraDisposicion.Checked = False
        radioUnaVezHoraDisposicion.Checked = False
        chkHoraDeposicion.Checked = False
    End Sub

    Private Sub radioUnaVezAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezHoraDisposicion.CheckedChanged
        If radioUnaVezHoraDisposicion.Checked Then
            lblFechaHoraDisposicion.Visible = True
            dtpFechaInicioHoraDisposicion.Visible = True
            lblHoraHoraDisposicion.Visible = True
            txtHoraHoraDisposicion.Visible = True
            lblCadaHoraDisposicion.Visible = False
            txtCadaHoraDisposicion.Visible = False
            lblNumeroDiasHoraDisposicion.Visible = False
            txtNumeroDiasHoraDisposicion.Visible = False
            txtHoraHoraDisposicion.Text = ""
            txtCadaHoraDisposicion.Text = ""
            txtNumeroDiasHoraDisposicion.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAplicacionEscalaCaida_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteHoraDisposicion.CheckedChanged
        If radioPeriodicamenteHoraDisposicion.Checked Then
            lblFechaHoraDisposicion.Visible = True
            dtpFechaInicioHoraDisposicion.Visible = True
            lblHoraHoraDisposicion.Visible = True
            txtHoraHoraDisposicion.Visible = True
            lblCadaHoraDisposicion.Visible = True
            txtCadaHoraDisposicion.Visible = True
            lblNumeroDiasHoraDisposicion.Visible = True
            txtNumeroDiasHoraDisposicion.Visible = True
            txtHoraHoraDisposicion.Text = ""
            txtCadaHoraDisposicion.Text = ""
            txtNumeroDiasHoraDisposicion.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkRevisionRotacionSng_CheckedChanged(sender As Object, e As EventArgs) Handles chkRevisionRotacionSng.CheckedChanged
        If chkRevisionRotacionSng.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkRevisionRotacionSng.Name, chkRevisionRotacionSng.Text))
            pnlRevisionRotacionSng.Enabled = True
        Else
            hideInputsRotacionSng()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkRevisionRotacionSng.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlRevisionRotacionSng.Enabled = False
        End If
    End Sub

    Private Sub hideInputsRotacionSng()
        lblFechaInicioRevisionRotacionSng.Visible = False
        dtpFechaInicioRevisionRotacionSng.Visible = False
        lblHoraRevisionRotacionSng.Visible = False
        txtHoraRevisionRotacionSng.Visible = False
        lblCadaRevisionRotacionSng.Visible = False
        txtCadaRevisionRotacionSng.Visible = False
        lblNumeroDiasRevisionRotacionSng.Visible = False
        txtNumeroDiasRevisionRotacionSng.Visible = False
        radioPeriodicamenteRevisionRotacionSng.Checked = False
        radioUnaVezRevisionRotacionSng.Checked = False
        chkRevisionRotacionSng.Checked = False
    End Sub

    Private Sub radioUnaVezAplicacionEscalaLpp_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezRevisionRotacionSng.CheckedChanged
        If radioUnaVezRevisionRotacionSng.Checked Then
            lblFechaInicioRevisionRotacionSng.Visible = True
            dtpFechaInicioRevisionRotacionSng.Visible = True
            lblHoraRevisionRotacionSng.Visible = True
            txtHoraRevisionRotacionSng.Visible = True
            lblCadaRevisionRotacionSng.Visible = False
            txtCadaRevisionRotacionSng.Visible = False
            lblNumeroDiasRevisionRotacionSng.Visible = False
            txtNumeroDiasRevisionRotacionSng.Visible = False
            txtHoraRevisionRotacionSng.Text = ""
            txtCadaRevisionRotacionSng.Text = ""
            txtNumeroDiasRevisionRotacionSng.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAplicacionEscalaLpp_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteRevisionRotacionSng.CheckedChanged
        If radioPeriodicamenteRevisionRotacionSng.Checked Then
            lblFechaInicioRevisionRotacionSng.Visible = True
            dtpFechaInicioRevisionRotacionSng.Visible = True
            lblHoraRevisionRotacionSng.Visible = True
            txtHoraRevisionRotacionSng.Visible = True
            lblCadaRevisionRotacionSng.Visible = True
            txtCadaRevisionRotacionSng.Visible = True
            lblNumeroDiasRevisionRotacionSng.Visible = True
            txtNumeroDiasRevisionRotacionSng.Visible = True
            txtHoraRevisionRotacionSng.Text = ""
            txtCadaRevisionRotacionSng.Text = ""
            txtNumeroDiasRevisionRotacionSng.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkRevisionRotacionCup_CheckedChanged(sender As Object, e As EventArgs) Handles chkRevisionRotacionCup.CheckedChanged
        If chkRevisionRotacionCup.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkRevisionRotacionCup.Name, chkRevisionRotacionCup.Text))
            pnlRevisionRotacionCup.Enabled = True
        Else
            hideInputsRevisionRotacionCup()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkRevisionRotacionCup.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlRevisionRotacionCup.Enabled = False
        End If
    End Sub

    Private Sub hideInputsRevisionRotacionCup()
        lblFechaInicioRevisionRotacionCup.Visible = False
        dtpFechaInicioRevisionRotacionCup.Visible = False
        lblHoraRevisionRotacionCup.Visible = False
        txtHoraRevisionRotacionCup.Visible = False
        lblCadaRevisionRotacionCup.Visible = False
        txtCadaRevisionRotacionCup.Visible = False
        lblNumeroDiasRevisionRotacionCup.Visible = False
        txtNumeroDiasRevisionRotacionCup.Visible = False
        radioPeriodicamenteRevisionRotacionCup.Checked = False
        radioUnaVezRevisionRotacionCup.Checked = False
        chkRevisionRotacionCup.Checked = False
    End Sub

    Private Sub radioUnaVezEducacionApoyo_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezRevisionRotacionCup.CheckedChanged
        If radioUnaVezRevisionRotacionCup.Checked Then
            lblFechaInicioRevisionRotacionCup.Visible = True
            dtpFechaInicioRevisionRotacionCup.Visible = True
            lblHoraRevisionRotacionCup.Visible = True
            txtHoraRevisionRotacionCup.Visible = True
            lblCadaRevisionRotacionCup.Visible = False
            txtCadaRevisionRotacionCup.Visible = False
            lblNumeroDiasRevisionRotacionCup.Visible = False
            txtNumeroDiasRevisionRotacionCup.Visible = False
            txtHoraRevisionRotacionCup.Text = ""
            txtCadaRevisionRotacionCup.Text = ""
            txtNumeroDiasRevisionRotacionCup.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteEducacionApoyo_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteRevisionRotacionCup.CheckedChanged
        If radioPeriodicamenteRevisionRotacionCup.Checked Then
            lblFechaInicioRevisionRotacionCup.Visible = True
            dtpFechaInicioRevisionRotacionCup.Visible = True
            lblHoraRevisionRotacionCup.Visible = True
            txtHoraRevisionRotacionCup.Visible = True
            lblCadaRevisionRotacionCup.Visible = True
            txtCadaRevisionRotacionCup.Visible = True
            lblNumeroDiasRevisionRotacionCup.Visible = True
            txtNumeroDiasRevisionRotacionCup.Visible = True
            txtHoraRevisionRotacionCup.Text = ""
            txtCadaRevisionRotacionCup.Text = ""
            txtNumeroDiasRevisionRotacionCup.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkVerificacionBaranda_CheckedChanged(sender As Object, e As EventArgs) Handles chkVerificacionBaranda.CheckedChanged
        If chkVerificacionBaranda.Checked Then
            listaCuidados.Add(New Tuple(Of String, String)(chkVerificacionBaranda.Name, chkVerificacionBaranda.Text))
            pnlVerificacionBaranda.Enabled = True
        Else
            hideInputsVerificacionBaranda()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If cuidado = chkVerificacionBaranda.Name Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlVerificacionBaranda.Enabled = False
        End If
    End Sub
    Private Sub hideInputsVerificacionBaranda()
        lblFechaInicioVerificacionBaranda.Visible = False
        dtpFechaInicioVerificacionBaranda.Visible = False
        lblHoraVerificacionBaranda.Visible = False
        txtHoraVerificacionBaranda.Visible = False
        lblCadaVerificacionBaranda.Visible = False
        txtCadaVerificacionBaranda.Visible = False
        lblNumeroVerificacionBaranda.Visible = False
        txtNumeroDiasVerificacionBaranda.Visible = False
        radioPeriodicamenteVerificacionBaranda.Checked = False
        radioUnaVezVerificacionBaranda.Checked = False
        chkVerificacionBaranda.Checked = False
    End Sub
    Private Sub hideInputsAseoCavidades()
        lblFechaInicioAseoCavidades.Visible = False
        dtpFechaInicioAseoCavidades.Visible = False
        lblHoraAseoCavidades.Visible = False
        txtHoraAseoCavidades.Visible = False
        lblCadaAseoCavidades.Visible = False
        txtCadaAseoCavidades.Visible = False
        lblNumeroDiasAseoCavidades.Visible = False
        txtNumeroDiasAseoCavidades.Visible = False
        radioPeriodicamenteAseoCavidades.Checked = False
        radioUnaVezAseoCavidades.Checked = False
        chkAseoCavidades.Checked = False
    End Sub

    Private Sub radioUnaVezEntregaInformacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezVerificacionBaranda.CheckedChanged
        If radioUnaVezVerificacionBaranda.Checked Then
            lblFechaInicioVerificacionBaranda.Visible = True
            dtpFechaInicioVerificacionBaranda.Visible = True
            lblHoraVerificacionBaranda.Visible = True
            txtHoraVerificacionBaranda.Visible = True
            lblCadaVerificacionBaranda.Visible = False
            txtCadaVerificacionBaranda.Visible = False
            lblNumeroVerificacionBaranda.Visible = False
            txtNumeroDiasVerificacionBaranda.Visible = False
            txtHoraVerificacionBaranda.Text = ""
            txtCadaVerificacionBaranda.Text = ""
            txtNumeroDiasVerificacionBaranda.Text = ""
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteEntregaInformacion_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteVerificacionBaranda.CheckedChanged
        If radioPeriodicamenteVerificacionBaranda.Checked Then
            lblFechaInicioVerificacionBaranda.Visible = True
            dtpFechaInicioVerificacionBaranda.Visible = True
            lblHoraVerificacionBaranda.Visible = True
            txtHoraVerificacionBaranda.Visible = True
            lblCadaVerificacionBaranda.Visible = True
            txtCadaVerificacionBaranda.Visible = True
            lblNumeroVerificacionBaranda.Visible = True
            txtNumeroDiasVerificacionBaranda.Visible = True
            txtHoraVerificacionBaranda.Text = ""
            txtCadaVerificacionBaranda.Text = ""
            txtNumeroDiasVerificacionBaranda.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub cleanFrmIntervencionTecnicoParamedico()
        hideInputsControlSignosVitales()
        hideInputsAseoCavidades()
        hideInputsLubricacionPiel()
        hideInputsProteccionProminencias()
        hideInputsCambioPañal()
        hideInputsAseoConfort()
        hideInputsCambioRopa()
        hideInputsHoraDisposicion()
        hideInputsVerificacionBaranda()
        hideInputsRotacionSng()
        hideInputsRevisionRotacionCup()
        hideInputsRotacionOximetro()
    End Sub

    Private Sub expandirModalIntervencionTecnicoParamedico()
        If listaRadioPeriodicamente.Count > 0 Then
            Me.Width = 1093
            btnGuardarIntervencionTecnicoParamedico.Location = New Point(853, 512)
            btnCancelarIntervencionTecnicoParamedico.Location = New Point(961, 512)
        ElseIf listaRadioUnaVez.Count > 0 Then
            Me.Width = 877
            btnGuardarIntervencionTecnicoParamedico.Location = New Point(640, 512)
            btnCancelarIntervencionTecnicoParamedico.Location = New Point(748, 512)
        Else
            Me.Width = 651
            btnGuardarIntervencionTecnicoParamedico.Location = New Point(399, 512)
            btnCancelarIntervencionTecnicoParamedico.Location = New Point(517, 512)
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
                If row.Cells(1).Value = "TENS" Then
                    listaIntervencion.Add(row)
                End If
            Next
        End If
        listaIntervencion.Reverse()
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
                dtpFechaInicioControlSignosVitales.MinDate = MesAnterior
                'dtpFechaInicioMedicionResiduo.MinDate = MesAnterior
                'dtpFechaInicioCambioPosicion.MinDate = MesAnterior
                dtpFechaInicioRotacionOximetro.MinDate = MesAnterior
                'dtpFechaInicioProteccionesProminenciasOseas.MinDate = MesAnterior
                dtpFechaInicioCambioPañal.MinDate = MesAnterior
                dtpFechaInicioAseoConfort.MinDate = MesAnterior
                dtpFechaInicioCambioRopa.MinDate = MesAnterior
                dtpFechaInicioHoraDisposicion.MinDate = MesAnterior
                dtpFechaInicioRevisionRotacionSng.MinDate = MesAnterior
                dtpFechaInicioRevisionRotacionCup.MinDate = MesAnterior
                dtpFechaInicioVerificacionBaranda.MinDate = MesAnterior
            End If
        Else
            dtpFechaInicioControlSignosVitales.MinDate = DateTime.Now
            'dtpFechaInicioMedicionResiduo.MinDate = DateTime.Now
            'dtpFechaInicioCambioPosicion.MinDate = DateTime.Now
            dtpFechaInicioRotacionOximetro.MinDate = DateTime.Now
            'dtpFechaInicioProteccionesProminenciasOseas.MinDate = DateTime.Now
            dtpFechaInicioCambioPañal.MinDate = DateTime.Now
            dtpFechaInicioAseoConfort.MinDate = DateTime.Now
            dtpFechaInicioCambioRopa.MinDate = DateTime.Now
            dtpFechaInicioHoraDisposicion.MinDate = DateTime.Now
            dtpFechaInicioRevisionRotacionSng.MinDate = DateTime.Now
            dtpFechaInicioRevisionRotacionCup.MinDate = DateTime.Now
            dtpFechaInicioVerificacionBaranda.MinDate = DateTime.Now
        End If
    End Sub

    Private Sub chkAseoCavidades_CheckedChanged(sender As Object, e As EventArgs) Handles chkAseoCavidades.CheckedChanged
        If (chkAseoCavidades.Checked) Then
            listaCuidados.Add(New Tuple(Of String, String)(chkAseoCavidades.Name, chkAseoCavidades.Text))
            pnlAseoCavidades.Enabled = True
        Else
            hideInputsAseoCavidades()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If (cuidado = chkAseoCavidades.Name) Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlAseoCavidades.Enabled = False
        End If
    End Sub

    Private Sub radioUnaVezAseoCavidades_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezAseoCavidades.CheckedChanged
        If (radioUnaVezAseoCavidades.Checked) Then
            lblFechaInicioAseoCavidades.Visible = True
            dtpFechaInicioAseoCavidades.Visible = True
            lblHoraInicioControlSignosVitales.Visible = True
            txtHoraAseoCavidades.Text = ""
            txtHoraAseoCavidades.Visible = True
            lblCadaAseoCavidades.Visible = False
            txtCadaAseoCavidades.Visible = False
            lblNumeroDiasAseoCavidades.Visible = False
            txtNumeroDiasAseoCavidades.Visible = False
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteAseoCavidades_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteAseoCavidades.CheckedChanged
        If (radioPeriodicamenteAseoCavidades.Checked) Then
            lblFechaInicioAseoCavidades.Visible = True
            dtpFechaInicioAseoCavidades.Visible = True
            lblHoraAseoCavidades.Visible = True
            txtHoraAseoCavidades.Visible = True
            lblCadaAseoCavidades.Visible = True
            txtCadaAseoCavidades.Visible = True
            lblNumeroDiasAseoCavidades.Visible = True
            txtNumeroDiasAseoCavidades.Visible = True
            txtHoraAseoCavidades.Text = ""
            txtCadaAseoCavidades.Text = ""
            txtNumeroDiasAseoCavidades.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkLubricacionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles chkLubricacionPiel.CheckedChanged
        If (chkLubricacionPiel.Checked) Then
            listaCuidados.Add((New Tuple(Of String, String)(chkLubricacionPiel.Name, chkLubricacionPiel.Text)))
            pnlLubricacionPiel.Enabled = True
        Else
            hideInputsLubricacionPiel()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If (cuidado = chkLubricacionPiel.Name) Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlLubricacionPiel.Enabled = False
        End If
    End Sub

    Sub hideInputsLubricacionPiel()
        lblFechaInicioLubricacionPiel.Visible = False
        dtpFechaInicioLubricacionPiel.Visible = False
        lblHoraLubricacionPiel.Visible = False
        txtHoraLubricacionPiel.Visible = False
        lblCadaLubricacionPiel.Visible = False
        txtCadaLubricacionPiel.Visible = False
        lblNumeroDiasLubricacionPiel.Visible = False
        txtNumeroDiasLubricacionPiel.Visible = False
        radioPeriodicamenteLubricacionPiel.Checked = False
        radioUnaVezLubricacionPiel.Checked = False
        chkLubricacionPiel.Checked = False
    End Sub

    Private Sub radioUnaVezLubricacionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezLubricacionPiel.CheckedChanged
        If (radioUnaVezLubricacionPiel.Checked) Then
            lblFechaInicioLubricacionPiel.Visible = True
            dtpFechaInicioLubricacionPiel.Visible = True
            lblHoraLubricacionPiel.Visible = True
            txtHoraLubricacionPiel.Visible = True
            txtHoraLubricacionPiel.Text = ""
            lblCadaLubricacionPiel.Visible = False
            txtCadaLubricacionPiel.Visible = False
            lblNumeroDiasLubricacionPiel.Visible = False
            txtNumeroDiasLubricacionPiel.Visible = False
            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteLubricacionPiel_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteLubricacionPiel.CheckedChanged
        If (radioPeriodicamenteLubricacionPiel.Checked) Then
            lblFechaInicioLubricacionPiel.Visible = True
            dtpFechaInicioLubricacionPiel.Visible = True
            lblHoraLubricacionPiel.Visible = True
            txtHoraLubricacionPiel.Visible = True
            lblCadaLubricacionPiel.Visible = True
            txtCadaLubricacionPiel.Visible = True
            lblNumeroDiasLubricacionPiel.Visible = True
            txtNumeroDiasLubricacionPiel.Visible = True
            txtHoraLubricacionPiel.Text = ""
            txtCadaLubricacionPiel.Text = ""
            txtNumeroDiasLubricacionPiel.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub chkProteccionProminencias_CheckedChanged(sender As Object, e As EventArgs) Handles chkProteccionProminencias.CheckedChanged
        If (chkProteccionProminencias.Checked) Then
            listaCuidados.Add(New Tuple(Of String, String)(chkProteccionProminencias.Name, chkProteccionProminencias.Text))
            pnlProteccionProminencias.Enabled = True
        Else
            hideInputsProteccionProminencias()
            Dim indice As Integer
            Dim cuidado As String
            For i As Integer = 1 To listaCuidados.Count
                indice = i - 1
                cuidado = listaCuidados(indice).Item1
                If (cuidado = chkProteccionProminencias.Name) Then
                    listaCuidados.RemoveAt(indice)
                    Exit For
                End If
            Next
            expandirModalIntervencionTecnicoParamedico()
            pnlProteccionProminencias.Enabled = False
        End If
    End Sub

    Sub hideInputsProteccionProminencias()
        lblFechaInicioProteccionProminencias.Visible = False
        dtpFechaInicioProteccionProminencias.Visible = False
        lblHoraProteccionProminencias.Visible = False
        txtHoraProteccionProminencias.Visible = False
        lblCadaProteccionProminencias.Visible = False
        txtCadaProteccionProminencias.Visible = False
        lblNumeroDiasProteccionProminencias.Visible = False
        txtNumeroDiasProteccionProminencias.Visible = False
        radioUnaVezProteccionProminencias.Checked = False
        radioPeriodicamenteProteccionProminencias.Checked = False
        chkProteccionProminencias.Checked = False
    End Sub

    Private Sub radioUnaVezProteccionProminencias_CheckedChanged(sender As Object, e As EventArgs) Handles radioUnaVezProteccionProminencias.CheckedChanged
        If (radioUnaVezProteccionProminencias.Checked) Then
            lblFechaInicioProteccionProminencias.Visible = True
            dtpFechaInicioProteccionProminencias.Visible = True
            lblHoraProteccionProminencias.Visible = True
            txtHoraProteccionProminencias.Visible = True
            txtHoraProteccionProminencias.Text = ""
            lblCadaProteccionProminencias.Visible = False
            txtCadaProteccionProminencias.Visible = False
            lblNumeroDiasProteccionProminencias.Visible = False
            txtNumeroDiasProteccionProminencias.Visible = False

            AddItemListaUnaVez()
            expandirModalIntervencionTecnicoParamedico()
        Else
            RemoveItemListUnaVez()
        End If
    End Sub

    Private Sub radioPeriodicamenteProteccionProminencias_CheckedChanged(sender As Object, e As EventArgs) Handles radioPeriodicamenteProteccionProminencias.CheckedChanged
        If (radioPeriodicamenteProteccionProminencias.Checked) Then
            lblFechaInicioProteccionProminencias.Visible = True
            dtpFechaInicioProteccionProminencias.Visible = True
            lblHoraProteccionProminencias.Visible = True
            txtHoraProteccionProminencias.Visible = True
            lblCadaProteccionProminencias.Visible = True
            txtCadaProteccionProminencias.Visible = True
            lblNumeroDiasProteccionProminencias.Visible = True
            txtNumeroDiasProteccionProminencias.Visible = True
            txtHoraProteccionProminencias.Text = ""
            txtCadaProteccionProminencias.Text = ""
            txtNumeroDiasProteccionProminencias.Text = ""
            addItemListaPeriodicamente()
            expandirModalIntervencionTecnicoParamedico()
        Else
            removeItemListaPeriodicamente()
        End If
    End Sub

    Private Sub radioSosCambioPañal_CheckedChanged(sender As Object, e As EventArgs) Handles radioSosCambioPañal.CheckedChanged

    End Sub

    Private Sub radioSosAseoConfort_CheckedChanged(sender As Object, e As EventArgs) Handles radioSosAseoConfort.CheckedChanged

    End Sub

    Private Sub pnlCambioRopa_Paint(sender As Object, e As PaintEventArgs) Handles pnlCambioRopa.Paint

    End Sub
End Class
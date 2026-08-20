Public Class FRM_ProgramacionIndicacion
    Private frm_registroAtencion As FRM_RegistroAtencion
    Private listaIndicacionesSeleccionadas As List(Of DataGridViewRow)
    Private numForm As String
    Private controlador As CLS_Controlador
    Private lista_dtp As List(Of DateTimePicker)
    Private lista_gb As List(Of GroupBox)
    Sub New(_frm_registroAtencion As FRM_RegistroAtencion, _listaIndicacionesSeleccionadas As List(Of DataGridViewRow), _numForm As String, _controlador As CLS_Controlador)

        'Esta llamada es exigida por el diseñador.
        InitializeComponent()
        frm_registroAtencion = _frm_registroAtencion
        listaIndicacionesSeleccionadas = _listaIndicacionesSeleccionadas
        numForm = _numForm
        controlador = _controlador
        'Agregue cualquier inicialización después de la llamada a InitializeComponent().
        lista_dtp = New List(Of DateTimePicker)
        lista_gb = New List(Of GroupBox)

    End Sub
    Private Sub FRM_ProgramacionIndicacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadIntervencionesSeleccionaEnFrm()
    End Sub

    Protected Friend Sub loadIntervencionesSeleccionaEnFrm()
        Try
            If (listaIndicacionesSeleccionadas.Count > 0) Then
                Dim iteracion As Integer = 1
                Dim frmHeight As Integer = 152
                Dim frmButtonHeight As Integer = 78
                Dim EjeYGroupBox = 16
                Dim ejeXGroupBox = 10
                For Each indicacion As DataGridViewRow In listaIndicacionesSeleccionadas
                    Dim ejeX As Integer = 10
                    Dim ejeY As Integer = 16
                    If (iteracion >= 2) Then
                        frmHeight += 50
                        frmButtonHeight += 50
                        Me.chkHabilitarFechaHoraAnterior.Location = New Point(12, frmButtonHeight)
                        Me.MinimumSize = New Size(760, frmHeight)
                        Me.btnCerrar.Location = New Point(803, frmButtonHeight)
                        Me.btnGuardarProgramacionIndicacion.Location = New Point(710, frmButtonHeight)
                    Else
                        Me.btnCerrar.Location = New Point(803, frmButtonHeight)
                        Me.btnGuardarProgramacionIndicacion.Location = New Point(710, frmButtonHeight)
                    End If
                    Dim customLblCorrelativo As Label = New Label()
                    Dim customLblIndicacion As Label = New Label()
                    Dim customLblFecha As Label = New Label()
                    Dim customTxtFecha As DateTimePicker = New DateTimePicker()
                    Dim customLblHora As Label = New Label()
                    Dim customMskHora As MaskedTextBox = New MaskedTextBox()
                    Dim customlblCada As Label = New Label()
                    Dim customTxtCada As TextBox = New TextBox()
                    Dim customLblNumeroDias As Label = New Label()
                    Dim customTxtNumeroDias As TextBox = New TextBox()
                    Dim customRadioUnaVez As RadioButton = New RadioButton()
                    Dim customRadioPeriodicamente As RadioButton = New RadioButton()
                    Dim customRadioSos As RadioButton = New RadioButton()
                    Dim customGroupBox As GroupBox = New GroupBox()
                    customLblHora.Text = "Hora"
                    customLblFecha.Text = "Fecha Inicio"
                    customlblCada.Text = "Cada"
                    customLblNumeroDias.Text = "Número de días"
                    customTxtFecha.Format = DateTimePickerFormat.Short
                    customTxtFecha.CustomFormat = "dd/MM/yyyy"
                    customMskHora.Mask = "00:00"
                    customRadioUnaVez.Text = "Una Vez"
                    customRadioPeriodicamente.Text = "Periodicamente"
                    customRadioSos.Text = "SOS"
                    Dim splitFecha As String() = indicacion.Cells(1).Value.ToString().Trim().Split("/")
                    Dim fechaInicio As Date = New Date(splitFecha(2), splitFecha(1), splitFecha(0))
                    customLblIndicacion.Text = indicacion.Cells(3).Value.ToString().ToUpper().Trim()
                    customLblCorrelativo.Text = indicacion.Cells(0).Value.ToString()
                    customMskHora.Text = indicacion.Cells(2).Value.ToString().Trim()
                    customLblCorrelativo.Visible = False
                    customTxtFecha.MinDate = fechaInicio
                    customTxtFecha.Value = fechaInicio
                    customLblIndicacion.Location = New Point(ejeX, ejeY)
                    customRadioUnaVez.Location = New Point(ejeX + 170, ejeY)
                    customRadioPeriodicamente.Location = New Point(ejeX + 250, ejeY)
                    customRadioSos.Location = New Point(ejeX + 360, ejeY)
                    customLblFecha.Location = New Point(ejeX + 400, ejeY)
                    customTxtFecha.Location = New Point(ejeX + 480, ejeY - 2)
                    customLblHora.Location = New Point(ejeX + 570, ejeY)
                    customMskHora.Location = New Point(ejeX + 610, ejeY - 2)
                    customlblCada.Location = New Point(ejeX + 650, ejeY)
                    customTxtCada.Location = New Point(ejeX + 690, ejeY - 2)
                    customLblNumeroDias.Location = New Point(ejeX + 730, ejeY)
                    customTxtNumeroDias.Location = New Point(ejeX + 820, ejeY - 2)
                    'customTxtFecha.MinimumSize = New Size(84, 20)
                    'customLblIndicacion.MaximumSize = New Size(510, 20)
                    customLblIndicacion.MinimumSize = New Size(150, 20)
                    customTxtFecha.MaximumSize = New Size(80, 20)
                    'customMskTxt.MinimumSize = New Size(35, 20)
                    customMskHora.MaximumSize = New Size(34, 20)
                    customLblHora.MaximumSize = New Size(30, 13)
                    customLblFecha.MaximumSize = New Size(74, 13)
                    customlblCada.MaximumSize = New Size(32, 13)
                    customTxtCada.MaximumSize = New Size(33, 20)
                    customLblNumeroDias.MaximumSize = New Size(83, 13)
                    customTxtNumeroDias.MaximumSize = New Size(30, 20)
                    customRadioUnaVez.Size = New Size(75, 17)
                    customRadioPeriodicamente.Size = New Size(98, 17)
                    customRadioSos.Size = New Size(75, 17)

                    'Asignar identificador a cada input que modifique el valor de la indicacion'
                    customGroupBox.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&gpbx"
                    customRadioUnaVez.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&radioUnaVez"
                    customRadioPeriodicamente.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&radioPeriodicamente"
                    customRadioSos.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&radioSos"
                    customTxtFecha.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtHora"
                    customMskHora.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&mskHora"
                    customTxtCada.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtCada"
                    customTxtNumeroDias.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtNumeroDias"
                    customTxtCada.MaxLength = 2
                    customTxtNumeroDias.MaxLength = 1

                    customLblFecha.Enabled = False
                    customTxtFecha.Enabled = False
                    customLblHora.Enabled = False
                    customMskHora.Enabled = False
                    customlblCada.Enabled = False
                    customTxtCada.Enabled = False
                    customLblNumeroDias.Enabled = False
                    customTxtNumeroDias.Enabled = False

                    customGroupBox.Controls.Add(customLblIndicacion)
                    customGroupBox.Controls.Add(customRadioUnaVez)
                    customGroupBox.Controls.Add(customRadioPeriodicamente)
                    customGroupBox.Controls.Add(customRadioSos)
                    customGroupBox.Controls.Add(customLblFecha)
                    customGroupBox.Controls.Add(customTxtFecha)
                    customGroupBox.Controls.Add(customLblHora)
                    customGroupBox.Controls.Add(customMskHora)
                    customGroupBox.Controls.Add(customlblCada)
                    customGroupBox.Controls.Add(customTxtCada)
                    customGroupBox.Controls.Add(customLblNumeroDias)
                    customGroupBox.Controls.Add(customTxtNumeroDias)
                    customGroupBox.Controls.Add(customLblCorrelativo)
                    customGroupBox.Size = New Size(870, 50)
                    customGroupBox.Location = New Point(ejeXGroupBox, EjeYGroupBox)
                    customGroupBox.Parent = Me
                    'customLblIndicacion.Parent = Me
                    'customTxtFecha.Parent = Me
                    'customLblFecha.Parent = Me
                    'customLblHora.Parent = Me
                    'customMskHora.Parent = Me
                    'customlblCada.Parent = Me
                    'customTxtCada.Parent = Me
                    'customLblNumeroDias.Parent = Me
                    'customTxtNumeroDias.Parent = Me
                    'customLblCorrelativo.Parent = Me
                    'customTxtFecha.Parent = Me
                    'customRadioUnaVez.Parent = Me
                    'customRadioPeriodicamente.Parent = Me
                    'customRadioSos.Parent = Me
                    lista_dtp.Add(customTxtFecha)
                    lista_gb.Add(customGroupBox)
                    EjeYGroupBox += 50
                    iteracion += 1

                    AddHandler customRadioUnaVez.Click, AddressOf CustomRBUnaVez_Clicked
                    AddHandler customRadioPeriodicamente.Click, AddressOf CustomRBPeriodicamente_Clicked
                    AddHandler customRadioSos.Click, AddressOf CustomRBSos_Clicked

                Next
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub btnGuardarProgramacionIntervencion_Click(sender As Object, e As EventArgs) Handles btnGuardarProgramacionIndicacion.Click
        Try
            If (listaIndicacionesSeleccionadas.Count > 0 And Me.Controls.Count > 0) Then

                If Not (validarCamposProgramacion()) Then
                    Return
                Else
                    Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
                    CLS_Controlador.Abrir_Formulario(buscarCodigo, 1)
                    Dim numeroUsuario As String = buscarCodigo.numCodigo
                    If (numeroUsuario = "" Or numeroUsuario Is Nothing) Then
                        MsgBox("No tiene código asociado, comunicarse con informática", MsgBoxStyle.Information)
                        Return
                    Else
                        If (buscarCodigo.tipoUser = "0010") Then
                            Dim indice As Integer = 0
                            For Each i As DataGridViewRow In listaIndicacionesSeleccionadas
                                Dim indicacion As String = lista_gb(indice).Controls(0).Text
                                Dim radioUnavez As RadioButton = TryCast(lista_gb(indice).Controls(1), RadioButton)
                                Dim radioPeriodicamente As RadioButton = TryCast(lista_gb(indice).Controls(2), RadioButton)
                                Dim radioSos As RadioButton = TryCast(lista_gb(indice).Controls(3), RadioButton)
                                Dim txtFecha As DateTimePicker = TryCast(lista_gb(indice).Controls(5), DateTimePicker)
                                Dim txtHora As MaskedTextBox = TryCast(lista_gb(indice).Controls(7), MaskedTextBox)
                                Dim correlativo As String = lista_gb(indice).Controls(12).Text
                                If (radioUnavez.Checked) Then
                                    Dim result As List(Of DataGridViewRow) = listaIndicacionesSeleccionadas.Where(Function(t) t.Cells(0).Value = correlativo).ToList()
                                    If (result.Count > 0) Then
                                        Dim fechahoratratamiento As String = $"{result(0).Cells(1).Value.ToString().Trim()} {result(0).Cells(2).Value.ToString().Trim()}"
                                        Dim fechahoratratamientofrm As String = $"{txtFecha.Value.Date.ToString("dd/MM/yyyy")} {txtHora.Text}"
                                        If (DateTime.Parse(fechahoratratamiento) <> DateTime.Parse(fechahoratratamientofrm)) Then
                                            controlador.updateFechaHoraIndicacionMedica(numForm, correlativo, txtFecha.Value.Date.ToString("dd/MM/yyyy"), txtHora.Text)
                                        End If
                                    End If
                                    controlador.grabaCuidadoEnfermeria(numForm, indicacion, txtFecha.Value.Date.ToString("dd/MM/yyyy"), txtHora.Text, "I", buscarCodigo.numCodigo)
                                ElseIf (radioPeriodicamente.Checked) Then
                                    Dim txtCada As String = lista_gb(indice).Controls(9).Text
                                    Dim txtNumeroDias As String = lista_gb(indice).Controls(11).Text
                                    'Dim hoy As DateTime = DateTime.Now
                                    Dim esHoraTurno As Boolean = True
                                    Dim programacion As DateTime = New DateTime(txtFecha.Value.Date.Year, txtFecha.Value.Date.Month, txtFecha.Value.Date.Day, txtHora.Text.Split(":")(0).ToString(), txtHora.Text.Split(":")(1).ToString(), 0)
                                    txtFecha.Value = txtFecha.Value.Date.AddDays(Integer.Parse(txtNumeroDias))
                                    Dim horaLimite As DateTime = New DateTime(txtFecha.Value.Date.Year, txtFecha.Value.Date.Month, txtFecha.Value.Date.Day, 7, 59, 0)
                                    While (esHoraTurno)
                                        If (programacion < horaLimite) Then
                                            controlador.grabaCuidadoEnfermeria(numForm, indicacion.ToUpper().Trim(), programacion.ToString("dd/MM/yyyy"), programacion.ToString("HH:mm:ss"), "I", numeroUsuario)
                                            programacion = programacion.AddHours(Integer.Parse(txtCada))
                                        Else
                                            Exit While
                                        End If
                                    End While
                                    Dim result As List(Of DataGridViewRow) = listaIndicacionesSeleccionadas.Where(Function(t) t.Cells(0).Value = correlativo).ToList()
                                    If (result.Count > 0) Then
                                        Dim fechahoratratamiento As String = $"{result(0).Cells(1).Value.ToString().Trim()} {result(0).Cells(2).Value.ToString().Trim()}"
                                        Dim fechahoratratamientofrm As String = $"{txtFecha.Value.Date.ToString("dd/MM/yyyy")} {txtHora.Text}"
                                        If (DateTime.Parse(fechahoratratamiento) <> DateTime.Parse(fechahoratratamientofrm)) Then
                                            controlador.updateFechaHoraIndicacionMedica(numForm, correlativo, txtFecha.Value.Date.ToString("dd/MM/yyyy"), txtHora.Text)
                                        End If
                                    End If
                                ElseIf (radioSos.Checked) Then
                                    Dim hoy As DateTime = DateTime.Now
                                    controlador.grabaCuidadoEnfermeria(numForm, $"{indicacion.ToUpper().Trim()} (SOS)", hoy.ToString("dd/MM/yyyy"), hoy.ToString("HH:mm:ss"), "I", numeroUsuario)
                                End If
                                controlador.actualizarUsuarioProgramacionIndicacion(numForm, correlativo, numeroUsuario)
                                indice += 1
                                Me.frm_registroAtencion.cargarGrillaTratamientos()
                                Me.frm_registroAtencion.cargarGrillaIntervenciones()
                            Next
                            Me.Dispose()
                        Else
                            MsgBox("Debe tener privilegios de enfermería para realizar programación.", MsgBoxStyle.Information)
                        End If
                    End If

                End If
            End If
        Catch ex As Exception
            Debug.Print(ex.Message)
        End Try
    End Sub
    Private Function IsValidTimeFormat(time As String) As Boolean
        ' Intenta convertir el texto en un DateTime
        Dim tempTime As DateTime
        Return DateTime.TryParseExact(time, "HH:mm", Nothing, Globalization.DateTimeStyles.None, tempTime)
    End Function

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Dispose()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chkHabilitarFechaHoraAnterior.CheckedChanged
        If (chkHabilitarFechaHoraAnterior.Checked) Then
            Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 1)
            CLS_Controlador.Abrir_Formulario(buscarCodigo, True)
            Dim numeroUsuario As String = buscarCodigo.numCodigo
            If (numeroUsuario = "" Or numeroUsuario Is Nothing) Then
                chkHabilitarFechaHoraAnterior.Checked = False
                MsgBox("No tiene código asociado, comunicarse con informática", MsgBoxStyle.Information)
            ElseIf (buscarCodigo.tipoUser = "0010") Then
                For indice As Integer = 1 To lista_dtp.Count
                    lista_dtp(indice - 1).MinDate = DateTime.Now.AddMonths(-1)
                Next
            Else
                chkHabilitarFechaHoraAnterior.Checked = False
                MsgBox("Para habilitar fecha/hora anterior debe tener provilegios de supervisor", MsgBoxStyle.Information)
            End If
        Else
            For i As Integer = 1 To lista_dtp.Count
                lista_dtp(i - 1).MinDate = DateTime.Now.AddMonths(1)
                For Each indicacion As DataGridViewRow In listaIndicacionesSeleccionadas
                    If (lista_dtp(i - 1).Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtHora") Then
                        Dim splitFecha As String() = indicacion.Cells(1).Value.ToString().Trim().Split("/")
                        Dim fechaInicio As Date = New Date(splitFecha(2), splitFecha(1), splitFecha(0))
                        lista_dtp(i - 1).MinDate = fechaInicio
                        lista_dtp(i - 1).Value = fechaInicio
                    End If
                Next
            Next
        End If
    End Sub

    Private Sub CustomRBUnaVez_Clicked(sender As Object, e As EventArgs)
        Dim cstmRb As RadioButton = DirectCast(sender, RadioButton)
        If (lista_gb.Count > 0) Then
            Dim indice As Integer = 0
            For i = 1 To lista_gb.Count
                Dim gb As GroupBox = lista_gb(indice)
                If (gb.Controls(1).Name = cstmRb.Name) Then
                    gb.Controls(4).Enabled = True
                    gb.Controls(5).Enabled = True
                    gb.Controls(6).Enabled = True
                    gb.Controls(7).Enabled = True
                    gb.Controls(8).Enabled = False
                    gb.Controls(9).Enabled = False
                    gb.Controls(10).Enabled = False
                    gb.Controls(11).Enabled = False
                End If
                indice += 1
            Next
        End If
    End Sub

    Private Sub CustomRBPeriodicamente_Clicked(sender As Object, e As EventArgs)
        Dim cstmRb As RadioButton = DirectCast(sender, RadioButton)
        If (lista_gb.Count > 0) Then
            Dim indice As Integer = 0
            For i = 1 To lista_gb.Count
                Dim gb As GroupBox = lista_gb(indice)
                If (gb.Controls(2).Name = cstmRb.Name) Then
                    gb.Controls(4).Enabled = True
                    gb.Controls(5).Enabled = True
                    gb.Controls(6).Enabled = True
                    gb.Controls(7).Enabled = True
                    gb.Controls(8).Enabled = True
                    gb.Controls(9).Enabled = True
                    gb.Controls(10).Enabled = True
                    gb.Controls(11).Enabled = True
                End If
                indice += 1
            Next
        End If
    End Sub
    Private Sub CustomRBSos_Clicked(sender As Object, e As EventArgs)
        Dim cstmRb As RadioButton = DirectCast(sender, RadioButton)
        If (lista_gb.Count > 0) Then
            Dim indice As Integer = 0
            For i = 1 To lista_gb.Count
                Dim gb As GroupBox = lista_gb(indice)
                If (gb.Controls(3).Name = cstmRb.Name) Then
                    gb.Controls(4).Enabled = False
                    gb.Controls(5).Enabled = False
                    gb.Controls(6).Enabled = False
                    gb.Controls(7).Enabled = False
                    gb.Controls(8).Enabled = False
                    gb.Controls(9).Enabled = False
                    gb.Controls(10).Enabled = False
                    gb.Controls(11).Enabled = False
                End If
                indice += 1
            Next
        End If
    End Sub

    Private Function validarCamposProgramacion()
        validarCamposProgramacion = False
        Try
            If (lista_gb.Count > 0) Then
                Dim indice As Integer = 0
                For i = 1 To lista_gb.Count
                    Dim indicacion As String = lista_gb(indice).Controls(0).Text
                    Dim radioUnaVez As RadioButton = TryCast(lista_gb(indice).Controls(1), RadioButton)
                    Dim radioPeriodicamente As RadioButton = TryCast(lista_gb(indice).Controls(2), RadioButton)
                    Dim radioSos As RadioButton = TryCast(lista_gb(indice).Controls(3), RadioButton)
                    Dim txtFecha As DateTimePicker = TryCast(lista_gb(indice).Controls(5), DateTimePicker)
                    Dim txtHora As MaskedTextBox = TryCast(lista_gb(indice).Controls(7), MaskedTextBox)
                    If (radioUnaVez.Checked Or radioPeriodicamente.Checked Or radioSos.Checked) Then
                        If (radioUnaVez.Checked) Then
                            If (txtFecha.Value.ToString() <> "" And txtHora.Text <> "") Then
                                Dim fechaHoraProgramacion As DateTime = New DateTime(txtFecha.Value.Date.Year, txtFecha.Value.Date.Month, txtFecha.Value.Date.Day, txtHora.Text.Split(":")(0).ToString(), txtHora.Text.Split(":")(1).ToString(), 0)
                                Dim fechaActual As DateTime = DateTime.Now
                                If Not (fechaHoraProgramacion >= fechaActual) Then
                                    If Not (chkHabilitarFechaHoraAnterior.Checked) Then
                                        MsgBox($"Fecha y/u hora de programación debe ser mayor a la actual en {indicacion}")
                                        validarCamposProgramacion = False
                                        Exit For
                                    Else
                                        validarCamposProgramacion = True
                                    End If
                                Else
                                    validarCamposProgramacion = True
                                    Exit For
                                End If
                            Else
                                validarCamposProgramacion = False
                                MsgBox($"Debe llenar los campos en {indicacion}")
                                Exit For
                            End If
                        ElseIf (radioPeriodicamente.Checked) Then
                            Dim txtCada As TextBox = TryCast(lista_gb(indice).Controls(9), TextBox)
                            Dim txtNumeroDias As TextBox = TryCast(lista_gb(indice).Controls(11), TextBox)
                            If (txtFecha.Value.ToString() <> "" And txtHora.Text <> "" And txtCada.Text <> "" And txtNumeroDias.Text <> "") Then
                                If (Integer.Parse(txtCada.Text) > 0 And Integer.Parse(txtCada.Text) <= 24) Then
                                    If (Integer.Parse(txtNumeroDias.Text) > 0 And Integer.Parse(txtNumeroDias.Text) <= 5) Then
                                        validarCamposProgramacion = True
                                    Else
                                        validarCamposProgramacion = False
                                        MsgBox($"Número de días debe ser entre 1 a 5 en {indicacion}", MsgBoxStyle.Information)
                                        Exit For
                                    End If
                                Else
                                    validarCamposProgramacion = False
                                    MsgBox($"Periodicidad debe ser entre 1 y 24 hrs en {indicacion}", MsgBoxStyle.Information)
                                    Exit For
                                End If
                            Else
                                validarCamposProgramacion = False
                                MsgBox($"Debe rellenar todos los campos en {indicacion}", MsgBoxStyle.Information)
                                Exit For
                            End If
                        ElseIf (radioSos.Checked) Then
                            validarCamposProgramacion = True
                        End If
                    Else
                        validarCamposProgramacion = False
                        MsgBox($"Debe seleccionar una opción en {indicacion}", MsgBoxStyle.Information)
                        Exit For
                    End If
                    indice += 1
                Next
            Else
                MsgBox("Ha ocurrido un problema, vuelva a seleccionar las indicaciones a programar", MsgBoxStyle.Information)
            End If

        Catch ex As Exception
            Debug.Print(ex.Message)
        End Try

        Return validarCamposProgramacion
    End Function

End Class
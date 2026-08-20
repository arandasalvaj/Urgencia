Public Class FRM_ProgramacionIndicacion

    Private frm_registroAtencion As FRM_RegistroAtencion
    Private listaIntervencionesSeleccionadas As List(Of DataGridViewRow)
    Private numForm As String
    Private controlador As CLS_Controlador

    Sub New(_frm_registroAtencion As FRM_RegistroAtencion, _listaIntervencionesSeleccionadas As List(Of DataGridViewRow), _numForm As String, _controlador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        frm_registroAtencion = _frm_registroAtencion
        listaIntervencionesSeleccionadas = _listaIntervencionesSeleccionadas
        numForm = _numForm
        controlador = _controlador
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
    Private Sub FRM_ProgramacionIntervencion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadIntervencionesSeleccionaEnFrm()
    End Sub

    Protected Friend Sub loadIntervencionesSeleccionaEnFrm()
        Try
            If (listaIntervencionesSeleccionadas.Count > 0) Then
                Dim ejeX As Integer = 50
                Dim ejeY As Integer = 56
                For Each indicacion As DataGridViewRow In listaIntervencionesSeleccionadas
                    Dim customLblIndicacion As Label = New Label()
                    Dim customLblFecha As Label = New Label()
                    Dim customTxtFecha As DateTimePicker = New DateTimePicker()
                    Dim customLblHora As Label = New Label()
                    Dim customMskHora As MaskedTextBox = New MaskedTextBox()
                    Dim customlblCada As Label = New Label()
                    Dim customTxtCada As TextBox = New TextBox()
                    Dim customLblNumeroDias As Label = New Label()
                    Dim customTxtNumeroDias As TextBox = New TextBox()
                    customLblHora.Text = "Hora"
                    customLblFecha.Text = "Fecha Inicio"
                    customlblCada.Text = "Cada"
                    customLblNumeroDias.Text = "Número de días"
                    customTxtFecha.Format = DateTimePickerFormat.Short
                    customTxtFecha.CustomFormat = "dd/MM/yyyy"
                    customMskHora.Mask = "00:00"
                    Dim splitFecha As String() = indicacion.Cells(1).Value.ToString().Trim().Split("/")
                    Dim fechaInicio As Date = New Date(splitFecha(2), splitFecha(1), splitFecha(0))
                    customLblIndicacion.Text = indicacion.Cells(3).Value.ToString().ToUpper().Trim()
                    customMskHora.Text = indicacion.Cells(2).Value.ToString().Trim()
                    customTxtFecha.Value = fechaInicio
                    customLblIndicacion.Location = New Point(ejeX, ejeY)
                    customLblFecha.Location = New Point(ejeX + 160, ejeY + 3)
                    customTxtFecha.Location = New Point(ejeX + 230, ejeY)
                    customLblHora.Location = New Point(ejeX + 320, ejeY + 3)
                    customMskHora.Location = New Point(ejeX + 355, ejeY)
                    customlblCada.Location = New Point(ejeX + 410, ejeY + 3)
                    customTxtCada.Location = New Point(ejeX + 450, ejeY)
                    customLblNumeroDias.Location = New Point(ejeX + 500, ejeY + 3)
                    customTxtNumeroDias.Location = New Point(ejeX + 590, ejeY)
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

                    'Asignar identificador a cada input que modifique el valor de la indicacion'
                    customTxtFecha.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtHora"
                    customMskHora.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&mskHora"
                    customTxtCada.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtCada"
                    customTxtNumeroDias.Name = $"{indicacion.Cells(0).Value.ToString().Trim()}&{indicacion.Cells(3).Value.ToString().Trim()}&txtNumeroDias"

                    Me.Controls.Add(customLblIndicacion)
                    Me.Controls.Add(customTxtFecha)
                    Me.Controls.Add(customLblFecha)
                    Me.Controls.Add(customLblHora)
                    Me.Controls.Add(customMskHora)
                    Me.Controls.Add(customlblCada)
                    Me.Controls.Add(customTxtCada)
                    Me.Controls.Add(customLblNumeroDias)
                    Me.Controls.Add(customTxtNumeroDias)
                    'customCheck.Visible = True
                    ejeY += 24
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Dispose()
    End Sub

    Private Sub btnGuardarProgramacionIntervencion_Click(sender As Object, e As EventArgs) Handles btnGuardarProgramacionIntervencion.Click
        Try
            If (listaIntervencionesSeleccionadas.Count > 0 And Me.Controls.Count > 0) Then
                Dim posicion As Integer = 3
                Dim estanLosCamposRellenados = True
                For Each i As DataGridViewRow In listaIntervencionesSeleccionadas
                    Dim frmLblIndicacion As Control = Me.Controls(posicion - 1)
                    Dim frmTxtFecha As Control = Me.Controls(posicion)
                    Dim frmTxtHora As Control = Me.Controls(posicion + 3)
                    Dim frmTxtCada As Control = Me.Controls(posicion + 5)
                    Dim frmTxtNumeroDias As Control = Me.Controls(posicion + 7)
                    If Not (frmTxtCada.Text <> "" And frmTxtNumeroDias.Text <> "") Then
                        estanLosCamposRellenados = False
                        MsgBox($"Debe ingresar periodicidad y numero días a aplicar {frmLblIndicacion.Text}", MsgBoxStyle.Critical)
                        Exit For
                    ElseIf Not (Integer.Parse(frmTxtCada.Text) > 0 And Integer.Parse(frmTxtNumeroDias.Text) > 0) Then
                        estanLosCamposRellenados = False
                        MsgBox($"Deben ser mayor a cero {frmLblIndicacion.Text}", MsgBoxStyle.Critical)
                        Exit For
                    ElseIf Not (IsValidTimeFormat(frmTxtHora.Text)) Then
                        estanLosCamposRellenados = False
                        MsgBox($"Deben ingresar hora {frmLblIndicacion.Text}", MsgBoxStyle.Critical)
                        Exit For
                    End If
                    posicion += 9
                Next
                If (estanLosCamposRellenados) Then
                    posicion = 3
                    For Each i As DataGridViewRow In listaIntervencionesSeleccionadas
                        Dim frmLblIndicacion As Control = Me.Controls(posicion - 1)
                        Dim esHoraTurno As Boolean = True
                        Dim frmTxtFecha As Control = Me.Controls(posicion)
                        Dim fechaInicio As DateTime = frmTxtFecha.Text
                        Dim frmTxtHora As Control = Me.Controls(posicion + 3)
                        Dim frmTxtCada As Control = Me.Controls(posicion + 5)
                        Dim frmTxtNumeroDias As Control = Me.Controls(posicion + 7)
                        'Dim turno As String = txtNumeroDiasVerificarFijacion.Text
                        Dim horaMinutos As String() = frmTxtHora.Text.Split(":")
                        Dim horaLimite As DateTime = New DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day + Integer.Parse(frmTxtNumeroDias.Text), 23, 59, 0)
                        ''turno -= 1
                        fechaInicio = fechaInicio.AddHours(Integer.Parse(frmTxtCada.Text))
                        While esHoraTurno
                            If fechaInicio < horaLimite Then
                                controlador.grabaCuidadoEnfermeria(numForm, frmLblIndicacion.Text.Trim().ToUpper(), fechaInicio.ToString("dd/mm/yyyy"), fechaInicio.ToString("hh:mm:ss"), "CE", numerousuario)
                                'fechaPeriodicidad = fechaPeriodicidad.AddHours(periodicidad)
                            Else
                                Exit While
                            End If
                            'hideInputsVerificarFijacion()
                        End While
                        posicion += 9
                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Function IsValidTimeFormat(time As String) As Boolean
        ' Intenta convertir el texto en un DateTime
        Dim tempTime As DateTime
        Return DateTime.TryParseExact(time, "HH:mm", Nothing, Globalization.DateTimeStyles.None, tempTime)
    End Function
End Class
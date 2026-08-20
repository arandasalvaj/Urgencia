Imports System.Globalization

Public Class FRM_TrasladoCamilla
    Private controlador As CLS_Controlador
    Private dau As CLS_Dau
    Private edificio As String
    Private numForm As String
    Private tieneEgreso As String

    '--Datos Paciente
    Private numPaciente As Integer
    Private edad As Integer
    Private edadCateg As Integer
    Private _sala As String
    Private _camillaSelec As String = ""
    Private cambioEdificio As String

    Private estado As String

    Sub New(ByVal _controlador As CLS_Controlador, _edificio As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio


    End Sub

    Private Sub FRM_TrasladoCamilla_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, TAB_BoxText)
        controlador.LlenarCombo(CLS_Combo.tipoCombo.motivoTraslado, Nothing, cbMotivoTraslado)
        pbTraslado.Image = ImageListCamas.Images.Item(0)
    End Sub
    Private Sub EnterNumerForm()
        LimpiaFormRegistroAtencion()
        Dim esEgreso As Integer = controlador.calcularEgreso(numForm)

        If esEgreso > 0 Then
            MsgBox("PACIENTE EGRESADO DE URGENCIA", vbOKOnly, "Aviso de Atención")
            tieneEgreso = "S"
        Else
            tieneEgreso = ""
        End If
        Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
        If existeDau = "si" Then
            cargarAntecedentesDau(numForm)
        End If

    End Sub
    Private Sub cargarAntecedentesDau(numForm As String)
        dau = controlador.cargaRegAtencionUrgencia(numForm)

        If dau.obtVigencia = "N" Then
            MsgBox("DAU No Vigente...", vbOKOnly, "Aviso de Atención")
            Exit Sub
        End If

        dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)
        RPA_FOR_NumerFormu.Text = dau.obtNumForm
        PAC_PAC_Rut.Text = dau.obtPaciente.obtRut
        PAC_PAC_Nombre.Text = dau.obtPaciente.obtNombre & " " & dau.obtPaciente.obtApPaterno & " " & dau.obtPaciente.obtApMaterno 'obtNumPaciente
        PAC_NUM.Text = dau.obtPaciente.obtNumPaciente
        PAC_CAR_NumerFicha.Text = dau.obtPaciente.obtNumFicha
        PAC_Edad.Text = dau.obtPaciente.obtEdad
        PAC_Unidad.Text = dau.obtPaciente.obtUnidadEdad
        numPaciente = dau.obtPaciente.obtNumPaciente
        cargarDiscapacidadPaciente()
        cargarAntecedentesClinicos()
        If tieneEgreso = "" Then
            cargarLugarAtencion()
            gbTraslado.Enabled = True
        Else
            lblEstado.Text = "PACIENTE EGRESADO DE URGENCIA: Fecha, " & dau.obtAtencionUrgencia.obtFechaEgreso
            lblEstado.Visible = True
            gbTraslado.Enabled = False

        End If
    End Sub
    Private Sub cargarAntecedentesClinicos()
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

    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As Object, e As KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            If RPA_FOR_NumerFormu.Text = "" Then
                MsgBox("Debe Ingresar Número de Dau", vbObjectError)
                Exit Sub
            Else
                numForm = Trim(RPA_FOR_NumerFormu.Text)
                EnterNumerForm()
            End If
        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub Btn_BuscarDau_Click(sender As Object, e As EventArgs) Handles Btn_BuscarDau.Click
        Dim buscarDau As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(0, controlador)
        CLS_Controlador.Abrir_Formulario(buscarDau, True)
        numForm = buscarDau.numForm
        EnterNumerForm()
    End Sub
    Public Sub cargarLugarAtencion()
        Dim lugarAtencion As CLS_LugarAtencion
        lugarAtencion = controlador.obtenerLugarAtencion(numForm)
        If lugarAtencion IsNot Nothing Then
            If lugarAtencion.getLugar = "3" Then
                lblLugarAtencion.Text = "ATENCION NO RESPIRATORIA"
            ElseIf lugarAtencion.getLugar = "2" Then
                lblLugarAtencion.Text = "ATENCION RESPIRATORIA"
            End If
            lblSala.Text = lugarAtencion.getSala
            Me.lblBoxAtencion.Text = lugarAtencion.getBox
            Me.lblCamilla.Text = lugarAtencion.getCamilla
            Select Case Trim(lugarAtencion.getEstadoCamilla)
                Case "01"
                    pbTraslado.Image = ImageListCamas.Images.Item(3)
                Case "02"
                    pbTraslado.Image = ImageListCamas.Images.Item(8)
                Case Else
                    pbTraslado.Image = ImageListCamas.Images.Item(4)
            End Select

            cargarDestinoPaciente(lugarAtencion)
        End If

    End Sub
    Private Sub LimpiaFormRegistroAtencion()

        'Datos recep folio
        PAC_PAC_Rut.Text = "."
        PAC_PAC_Nombre.Text = "."
        PAC_CAR_NumerFicha.Text = "."
        PAC_Edad.Text = "."
        PAC_Unidad.Text = "."
        lb_diabetico.Visible = False
        lb_alergico.Visible = False
        lb_hipertenso.Visible = False
        lbldiscapacidad.Visible = False
        RPA_FOR_NumerFormu.Text = ""

        'Isapre
        lbl_Isapre.Visible = False

        'estado
        lblEstado.Text = "ESTADO"
        lblEstado.Visible = False

        'Detalle atencion
        lblSala.Text = "."
        lblLugarAtencion.Text = "------------"
        lblBoxAtencion.Text = "."
        lblCamilla.Text = "."
        pbTraslado.Image = ImageListCamas.Images.Item(0)

    End Sub

    Private Sub cargarDestinoPaciente(lugarAtencion As CLS_LugarAtencion)
        If lugarAtencion.getLugar = "3" Then
            lblLugarDestino.Text = "ATENCION RESPIRATORIA"
            cambioEdificio = "2"
        ElseIf lugarAtencion.getLugar = "2" Then
            lblLugarDestino.Text = "ATENCION NO RESPIRATORIA"
            cambioEdificio = "3"
        End If
        Select Case lugarAtencion.getEstadoCamilla
            Case "01"
                rbHospitalizado.Checked = True
                estado = "01"
            Case "02"
                rbNormal.Checked = True
                estado = "02"
            Case "03"
                rbObservacion.Checked = True
                estado = "03"
            Case Else
                rbObservacion.Checked = False
                rbNormal.Checked = False
                rbHospitalizado.Checked = False
                estado = ""

        End Select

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
                            Else
                                If ListaPabellones.Item(i).get_eshosp = "03" Then 'observación
                                    pab.Image = ImageListCamas.Images.Item(4)
                                    etiqueta.ForeColor = Color.Teal
                                Else
                                    pab.Image = ImageListCamas.Images.Item(8) 'ocupada
                                    etiqueta.ForeColor = Color.DarkOrange
                                End If
                            End If
                        End If
                    Case Else
                        etiqueta.Text = "CBloq"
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
            MsgBox("¡Cama Bloqueada !", 16, "UNIDAD DE EMERGENCIA")
            esBloq.Text = sender.tag
            Exit Sub
        End If

        If ocupada = "S" Then
            MsgBox("Camilla Ocupada", vbInformation, "UNIDAD DE EMERGENCIA")
            Exit Sub
        Else
            lb_camilla.Text = sender.tag
            _camillaSelec = sender.Tag
            esBloq.Text = "esBloq"
        End If
    End Sub

    Private Sub TAB_BoxText_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TAB_BoxText.SelectedIndexChanged
        Dim param As List(Of String) = New List(Of String)
        param = New List(Of String)
        limpiarMapa()
        cb_sala.Text = ""

        Dim test As String = TAB_BoxText.SelectedIndex.ToString()

        Try
            If Not TAB_BoxText.SelectedItem Is Nothing Then
                '  If (Trim(TAB_BoxText.SelectedValue) = "03" And sexoPaciente <> "F") Then
                ' MsgBox("¡Ingreso box maternal sólo pacientes femeninos!", 16, "Grabación del DAU")
                ' Exit Sub
                ' Else
                Dim param3 As List(Of String) = New List(Of String)
                '_clsCombo = cmbLugarCamillas.SelectedItem
                param3.Add(TAB_BoxText.SelectedValue)
                param3.Add(0) 'Disponibles
                param3.Add("")
                controlador.LlenarCombo(CLS_Combo.tipoCombo.camillasDisponibilidad, param3, Cmb_Camilla)
                ' End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cb_sala_DropDown(sender As Object, e As EventArgs) Handles cb_sala.DropDown
        Dim clave As String = TAB_BoxText.SelectedValue
        If clave <> "" Then
            controlador.LlenarComboClave(CLS_Combo.tipoCombo.sala, clave, cb_sala, cambioEdificio)
        End If
    End Sub

    Private Sub cb_sala_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_sala.SelectedIndexChanged
        Dim combo As CLS_Combo
        combo = Me.cb_sala.SelectedItem
        If combo IsNot Nothing Then
            _sala = combo.value

            BuscarMapa()
        End If

    End Sub

    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As Object, e As EventArgs) Handles Cmd_Limpiar.Click
        LimpiaFormRegistroAtencion()
        LimpiarGbTraslado()
        LimpiarVariables()
    End Sub

    Private Sub LimpiarGbTraslado()
        cbMotivoTraslado.SelectedIndex = -1
        txtDetalleTraslado.Text = ""
        cb_sala.SelectedIndex = -1
        TAB_BoxText.SelectedIndex = -1
        rbHospitalizado.Checked = False
        rbNormal.Checked = False
        rbObservacion.Checked = False

        '-------
        'camillas
        lb_camilla.Text = ":"
        _camillaSelec = ""
        _sala = ""
        lb_camDes.Text = ""

        gbTraslado.Enabled = False
    End Sub

    Private Sub LimpiarVariables()
        numPaciente = 0
        numForm = ""
        RPA_FOR_NumerFormu.Text = ""
        tieneEgreso = ""
    End Sub

    Private Sub btn_grIngreso_Click(sender As Object, e As EventArgs) Handles btn_grIngreso.Click

        If RPA_FOR_NumerFormu.Text = "" Then
            MessageBox.Show("Error: Debe Ingresar Número de DAU", "UNIDAD DE EMERGENCIA", MessageBoxButtons.OK, MessageBoxIcon.Error,
                               MessageBoxDefaultButton.Button1)
            Exit Sub
        End If

        If RTrim(_camillaSelec) <> "" Then

            If cbMotivoTraslado.SelectedIndex = -1 Then
                MsgBox("¡ Denbe selecionar motivo de traslado !", 16, "UNIDAD DE EMERGENCIA")
                Exit Sub
            End If
            If estado = "" Then
                MsgBox("¡ Ingresar el estado del paciente !", 16, "UNIDAD DE EMERGENCIA")
                Exit Sub
            End If


            Dim _evento As String
            _evento = "Se Actualizó  DAU " & numForm & " en camilla " & _camillaSelec 'Cmb_Camilla.SelectedValue

            If _camillaSelec <> ":" Then
                controlador.SetLogCamilla(_camillaSelec, numForm, _evento, "T") 'Cmb_Camilla.SelectedValue
            End If
            controlador.AsignarActualizarDauEnCamilla(numForm, _camillaSelec, estado) 'camilla hospitalizado
            Dim grabo As String

            grabo = controlador.ingresarDatosTraslado(numForm, txtDetalleTraslado.Text, cbMotivoTraslado.SelectedValue, cambioEdificio)

            If Trim(grabo) = "No" Then
                MsgBox("¡ Problemas al Grabar Revise los Datos !", 16, "UNIDAD DE EMERGENCIA")
                Exit Sub
            Else
                If Trim(grabo) = "Si" Then
                    MsgBox("¡ Datos Grabados !", 48, "UNIDAD DE EMERGENCIA")
                End If
            End If
        Else
            MsgBox("¡ Debe seleccionar camilla !", 48, "UNIDAD DE EMERGENCIA")
            Exit Sub
        End If
    End Sub

    Private Sub rbNormal_Click(sender As Object, e As EventArgs) Handles rbNormal.Click
        estado = "02"
    End Sub

    Private Sub rbObservacion_Click(sender As Object, e As EventArgs) Handles rbObservacion.Click
        estado = "03"
    End Sub

    Private Sub rbHospitalizado_Click(sender As Object, e As EventArgs) Handles rbHospitalizado.Click
        estado = "01"
    End Sub
End Class
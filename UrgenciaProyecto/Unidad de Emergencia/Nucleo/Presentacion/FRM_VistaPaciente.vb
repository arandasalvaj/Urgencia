Public Class FRM_VistaPaciente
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

    Private numUsuario As String
    Private tipoUser As String
    Private _acceptedUserProfession As New List(Of String) From {"0016"} ' Asistente Social
    Private estado As String

    Sub New(ByVal _controlador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
    End Sub
    Private Sub FRM_VistaPaciente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pbTraslado.Image = ImageListCamas.Images.Item(0)
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As Object, e As EventArgs) Handles Cmd_Limpiar.Click
        LimpiaFormRegistroAtencion()
        LimpiarVariables()
    End Sub

    Private Sub Btn_BuscarDau_Click(sender As Object, e As EventArgs) Handles Btn_BuscarDau.Click
        Dim buscarDau As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(0, controlador)
        CLS_Controlador.Abrir_Formulario(buscarDau, True)
        numForm = buscarDau.numForm
        EnterNumerForm()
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
        txt_registro_asistente.Text = dau.obtAtencionUrgencia.obtHipotDiagn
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
        Else
            lblEstado.Text = "PACIENTE EGRESADO DE URGENCIA: Fecha, " & dau.obtAtencionUrgencia.obtFechaEgreso
            lblEstado.Visible = True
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

        '--registro asistente social
        txt_registro_asistente.Text = ""

    End Sub
    Private Sub LimpiarVariables()
        numPaciente = 0
        numForm = ""
        RPA_FOR_NumerFormu.Text = ""
        tieneEgreso = ""
    End Sub

    Private Sub btn_grIngreso_Click(sender As Object, e As EventArgs) Handles btn_grIngreso.Click
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(controlador, 0)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser

        If (numUsuario Is Nothing Or tipoUser Is Nothing) Then
            MsgBox("No tiene código asociado, comunicarse con infórmatica", vbCritical)
            Exit Sub
        End If

        If (Not _acceptedUserProfession.Contains(tipoUser)) Then
            MsgBox("No cuenta con el privilegio de generar esta solicitud", vbCritical)
            Exit Sub
        Else
            ingresarContactoFamiliar()
        End If
    End Sub

    Private Sub ingresarContactoFamiliar()
        Dim estado As String = ""
        If Trim(txt_registro_asistente.Text) <> "" Then
            estado = controlador.grabaRegAsistenteSocial(numForm, Trim(txt_registro_asistente.Text))
            If Trim(estado) = "si" Then
                MsgBox("¡ Datos Grabados !", 48, "Grabación")
                EnterNumerForm()
            End If
        Else
            MsgBox("¡ No puede enviar el campo vacío !", 16, "Grabación")
            Exit Sub
        End If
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

    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub
End Class
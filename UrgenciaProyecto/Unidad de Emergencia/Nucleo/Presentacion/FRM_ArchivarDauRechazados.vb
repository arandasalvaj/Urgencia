Public Class FRM_ArchivarDauRechazados
    Private controlador As CLS_Controlador
    Private paciente As CLS_Paciente
    Private numForm As String
    Private fechaAdmision As String
    Private fechaEgreso As String
    Private dau As CLS_Dau
    Sub New(micontrolador As CLS_Controlador)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = micontrolador
    End Sub

    Private Sub FRM_ArchivarDauRechazados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        controlador.LlenarCombo(CLS_Combo.tipoCombo.tipoProfesional, Nothing, cbxTipoAlta)
        visibilizarDatos(False)

    End Sub

    Private Sub cbxTipoAlta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxTipoAlta.SelectedIndexChanged
        Try
            If cbxTipoAlta.SelectedIndex = -1 Then
                Exit Sub
            End If
            cbxMedAlta.DataSource = Nothing
            cbxMedAlta.Items.Clear()
            Dim param As List(Of String) = New List(Of String)
            param.Add(cbxTipoAlta.SelectedValue)
            controlador.LlenarCombo(CLS_Combo.tipoCombo.profesionalesMedUE, param, cbxMedAlta)
        Catch ex As Exception

        End Try
    End Sub


    Private Sub despliegaDatosPaciente()
        PAC_NUM.Text = paciente.obtNumPaciente
        PAC_PAC_Rut.Text = paciente.obtRut
        PAC_PAC_Nombre.Text = paciente.obtNombre + " " + paciente.obtApPaterno + " " + paciente.obtApMaterno
        PAC_CAR_NumerFicha.Text = paciente.obtNumFicha
        PAC_Unidad.Text = paciente.obtUnidadEdad
        PAC_Edad.Text = paciente.obtEdad
        visibilizarDatos(True)


    End Sub
    Private Sub visibilizarDatos(esboolean As Boolean)
        PAC_PAC_Rut.Visible = esboolean
        PAC_PAC_Nombre.Visible = esboolean
        PAC_CAR_NumerFicha.Visible = esboolean
        PAC_Unidad.Visible = esboolean
        PAC_Edad.Visible = esboolean
    End Sub
    Private Sub btnSubirPDF_Click(sender As Object, e As EventArgs) Handles btnSubirPDF.Click
        If RPA_FOR_NumerFormu.Text = "" Then
            MsgBox("Debe Seleccionar Paciente", vbObjectError)
            Exit Sub
        ElseIf cbxMedAlta.SelectedValue = "" Then
            MsgBox("Debe Seleccionar Profesional que ingresa el rechazo", vbObjectError)
            Exit Sub
        Else
            FormSubidaPdf.lblMedico.Text = cbxMedAlta.SelectedValue
            FormSubidaPdf.lblServicio.Text = "0022-002"
            FormSubidaPdf.lblNumPac.Text = RTrim(PAC_NUM.Text)
            FormSubidaPdf.lblTipoArchivo.Text = "daurechazado"
            FormSubidaPdf.lblNumFormulario.Text = RTrim(RPA_FOR_NumerFormu.Text)
            FormSubidaPdf.lblFechaAdmision.Text = fechaAdmision
            FormSubidaPdf.lblFechaEgreso.Text = fechaEgreso
            FormSubidaPdf.Show()
        End If


    End Sub

    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As Object, e As KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = Trim(RPA_FOR_NumerFormu.Text)
            EnterNumerForm(numForm)

        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub
    Private Sub EnterNumerForm(numeroFormulario As String)
        Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numeroFormulario)
        If existeDau = "si" Then
            dau = controlador.cargaRegAtencionUrgencia(numeroFormulario)
            fechaAdmision = dau.obtFechaSolic
            fechaEgreso = dau.obtAtencionUrgencia.obtFechaEgreso + " " + dau.obtAtencionUrgencia.obtHoraEgreso
            paciente = dau.obtPaciente
            despliegaDatosPaciente()
        Else
            MsgBox("No existe DAU...", vbOKOnly, "Aviso de Atención")
            RPA_FOR_NumerFormu.Select()
            Limpiar()
            Exit Sub
        End If


    End Sub
    Private Sub Cmd_Salir_Click(sender As Object, e As EventArgs) Handles Cmd_Salir.Click
        Me.Close()
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        Limpiar()
    End Sub
    Private Sub Limpiar()
        visibilizarDatos(False)
        RPA_FOR_NumerFormu.Text = ""
        cbxTipoAlta.SelectedIndex = -1
        cbxMedAlta.DataSource = Nothing
        cbxMedAlta.SelectedIndex = -1
    End Sub

    Private Sub Btn_BuscarDau_Click(sender As Object, e As EventArgs) Handles Btn_BuscarDau.Click
        numForm = Trim(RPA_FOR_NumerFormu.Text)
        EnterNumerForm(numForm)
    End Sub
End Class
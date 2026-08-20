Public Class FRM_ConsentimientoInformado

    Private _var_concentimientoInfom As String
    Private _listaCausaConsentimientoInformado As List(Of String)
    Private controlador As CLS_Controlador
    Private rutProfesional As String
    Private _numeroDau As String
    Private _tipoDau As String

    Public Sub New(controlador As CLS_Controlador, rutProfesional As String, numeroDau As String, tipoDau As String)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.controlador = controlador
        Me.rutProfesional = rutProfesional
        Me._numeroDau = numeroDau
        Me._tipoDau = tipoDau
    End Sub

    Private Sub limpiarPanelRepresentante()
        txt_nombreRep.Text = ""
        txt_apellPatRep.Text = ""
        txt_apellMatRep.Text = ""
        txt_rutRep.Text = ""
        op_Menor18.Checked = False
        op_CapMentalReducida.Checked = False
        op_CompromisoConciencia.Checked = False
        'cod_estadoCivilRep = ""
        'cod_ciudadRep = ""

    End Sub

    Private Sub op_paciente_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles op_paciente.CheckedChanged
        Me.limpiarPanelRepresentante()
        If Me.op_paciente.Checked Then
            Me._var_concentimientoInfom = "P"
        End If
    End Sub

    Private Sub op_representante_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles op_representante.CheckedChanged
        Me.grb_Representante.Enabled = op_representante.Checked
        If op_representante.Checked Then
            _var_concentimientoInfom = "R"
        End If
    End Sub

    Private Sub FRM_ConsentimientoInformado_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Me.op_representante.Checked = True
        Me.op_paciente.Checked = True
        Me.chk_UrgVital.Checked = True
        Me.chk_UrgVital.Checked = False

        Try
            Me._listaCausaConsentimientoInformado = controlador.getCausaConsentimientoInformado(Me.rutProfesional)

            Dim listaRegistros As List(Of CLS_Registro) = controlador.cargaDatosRegistro(Me._numeroDau, CLS_Registro.tipoRegistro.diagnostico)
            Me.cmbDiagnostico.Items.Clear()
            For Each registro As CLS_Registro In listaRegistros
                Me.cmbDiagnostico.Items.Add(registro.obtRegistro.ToString.Trim)
            Next
            Me.cmbDiagnostico.SelectedIndex = 1
        Catch ex As Exception

        End Try

        Dim listaMedicos As Dictionary(Of String, String) = controlador.getAllMedicos()
        Me.cmbCirujano.DataSource = Nothing
        Me.cmbCirujano.DataSource = listaMedicos.ToList
        Me.cmbCirujano.ValueMember = "Key"
        Me.cmbCirujano.DisplayMember = "Value"
        Me.cmbCirujano.SelectedIndex = -1
        Me.cmbAyudante.DataSource = Nothing
        Me.cmbAyudante.DataSource = listaMedicos.ToList
        Me.cmbAyudante.ValueMember = "Key"
        Me.cmbAyudante.DisplayMember = "Value"
        Me.cmbAyudante.SelectedIndex = -1

        Me.cmbAnestesia.DataSource = Nothing
        Me.cmbAnestesia.DataSource = controlador.getAnestesias.ToList
        Me.cmbAnestesia.ValueMember = "Key"
        Me.cmbAnestesia.DisplayMember = "Value"
        Me.cmbAnestesia.SelectedIndex = -1

        'Me.cmbGrupoSanguineo.DataSource = Nothing
        'Me.cmbGrupoSanguineo.DataSource = controlador.getTipoSangre.ToList
        'Me.cmbGrupoSanguineo.ValueMember = "Key"
        'Me.cmbGrupoSanguineo.DisplayMember = "Value"
        'Me.cmbGrupoSanguineo.SelectedIndex = -1

        controlador.LlenarCombo(CLS_Combo.tipoCombo.grupoSanguineo, Nothing, cmbGrupoSanguineo)

        Try
            Dim antecedentes As CLS_AntecedentesClinicos = controlador.buscarAntecedentesClinicos(controlador.getPaciente(Me._numeroDau))
            Me.cmbGrupoSanguineo.SelectedValue = Trim(antecedentes.obtGSang)
            If antecedentes.obtFactRH.Equals("2") Then
                Me.rbSangrePositiva.Checked = True
            ElseIf antecedentes.obtFactRH.Equals("1") Then
                Me.rbSangreNegativa.Checked = True
            Else
                Me.rbSangrePositiva.Checked = False
                Me.rbSangreNegativa.Checked = False
            End If
        Catch ex As Exception
            Me.cmbGrupoSanguineo.SelectedIndex = -1
            Me.rbSangrePositiva.Checked = False
            Me.rbSangreNegativa.Checked = False
        End Try
        
    End Sub

    Private Sub txt_nombreRep_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_nombreRep.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "abcdefghijklmnñopqrstuvwxyzABCDEFGHIJKLMNÑOPQRSTUVWXYZ" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub txt_apellPatRep_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_apellPatRep.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "abcdefghijklmnñopqrstuvwxyzABCDEFGHIJKLMNÑOPQRSTUVWXYZ" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub txt_apellMatRep_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_apellMatRep.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "abcdefghijklmnñopqrstuvwxyzABCDEFGHIJKLMNÑOPQRSTUVWXYZ" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub txt_rutRep_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_rutRep.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True

        Else
            If InStr(1, "0123456789-kK" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub chk_UrgVital_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chk_UrgVital.CheckedChanged
        grb_Consentimiento.Enabled = Not chk_UrgVital.Checked
        grb_Firma.Enabled = Not chk_UrgVital.Checked
        grb_Representante.Enabled = Not chk_UrgVital.Checked
    End Sub

    Private Sub chk_AceptaConsentimiento_Click(sender As System.Object, e As System.EventArgs) Handles chk_AceptaConsentimiento.Click
        If chk_AceptaConsentimiento.Checked Then
            chk_RechazaConsentimiento.Checked = False
        End If
    End Sub

    Private Sub chk_RechazaConsentimiento_Click(sender As System.Object, e As System.EventArgs) Handles chk_RechazaConsentimiento.Click
        If chk_RechazaConsentimiento.Checked Then
            chk_AceptaConsentimiento.Checked = False
        End If
    End Sub

    Private Sub chk_AceptaRevocacion_Click(sender As System.Object, e As System.EventArgs) Handles chk_AceptaRevocacion.Click
        If chk_AceptaRevocacion.Checked Then
            chk_RechazaRevocacion.Checked = False
        End If
    End Sub

    Private Sub chk_RechazaRevocacion_Click(sender As System.Object, e As System.EventArgs) Handles chk_RechazaRevocacion.Click
        If chk_RechazaRevocacion.Checked Then
            chk_AceptaRevocacion.Checked = False
        End If
    End Sub

    Private Sub txtCausaConsentimiento_Enter(sender As System.Object, e As System.EventArgs) Handles txtCausaConsentimiento.Enter
        pnlSugerido.Visible = True
    End Sub

    Private Sub txtCausaConsentimiento_Leave(sender As System.Object, e As System.EventArgs) Handles txtCausaConsentimiento.Leave
        If Not dgvProcedimientoConsentimiento.Focused Then
            pnlSugerido.Visible = False
        End If
    End Sub

    Private Sub dgvProcedimientoConsentimiento_Leave(sender As System.Object, e As System.EventArgs) Handles dgvProcedimientoConsentimiento.Leave
        If Not txtCausaConsentimiento.Focused Then
            pnlSugerido.Visible = False
        End If
    End Sub

    Private Sub txtCausaConsentimiento_KeyUp(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles txtCausaConsentimiento.KeyUp
        dgvProcedimientoConsentimiento.Rows.Clear()
        Dim nuevoTexto As String = Nothing
        Dim buscaRelleno As Boolean = True
        For Each posibleValor As String In _listaCausaConsentimientoInformado
            If buscaRelleno Then
                If posibleValor.StartsWith(txtCausaConsentimiento.Text) And Not txtCausaConsentimiento.Text.Trim.Equals("") Then
                    nuevoTexto = posibleValor
                    buscaRelleno = False
                End If
            End If
            If posibleValor.Contains(txtCausaConsentimiento.Text) Then
                dgvProcedimientoConsentimiento.Rows.Add(posibleValor)
            End If
        Next
        If nuevoTexto IsNot Nothing And _
                e.KeyCode <> Keys.Back And _
                e.KeyCode <> Keys.Up And _
                e.KeyCode <> Keys.Down And _
                e.KeyCode <> Keys.Left And _
                e.KeyCode <> Keys.Right And _
                e.KeyCode <> Keys.Shift And _
                e.KeyCode <> Keys.Delete And _
                e.KeyCode <> Keys.ShiftKey _
        Then
            Dim largoSeleccion As Integer = nuevoTexto.Length - txtCausaConsentimiento.Text.Length
            Dim inicioSeleccion As Integer = txtCausaConsentimiento.Text.Length
            If inicioSeleccion > 0 And largoSeleccion > 0 Then
                txtCausaConsentimiento.Text = nuevoTexto
                txtCausaConsentimiento.Select(inicioSeleccion, largoSeleccion)
                txtCausaConsentimiento.Refresh()
            End If
        End If
    End Sub

    Private Sub dgvProcedimientoConsentimiento_CellClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvProcedimientoConsentimiento.CellClick
        Try
            Me.txtCausaConsentimiento.Text = dgvProcedimientoConsentimiento.SelectedCells(0).Value
        Catch ex As Exception

        End Try
    End Sub

    Private Function ValidaConsentimiento() As Boolean

        'If txtDescProcedimiento.Text.Trim = "" Then
        '    MessageBox.Show("Debe Indicar el procedimiento o intervención !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Return False
        'End If

        If chk_UrgVital.Checked Then
            If txt_TestigoUrgVital.Text.Trim = "" Or txt_RutTestigoUrgVital.Text.Trim = "" Then
                MessageBox.Show("Debe ingresar Nombre y Rut de Testigo de urgencia Vital !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If
            Return True
        End If

        If op_representante.Checked Then
            If Not op_CapMentalReducida.Checked And Not op_CompromisoConciencia.Checked And Not op_Menor18.Checked Then
                MessageBox.Show("Debe Indicar la causa del requerimiento de representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txt_nombreRep.Text = "" Then
                MessageBox.Show("Debe Indicar Nombre Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txt_apellPatRep.Text = "" Then
                MessageBox.Show("Debe Indicar Apellido Paterno Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txt_apellMatRep.Text = "" Then
                MessageBox.Show("Debe Indicar Apellido Materno Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txt_rutRep.Text = "" Then
                MessageBox.Show("Debe Indicar Rut Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txtDomicilioRepresentante.Text.Trim = "" Then
                MessageBox.Show("Debe Indicar Domicilio Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If

            If txtPrestacionFonasa.Text.Trim = "" Then
                MessageBox.Show("Debe Indicar Prestación Fonasa Representante !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If
        End If

        'If Not chk_AceptaConsentimiento.Checked And Not chk_RechazaConsentimiento.Checked Then
        '    MessageBox.Show("Debe Indicar si ACEPTA o RECHAZA el consentimiento !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Return False
        'End If

        Return True
    End Function

    Private Sub btnGrabar_Click(sender As System.Object, e As System.EventArgs) Handles btnGrabar.Click
        If Not ValidaConsentimiento() Then Exit Sub

        Dim causaRep As Integer
        If op_Menor18.Checked Then causaRep = 1
        If op_CapMentalReducida.Checked Then causaRep = 2
        If op_CompromisoConciencia.Checked Then causaRep = 3

        Dim grupoSangre As String = "0"
        If Me.rbSangrePositiva.Checked Then
            grupoSangre = Me.rbSangrePositiva.Tag.ToString
        End If

        If Me.rbSangreNegativa.Checked Then
            grupoSangre = Me.rbSangreNegativa.Tag.ToString
        End If

        Dim consentimiento As New CLS_ConsentimientoInformado( _
            Me.rutProfesional, _
            Me.dtpFechaSolicitud.Value, _
            Me.txtCodigoFonasa.Text, _
            Me.txtCausaConsentimiento.Text, _
            Me.cmbDiagnostico.Text, _
            Me.chk_UrgVital.Checked, _
            Me.txt_TestigoUrgVital.Text, _
            Me.txt_RutTestigoUrgVital.Text, _
            Me.chk_AceptaConsentimiento.Checked, _
            Me.chk_RechazaConsentimiento.Checked, _
            Me.op_paciente.Checked, _
            Me.txt_nombreRep.Text, _
            Me.txt_apellPatRep.Text, _
            Me.txt_apellMatRep.Text, _
            Me.txt_rutRep.Text, _
            causaRep, _
            Me.txtRelacionPac.Text, _
            Me._numeroDau, _
            Me._tipoDau, _
            Not cbNoRegistraGrupoSanguineo.Checked, _
            Me.cmbGrupoSanguineo.SelectedValue, _
            grupoSangre, _
            Me.cmbAnestesia.SelectedValue, _
            Me.cmbCirujano.SelectedValue, _
            Me.cmbAyudante.SelectedValue, _
            Me.txtDomicilioRepresentante.Text _
        )
        Try
            controlador.GrabarCausaConsentimientoInformado(consentimiento)
            MsgBox("Consenimiento grabado" + vbCrLf + "Preparando impresión", MsgBoxStyle.OkOnly, "UNIDAD DE EMERGENCIA")
            controlador.generaReporteConsentimiento(_numeroDau, _tipoDau, Nothing, rutProfesional)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Btn_ImprimirDato_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ImprimirDato.Click
        controlador.generaReporteConsentimiento(_numeroDau, _tipoDau, Nothing, rutProfesional)
    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Close()
    End Sub

    Private Sub txtCodigoFonasa_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtCodigoFonasa.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            Me.txtPrestacionFonasa.Text = controlador.getPrestacionFonasa(Me.txtCodigoFonasa.Text)
        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub cbNoRegistraGrupoSanguineo_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles cbNoRegistraGrupoSanguineo.CheckedChanged
        If cbNoRegistraGrupoSanguineo.Checked Then
            Me.gbGrupoSanguineo.Enabled = False
        Else
            Me.gbGrupoSanguineo.Enabled = True
        End If
    End Sub
End Class
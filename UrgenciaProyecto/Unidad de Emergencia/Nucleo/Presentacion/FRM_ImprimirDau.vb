Public Class FRM_ImprimirDau
    Private numForm As String
    Private numPaciente As Integer
    Private dau As CLS_Dau
    Private controlador As CLS_Controlador
    Private esNea As String
    Private esAbandono As String
    Private edificio As Integer

    Sub New(_controlador As CLS_Controlador, _edificio As Integer)

        ' Llamada necesaria para el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        controlador = _controlador
        edificio = _edificio

    End Sub
    Private Sub Btn_BuscarDau_Click(sender As System.Object, e As System.EventArgs) Handles Btn_BuscarDau.Click
        lblEstado.Text = ""
        lblEstado.Visible = False
        esNea = "N"
        Dim buscarDau As FRM_BuscaFoliosPorPaciente = New FRM_BuscaFoliosPorPaciente(numPaciente, controlador)
        CLS_Controlador.Abrir_Formulario(buscarDau, True)
        numForm = buscarDau.numForm
        cargarDAU()
    End Sub

    Private Sub cargarDAU()
        Dim existeDau As String = controlador.VBG_SC_URG_ValidaExisteDAU_Exec(numForm)
        If existeDau = "si" Then
            dau = controlador.cargaRegAtencionUrgencia(numForm)
            'Datos recep folio
            txt_FechaDigit.Text = dau.obtFechaDigit
            Txt_HoraDigit.Text = dau.obtHoraDigit
            Txt_Recep.Text = dau.obtCodigRecep
            RPA_FOR_NumerFormu.Text = dau.obtNumForm
            If dau.obtMotivConsu = 0 Then
                lbl_motivoAtencion.Text = "Accidente"
                lbl_motivoAtencionUbic.Text = dau.obtClaseAccGlosa
            Else
                lbl_motivoAtencion.Text = dau.obtMotConGlosa
                lbl_motivoAtencionUbic.Text = dau.obtMotUbicacionGlosa
            End If



            dau.obtPaciente = controlador.buscaPacientePorNumPac(dau.obtPaciente.obtNumPaciente)
            numPaciente = dau.obtPaciente.obtNumPaciente
            PAC_PAC_Rut.Text = dau.obtPaciente.obtRut
            PAC_PAC_Nombre.Text = dau.obtPaciente.obtNombre
            PAC_PAC_ApellPater.Text = dau.obtPaciente.obtApPaterno
            PAC_PAC_ApellMater.Text = dau.obtPaciente.obtApMaterno
            PAC_CAR_NumerFicha.Text = dau.obtPaciente.obtNumFicha
            PAC_Edad.Text = dau.obtPaciente.obtEdad
            PAC_Unidad.Text = dau.obtPaciente.obtUnidadEdad

            Dim existe As String = controlador.buscarNea(numForm)

            If existe <> "" Then
                lblEstado.Text = "Motivo Anulacion: " + existe
                lblEstado.Visible = True
                esNea = "S"
            Else
                Dim existeAbandono As String = controlador.buscarAbandono(numForm)
                If existeAbandono = "Si" Then
                    esAbandono = "S"
                    lblEstado.Text = "PACIENTE ABANDONA ATENCION MEDICA"
                    lblEstado.Visible = True
                Else
                    esAbandono = "N"
                End If
                esNea = "N"
            End If
            Btn_ImprimirDato.Enabled = True
        Else
            limpiar()
        End If
    End Sub

    Private Sub Btn_ImprimirDato_Click(sender As System.Object, e As System.EventArgs) Handles Btn_ImprimirDato.Click
        'controlador.levantarReporteDauTotal("DauPImp.rpt", numForm, 1, " ")
        controlador.levantarReporteDauTotal("DauRegional.rpt", numForm, 1, " ")
    End Sub

    Private Sub Cmd_Salir_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Salir.Click
        Me.Dispose()
    End Sub

    Private Sub FRM_ImprimirDau_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Btn_ImprimirDato.Enabled = False
        numPaciente = 0
        controlador.LlenarCombo(CLS_Combo.tipoCombo.boxAtencion, Nothing, cmb_box)
        cmb_box.SelectedValue = "01"
    End Sub

    Private Sub limpiar()
        numPaciente = 0
        numForm = ""
        txt_FechaDigit.Text = ""
        Txt_HoraDigit.Text = ""
        Txt_Recep.Text = ""
        RPA_FOR_NumerFormu.Text = ""

        lbl_motivoAtencion.Text = ""

        lbl_motivoAtencionUbic.Text = ""
        PAC_PAC_Rut.Text = ""
        PAC_PAC_Nombre.Text = ""
        PAC_PAC_ApellPater.Text = ""
        PAC_PAC_ApellMater.Text = ""
        PAC_CAR_NumerFicha.Text = ""
        PAC_Edad.Text = ""
        PAC_Unidad.Text = ""
        Btn_ImprimirDato.Enabled = False
        lblEstado.Text = "ESTADO"
        lblEstado.Visible = False
    End Sub

    Private Sub buscar_sinrut_Click(sender As System.Object, e As System.EventArgs) Handles buscar_sinrut.Click
        Dim buscarSinRut As FRM_PacientesSinRut = New FRM_PacientesSinRut(controlador, Mid(calendario.Value, 1, 10), Trim(cmb_box.SelectedValue), cmb_box.Text, edificio)
        CLS_Controlador.Abrir_Formulario(buscarSinRut, True)
        numForm = buscarSinRut.numForm
        cargarDAU()
    End Sub

    Private Sub PAC_PAC_Rut_TextChanged(sender As System.Object, e As System.EventArgs) Handles PAC_PAC_Rut.TextChanged

    End Sub

    Private Sub RPA_FOR_NumerFormu_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles RPA_FOR_NumerFormu.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            numForm = RTrim(RPA_FOR_NumerFormu.Text)
            cargarDAU()
        Else
            If InStr(1, "0123456789" & Chr(8), e.KeyChar) = 0 Then
                e.KeyChar = ""
            End If
        End If
    End Sub

    Private Sub Cmd_Limpiar_Click(sender As System.Object, e As System.EventArgs) Handles Cmd_Limpiar.Click
        limpiar()
    End Sub
End Class
Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales
Public Class UC_Traslado
    Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
#Region "Variables"
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _interfaz As New ClsControlador

    <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Solicitario_estatico")> _
    Public Property TipoDocumento() As Integer
        Get
            Return 1
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _idActual As Integer = 0
    Public Property IdActual() As Integer
        Get
            Return _idActual
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _mereceTimbre As String
    Public Property MereceTimbre() As String
        Get
            Return _mereceTimbre
        End Get
        Set(ByVal value As String)
            _mereceTimbre = value
        End Set
    End Property

    Private _tipoAtencion As String = Nothing
    <System.ComponentModel.Description("Tipo de atenición"), System.ComponentModel.Category("Solicitario")> _
    Public Property TipoAtencion() As String
        Get
            Return _tipoAtencion
        End Get
        Set(ByVal value As String)
            _tipoAtencion = value
        End Set
    End Property

    Private _referenciaEpisodio As String = Nothing
    <System.ComponentModel.Description("Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia"), System.ComponentModel.Category("Solicitario")> _
    Public Property ReferenciaEpisodio() As String
        Get
            Return _referenciaEpisodio
        End Get
        Set(ByVal value As String)
            _referenciaEpisodio = value
        End Set
    End Property

    Private _tipoServicio As String = ""
    <System.ComponentModel.Description("Indica si el Servicio lo rescata de SER_Servicios (1) o de SER_Especiali (2)"), System.ComponentModel.Category("Solicitario")> _
    Public Property TipoServicio() As String
        Get
            Return _tipoServicio
        End Get
        Set(ByVal value As String)
            _tipoServicio = value
        End Set
    End Property

    Private _servicio As String
    <System.ComponentModel.Description("Servicio o Especialidad donde se encuentra el paciente"), System.ComponentModel.Category("Solicitario")> _
    Public Property Servicio() As String
        Get
            Return _servicio
        End Get
        Set(ByVal value As String)
            _servicio = value
        End Set
    End Property

    Private _cama As String
    <System.ComponentModel.Description("Cama o Camilla donde se encuentra el paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property Cama() As String
        Get
            Return _cama
        End Get
        Set(ByVal value As String)
            _cama = value
        End Set
    End Property

    Private _numeroPaciente As Double
    <System.ComponentModel.Description("Ide del Paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property NumeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    Private _fechaAtencion As Date
    <System.ComponentModel.Description("Fecha de la solicitud actual."), System.ComponentModel.Category("Solicitario")> _
    Public Property FechaAtencion() As Date
        Get
            Return _fechaAtencion
        End Get
        Set(ByVal value As Date)
            _fechaAtencion = value
        End Set
    End Property

    Private _diagnostico As String
    <System.ComponentModel.Description("Diagnostico del paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property Diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(ByVal value As String)
            _diagnostico = value
        End Set
    End Property

    <System.ComponentModel.Description("Acción de cargar el UC."), System.ComponentModel.Category("Acciones")> _
    Public Property GatilloInicial() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If value Then
                IntentarConectar()
                CargarData()
                limpiarFormulario()
                CargarIndice()
            End If
        End Set
    End Property

    <System.ComponentModel.Description("Gatilla la conexión a la base de datos."), System.ComponentModel.Category("Acciones")> _
    Public Property GatillaConexionBaseDatos() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If value Then
                IntentarConectar()
            End If
        End Set
    End Property
#End Region

#Region "variables de conexion"
    Private _usuario As String
    <System.ComponentModel.Description("Usuario de Base de Datos"), System.ComponentModel.Category("Conexión")> _
    Public Property Usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
        End Set
    End Property

    Private _password As String
    <System.ComponentModel.Description("Contraseña del Usuario"), System.ComponentModel.Category("Conexión")> _
    Public Property Password() As String
        Get
            Return _password
        End Get
        Set(ByVal value As String)
            _password = value
        End Set
    End Property

    Private _servidor As String
    <System.ComponentModel.Description("Base de datos a Conectar"), System.ComponentModel.Category("Conexión")> _
    Public Property Servidor() As String
        Get
            Return _servidor
        End Get
        Set(ByVal value As String)
            _servidor = value
        End Set
    End Property

    <System.ComponentModel.Description("Indica si estas haciendo pruebas en el controlador"), System.ComponentModel.Category("Accesibilidad")> _
    Public Property Debug() As Boolean
        Get
            Return pbDebug.Visible
        End Get
        Set(ByVal value As Boolean)
            pbDebug.Visible = value
        End Set
    End Property
#End Region

    Private _ges As String
    Public Property ges() As String
        Get
            Return _ges
        End Get
        Set(ByVal value As String)
            _ges = value
        End Set
    End Property


#Region "Sub"
    Private Sub limpiarFormulario()
        Me.cmbRegion.SelectedIndex = 0
        Me.cbHospital.SelectedIndex = 0
        Me.cmbServicio.SelectedIndex = 0
        Me.cbUrgente.Checked = False
        Me.cbAcompanante.Checked = False
        Me.txtRazonAcompaniante.Text = ""
        Me.dtpFechaTraslado.Value = _interfaz.GetNow
        If Me.rbAmbulatoria.Enabled Then
            Me.rbAmbulatoria.Checked = True
        Else
            Me.rbHospitalizado.Checked = True
        End If
        Me.cmbBoxViaTraslado.SelectedIndex = 0
        Me.txtMotivoViaTraslado.Text = ""

        Me.rbTrasladoALaRed.Checked = True
        Me.richTxtBoxDiagnosticoPresuntivo.Text = ""
        Me.txtPrincipalSintomatologia.Text = ""
        Me.txtExamenClinico.Text = ""
        Me.txtExamenApoyoPracticado.Text = ""
        Me.txtTratamientoRealizado.Text = ""
        Me.txtMotivoTraslado.Text = ""

        Me.rtxtDiagnostico.Text = ""
        Me.cbControl.Checked = False
        Me.cbTomaExamen.Checked = False
        Me.cbQuimio.Checked = False
        Me.cbOtrosFechas.Checked = False

        Me.txtRutRecibeConforme.Text = ""
        Me.txtNombreRecibeConforme.Text = ""
        Me.lblRutRecibeConforme.Visible = True
        Me.lblNombreRecibeConforme.Visible = True
        Me.txtOtrosControles.Text = ""
        Me.txtRutAcompanante.Text = ""
        Me.lblRutAcompanante.Visible = False
        Try
            Me.cmbHoraIda.SelectedIndex = 0
            Me.cmbHoraVuelta.SelectedIndex = 0
        Catch ex As Exception

        End Try
        Me.dtpFechaVuelta.Value = Date.Now.AddDays(1)
        Me.txtCentroAcogida.Text = ""
    End Sub

    Private Sub llenarFormulario(ByVal traslado As CLS_Traslado)
        Me.txtCentroAcogida.Text = traslado.centroAcogida
        Me.cmbRegion.SelectedIndex = 0
        Try
            Me.cbHospital.SelectedValue = traslado.hospital
        Catch ex As Exception
            Me.cbHospital.SelectedIndex = 0
        End Try
        Try
            Me.cmbServicio.SelectedValue = traslado.servicioDestino
        Catch ex As Exception
            Me.cmbServicio.SelectedIndex = 0
        End Try
        Me.cbUrgente.Checked = traslado.urgente
        Me.cbAcompanante.Checked = traslado.acompaniante
        Me.txtRazonAcompaniante.Text = traslado.motivoAcompaniante
        Me.dtpFechaTraslado.Value = traslado.fechaIda
        If traslado.ambitoDerivacion = "A" Then
            Me.rbAmbulatoria.Checked = True
        End If
        If traslado.ambitoDerivacion = "C" Then
            Me.rbHospitalizado.Checked = True
        End If
        Try
            Me.cmbBoxViaTraslado.SelectedValue = CInt(traslado.tipoMovil)
        Catch ex As Exception
            Me.cmbBoxViaTraslado.SelectedIndex = 0
        End Try
        Me.txtMotivoViaTraslado.Text = traslado.motivoTipoMovil

        Me.txtRutRecibeConforme.Text = traslado.rutFirma
        Me.txtNombreRecibeConforme.Text = traslado.nombreFirma
        Me.dtpFechaVuelta.Value = traslado.fechaVuelta
        For Each item As KeyValuePair(Of Integer, String) In Me.cmbHoraIda.Items
            If item.Key = traslado.horarioIda Then
                Me.cmbHoraIda.SelectedItem = item
            End If
        Next
        For Each item As KeyValuePair(Of Integer, String) In Me.cmbHoraVuelta.Items
            If item.Key = traslado.horarioVuelta Then
                Me.cmbHoraVuelta.SelectedItem = item
            End If
        Next
        Me.txtRutAcompanante.Text = traslado.rutAcompaniante

        If traslado.aLaRed IsNot Nothing Then
            Me.rbTrasladoALaRed.Checked = True
            Me.richTxtBoxDiagnosticoPresuntivo.Text = traslado.diagnostico
            Me.txtPrincipalSintomatologia.Text = traslado.aLaRed.sintomatologia
            Me.txtExamenClinico.Text = traslado.aLaRed.examenGeneral
            Me.txtExamenApoyoPracticado.Text = traslado.aLaRed.examenApoyo
            Me.txtTratamientoRealizado.Text = traslado.aLaRed.tratamientos
            Me.txtMotivoTraslado.Text = traslado.aLaRed.motivo
        End If

        If traslado.aControl IsNot Nothing Then
            Me.rbTrasladoControl.Checked = True
            Me.rtxtDiagnostico.Text = traslado.diagnostico
            Me.cbControl.Checked = (traslado.aControl.fechaControl IsNot Nothing)
            Try
                Me.dtpControl.Value = traslado.aControl.fechaControl
            Catch ex As Exception

            End Try
            Me.cbTomaExamen.Checked = (traslado.aControl.fechaTomaExamen IsNot Nothing)
            Try
                Me.dtpTomaExamen.Value = traslado.aControl.fechaTomaExamen
            Catch ex As Exception

            End Try
            Me.cbQuimio.Checked = (traslado.aControl.fechaQuimio IsNot Nothing)
            Try
                Me.dtpQuimio.Value = traslado.aControl.fechaQuimio
            Catch ex As Exception

            End Try
            Me.cbOtrosFechas.Checked = (traslado.aControl.fechaOtros IsNot Nothing)
            Try
                Me.dtpOtrosFechas.Value = traslado.aControl.fechaOtros
            Catch ex As Exception

            End Try
            Me.txtOtrosControles.Text = traslado.aControl.txtOtros
        End If
    End Sub
#End Region

    Private Sub rbTrasladoControl_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTrasladoALaRed.CheckedChanged, rbTrasladoControl.CheckedChanged
        Select Case CType(sender, Control).Tag
            Case rbTrasladoALaRed.Tag
                Me.tlpTrasladoPpal.RowStyles(2).SizeType = SizeType.Percent
                Me.tlpTrasladoPpal.RowStyles(3).SizeType = SizeType.Percent
                Me.tlpTrasladoPpal.RowStyles(2).Height = 100
                Me.tlpTrasladoPpal.RowStyles(3).Height = 0
            Case rbTrasladoControl.Tag
                Me.tlpTrasladoPpal.RowStyles(2).SizeType = SizeType.Percent
                Me.tlpTrasladoPpal.RowStyles(3).SizeType = SizeType.Percent
                Me.tlpTrasladoPpal.RowStyles(2).Height = 0
                Me.tlpTrasladoPpal.RowStyles(3).Height = 100
        End Select
    End Sub

    Private Sub chkBoxAcompanante_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbAcompanante.CheckedChanged
        If CType(sender, CheckBox).Checked Then
            Me.lblHoverTieneAcompaniante.Visible = Me.txtRazonAcompaniante.Text.Trim.Equals("")
            Me.txtRazonAcompaniante.Visible = True

            Me.lblRutAcompanante.Visible = Me.txtRazonAcompaniante.Text.Trim.Equals("")
            Me.txtRutAcompanante.Visible = True
        Else
            Me.txtRutAcompanante.Text = ""
            Me.lblHoverTieneAcompaniante.Visible = False
            Me.txtRazonAcompaniante.Visible = False
            Me.txtRazonAcompaniante.Text = ""

            Me.txtRutAcompanante.Visible = False
            Me.lblRutAcompanante.Visible = False
        End If
    End Sub

    Private Sub lblHoverTieneAcompaniante_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblHoverTieneAcompaniante.Click
        Me.lblHoverTieneAcompaniante.ForeColor = SystemColors.ButtonShadow
        Me.txtRazonAcompaniante.Focus()
    End Sub

    Private Sub txtRazonAcompaniante_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRazonAcompaniante.TextChanged
        Me.lblHoverTieneAcompaniante.ForeColor = SystemColors.ButtonShadow
        Me.lblHoverTieneAcompaniante.Visible = Me.txtRazonAcompaniante.Text.Trim.Equals("") And cbAcompanante.Checked
    End Sub

    Private Sub cbControl_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbControl.CheckedChanged
        Me.dtpControl.Value = _interfaz.GetNow()
        Me.dtpControl.Visible = Me.cbControl.Checked
    End Sub

    Private Sub cbTomaExamen_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbTomaExamen.CheckedChanged
        Me.dtpTomaExamen.Value = _interfaz.GetNow()
        Me.dtpTomaExamen.Visible = Me.cbTomaExamen.Checked
    End Sub

    Private Sub cbQuimio_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbQuimio.CheckedChanged
        Me.dtpQuimio.Value = _interfaz.GetNow()
        Me.dtpQuimio.Visible = Me.cbQuimio.Checked
    End Sub

    Private Sub cbOtrosFechas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbOtrosFechas.CheckedChanged
        Me.dtpOtrosFechas.Value = _interfaz.GetNow()
        Me.dtpOtrosFechas.Visible = Me.cbOtrosFechas.Checked
        Me.txtOtrosControles.Visible = Me.cbOtrosFechas.Checked
        Me.txtOtrosControles.Text = ""
        Me.lblOtroControl.Visible = Me.cbOtrosFechas.Checked
    End Sub

    Private Sub cmbRegion_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbRegion.SelectedIndexChanged
        Try
            If cmbRegion.SelectedValue.Equals("-1") Then
                Me.cbHospital.DataSource = New BindingSource(_interfaz.getHospitales(Nothing), Nothing)
                Me.cbHospital.DisplayMember = "Value"
                Me.cbHospital.ValueMember = "Key"
            Else
                Me.cbHospital.DataSource = New BindingSource(_interfaz.getHospitales(cmbRegion.SelectedValue), Nothing)
                Me.cbHospital.DisplayMember = "Value"
                Me.cbHospital.ValueMember = "Key"
            End If
        Catch ex As Exception
            Try
                Dim temp As New Dictionary(Of String, String)
                temp.Add("-1", "No hay registro")
                Me.cbHospital.DataSource = New BindingSource(temp, Nothing)
                Me.cbHospital.DisplayMember = "Value"
                Me.cbHospital.ValueMember = "Key"
            Catch ex1 As Exception

            End Try
        End Try
    End Sub

    Private Sub cmbBoxViaTraslado_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbBoxViaTraslado.SelectedIndexChanged
        Try
            If cmbBoxViaTraslado.SelectedValue = "3" Then
                Me.lblHoverViaTrsalado.Visible = Me.txtMotivoViaTraslado.Text.Trim.Equals("")
                Me.txtMotivoViaTraslado.Visible = True
            Else
                Me.lblHoverViaTrsalado.Visible = False
                Me.txtMotivoViaTraslado.Visible = False
                Me.txtMotivoViaTraslado.Text = ""
            End If
        Catch ex As Exception
            Me.lblHoverViaTrsalado.Visible = False
            Me.txtMotivoViaTraslado.Visible = False
            Me.txtMotivoViaTraslado.Text = ""
        End Try
    End Sub

    Private Sub lblHoverViaTrsalado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblHoverViaTrsalado.Click
        Me.lblHoverViaTrsalado.ForeColor = SystemColors.ButtonShadow
        Me.txtMotivoViaTraslado.Focus()
    End Sub

    Private Sub txtMotivoViaTraslado_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMotivoViaTraslado.TextChanged
        Me.lblHoverViaTrsalado.ForeColor = SystemColors.ButtonShadow
        Me.lblHoverViaTrsalado.Visible = Me.txtMotivoViaTraslado.Text.Trim.Equals("") And (cmbBoxViaTraslado.SelectedValue = "3")
    End Sub

    Private Sub lblRutAcompanante_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblRutAcompanante.Click
        Me.txtRutAcompanante.Focus()
    End Sub

    Private Sub txtRutAcompanante_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRutAcompanante.TextChanged
        Me.lblRutAcompanante.ForeColor = SystemColors.ButtonShadow
        Me.lblRutAcompanante.Visible = Me.txtRutAcompanante.Text.Trim.Equals("") And Me.cbAcompanante.Checked
    End Sub

    Private Sub lblRutRecibeConforme_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblRutRecibeConforme.Click
        Me.lblRutRecibeConforme.ForeColor = SystemColors.ButtonShadow
        Me.txtRutRecibeConforme.Focus()
    End Sub

    Private Sub lblNombreRecibeConforme_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblNombreRecibeConforme.Click
        Me.lblNombreRecibeConforme.ForeColor = SystemColors.ButtonShadow
        Me.txtNombreRecibeConforme.Focus()
    End Sub

    Private Sub txtRutRecibeConforme_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRutRecibeConforme.TextChanged
        Me.lblRutRecibeConforme.ForeColor = SystemColors.ButtonShadow
        Me.lblRutRecibeConforme.Visible = Me.txtRutRecibeConforme.Text.Trim.Equals("")
    End Sub

    Private Sub txtNombreRecibeConforme_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNombreRecibeConforme.TextChanged
        Me.lblNombreRecibeConforme.ForeColor = SystemColors.ButtonShadow
        Me.lblNombreRecibeConforme.Visible = Me.txtNombreRecibeConforme.Text.Trim.Equals("")
    End Sub

    Private Sub lblOtroControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblOtroControl.Click
        Me.lblOtroControl.ForeColor = SystemColors.ButtonShadow
        Me.txtOtrosControles.Focus()
    End Sub

    Private Sub txtOtrosControles_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOtrosControles.TextChanged
        Me.lblOtroControl.ForeColor = SystemColors.ButtonShadow
        Me.lblOtroControl.Visible = Me.txtOtrosControles.Text.Trim.Equals("") And Me.cbOtrosFechas.Checked
    End Sub

    Private Sub lblCentroAcogida_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblCentroAcogida.Click
        Me.txtCentroAcogida.Focus()
    End Sub

    Private Sub txtCentroAcogida_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCentroAcogida.TextChanged
        Me.lblCentroAcogida.Visible = Me.txtCentroAcogida.Text.Trim.Length = 0
    End Sub

    Private Sub IntentarConectar()
        Try
            If _interfaz.Conectar(Usuario, Password, Servidor) Then
                pbDebug.Image = iconos.Images("debug_ok")
            Else
                pbDebug.Image = iconos.Images("debug_no_ok")
            End If
        Catch ex As Exception
            pbDebug.Image = iconos.Images("debug_no_ok")
        End Try
    End Sub

    Public Sub CargarData()
        Dim dic As New Dictionary(Of Integer, String)
        dic.Add(1, "MAÑANA (07:00-12:00)")
        dic.Add(2, "TARDE (12:01-19:00)")
        dic.Add(3, "NOCHE (19:01-22:00)")

        Me.cmbHoraIda.DataSource = Nothing
        Me.cmbHoraIda.DataSource = New BindingSource(dic, Nothing)
        Me.cmbHoraIda.ValueMember = "Key"
        Me.cmbHoraIda.DisplayMember = "Value"

        Me.cmbHoraVuelta.DataSource = Nothing
        Me.cmbHoraVuelta.DataSource = New BindingSource(dic, Nothing)
        Me.cmbHoraVuelta.ValueMember = "Key"
        Me.cmbHoraVuelta.DisplayMember = "Value"

        Me.cmbRegion.DataSource = Nothing
        Me.cmbRegion.DataSource = New BindingSource(_interfaz.llenarComboRegiones(), Nothing)
        Me.cmbRegion.DisplayMember = "Value"
        Me.cmbRegion.ValueMember = "Key"
        Me.cmbRegion.SelectedIndex = 0

        cmbRegion_SelectedIndexChanged(Nothing, Nothing)

        Me.cmbServicio.DataSource = Nothing
        Me.cmbServicio.DataSource = New BindingSource(_interfaz.getServicios(), Nothing)
        Me.cmbServicio.DisplayMember = "Value"
        Me.cmbServicio.ValueMember = "Key"
        Me.cmbServicio.SelectedIndex = 0

        Me.cmbBoxViaTraslado.DataSource = Nothing
        Me.cmbBoxViaTraslado.DataSource = New BindingSource(_interfaz.getTransportesTraslado, Nothing)
        Me.cmbBoxViaTraslado.DisplayMember = "Value"
        Me.cmbBoxViaTraslado.ValueMember = "Key"

        Me.rbTrasladoALaRed.Checked = True
        Me.rtxtDiagnostico.Text = Diagnostico
        Me.richTxtBoxDiagnosticoPresuntivo.Text = Diagnostico
    End Sub

    Private Sub cargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "8", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "8", NumeroPaciente, 1)
            End If
        Catch ex As Exception
        End Try

        If indiceIdSolicitud Is Nothing Then
            indiceIdSolicitud = New List(Of String)
        End If

        indiceIdSolicitud.Add("0")

        BindingSource1 = New BindingSource(indiceIdSolicitud, Nothing)
        BindingNavigator1.BindingSource = Nothing
        BindingNavigator1.BindingSource = BindingSource1
        BindingNavigatorMoveLastItem.PerformClick()
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.Click
        Dim diagnostico As String = ""
        Dim trasladoControl As CLS_TrasladoControl = Nothing
        Dim trasladoALaRed As CLS_TrasladoALaRed = Nothing
        If rbTrasladoALaRed.Checked Then
            trasladoALaRed = New CLS_TrasladoALaRed(Me.txtPrincipalSintomatologia.Text, Me.txtExamenClinico.Text, Me.txtExamenApoyoPracticado.Text, _
                                                    Me.txtTratamientoRealizado.Text, Me.txtMotivoTraslado.Text)
            diagnostico = Me.richTxtBoxDiagnosticoPresuntivo.Text
        ElseIf rbTrasladoControl.Checked Then
            Dim v1 As DateTime? = Nothing
            Dim v2 As DateTime? = Nothing
            Dim v3 As DateTime? = Nothing
            Dim v4 As DateTime? = Nothing
            If Me.cbControl.Checked Then
                v1 = Me.dtpControl.Value
            End If
            If Me.cbTomaExamen.Checked Then
                v2 = Me.dtpTomaExamen.Value
            End If
            If Me.cbQuimio.Checked Then
                v3 = Me.dtpQuimio.Value
            End If
            If Me.cbOtrosFechas.Checked Then
                v4 = Me.dtpOtrosFechas.Value
            End If

            Dim texto As String = Me.txtOtrosControles.Text

            trasladoControl = New CLS_TrasladoControl(v1, v2, v3, v4, texto)
            diagnostico = rtxtDiagnostico.Text
        End If

        Dim ambitoEnviado As String = "C"
        If (rbAmbulatoria.Checked) Then
            ambitoEnviado = "A"
        End If

        Dim aGrabar As New ClsSolicitudDeApoyo(8, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        Dim traslado As New CLS_Traslado(nuevoId, cbHospital.SelectedValue, cmbServicio.SelectedValue, cbUrgente.Checked, cbAcompanante.Checked, txtRutAcompanante.Text, txtRazonAcompaniante.Text, dtpFechaTraslado.Value, dtpFechaVuelta.Value, cmbHoraIda.SelectedValue, cmbHoraVuelta.SelectedValue, cmbBoxViaTraslado.SelectedValue, txtMotivoTraslado.Text, ambitoEnviado, txtCentroAcogida.Text, diagnostico, txtRutRecibeConforme.Text, txtNombreRecibeConforme.Text, trasladoALaRed, trasladoControl)
        _interfaz.grabarTraslado(traslado)

        cargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub BindingSource1_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.PositionChanged
        Dim idSolicitud As String = BindingSource1.Current
        If (idSolicitud = 0) Then
            limpiarFormulario()
        Else
            Dim constancia As CLS_Traslado = _interfaz.getTraslado(idSolicitud)
            llenarFormulario(constancia)
        End If
    End Sub

    Private Sub pib_imprimirExamenRayo_Click(ByVal sender As System.Object, ByVal e As EventArgs) Handles pib_imprimirExamenRayo.Click
        Dim idSolicitud As String = BindingSource1.Current
        If (idSolicitud = 0) Then
            MsgBox("No ha sido grabado el registro, no se puede imprimir aún")
        Else
            RaiseEvent Imprimir(Me, New CLS_EventoImprimir(idSolicitud, 8, Me.NumeroPaciente))
        End If
    End Sub
End Class

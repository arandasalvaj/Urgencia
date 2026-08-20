Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales
Public Class UC_GesExecpcion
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
                cargarIndice()
                limpiarFormulario()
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

    Private Sub CargarData()
        cmbProblemaGesC.DataSource = New BindingSource(_interfaz.getProblemasGes(), Nothing)
        cmbProblemaGesC.DisplayMember = "Value"
        cmbProblemaGesC.ValueMember = "Key"

        cmbCausalExc.DataSource = New BindingSource(_interfaz.getCausasExcep("E"), Nothing)
        cmbCausalExc.DisplayMember = "Value"
        cmbCausalExc.ValueMember = "Key"
    End Sub

    Private Sub limpiarFormulario()
        txtSubprobGesIPD.Text = ""
        txtDiagGesExcep.Text = ""
        txtDiasExcep.Text = ""
        dtpFechaExcep.Value = Date.Now
        txtOtraCausal.Text = ""
        txtCodPrestExc.Text = ""
        txtDesPrestExc.Text = ""
        txtObservaGesExcep.Text = ""
        chkOtroResp.Checked = False
        txtNombreRExcep.Text = ""
        txtApePRExcep.Text = ""
        txtApeMRExcep.Text = ""
        txtRutRExcep.Text = ""

        cmbProblemaGesC.SelectedIndex = -1
        cmbCausalExc.SelectedIndex = -1
    End Sub

    Private Sub cargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "12", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "12", NumeroPaciente, 1)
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

    Private Sub pibImprimirConsGes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pibImprimirConsGes.Click
        Dim aGrabar As New ClsSolicitudDeApoyo(12, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        Dim diasInasistencia As Integer = 0
        If (txtDiasExcep.Text <> "") Then
            diasInasistencia = txtDiasExcep.Text
        End If
        Dim excepcion As New CLS_GesExcepcion(nuevoId, cmbProblemaGesC.SelectedValue, txtSubprobGesIPD.Text, txtDiagGesExcep.Text, cmbCausalExc.SelectedValue, diasInasistencia, dtpFechaExcep.Value, txtOtraCausal.Text, txtCodPrestExc.Text, txtDesPrestExc.Text, txtObservaGesExcep.Text, chkOtroResp.Checked, txtNombreRExcep.Text, txtApePRExcep.Text, txtApeMRExcep.Text, txtRutRExcep.Text)
        _interfaz.grabarExcepcionGarantia(excepcion)
        cargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        Dim evento As New CLS_EventoImprimir(nuevoId, 12, Me.NumeroPaciente)
        RaiseEvent Imprimir(Me, evento)
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub BindingSource1_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.PositionChanged
        Dim idSolicitud As String = BindingSource1.Current
        If (idSolicitud = 0) Then
            limpiarFormulario()
        Else
            Dim excepcion As CLS_GesExcepcion = _interfaz.getExcepcionGarantia(idSolicitud)
            llenarFormulario(excepcion)
        End If
    End Sub

    Private Sub llenarFormulario(ByVal excepcion As CLS_GesExcepcion)
        cmbProblemaGesC.SelectedValue = CStr(excepcion.gesCodigo)
        txtSubprobGesIPD.Text = excepcion.subproblemaGes
        txtDiagGesExcep.Text = excepcion.diagnostico
        cmbCausalExc.SelectedValue = CStr(excepcion.causaExcepcion)
        If (excepcion.diasInasistencia <> 0) Then
            txtDiasExcep.Text = excepcion.diasInasistencia
            dtpFechaExcep.Value = excepcion.fechaInasistencia
        End If
        txtOtraCausal.Text = excepcion.otraCausa
        txtCodPrestExc.Text = excepcion.codPrestacion
        txtDesPrestExc.Text = excepcion.glosaPrestacion
        txtObservaGesExcep.Text = excepcion.observaciones
        chkOtroResp.Checked = excepcion.firmaOtro
        txtNombreRExcep.Text = excepcion.nombreResponsable
        txtApePRExcep.Text = excepcion.apellPatResponsable
        txtApeMRExcep.Text = excepcion.apellMatResponsable
        txtRutRExcep.Text = excepcion.rutResponsable
    End Sub

    Private Sub LimpiaCausalesExc()
        pnlInasistencia.Visible = False
        pnlPrestacion.Visible = False
        pnlOtraCausal.Visible = False
        txtCodPrestExc.Text = ""
        txtDesPrestExc.Text = ""
        txtOtraCausal.Text = ""
        dtpFechaExcep.Value = Date.Now
        txtDiasExcep.Text = ""
    End Sub

    Private Sub MuestraDetalleCausalExc()
        Try
            Select Case cmbCausalExc.SelectedValue
                Case "1"
                    pnlInasistencia.Visible = True
                Case "5"
                    pnlPrestacion.Visible = True
                Case "6"
                    pnlOtraCausal.Visible = True

            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbCausalExc_SelectionChangeCommitted(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbCausalExc.SelectedIndexChanged
        LimpiaCausalesExc()
        MuestraDetalleCausalExc()
    End Sub

    Private Sub txtDiasExcep_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDiasExcep.KeyPress
        If Not (Char.IsNumber(e.KeyChar) Or Char.IsControl(e.KeyChar) Or Asc(e.KeyChar) = 8) Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub chkOtroResp_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOtroResp.CheckedChanged
        pnlResponsable.Enabled = chkOtroResp.Checked
        If Not chkOtroResp.Checked Then
            txtNombreRExcep.Text = ""
            txtApePRExcep.Text = ""
            txtApeMRExcep.Text = ""
            txtRutRExcep.Text = ""
        End If
    End Sub

    Private Sub UC_GesExecpcion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class

Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public Class UcBolsasLaboratorio
    Public Event Imprimir As EventHandler(Of EventArgs)

    Private Sub btnAgregarRegistro_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAgregarRegistro.Click
        Dim idRow As Integer = dgvBolsas.Rows.Add()
        Dim pivote As New Dictionary(Of Integer, String)
        pivote.Add(dgvBolsasCVolumen.Index, nudVolumen.Value)
        pivote.Add(dgvBolsasCUnidadMedida.Index, cbUnidadMedida.Text)
        pivote.Add(dgvBolsasCFechaSolicitada.Index, dtpFechaSolicitada.Value.ToString("dd/MM/yyyy HH:mm", Globalization.CultureInfo.InvariantCulture))
        pivote.Add(dgvBolsasCIdUnidadMedida.Index, cbUnidadMedida.SelectedValue)
        pivote.Add(dgvBolsasCComponente.Index, cbComponente.Text)
        pivote.Add(dgvBolsasCComponenteId.Index, cbComponente.SelectedValue)
        pivote.Add(dgvBolsasCTratamiento.Index, cmbTratamiento.Text)
        pivote.Add(dgvBolsasCTratamientoId.Index, cmbTratamiento.SelectedValue)
        For Each item In pivote
            dgvBolsas.Rows(idRow).Cells(item.Key).Value = item.Value
        Next
    End Sub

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
                LimpiarFormulario()
                cbUnidadMedida.DisplayMember = "Value"
                cbUnidadMedida.ValueMember = "Key"
                cbComponente.DisplayMember = "Value"
                cbComponente.ValueMember = "Key"
                CargarData()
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

    Public Sub CargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "4", FechaAtencion, 4)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "4", NumeroPaciente, 4)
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

    Private Sub LimpiarFormulario()
        nudVolumen.Value = 0
        Try
            cbUnidadMedida.SelectedIndex = 0
        Catch ex As Exception

        End Try
        rbConsentimientoNo.Checked = False
        rbConsentimientoSi.Checked = False
        dtpFechaSolicitada.Value = Date.Now

        dgvBolsas.Rows.Clear()
    End Sub

    Private Sub CargarData()
        cmbPrioridad.DataSource = New BindingSource(_interfaz.GetPrioridadSolicitudCentroApoyoAmbulatorio, Nothing)
        cmbPrioridad.DisplayMember = "Value"
        cmbPrioridad.ValueMember = "Key"
        cmbPrioridad.SelectedValue = "R"
        cbUnidadMedida.DataSource = New BindingSource(_interfaz.GetUnidadMedidaBolsa, Nothing)
        cbUnidadMedida.DisplayMember = "Value"
        cbUnidadMedida.ValueMember = "Key"
        cbComponente.DataSource = New BindingSource(_interfaz.GetComponenteBolsa, Nothing)
        cbComponente.DisplayMember = "Value"
        cbComponente.ValueMember = "Key"
        cmbTratamiento.DataSource = New BindingSource(_interfaz.GetTratamientosBancoSangre, Nothing)
        cmbTratamiento.DisplayMember = "Value"
        cmbTratamiento.ValueMember = "Key"
        cmbPrioridad.SelectedValue = "FR"
    End Sub


    Private Sub pib_grabarSolPabellon_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_grabarSolPabellon.Click
        if not((rbConsentimientoNo.Checked Or rbConsentimientoSi.Checked))
            MsgBox("Debe indicar si firmo o no el consentimiento")
            Return
        End If

        if(cmbPrioridad.SelectedIndex < 0)
            MsgBox("Indique prioridad")
            Return
        End If

        Dim firmoConsentimiento = rbConsentimientoSi.Checked

        If dgvBolsas.Rows.Count = 0 Then
            MsgBox("Debe contener al menos una bolsa para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If
        Dim aGrabar As New ClsSolicitudDeApoyo(4, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, cmbPrioridad.SelectedValue, firmoConsentimiento)
        For Each fila As DataGridViewRow In dgvBolsas.Rows
            Dim volumen As Double = fila.Cells(dgvBolsasCVolumen.Index).Value
            Dim uMedida As String = fila.Cells(dgvBolsasCIdUnidadMedida.Index).Value
            Dim fecha As DateTime = DateTime.ParseExact(fila.Cells(dgvBolsasCFechaSolicitada.Index).Value.ToString, "dd/MM/yyyy HH:mm", Globalization.CultureInfo.InvariantCulture)
            Dim componente As string = fila.Cells(dgvBolsasCComponenteId.Index).Value
            dim idTratamiento As String = fila.Cells(dgvBolsasCTratamientoId.Index).Value
            Dim itemSolicitud As New ClsItemSolicitudDeApoyo(uMedida, volumen, fecha, componente)
            itemSolicitud.listadoObservaciones.Add(new KeyValuePair(Of String,String)("tratamiento", idTratamiento))
            aGrabar.ListaSolicitudDeApoyos.Add(itemSolicitud)
        Next
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        CargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub BindingSource1_PositionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles BindingSource1.PositionChanged
        dgvBolsas.Rows.Clear()
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud = 0 Then
            lblIde.Text = "NUEVO"
            lblNombreMedico.Text = ""
            lblFecha.Text = ""
            Exit Sub
        End If
        Dim solicitud As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo)) = _interfaz.GetSolicitudCentroApoyo(idSolicitud, 4)
        cmbPrioridad.SelectedValue = solicitud.Key
        For Each item As ClsItemSolicitudDeApoyo In solicitud.Value
            dgvBolsas.Rows.Add(item.Volumen, item.MedidaTxt, item.ComponenteText, item.FechaSol.ToString("dd/MM/yyyy HH:mm", Globalization.CultureInfo.InvariantCulture), item.UMedida, item.Componente)
            lblIde.Text = idSolicitud
            lblNombreMedico.Text = item.Profesional
            lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Next
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirComprobanteExLabor.Click
        RaiseEvent Imprimir(Me, New EventArgs())
    End Sub
End Class

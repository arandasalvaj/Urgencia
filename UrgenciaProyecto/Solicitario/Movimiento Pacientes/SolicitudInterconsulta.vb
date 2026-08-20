Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales
''' <summary>
''' 
''' </summary>
''' <remarks></remarks>
''' 
Public Class SolicitudInterconsulta
    <System.ComponentModel.Category("Action")>
    <System.ComponentModel.Description("Se gatilla al hacer clic en el botón de impresión.")>
    Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
    Public Event Guardar As EventHandler(Of EventArgs)
    Public Event SolicitudSeraGuardada As EventHandler(Of EventArgs)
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
                limpiarFormulario()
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

    Private Sub limpiarFormulario()
        Me.cmbBoxEstablecimiento.SelectedIndex = -1
        Me.cmbBoxEspecialidad.SelectedIndex = -1
        Me.radioBtnConfirmacionDiagnostica.Checked = False
        Me.radioBtnRealizarTratamiento.Checked = False
        Me.radioBtnSeguimiento.Checked = False
        Me.radioBtnOtro.Checked = False
        Me.txtBoxMotivoDerivacionOtro.Clear()
        Me.richTxtBoxFundamentoDiagnostico.Clear()
        Me.richTxtBoxExamenesRealizados.Clear()
        txtDiagnostico.Text = ""
        cmbProblemaGesC.SelectedValue = ""
    End Sub

    Private Sub CargarData()
        Me.cmbRegion.DataSource = Nothing
        Me.cmbRegion.DataSource = New BindingSource(_interfaz.llenarComboRegiones(), Nothing)
        Me.cmbRegion.DisplayMember = "Value"
        Me.cmbRegion.ValueMember = "Key"

        Me.cmbBoxEstablecimiento.DataSource = Nothing
        Me.cmbBoxEstablecimiento.DataSource = New BindingSource(_interfaz.getHospitales(Nothing), Nothing)
        Me.cmbBoxEstablecimiento.DisplayMember = "Value"
        Me.cmbBoxEstablecimiento.ValueMember = "Key"

        Me.cmbBoxEspecialidad.DataSource = Nothing
        Me.cmbBoxEspecialidad.DataSource = New BindingSource(_interfaz.getServicios(), Nothing)
        Me.cmbBoxEspecialidad.DisplayMember = "Value"
        Me.cmbBoxEspecialidad.ValueMember = "Key"

        Dim problemasGes as New Dictionary(Of String,String)
        problemasGes.Add("", "Sin problema GES")
        For Each item As KeyValuePair(Of String,String) In _interfaz.getProblemasGes().ToList()
            problemasGes.Add(item.Key, item.Value)
        Next
        
        cmbProblemaGesC.DataSource = New BindingSource(problemasGes, Nothing)
        cmbProblemaGesC.DisplayMember = "Value"
        cmbProblemaGesC.ValueMember = "Key"
    End Sub

    Public Sub CargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "6", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "6", NumeroPaciente, 1)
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

    Private Sub cmbRegion_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbRegion.SelectedIndexChanged
        Try
            If cmbRegion.SelectedValue.Equals("-1") Then
                Me.cmbBoxEstablecimiento.DataSource = New BindingSource(_interfaz.getHospitales(Nothing), Nothing)
                Me.cmbBoxEstablecimiento.DisplayMember = "Value"
                Me.cmbBoxEstablecimiento.ValueMember = "Key"
            Else
                Me.cmbBoxEstablecimiento.DataSource = New BindingSource(_interfaz.getHospitales(cmbRegion.SelectedValue), Nothing)
                Me.cmbBoxEstablecimiento.DisplayMember = "Value"
                Me.cmbBoxEstablecimiento.ValueMember = "Key"
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.Click
        If cmbBoxEstablecimiento.Text = "" Then
            MessageBox.Show("Error Debe Indicar Establecimiento !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If cmbBoxEspecialidad.Text = "" Then
            MessageBox.Show("Error Debe Indicar Especialidad !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If _
            Not (
                radioBtnConfirmacionDiagnostica.Checked Or
                radioBtnRealizarTratamiento.Checked Or
                radioBtnSeguimiento.Checked Or
                (radioBtnOtro.Checked And txtBoxMotivoDerivacionOtro.Text.Trim.Length <> 0)
            ) Then
            MessageBox.Show("Error Debe Indicar Tipo Consulta !!!", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        RaiseEvent Guardar(Me, Nothing)

        Dim aGrabar As New ClsSolicitudDeApoyo(6, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        Dim detalleAGrabar As New CLS_Interconsulta(cmbBoxEstablecimiento.SelectedValue, _
                                                    cmbBoxEspecialidad.SelectedValue, _
                                                    getTipoConsulta(), _
                                                    txtBoxMotivoDerivacionOtro.Text, _
                                                    richTxtBoxFundamentoDiagnostico.Text, _
                                                    richTxtBoxExamenesRealizados.Text, _
                                                    txtDiagnostico.Text, _
                                                    cmbProblemaGesC.SelectedValue)
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        _interfaz.grabarInterconsulta(nuevoId, detalleAGrabar)
        CargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MessageBox.Show("Registro Grabado", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    End Sub

    Private Function getTipoConsulta() As String
        If radioBtnConfirmacionDiagnostica.Checked = True Then
            Return "D"
        End If
        If radioBtnSeguimiento.Checked = True Then
            Return "S"
        End If
        If radioBtnRealizarTratamiento.Checked = True Then
            Return "T"
        End If
        If radioBtnOtro.Checked = True Then
            Return "O"
        End If
        Throw New Exception("TIPO DE CONSULTA FUERA DE RANGO")
    End Function

    Private Sub setTipoConsulta(ByVal id As String)
        radioBtnOtro.Checked = True
        radioBtnOtro.Checked = False
        If id = "D" Then
            radioBtnConfirmacionDiagnostica.Checked = True
        End If
        If id = "S" Then
            radioBtnSeguimiento.Checked = True
        End If
        If id = "T" Then
            radioBtnRealizarTratamiento.Checked = True
        End If
        If id = "O" Then
            radioBtnOtro.Checked = True
        End If
    End Sub

    Private Sub setFormulario(ByVal formulario As CLS_Interconsulta)
        cmbRegion.SelectedValue = "-1"
        If (formulario.establecimiento <> 0) Then
            cmbBoxEstablecimiento.SelectedValue = formulario.establecimiento
        End If
        If (formulario.especialidad <> "") Then
            cmbBoxEspecialidad.SelectedValue = formulario.especialidad
        End If
            cmbProblemaGesC.SelectedValue = formulario.problemaGes
        setTipoConsulta(formulario.tipoInterconsulta)
        txtBoxMotivoDerivacionOtro.Text = formulario.descripcionOtro
        richTxtBoxFundamentoDiagnostico.Text = formulario.fundamento
        richTxtBoxExamenesRealizados.Text = formulario.examenRealizado
        txtDiagnostico.Text = formulario.diagnostico
    End Sub

    Private Sub BindingSource1_CurrentChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.CurrentChanged
        Dim idSolicitud As String = BindingSource1.Current
        Dim interconsulta As CLS_Interconsulta = Nothing
        If idSolicitud <> 0 Then
            interconsulta = _interfaz.getInterconsulta(idSolicitud)
            setFormulario(interconsulta)
        Else
            limpiarFormulario()
        End If
    End Sub

    Private Sub radioBtnOtro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radioBtnOtro.CheckedChanged
        txtBoxMotivoDerivacionOtro.Enabled = radioBtnOtro.Checked
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirComprobanteExLabor.Click
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud <> 0 Then
            RaiseEvent Imprimir(Me, New CLS_EventoImprimir(idSolicitud, 6, Me.NumeroPaciente))
        Else
            MessageBox.Show("No se ha grabado el registro, no se puede imprimir", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub pib_grabarSolPabellon_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.MouseLeave
        pib_grabarSolPabellon.Image = iconos.Images("grabar_off")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_grabarSolPabellon.MouseMove
        pib_grabarSolPabellon.Image = iconos.Images("grabar_on")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirComprobanteExLabor.MouseLeave
        pib_imprimirComprobanteExLabor.Image = iconos.Images("imprimir_off")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_imprimirComprobanteExLabor.MouseMove
        pib_imprimirComprobanteExLabor.Image = iconos.Images("imprimir_on")
    End Sub
End Class
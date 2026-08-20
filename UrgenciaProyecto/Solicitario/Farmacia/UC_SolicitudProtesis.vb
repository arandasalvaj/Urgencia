Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales
Public Class UC_SolicitudProtesis
    <System.ComponentModel.Category("Action")> _
<System.ComponentModel.Description("Se gatilla al hacer clic en el botón de impresión.")> _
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
        Me.txtDiagnosticoProtesis.Text = ""
        Me.txtInformeSocial.Text = ""
        Me.txtTipoProtesisSolicitada.Text = ""
    End Sub

    Private Sub CargarData()
        
    End Sub

    Public Sub CargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "9", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "9", NumeroPaciente, 1)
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

    Private Sub btnGrabarSolicitudProtesis_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGrabarSolicitudProtesis.Click
        Dim aGrabar As New ClsSolicitudDeApoyo(9, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        Dim detalleAGrabar As New CLS_SolicitudProtesis(txtTipoProtesisSolicitada.Text, txtDiagnosticoProtesis.Text, txtInformeSocial.Text)
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        _interfaz.grabarSolProtesis(nuevoId, detalleAGrabar)
        CargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MessageBox.Show("Registro Grabado", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    End Sub

    Private Sub setFormulario(ByVal formulario As CLS_SolicitudProtesis)
        txtDiagnosticoProtesis.Text = formulario.diagnostico
        txtInformeSocial.Text = formulario.informeSocial
        txtTipoProtesisSolicitada.Text = formulario.tipoProtesis
    End Sub

    Private Sub BindingSource1_CurrentChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.CurrentChanged
        Dim idSolicitud As String = BindingSource1.Current
        Dim solProtesis As CLS_SolicitudProtesis = Nothing
        If idSolicitud <> 0 Then
            solProtesis = _interfaz.getSolProtesis(idSolicitud)
            setFormulario(solProtesis)
        Else
            limpiarFormulario()
        End If
    End Sub

    Private Sub btnImprimirSolicitudProtesis_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimirSolicitudProtesis.Click
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud <> 0 Then
            Dim evento As New CLS_EventoImprimir(idSolicitud, 9, Me.NumeroPaciente)
            RaiseEvent Imprimir(Me, evento)
        Else
            MessageBox.Show("No se ha grabado el registro, no se puede imprimir", "SICLOPE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnGrabarSolicitudProtesis_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGrabarSolicitudProtesis.MouseLeave
        btnGrabarSolicitudProtesis.Image = iconos.Images("grabar_off")
    End Sub

    Private Sub btnGrabarSolicitudProtesis_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles btnGrabarSolicitudProtesis.MouseMove
        btnGrabarSolicitudProtesis.Image = iconos.Images("grabar_on")
    End Sub

    Private Sub btnImprimirSolicitudProtesis_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimirSolicitudProtesis.MouseLeave
        btnImprimirSolicitudProtesis.Image = iconos.Images("imprimir_off")
    End Sub

    Private Sub btnImprimirSolicitudProtesis_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles btnImprimirSolicitudProtesis.MouseMove
        btnImprimirSolicitudProtesis.Image = iconos.Images("imprimir_on")
    End Sub
End Class

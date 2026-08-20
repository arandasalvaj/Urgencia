Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public Class UC_VisorSolicitud
    Public Class EV_AR_AlImprimir
        Inherits EventArgs

        Private _tipo As String
        Public Property tipo() As String
            Get
                Return _tipo
            End Get
            Set(ByVal value As String)
                _tipo = value
            End Set
        End Property

        Private _idSolicitud As String
        Public Property idSolicitud() As String
            Get
                Return _idSolicitud
            End Get
            Set(ByVal value As String)
                _idSolicitud = value
            End Set
        End Property

        Public Sub New(ByVal tipo As String, ByVal idSolicitud As String)
            Me.idSolicitud = idSolicitud
            Me.tipo = tipo
        End Sub
    End Class

    Public Event imprimirSolicitud As EventHandler(Of EV_AR_AlImprimir)
    Public Event imprimirResultado As EventHandler(Of EV_AR_AlImprimir)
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
#End Region

#Region "Variables"
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _interfaz As New ClsControlador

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

    Private _tipoSolicitud As Integer
    <System.ComponentModel.Description("Tipo de Solicitud."), System.ComponentModel.Category("Solicitario")> _
    Public Property tipoSolicitud() As Integer
        Get
            Return _tipoSolicitud
        End Get
        Set(ByVal value As Integer)
            _tipoSolicitud = value
        End Set
    End Property

    Private _subtipo As Integer
    <System.ComponentModel.Description("Subtipo de Solicitud."), System.ComponentModel.Category("Solicitario")> _
    Public Property subtipo() As Integer
        Get
            Return _subtipo
        End Get
        Set(ByVal value As Integer)
            _subtipo = value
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
                cargarData()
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

    Private Sub IntentarConectar()
        Try
            If _interfaz.Conectar(Usuario, Password, Servidor) Then

            End If
        Catch ex As Exception
        End Try
    End Sub
#End Region

    Private Sub cargarData()
        dgvSolicitudes.DataSource = Nothing
        dgvSolicitudes.DataSource = _interfaz.getSolicitudes(tipoSolicitud, subtipo)
    End Sub

    Private Sub btnImprimirSolicitud_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimirSolicitud.Click
        Try
            Dim escogido As CLS_SolicitudAMostrar = dgvSolicitudes.SelectedRows(0).DataBoundItem
            Dim evento As New EV_AR_AlImprimir(Me.tipoSolicitud, escogido.correlativo)
            RaiseEvent imprimirSolicitud(Me, evento)
        Catch ex As Exception
            MsgBox("No ha seleccionado una solicitud", MsgBoxStyle.OkOnly, "SICLOPE")
        End Try
    End Sub

    Private Sub btnImprimirResultado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImprimirResultado.Click
        Try
            Dim escogido As CLS_SolicitudAMostrar = dgvSolicitudes.SelectedRows(0).DataBoundItem
            Dim evento As New EV_AR_AlImprimir(Me.tipoSolicitud, escogido.correlativo)
            RaiseEvent imprimirResultado(Me, evento)
        Catch ex As Exception
            MsgBox("No ha seleccionado una solicitud", MsgBoxStyle.OkOnly, "SICLOPE")
        End Try
    End Sub
End Class

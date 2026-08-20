Imports Solicitario.Clases.Compartido

Namespace ControlesUsuario.Imagenologia
    Public Class UcVisorImagenes
        Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
        Public Event ImprimirInforme As EventHandler(Of CLS_EventoImprimir)
#Region "Variables"
        ''' <summary>
        ''' Controlador Base de Datos
        ''' </summary>
        ''' <remarks></remarks>
        Private ReadOnly _interfaz As New ClsControlador

        <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Solicitario_estatico")>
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
        <System.ComponentModel.Description("Tipo de atenición"), System.ComponentModel.Category("Solicitario")>
        Public Property TipoAtencion() As String
            Get
                Return _tipoAtencion
            End Get
            Set(ByVal value As String)
                _tipoAtencion = value
            End Set
        End Property

        Private _referenciaEpisodio As String = Nothing
        <System.ComponentModel.Description("Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia"), System.ComponentModel.Category("Solicitario")>
        Public Property ReferenciaEpisodio() As String
            Get
                Return _referenciaEpisodio
            End Get
            Set(ByVal value As String)
                _referenciaEpisodio = value
            End Set
        End Property

        Private _tipoServicio As String = ""
        <System.ComponentModel.Description("Indica si el Servicio lo rescata de SER_Servicios (1) o de SER_Especiali (2)"), System.ComponentModel.Category("Solicitario")>
        Public Property TipoServicio() As String
            Get
                Return _tipoServicio
            End Get
            Set(ByVal value As String)
                _tipoServicio = value
            End Set
        End Property

        Private _servicio As String
        <System.ComponentModel.Description("Servicio o Especialidad donde se encuentra el paciente"), System.ComponentModel.Category("Solicitario")>
        Public Property Servicio() As String
            Get
                Return _servicio
            End Get
            Set(ByVal value As String)
                _servicio = value
            End Set
        End Property

        Private _cama As String
        <System.ComponentModel.Description("Cama o Camilla donde se encuentra el paciente."), System.ComponentModel.Category("Solicitario")>
        Public Property Cama() As String
            Get
                Return _cama
            End Get
            Set(ByVal value As String)
                _cama = value
            End Set
        End Property

        Private _numeroPaciente As Double
        <System.ComponentModel.Description("Ide del Paciente."), System.ComponentModel.Category("Solicitario")>
        Public Property NumeroPaciente() As Double
            Get
                Return _numeroPaciente
            End Get
            Set(ByVal value As Double)
                _numeroPaciente = value
            End Set
        End Property

        Private _fechaAtencion As Date
        <System.ComponentModel.Description("Fecha de la solicitud actual."), System.ComponentModel.Category("Solicitario")>
        Public Property FechaAtencion() As Date
            Get
                Return _fechaAtencion
            End Get
            Set(ByVal value As Date)
                _fechaAtencion = value
            End Set
        End Property

        Private _diagnostico As String
        <System.ComponentModel.Description("Diagnostico del paciente."), System.ComponentModel.Category("Solicitario")>
        Public Property Diagnostico() As String
            Get
                Return _diagnostico
            End Get
            Set(ByVal value As String)
                _diagnostico = value
            End Set
        End Property

        <System.ComponentModel.Description("Acción de cargar el UC."), System.ComponentModel.Category("Acciones")>
        Public Property GatilloInicial() As Boolean
            Get
                Return False
            End Get
            Set(ByVal value As Boolean)
                If value Then
                    IntentarConectar()
                    CargarData()
                End If
            End Set
        End Property

        <System.ComponentModel.Description("Gatilla la conexión a la base de datos."), System.ComponentModel.Category("Acciones")>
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
        Private Sub IntentarConectar()
            Try
                If _interfaz.Conectar(Usuario, Password, Servidor) Then
                    'pbDebug.Image = iconos.Images("debug_ok")
                Else
                    'pbDebug.Image = iconos.Images("debug_no_ok")
                End If
            Catch ex As Exception
                'pbDebug.Image = iconos.Images("debug_no_ok")
            End Try
        End Sub

        Private _usuario As String
        <System.ComponentModel.Description("Usuario de Base de Datos"), System.ComponentModel.Category("Conexión")>
        Public Property Usuario() As String
            Get
                Return _usuario
            End Get
            Set(ByVal value As String)
                _usuario = value
            End Set
        End Property

        Private _password As String
        <System.ComponentModel.Description("Contraseña del Usuario"), System.ComponentModel.Category("Conexión")>
        Public Property Password() As String
            Get
                Return _password
            End Get
            Set(ByVal value As String)
                _password = value
            End Set
        End Property

        Private _servidor As String
        <System.ComponentModel.Description("Base de datos a Conectar"), System.ComponentModel.Category("Conexión")>
        Public Property Servidor() As String
            Get
                Return _servidor
            End Get
            Set(ByVal value As String)
                _servidor = value
            End Set
        End Property
#End Region

        Private Sub UC_VisorImagenes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            'Dim file As String = (System.IO.Path.GetDirectoryName(Application.ExecutablePath) + "/vistas_web/resultados.html").Replace("\", "/")
            'Dim source As FileStream = New FileStream(file, FileMode.Open, FileAccess.Read)
            'wbResultado.DocumentStream = source
        End Sub

        Private Sub CargarData()
            dgvRayos.Rows.Clear()
            dgvRayos.Columns.Clear()
            dgvRayos.DataSource = Nothing
            dgvRayos.DataSource = _interfaz.getSolicitudesPaciente(2, _numeroPaciente)
            Dim col As New DataGridViewButtonColumn()
            col.Name = "btn3"
            col.HeaderText = "Ver Imagenes"
            col.Width = 50
            col.UseColumnTextForButtonValue = true
            col.Text = "Imagen"
            dgvRayos.Columns.Insert(0, col)
            col = New DataGridViewButtonColumn()
            col.Name = "btn2"
            col.HeaderText = "Ver Informe"
            col.Width = 50
            col.UseColumnTextForButtonValue = true
            col.Text = "Informe"
            dgvRayos.Columns.Insert(0, col)
            col = New DataGridViewButtonColumn()
            col.Name = "btn1"
            col.HeaderText = "Imprimir Solicitud"
            col.Width = 50
            col.UseColumnTextForButtonValue = true
            col.Text = "Solicitud"
            dgvRayos.Columns.Insert(0, col)
            For Each _col As DataGridViewColumn In dgvRayos.Columns
                If (_col.HeaderText.Contains("|")) Then
                    Dim separacion() As String = _col.HeaderText.Split("|")
                    _col.HeaderText = separacion.First()
                    _col.Width = separacion(1)
                    If separacion.Count >= 3 Then
                        _col.Visible = separacion(2).Equals("visible")
                    End If
                End If
            Next
            For Each row As DataGridViewRow In dgvRayos.Rows
                row.Cells(0).Value = "Solicitud"
                row.Cells(1).Value = "Informe"
                row.Cells(2).Value = "Imagen"
            Next
        End Sub

        Private Sub dgvRayos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRayos.CellClick
            If (e.RowIndex >= 0) Then
                Select Case e.ColumnIndex
                    Case 0
                        RaiseEvent Imprimir(Me, New CLS_EventoImprimir(dgvRayos(3, e.RowIndex).Value, 2, _numeroPaciente))
                    Case 1
                        Dim evento As New CLS_EventoImprimir(dgvRayos(3, e.RowIndex).Value, 2, _numeroPaciente)
                        evento.correlativoExamen = dgvRayos(4, e.RowIndex).Value
                        RaiseEvent ImprimirInforme(Me, evento)
                    Case 2
                        Dim ruta As String = _interfaz.getUrlImagenes(dgvRayos(3, e.RowIndex).Value, 2, dgvRayos(4, e.RowIndex).Value)
                        If (ruta.Equals("")) Then
                            MessageBox.Show("No existe imagen para esta solicitud")
                            Return
                        End If
                        Process.Start("chrome.exe", ruta)

                        'Dim _next As New VisorIma(ruta)
                        '_next.ShowDialog()
                    Case Else
                        ' Nada
                End Select
            End If
        End Sub
    End Class
End NameSpace
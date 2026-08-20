Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public Class UC_ExamenesCompraServicio

#Region "Variables"
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private interfaz As New ClsControlador

    <System.ComponentModel.Description("Tipo de documento"), System.ComponentModel.Category("Solicitario_estatico")> _
    Public Property tipoDocumento() As Integer
        Get
            Return 1
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _idActual As Integer = 0
    Public Property idActual() As Integer
        Get
            Return _idActual
        End Get
        Set(ByVal value As Integer)
        End Set
    End Property

    Private _mereceTimbre As String
    Public Property mereceTimbre() As String
        Get
            Return _mereceTimbre
        End Get
        Set(ByVal value As String)
            _mereceTimbre = value
        End Set
    End Property


    ''' <summary>
    ''' Tipo de atención ('E': 'Urgencias', 'I': 'Hospitalizado', 'O': 'Ambulatorio')
    ''' </summary>
    ''' <remarks></remarks>
    Private _tipoAtencion As String = Nothing
    <System.ComponentModel.Description("Tipo de atenición"), System.ComponentModel.Category("Solicitario")> _
    Public Property tipoAtencion() As String
        Get
            Return _tipoAtencion
        End Get
        Set(ByVal value As String)
            _tipoAtencion = value
        End Set
    End Property

    ''' <summary>
    ''' Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia 
    ''' </summary>
    ''' <remarks></remarks>
    Private _referenciaEpisodio As String = Nothing
    <System.ComponentModel.Description("Referencia del episodio. ID SIC para abierta, cuenta para cerrada y DAU para urgencia"), System.ComponentModel.Category("Solicitario")> _
    Public Property referenciaEpisodio() As String
        Get
            Return _referenciaEpisodio
        End Get
        Set(ByVal value As String)
            _referenciaEpisodio = value
        End Set
    End Property

    ''' <summary>
    ''' Indica fuente del tipo de Servicio
    ''' </summary>
    ''' <remarks></remarks>
    Private _tipoServicio As String = ""
    <System.ComponentModel.Description("Indica si el Servicio lo rescata de SER_Servicios (1) o de SER_Especiali (2)"), System.ComponentModel.Category("Solicitario")> _
    Public Property tipoServicio() As String
        Get
            Return _tipoServicio
        End Get
        Set(ByVal value As String)
            _tipoServicio = value
        End Set
    End Property

    ''' <summary>
    ''' Servicio o Especialidad fuente de la solicitud
    ''' </summary>
    ''' <remarks></remarks>
    Private _servicio As String
    <System.ComponentModel.Description("Servicio o Especialidad donde se encuentra el paciente"), System.ComponentModel.Category("Solicitario")> _
    Public Property servicio() As String
        Get
            Return _servicio
        End Get
        Set(ByVal value As String)
            _servicio = value
        End Set
    End Property

    ''' <summary>
    ''' Cama o camilla donde descansa el paciente
    ''' </summary>
    ''' <remarks></remarks>
    Private _cama As String
    <System.ComponentModel.Description("Cama o Camilla donde se encuentra el paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property cama() As String
        Get
            Return _cama
        End Get
        Set(ByVal value As String)
            _cama = value
        End Set
    End Property

    ''' <summary>
    ''' Identificador del paciente dueño de la solicitud
    ''' </summary>
    ''' <remarks></remarks>
    Private _numeroPaciente As Double
    <System.ComponentModel.Description("Ide del Paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property numeroPaciente() As Double
        Get
            Return _numeroPaciente
        End Get
        Set(ByVal value As Double)
            _numeroPaciente = value
        End Set
    End Property

    ''' <summary>
    ''' Fecha de la solicitud
    ''' </summary>
    ''' <remarks></remarks>
    Private _fechaAtencion As Date
    <System.ComponentModel.Description("Fecha de la solicitud actual."), System.ComponentModel.Category("Solicitario")> _
    Public Property fechaAtencion() As Date
        Get
            Return _fechaAtencion
        End Get
        Set(ByVal value As Date)
            _fechaAtencion = value
        End Set
    End Property

    ''' <summary>
    ''' Diagnostico asociado a la solicitud
    ''' </summary>
    ''' <remarks></remarks>
    Private _diagnostico As String
    <System.ComponentModel.Description("Diagnostico del paciente."), System.ComponentModel.Category("Solicitario")> _
    Public Property diagnostico() As String
        Get
            Return _diagnostico
        End Get
        Set(ByVal value As String)
            _diagnostico = value
        End Set
    End Property

    <System.ComponentModel.Description("Acción de cargar el UC."), System.ComponentModel.Category("Acciones")> _
    Public Property gatilloInicial() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If(value)
                Me.intentarConectar()
                limpiarFormulario()
                Me.cmbTipoMuestra.DataSource = New BindingSource(interfaz.GetSeccionesCompraServicio(True, "%"), Nothing)
                Me.cmbTipoMuestra.DisplayMember = "Value"
                Me.cmbTipoMuestra.ValueMember = "Key"
                cargarData()

                cargarIndice()
            End If
        End Set
    End Property

    <System.ComponentModel.Description("Gatilla la conexión a la base de datos."), System.ComponentModel.Category("Acciones")> _
    Public Property gatillaConexionBaseDatos() As Boolean
        Get
            Return False
        End Get
        Set(ByVal value As Boolean)
            If(value)
                Me.intentarConectar()
            End If
        End Set
    End Property
#End Region
    <System.ComponentModel.Description("Esta integrado con LIS"), System.ComponentModel.Category("Solicitario_estatico")> _
    Property Integrado() As Boolean = True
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
    Public Property servidor() As String
        Get
            Return _servidor
        End Get
        Set(ByVal value As String)
            _servidor = value
        End Set
    End Property

    <System.ComponentModel.Description("Indica si estas haciendo pruebas en el controlador"), System.ComponentModel.Category("Accesibilidad")> _
    Public Property debug() As Boolean
        Get
            Return Me.pbDebug.Visible
        End Get
        Set(ByVal value As Boolean)
            Me.pbDebug.Visible = value
        End Set
    End Property
#End Region

    Private Sub cargarData()
        Dim plantillaLaboratorio As DataTable = interfaz.GetPlanillaExamenesLaboratorio()


        'Select Case idFamilia
        '    Case 1
        '        flwpnlExamenesBioquimicos.Controls.Add(nuevoCheck)
        '    Case 2
        '        flwpnlExamenesUrinaria.Controls.Add(nuevoCheck)
        '    Case 3
        '        flwpnlExamenesBioquimica.Controls.Add(nuevoCheck)
        '    Case 4
        '        flwpnlExamenesHormonales.Controls.Add(nuevoCheck)
        '    Case 5
        '        flwpnlExamenesInmunoquimicos.Controls.Add(nuevoCheck)
        '    Case 6
        '        flwpnlExamenesHematologicos.Controls.Add(nuevoCheck)
        '    Case 7
        '        flwpnlExamenesBancoSangre.Controls.Add(nuevoCheck)
        'End Select

        Me.cmbTipoEstudio.DataSource = interfaz.getSeccionesExamenes()
        Me.cmbTipoEstudio.DisplayMember = "Seccion"
        Me.cmbTipoEstudio.ValueMember = "Seccion"

        Me.cmbPrioridad.DataSource = New BindingSource(interfaz.GetPrioridadSolicitudCentroApoyoAmbulatorio, Nothing)
        Me.cmbPrioridad.DisplayMember = "Value"
        Me.cmbPrioridad.ValueMember = "Key"
        Me.cmbPrioridad.SelectedValue = "R"
    End Sub

    Private Sub limpiarFormulario()
        'Txt_DescExamen.Text = ""
        DataGridViewExamenes.Rows.Clear()
        'grilla_DescExamenes.Rows.Clear()
    End Sub
    Private Sub intentarConectar()
        Try
            If interfaz.Conectar(Me.Usuario, Me.Password, Me.servidor) Then
                Me.pbDebug.Image = Me.iconos.Images("debug_ok")
            Else
                Me.pbDebug.Image = Me.iconos.Images("debug_no_ok")
            End If
        Catch ex As Exception
            Me.pbDebug.Image = Me.iconos.Images("debug_no_ok")
        End Try
    End Sub

    Private Sub cmbTipoEstudio_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTipoEstudio.SelectedIndexChanged
        Me.dgvExamenesBuscados.Rows.Clear()
        Me.dgvExamenesBuscados.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.dgvExamenesBuscados.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Try
            Me.cmbTipoMuestra.DataSource = New BindingSource(interfaz.getMuestrasExamenes(Me.cmbTipoEstudio.SelectedValue), Nothing)
            Me.cmbTipoMuestra.DisplayMember = "nombre"
            Me.cmbTipoMuestra.ValueMember = "id"
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvExamenesBuscados_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvExamenesBuscados.CellDoubleClick
        Me.DataGridViewExamenes.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.DataGridViewExamenes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Dim fila As DataGridViewRow = Me.dgvExamenesBuscados.SelectedRows(0)
        Dim codigoExamen As String = fila.Cells(Me.dgvExamenesBuscadosCodExamen.Index).Value
        Dim examen As String = fila.Cells(Me.dgvExamenesBuscadosExamen.Index).Value
        Dim muestra As String = fila.Cells(Me.dgvExamenesBuscadosMuestra.Index).Value

        For Each row As DataGridViewRow In Me.DataGridViewExamenes.Rows
            If (row.Cells(DataGridViewExamenesCodigoExamen.Index).Value = codigoExamen) Then
                MessageBox.Show("Ya ha ingresado el examen en la solicitud", "SICLOPE", MessageBoxButtons.OK)
                Return
            End If
        Next

        Dim idRow As Integer = Me.DataGridViewExamenes.Rows.Add()
        Me.DataGridViewExamenes(Me.DataGridViewExamenesCodigoExamen.Index, idRow).Value = codigoExamen
        Me.DataGridViewExamenes(Me.DataGridViewExamenesExamen.Index, idRow).Value = examen
        Me.DataGridViewExamenes(Me.DataGridViewExamenesMuestra.Index, idRow).Value = muestra
    End Sub

    Private Sub pibLabMoreInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pibLabMoreInfo.Click
        Process.Start("Http://10.8.87.99/laboratorio")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_eliminarExamenPrestacion.Click
        Try
            Me.DataGridViewExamenes.Rows.Remove(Me.DataGridViewExamenes.SelectedRows(0))
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pib_agregarExamenPrestacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_agregarExamenPrestacion.Click
        Me.dgvExamenesBuscados_CellDoubleClick(Nothing, Nothing)
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.Click
        If Me.DataGridViewExamenes.Rows.Count = 0 Then
            MsgBox("Debe contener al menos un exámen para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If

        Dim aGrabar As New ClsSolicitudDeApoyo(1, Me.tipoAtencion, Me.referenciaEpisodio, Me.servicio, Me.tipoServicio, Me.cama, Me.numeroPaciente, Me.cmbPrioridad.SelectedValue, "")
        For Each fila As DataGridViewRow In Me.DataGridViewExamenes.Rows
            aGrabar.ListaSolicitudDeApoyos.Add(New ClsItemSolicitudDeApoyo(fila.Cells(0).Value, 1, ""))
        Next
        Dim nuevoId As String = interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 3, integrado:= Integrado)
        cargarIndice()
        Me.BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Public Sub cargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If tipoAtencion = "O" Then
                indiceIdSolicitud = interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(numeroPaciente, "1", fechaAtencion, 3)
            Else
                indiceIdSolicitud = interfaz.GetIdeSolicitudCentroApoyo(tipoAtencion, referenciaEpisodio, "1", numeroPaciente, 3)
            End If
        Catch ex As Exception
        End Try

        If indiceIdSolicitud Is Nothing Then
            indiceIdSolicitud = New List(Of String)
        End If

        indiceIdSolicitud.Add("0")

        Me.BindingSource1 = New BindingSource(indiceIdSolicitud, Nothing)
        BindingNavigator1.BindingSource = Nothing
        BindingNavigator1.BindingSource = BindingSource1
        Me.BindingNavigatorMoveLastItem.PerformClick()
    End Sub

    Private Sub UC_SolicitudMicrobiologico_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'Me.cmbTipoEstudio.DataSource = interfaz.getSeccionesExamenes()
        'Me.cmbTipoEstudio.DisplayMember = "Seccion"
        'Me.cmbTipoEstudio.ValueMember = "Seccion"
    End Sub

    Private Sub BindingSource1_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.PositionChanged
        Me.DataGridViewExamenes.Rows.Clear()
        Me.DataGridViewExamenes.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.DataGridViewExamenes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud = 0 Then
            Me.lblIde.Text = "NUEVO"
            Me.lblNombreMedico.Text = ""
            Me.lblFecha.Text = ""
            Exit Sub
        End If
        Dim solicitud As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo)) = interfaz.GetSolicitudCentroApoyoCompraServicio(idSolicitud, 1)
        Me.cmbPrioridad.SelectedValue = solicitud.Key
        For Each item As ClsItemSolicitudDeApoyo In solicitud.Value
            Me.DataGridViewExamenes.Rows.Add(item.CodigoPrestacion, item.Prestacion, item.Muestra)
            Me.lblIde.Text = idSolicitud
            Me.lblNombreMedico.Text = item.Profesional
            Me.lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Next
    End Sub

#Region "Hover en botones"
    Private Sub pib_agregarExamenPrestacion_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_agregarExamenPrestacion.MouseLeave
        Me.pib_agregarExamenPrestacion.Image = Me.iconos.Images("retroceso_off")
    End Sub

    Private Sub pib_agregarExamenPrestacion_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_agregarExamenPrestacion.MouseMove
        Me.pib_agregarExamenPrestacion.Image = Me.iconos.Images("retroceso_on")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_eliminarExamenPrestacion.MouseLeave
        Me.pib_eliminarExamenPrestacion.Image = Me.iconos.Images("eliminar_off")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_eliminarExamenPrestacion.MouseMove
        Me.pib_eliminarExamenPrestacion.Image = Me.iconos.Images("eliminar_on")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.MouseLeave
        Me.pib_grabarSolPabellon.Image = Me.iconos.Images("grabar_off")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_grabarSolPabellon.MouseMove
        Me.pib_grabarSolPabellon.Image = Me.iconos.Images("grabar_on")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirComprobanteExLabor.MouseLeave
        pib_imprimirComprobanteExLabor.Image = Me.iconos.Images("imprimir_off")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_imprimirComprobanteExLabor.MouseMove
        Me.pib_imprimirComprobanteExLabor.Image = Me.iconos.Images("imprimir_on")
    End Sub

    Private Sub pibLabMoreInfo_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pibLabMoreInfo.MouseLeave
        Me.pibLabMoreInfo.Image = Me.iconos.Images("more_info_off")
    End Sub

    Private Sub pibLabMoreInfo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pibLabMoreInfo.MouseMove
        Me.pibLabMoreInfo.Image = Me.iconos.Images("more_info_on")
    End Sub

    Private Sub BindingSource1_CurrentChanged(sender As Object, e As EventArgs) Handles BindingSource1.CurrentChanged

    End Sub

    Private Sub txtNombreExamenBuscado_KeyUp(sender As Object, e As KeyEventArgs) Handles txtNombreExamenBuscado.KeyUp
        Dim seccion = cmbTipoEstudio.SelectedValue.ToString
        Dim muestra = cmbTipoMuestra.SelectedValue
        Dim texto = txtNombreExamenBuscado.Text

        dgvExamenesBuscados.Rows.Clear()

        Dim dt As DataTable = interfaz.getExamenesLaboratorio(seccion, muestra, texto)

        For i As Integer = 0 To dt.Rows.Count() - 1 Step 1
            dgvExamenesBuscados.Rows.Add(dt.Rows(i)(0).ToString, dt.Rows(i)(1).ToString, dt.Rows(i)(2).ToString)
        Next

    End Sub


#End Region
End Class

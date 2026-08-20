Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public Class UcSolicitudMicrobiologico
    <System.ComponentModel.Category("Action")> _
    <System.ComponentModel.Description("Se gatilla al hacer clic en el botón de impresión.")> _
    Public Event Imprimir As EventHandler(Of CLS_EventoImprimir)
    Public Event Guardar As EventHandler(Of EventArgs)

#Region "Variables"
    ''' <summary>
    ''' Controlador Base de Datos
    ''' </summary>
    ''' <remarks></remarks>
    Private ReadOnly _interfaz As New ClsControlador
    Private numUsuario As String
    Private tipoUser As String
    Private rutUser As String

    <System.ComponentModel.Description("Esta integrado con LIS"), System.ComponentModel.Category("Solicitario_estatico")> _
    Property Integrado() As Boolean = True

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

    Private Sub CargarData()

        cmbPrioridad.DataSource = New BindingSource(_interfaz.GetPrioridadSolicitudCentroApoyoAmbulatorio, Nothing)
        cmbPrioridad.DisplayMember = "Value"
        cmbPrioridad.ValueMember = "Key"
        cmbPrioridad.SelectedValue = "R"

        cmbTipoEstudio.DataSource = New BindingSource(_interfaz.GetGruposLab(1, True), Nothing)
        cmbTipoEstudio.DisplayMember = "Value"
        cmbTipoEstudio.ValueMember = "Key"

        cmbTipoMuestra.DataSource = New BindingSource(_interfaz.GetMuestrasMicro(True), Nothing)
        cmbTipoMuestra.DisplayMember = "Value"
        cmbTipoMuestra.ValueMember = "Key"
    End Sub

    Private Sub LimpiarFormulario()
        'Txt_DescExamen.Text = ""
        DataGridViewExamenes.Rows.Clear()
        'grilla_DescExamenes.Rows.Clear()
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

    Private Sub cmbTipoEstudio_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbTipoEstudio.SelectedIndexChanged, cmbTipoMuestra.SelectedIndexChanged, txtNombreExamenBuscado.KeyUp
        dgvExamenesBuscados.Rows.Clear()
        dgvExamenesBuscados.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvExamenesBuscados.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Try
            Dim codTipoEstudio As String = cmbTipoEstudio.SelectedValue
            Dim codMuestra As String = cmbTipoMuestra.SelectedValue
            Dim nombreExamen As String = txtNombreExamenBuscado.Text

            For Each item As Dictionary(Of String, String) In _interfaz.GetExamenesDeCarteraMicro(codTipoEstudio, codMuestra, nombreExamen)
                Dim rowId As Integer = dgvExamenesBuscados.Rows.Add()
                dgvExamenesBuscados(0, rowId).Value = item("codExamen")
                dgvExamenesBuscados(1, rowId).Value = item("codMuestra")
                dgvExamenesBuscados(2, rowId).Value = item("examen")
                dgvExamenesBuscados(3, rowId).Value = item("Muestra")
                dgvExamenesBuscados(4, rowId).Value = item("observaciones")
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvExamenesBuscados_CellDoubleClick(ByVal sender As Object, ByVal e As Windows.Forms.DataGridViewCellEventArgs) Handles dgvExamenesBuscados.CellDoubleClick
        DataGridViewExamenes.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DataGridViewExamenes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Dim fila As DataGridViewRow = dgvExamenesBuscados.SelectedRows(0)
        Dim codigoExamen As String = fila.Cells(dgvExamenesBuscadosCodExamen.Index).Value
        Dim codigoMuestra As String = fila.Cells(dgvExamenesBuscadosCodMuestra.Index).Value
        Dim examen As String = fila.Cells(dgvExamenesBuscadosExamen.Index).Value
        Dim muestra As String = fila.Cells(dgvExamenesBuscadosMuestra.Index).Value
        Dim observacion As String = fila.Cells(dgvExamenesBuscadosObservaciones.Index).Value

        For Each row As DataGridViewRow In DataGridViewExamenes.Rows
            If ( _
                (row.Cells(DataGridViewExamenesCodigoExamen.Index).Value = codigoExamen) And _
                (row.Cells(DataGridViewExamenesCodMuestra.Index).Value = codigoMuestra) _
                 ) Then
                MessageBox.Show("Ya ha ingresado el examen en la solicitud", "SICLOPE", MessageBoxButtons.OK)
                Return
            End If
        Next

        Dim idRow As Integer = DataGridViewExamenes.Rows.Add()
        DataGridViewExamenes(DataGridViewExamenesCodigoExamen.Index, idRow).Value = codigoExamen
        DataGridViewExamenes(DataGridViewExamenesCodMuestra.Index, idRow).Value = codigoMuestra
        DataGridViewExamenes(DataGridViewExamenesExamen.Index, idRow).Value = examen
        DataGridViewExamenes(DataGridViewExamenesMuestra.Index, idRow).Value = muestra
        DataGridViewExamenes(DataGridViewExamenesObservacion.Index, idRow).Value = observacion
    End Sub

    Private Sub pibLabMoreInfo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pibLabMoreInfo.Click
        Process.Start("Http://10.6.30.142/laboratorio")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_eliminarExamenPrestacion.Click
        Try
            DataGridViewExamenes.Rows.Remove(DataGridViewExamenes.SelectedRows(0))
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pib_agregarExamenPrestacion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_agregarExamenPrestacion.Click
        dgvExamenesBuscados_CellDoubleClick(Nothing, Nothing)
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_grabarSolPabellon.Click
        Dim buscarCodigo As FRM_Codigo = New FRM_Codigo(_interfaz)
        buscarCodigo.Activate()
        buscarCodigo.BringToFront()
        buscarCodigo.ShowDialog()

        numUsuario = buscarCodigo.numCodigo
        tipoUser = buscarCodigo.tipoUser
        rutUser = buscarCodigo.rutUser

        If numUsuario = "" Then
            MsgBox("No tiene código asociado para ingreso a box, comunicarse con infórmatica", vbCritical)
            Exit Sub
        Else
            If tipoUser <> "0001" And tipoUser <> "0009" Then
                MsgBox("Sólo los Médicos pueden solicitar exámenes de laboratorio. ", vbCritical)
                Exit Sub
            End If
        End If

        RaiseEvent Guardar(Me, Nothing)

        For Each row As DataGridViewRow In DataGridViewExamenes.Rows
            If (row.DefaultCellStyle.BackColor = Color.LightGreen) Then
                Dim result As Integer = MessageBox.Show("Este mensaje ya se ha enviado en el pasado, ¿Esta seguro que quiere volver a solicitarlo?", "Solicitario", MessageBoxButtons.YesNo)
                If (result = DialogResult.Yes) Then
                    Exit For
                Else
                    Return
                End If
            End If
        Next
        Dim tratamientoMicrobiologico As String = Nothing
        Dim tipoExamen As String
        If DataGridViewExamenes.Rows.Count = 0 Then
            MsgBox("Debe contener al menos un exámen para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If

        If Not cbSinTratamiento.Checked And txtTratamientoAntimicrobianoActual.Text.Trim.Equals("") Then
            MsgBox("Debe indicar el tratamiento antimicrobiano actual o indicar que no tiene", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If

        If Not (rbIAAS.Checked Or rbCOM.Checked) Then
            MsgBox("Debe indicar el tipo de examen", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If

        If rbIAAS.Checked Then
            tipoExamen = rbIAAS.Tag
        Else
            tipoExamen = rbCOM.Tag
        End If

        If Not cbSinTratamiento.Checked Then
            tratamientoMicrobiologico = txtTratamientoAntimicrobianoActual.Text
        End If

        Dim aGrabar As New ClsSolicitudDeApoyo(1, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, cmbPrioridad.SelectedValue, rutUser)
        For Each fila As DataGridViewRow In DataGridViewExamenes.Rows
            aGrabar.ListaSolicitudDeApoyos.Add(New ClsItemSolicitudDeApoyo(fila.Cells(0).Value.ToString, 1, fila.Cells(1).Value.ToString))
        Next
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 2, integrado:= Integrado)
        _interfaz.GrabarDetalleSolicitudMicrobiologica(nuevoId, 1, tratamientoMicrobiologico, tipoExamen)
        CargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub cbSinTratamiento_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cbSinTratamiento.CheckedChanged
        txtTratamientoAntimicrobianoActual.Enabled = Not cbSinTratamiento.Checked
        If cbSinTratamiento.Checked Then
            txtTratamientoAntimicrobianoActual.Text = ""
        End If
    End Sub

    Public Sub CargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "1", FechaAtencion, 2)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "1", NumeroPaciente, 2)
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

    Private Sub BindingSource1_PositionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles BindingSource1.PositionChanged
        DataGridViewExamenes.Rows.Clear()
        DataGridViewExamenes.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DataGridViewExamenes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud = 0 Then
            lblIde.Text = "NUEVO"
            lblNombreMedico.Text = ""
            lblFecha.Text = ""
            txtTratamientoAntimicrobianoActual.Text = ""
            cbSinTratamiento.Checked = False
            rbIAAS.Checked = False
            rbCOM.Checked = False
            Exit Sub
        End If
        Dim solicitud As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo)) = _interfaz.GetSolicitudCentroApoyo(idSolicitud, 1,2)
        cmbPrioridad.SelectedValue = solicitud.Key
        For Each item As ClsItemSolicitudDeApoyo In solicitud.Value
            dim rowId as integer = DataGridViewExamenes.Rows.Add(item.CodigoPrestacion, item.Observacion, item.Prestacion, item.Muestra, item.ObsMuestra)
            DataGridViewExamenes.rows(rowId).DefaultCellStyle.BackColor = Color.LightGreen
            lblIde.Text = idSolicitud
            lblNombreMedico.Text = item.Profesional
            lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Next
        Dim detalle As Dictionary(Of String, String) = _interfaz.GetDetalleSolicitudMicrobiologica(idSolicitud, 1)
        If detalle("tratamiento").Length = 0 Then
            cbSinTratamiento.Checked = True
        Else
            cbSinTratamiento.Checked = False
            txtTratamientoAntimicrobianoActual.Text = detalle("tratamiento")
        End If
        rbIAAS.Checked = (rbIAAS.Tag = detalle("tipoExamen"))
        rbCOM.Checked = (rbCOM.Tag = detalle("tipoExamen"))
    End Sub

#Region "Hover en botones"
    Private Sub pib_agregarExamenPrestacion_MouseLeave(ByVal sender As Object, ByVal e As EventArgs) Handles pib_agregarExamenPrestacion.MouseLeave
        pib_agregarExamenPrestacion.Image = iconos.Images("retroceso_off")
    End Sub

    Private Sub pib_agregarExamenPrestacion_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles pib_agregarExamenPrestacion.MouseMove
        pib_agregarExamenPrestacion.Image = iconos.Images("retroceso_on")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_MouseLeave(ByVal sender As Object, ByVal e As EventArgs) Handles pib_eliminarExamenPrestacion.MouseLeave
        pib_eliminarExamenPrestacion.Image = iconos.Images("eliminar_off")
    End Sub

    Private Sub pib_eliminarExamenPrestacion_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles pib_eliminarExamenPrestacion.MouseMove
        pib_eliminarExamenPrestacion.Image = iconos.Images("eliminar_on")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseLeave(ByVal sender As Object, ByVal e As EventArgs) Handles pib_grabarSolPabellon.MouseLeave
        pib_grabarSolPabellon.Image = iconos.Images("grabar_off")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles pib_grabarSolPabellon.MouseMove
        pib_grabarSolPabellon.Image = iconos.Images("grabar_on")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseLeave(ByVal sender As Object, ByVal e As EventArgs) Handles pib_imprimirComprobanteExLabor.MouseLeave
        pib_imprimirComprobanteExLabor.Image = iconos.Images("imprimir_off")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles pib_imprimirComprobanteExLabor.MouseMove
        pib_imprimirComprobanteExLabor.Image = iconos.Images("imprimir_on")
    End Sub

    Private Sub pibLabMoreInfo_MouseLeave(ByVal sender As Object, ByVal e As EventArgs) Handles pibLabMoreInfo.MouseLeave
        pibLabMoreInfo.Image = iconos.Images("more_info_off")
    End Sub

    Private Sub pibLabMoreInfo_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles pibLabMoreInfo.MouseMove
        pibLabMoreInfo.Image = iconos.Images("more_info_on")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_Click(sender As Object, e As EventArgs) Handles pib_imprimirComprobanteExLabor.Click
        'If BindingSource1.Current = 0 Then
        '    pib_grabarSolPabellon_Click(Nothing, Nothing)
        'End If
        RaiseEvent Imprimir(Me, New CLS_EventoImprimir(BindingSource1.Current, 1, NumeroPaciente))
    End Sub
#End Region

    Private Sub UcSolicitudMicrobiologico_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class

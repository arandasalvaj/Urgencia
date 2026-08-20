Imports Solicitario.Clases.Compartido
Imports Solicitario.Clases_Generales
Imports Solicitario.solicitud_laboratorio

Public Class SolicitudBancoSangreAnalitica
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
        End Get
        Set(ByVal value As Boolean)
        End Set
    End Property
#End Region

    Private Sub IntentarConectar()
        Try
            _interfaz.Conectar(Usuario, Password, Servidor)
        Catch ex As Exception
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

#Region "Funciones"
    Public Sub GuardarSolicitudExamenLaboratorio(ByVal sender As Object, ByVal e As EventArgs)
        Dim check As CheckBox = sender
        Dim descExamen As String
        Dim codExamen As String

        Dim infoSeleccionada As Dictionary(Of String, String) = check.Tag

        descExamen = check.Text
        codExamen = infoSeleccionada("codigo")

        If Not codExamen Is Nothing Then
            AgregarOQuitarExamenDesdeRecurrentes(New ClsCombo(codExamen, descExamen), check.CheckState)
        End If
    End Sub

    Private Sub CargarData()
        cmbPrioridad.DataSource = New BindingSource(_interfaz.GetPrioridadSolicitudCentroApoyoAmbulatorio, Nothing)
        cmbPrioridad.DisplayMember = "Value"
        cmbPrioridad.ValueMember = "Key"
        cmbPrioridad.SelectedValue = "R"
    End Sub

    ''' <summary>
    ''' Busca exámenes dependiendo de la búsqueda ingresada por el usuario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub BuscarExamen()
        grilla_DescExamenes.Rows.Clear()
        If Txt_DescExamen.Text.Trim <> "" Then
            Dim listaExamenes As List(Of ClsExamenes) = _interfaz.GetExamenesPorNombreBancoSangre(Txt_DescExamen.Text)
            CargarGrillaExamenes(listaExamenes, grilla_DescExamenes)
        End If
    End Sub

    Public Sub CargarGrillaExamenes(ByVal listaExam As List(Of ClsExamenes), ByVal grilla As DataGridView)
        Dim exa As ClsExamenes
        'Dim posicion As Integer = 0
        Dim indice As Integer = 0
        If listaExam.Count > 0 Then

            For Each exa In listaExam
                grilla.Rows.Add()
                grilla.Item(0, indice).Value = exa.GetCodigoPrestacion
                grilla.Item(1, indice).Value = exa.GetDescripcionPres

                indice = indice + 1
            Next exa
            grilla.Columns.Item(1).Width = 306
            grilla.Columns.Item(1).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            grilla.Columns.Item(0).Visible = False
        End If
    End Sub

    ''' <summary>
    ''' Ingresa el exámen seleccionado a la lista de exámenes actuales.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SeleccionarExamenDeBuscador()
        Try
            Dim codigo As String = grilla_DescExamenes.Item(0, grilla_DescExamenes.CurrentCell.RowIndex).Value
            Dim nombre As String = grilla_DescExamenes.Item(1, grilla_DescExamenes.CurrentCell.RowIndex).Value
            DataGridViewExamenes.Rows.Add(codigo, nombre)
        Catch ex As Exception
            ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
        End Try
    End Sub

    ''' <summary>
    ''' Elimina el exámen actual seleccionado.
    ''' No elimina en base de datos hasta que el usuario graba la solicitud.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EliminarExamenSeleccionado()
        If Not DataGridViewExamenes.SelectedCells.Count = 0 Then
            DataGridViewExamenes.Rows.RemoveAt(DataGridViewExamenes.CurrentCell.RowIndex)
        End If
    End Sub

    ''' <summary>
    ''' Limpia el formulario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LimpiarFormulario()
        Txt_DescExamen.Text = ""
        DataGridViewExamenes.Rows.Clear()
        grilla_DescExamenes.Rows.Clear()
    End Sub

    ''' <summary>
    ''' Agrega o elimina el exámen recurrente a los exámenes solicitados.
    ''' </summary>
    ''' <param name="combo">Combo al que se le hizo check o uncheck</param>
    ''' <param name="checkeado">Si fue checkeado o uncheked</param>
    ''' <remarks></remarks>
    Private Sub AgregarOQuitarExamenDesdeRecurrentes(ByVal combo As ClsCombo, ByVal checkeado As CheckState)
        '------------------------------------------------------------------------------
        ' En caso de que el combo no este definido, no hace nada.
        '------------------------------------------------------------------------------
        If Not combo Is Nothing Then
            Dim codigo As String = combo.ObtId()
            Dim nombre As String = combo.ObtDescripcion
            '------------------------------------------------------------------------------
            ' Si desmarco el check, se elimina el exámen de los exámenes actuales.
            ' Si marco el check, se agrega a la lista de exámenes actuales.
            '------------------------------------------------------------------------------
            If Not codigo Is Nothing Then
                If checkeado = CheckState.Unchecked Then
                    For Each fila As DataGridViewRow In DataGridViewExamenes.Rows
                        If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                            DataGridViewExamenes.Rows.Remove(fila)
                            Return
                        End If
                    Next
                End If
                If checkeado = CheckState.Checked Then
                    Try
                        DataGridViewExamenes.Rows.Add(codigo, nombre)
                    Catch ex As Exception
                        ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
                    End Try
                End If
            End If

        End If
    End Sub

    ''' <summary>
    ''' Valida que el ingreso a la grilla de exámenes actuales sea valida.
    ''' No deben existir dos exámenes con el mismo código.
    ''' </summary>
    ''' <param name="sender">La grilla de exámenes actuales.</param>
    ''' <param name="indiceElementoAgregado">Índice de la fila agregada.</param>
    ''' <remarks></remarks>
    Private Sub validarExamenesNoRepetidos(ByVal sender As DataGridView, ByVal indiceElementoAgregado As Integer)
        '------------------------------------------------------------------------------
        ' Valida que el exámen solicitado no este en la lista de exámenes solicitados
        '------------------------------------------------------------------------------
        Dim codigo As String = sender.Rows(indiceElementoAgregado).Cells(0).Value
        For Each fila As DataGridViewRow In sender.Rows
            If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                If Not fila.Index = indiceElementoAgregado Then
                    sender.Rows.RemoveAt(indiceElementoAgregado)
                    MsgBox("Ya se encuentra ingresado el exámen solicitado", MsgBoxStyle.Critical, "No se pudo procesar la petición.")
                    Return
                End If
            End If
        Next
    End Sub
#End Region

#Region "Eventos"
    Private Sub Txt_DescExamen_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Txt_DescExamen.TextChanged
        BuscarExamen()
    End Sub

    Private Sub grilla_DescExamenes_CellContentDoubleClick(ByVal sender As Object, ByVal e As Windows.Forms.DataGridViewCellEventArgs) Handles grilla_DescExamenes.CellContentDoubleClick
        SeleccionarExamenDeBuscador()
    End Sub

    Private Sub pib_agregarExamenPrestacion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_agregarExamenPrestacion.Click
        SeleccionarExamenDeBuscador()
    End Sub

    Private Sub pib_LimpiarExaLaboratorio_Click(ByVal sender As Object, ByVal e As EventArgs)
        LimpiarFormulario()
    End Sub

    Private Sub pib_eliminarExamenPrestacion_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_eliminarExamenPrestacion.Click
        EliminarExamenSeleccionado()
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_grabarSolPabellon.Click
        If DataGridViewExamenes.Rows.Count = 0 Then
            MsgBox("Debe contener al menos un exámen para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If
        Dim aGrabar As New ClsSolicitudDeApoyo(4, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, cmbPrioridad.SelectedValue, "")
        For Each fila As DataGridViewRow In DataGridViewExamenes.Rows
            aGrabar.ListaSolicitudDeApoyos.Add(New ClsItemSolicitudDeApoyo(fila.Cells(0).Value, 1, ""))
        Next
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 4)
        CargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub pib_imprimirComprobanteExLabor_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pib_imprimirComprobanteExLabor.Click
        If BindingSource1.Current = 0 Then
            pib_grabarSolPabellon_Click(Nothing, Nothing)
        End If

        RaiseEvent Imprimir(Me, New CLS_EventoImprimir(BindingSource1.Current, 4, Me.NumeroPaciente))
        'CLS_Reporte.Conexion_CrystalE(rpt, interfaz.getUsuario, interfaz.getClave, interfaz.getServer)
        'CLS_Reporte.MostrarReporteE(rpt)
    End Sub

    Private Sub DataGridViewExamenes_RowsAdded(ByVal sender As Object, ByVal e As Windows.Forms.DataGridViewRowsAddedEventArgs) Handles DataGridViewExamenes.RowsAdded
        validarExamenesNoRepetidos(sender, e.RowIndex)
    End Sub
#End Region

#Region "Hover en botones"
    'Private Sub pib_LimpiarExaLaboratorio_MouseLeave(ByVal sender As Object, ByVal e As EventArgs)
    '    pib_LimpiarExaLaboratorio.Image = iconos.Images("borrar_off")
    'End Sub

    'Private Sub pib_LimpiarExaLaboratorio_MouseMove(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs)
    '    pib_LimpiarExaLaboratorio.Image = iconos.Images("borrar_on")
    'End Sub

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
#End Region

    Private Sub BindingSource1_PositionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles BindingSource1.PositionChanged
        DataGridViewExamenes.Rows.Clear()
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
            DataGridViewExamenes.Rows.Add(item.CodigoPrestacion, item.Prestacion)
            lblIde.Text = idSolicitud
            lblNombreMedico.Text = item.Profesional
            lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Next
    End Sub

    Private Sub pibLabMoreInfo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles pibLabMoreInfo.Click
        Process.Start("Http://10.6.30.142/laboratorio")
    End Sub

    Private Sub UC_SolicitudLaboratorio_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        lblNombreMedico.Text = ""
        lblNombreMedico.Text = ""
        lblFecha.Text = ""
        lblIde.Text = ""
    End Sub
End Class

Imports Solicitario.Clases.Compartido
Imports Solicitario.clases_generales

Public Class UC_Procedimiento
    Public Event Imprimir As EventHandler(Of EventArgs)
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
                cargarIndice()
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

    ''' <summary>
    ''' Elimina el exámen de rayos actual seleccionado.
    ''' No elimina en base de datos hasta que el usuario graba la solicitud.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub eliminarExamenRayoSeleccionado()
        If Not DataGridViewProcedimientos.SelectedCells.Count = 0 Then
            DataGridViewProcedimientos.Rows.RemoveAt(DataGridViewProcedimientos.CurrentCell.RowIndex)
        End If
    End Sub

    ''' <summary>
    ''' Limpia el formulario
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub limpiarFormulario()
        Txt_DescProced.Text = ""
        grilla_DescProcedimiento.Rows.Clear()
        DataGridViewProcedimientos.Rows.Clear()
    End Sub

    ''' <summary>
    ''' Valida que el ingreso a la grilla de procedimientos actuales sea valida.
    ''' No deben existir dos exámenes con el mismo código.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="indiceElementoAgregado"></param>
    ''' <remarks></remarks>
    Private Sub validarProcedimientosNoRepetidos(ByVal sender As DataGridView, ByVal indiceElementoAgregado As Integer)
        '------------------------------------------------------------------------------
        ' Valida que el exámen solicitado no este en la lista de exámenes solicitados
        '------------------------------------------------------------------------------
        Dim codigo As String = sender.Rows(indiceElementoAgregado).Cells(0).Value
        For Each fila As DataGridViewRow In CType(sender, DataGridView).Rows
            If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                If Not fila.Index = indiceElementoAgregado Then
                    CType(sender, DataGridView).Rows.RemoveAt(indiceElementoAgregado)
                    MsgBox("Ya se encuentra ingresado el procedimiento solicitado", MsgBoxStyle.Critical, "No se pudo procesar la petición.")
                    Return
                End If
            End If
        Next
    End Sub

    Private Sub seleccionarProcedimientoDeBuscador()
        If Me.grilla_DescProcedimiento.Rows.Count > 0 Then
            Dim codigo As String = Me.grilla_DescProcedimiento.Item(0, Me.grilla_DescProcedimiento.CurrentCell.RowIndex).Value
            Dim nombre As String = Me.grilla_DescProcedimiento.Item(1, Me.grilla_DescProcedimiento.CurrentCell.RowIndex).Value
            Try
                DataGridViewProcedimientos.Rows.Add(codigo, nombre)
            Catch ex As Exception
                ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
            End Try
        End If

        Me.DataGridViewProcedimientos.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.DataGridViewProcedimientos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub buscarExamen()
        grilla_DescProcedimiento.Rows.Clear()
        
        realizarBusqueda()
        Me.grilla_DescProcedimiento.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.grilla_DescProcedimiento.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub realizarBusqueda()

        For Each item As KeyValuePair(Of String, String) In _interfaz.getProcedimientosPorNombre(Me.Txt_DescProced.Text)
            Me.grilla_DescProcedimiento.Rows.Add(item.Key, item.Value)
        Next

        Me.grilla_DescProcedimiento.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.grilla_DescProcedimiento.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridViewProcedimientos.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Me.DataGridViewProcedimientos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
    End Sub

    Private Sub SolicitudImagenologia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub

    Private Sub grabarExamen()

        MsgBox("Información guardada", MsgBoxStyle.OkOnly, "SICLOPE")
    End Sub

    ''' <summary>
    ''' Agrega o elimina el procedimiento recurrente a los procedimientos solicitados.
    ''' </summary>
    ''' <param name="combo">Combo al que se le hizo check o uncheck</param>
    ''' <param name="checkeado">Si fue checkeado o uncheked</param>
    ''' <remarks></remarks>
    Private Sub agregarOQuitarExamenDesdeRecurrentes(ByVal combo As ClsCombo, ByVal checkeado As CheckState)
        '------------------------------------------------------------------------------
        ' En caso de que el combo no este definido, no hace nada.
        '------------------------------------------------------------------------------
        If Not combo Is Nothing Then
            Dim codigo As String = combo.obtId()
            Dim nombre As String = combo.obtDescripcion
            '------------------------------------------------------------------------------
            ' Si desmarco el check, se elimina el procedimiento de los procedimientos actuales.
            ' Si marco el check, se agrega a la lista de procedimientos actuales.
            '------------------------------------------------------------------------------
            If Not codigo Is Nothing Then
                If checkeado = CheckState.Unchecked Then
                    For Each fila As DataGridViewRow In DataGridViewProcedimientos.Rows
                        If CType(fila.Cells(0).Value, String).Trim.Equals(codigo.Trim) Then
                            DataGridViewProcedimientos.Rows.Remove(fila)
                            Return
                        End If
                    Next
                End If
                If checkeado = CheckState.Checked Then
                    Try
                        DataGridViewProcedimientos.Rows.Add(codigo, nombre, "Generar")
                    Catch ex As Exception
                        ' El valor esta repetido, el evento de la grilla se encarga de mostrar el error
                    End Try
                End If
            End If

        End If
    End Sub

    Private Sub Txt_DescExamenRayo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txt_DescProced.TextChanged
        buscarExamen()
    End Sub

    Private Sub pib_agregarExamenRayo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_agregarProcedimiento.Click
        seleccionarProcedimientoDeBuscador()
    End Sub

    Private Sub grilla_DescExamenRayo_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grilla_DescProcedimiento.CellDoubleClick
        seleccionarProcedimientoDeBuscador()
    End Sub

    Private Sub DataGridViewExamenRayo_RowsAdded(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewRowsAddedEventArgs) Handles DataGridViewProcedimientos.RowsAdded
        validarProcedimientosNoRepetidos(sender, e.RowIndex)
    End Sub

    Private Sub pib_eliminarExamenRayo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        eliminarExamenRayoSeleccionado()
    End Sub

    Private Sub pib_LimpiarExamenRayo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_LimpiarProcedimiento.Click
        limpiarFormulario()
    End Sub

    Private Sub pib_grabarSolPabellon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.Click
        If DataGridViewProcedimientos.Rows.Count = 0 Then
            MsgBox("Debe contener al menos un exámen para ser solicitado", MsgBoxStyle.Critical, "SICLOPE")
            Exit Sub
        End If
        Dim aGrabar As New ClsSolicitudDeApoyo(3, TipoAtencion, ReferenciaEpisodio, Servicio, TipoServicio, Cama, NumeroPaciente, "R", "")
        For Each fila As DataGridViewRow In DataGridViewProcedimientos.Rows
            aGrabar.ListaSolicitudDeApoyos.Add(New ClsItemSolicitudDeApoyo(fila.Cells(0).Value, 2, ""))
        Next
        Dim nuevoId As String = _interfaz.GrabarSolicitudCentroApoyoAmbulatorio(aGrabar, 1)
        cargarIndice()
        BindingNavigatorMovePreviousItem.PerformClick()
        MsgBox("Solicitud guardada: " + nuevoId, MsgBoxStyle.Information, "SICLOPE")
    End Sub

    Private Sub pib_imprimirExamenRayo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirProcedimiento.Click
        If BindingSource1.Current = 0 Then
            pib_grabarSolPabellon_Click(Nothing, Nothing)
        End If

        Dim checkTimbre As New FrmTimbre
        checkTimbre.Show()
        Dim tieneTimbre As Boolean = checkTimbre.Record(NumeroPaciente)
        checkTimbre.Hide()
        _idActual = BindingSource1.Current
        If tieneTimbre Then
            MereceTimbre = "'1'"
        Else
            MereceTimbre = "'0'"
        End If
        RaiseEvent Imprimir(Me, New EventArgs())
    End Sub

    Private Sub clb_ExamenRayo_ItemCheck(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ItemCheckEventArgs) Handles clb_procedimientos.ItemCheck
        agregarOQuitarExamenDesdeRecurrentes(CType(sender, CheckedListBox).Items(e.Index), e.NewValue)
    End Sub

    Private Sub cargarIndice()
        Dim indiceIdSolicitud As List(Of String) = Nothing

        Try
            If TipoAtencion = "O" Then
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyoAmbulatorio(NumeroPaciente, "3", FechaAtencion, 1)
            Else
                indiceIdSolicitud = _interfaz.GetIdeSolicitudCentroApoyo(TipoAtencion, ReferenciaEpisodio, "3", NumeroPaciente, 1)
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

    Private Sub BindingSource1_PositionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingSource1.PositionChanged
        DataGridViewProcedimientos.Rows.Clear()
        Dim idSolicitud As String = BindingSource1.Current
        If idSolicitud = 0 Then
            lblIde.Text = "NUEVO"
            lblNombreMedico.Text = ""
            lblFecha.Text = ""
            Exit Sub
        End If
        Dim solicitud As KeyValuePair(Of String, List(Of ClsItemSolicitudDeApoyo)) = _interfaz.GetSolicitudCentroApoyo(idSolicitud, 3)
        'cmbPrioridad.SelectedValue = solicitud.Key
        For Each item As ClsItemSolicitudDeApoyo In solicitud.Value
            DataGridViewProcedimientos.Rows.Add(item.CodigoPrestacion, item.Prestacion)
            lblIde.Text = idSolicitud
            lblNombreMedico.Text = item.Profesional
            lblFecha.Text = item.Fecha.ToString("dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Next
    End Sub

    Private Sub pib_LimpiarExamenRayo_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_LimpiarProcedimiento.MouseLeave
        pib_LimpiarProcedimiento.Image = iconos.Images("borrar_off")
    End Sub

    Private Sub pib_LimpiarExamenRayo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_LimpiarProcedimiento.MouseMove
        pib_LimpiarProcedimiento.Image = iconos.Images("borrar_on")
    End Sub

    Private Sub pib_agregarExamenRayo_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_agregarProcedimiento.MouseLeave
        pib_agregarProcedimiento.Image = iconos.Images("retroceso_off")
    End Sub

    Private Sub pib_agregarExamenRayo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_agregarProcedimiento.MouseMove
        pib_agregarProcedimiento.Image = iconos.Images("retroceso_on")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_grabarSolPabellon.MouseLeave
        pib_grabarSolPabellon.Image = iconos.Images("grabar_off")
    End Sub

    Private Sub pib_grabarSolPabellon_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_grabarSolPabellon.MouseMove
        pib_grabarSolPabellon.Image = iconos.Images("grabar_on")
    End Sub

    Private Sub pib_imprimirExamenRayo_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pib_imprimirProcedimiento.MouseLeave
        pib_imprimirProcedimiento.Image = iconos.Images("imprimir_off")
    End Sub

    Private Sub pib_imprimirExamenRayo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pib_imprimirProcedimiento.MouseMove
        pib_imprimirProcedimiento.Image = iconos.Images("imprimir_on")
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

    Private Sub CargarData()
        
    End Sub
End Class
